using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Object=UnityEngine.Object;

public static class Assignment13Setup {
 [MenuItem("Pirate Bombs/Assignment 13/Configure Juice Pass")]
 public static void Configure(){
  if(EditorApplication.isPlaying)throw new Exception("Exit Play mode first.");
  var scene=EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
  AssetDatabase.Refresh();
  var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/VFX/HitFlash.shadergraph");
  if(shader==null||ShaderUtil.ShaderHasError(shader))throw new Exception("HitFlash graph failed import");
  var flash=AssetDatabase.LoadAssetAtPath<Material>("Assets/VFX/HitFlash.mat");
  if(flash==null){flash=new Material(shader);AssetDatabase.CreateAsset(flash,"Assets/VFX/HitFlash.mat");}
  flash.EnableKeyword("_USE_COLOR");flash.SetFloat("_FlashAmount",0);
  var death=CreateDeath();
  foreach(var player in Object.FindObjectsByType<PlayerHealth>(FindObjectsInactive.Include,FindObjectsSortMode.None))ConfigureFlash(player.gameObject,flash);
  foreach(var enemy in Object.FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include,FindObjectsSortMode.None)){
   ConfigureFlash(enemy.gameObject,flash);Get<EnemyDeathEffect>(enemy.gameObject).prefab=death;
  }
  var bomb=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Bomb.prefab").GetComponent<Bomb>();
  string explosionPath=AssetDatabase.GetAssetPath(bomb.explosionPrefab);
  foreach(var path in new[]{"Assets/Prefab/VFX/RunDust.prefab","Assets/Prefab/VFX/JumpDust.prefab","Assets/Prefab/VFX/LandingDust.prefab",explosionPath}.Distinct()){
   var root=PrefabUtility.LoadPrefabContents(path);Get<JuiceVisual>(root);PrefabUtility.SaveAsPrefabAsset(root,path);PrefabUtility.UnloadPrefabContents(root);
  }
  var juice=GameObject.Find("JuiceEffects")??new GameObject("JuiceEffects");Get<HitStop>(juice);
  var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/VFX/JuiceVolume.asset");
  if(profile==null){profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,"Assets/VFX/JuiceVolume.asset");}
  var bloom=Override<Bloom>(profile);bloom.threshold.Override(0.85f);bloom.intensity.Override(0.15f);bloom.scatter.Override(0.45f);bloom.highQualityFiltering.Override(false);
  var color=Override<ColorAdjustments>(profile);color.contrast.Override(4);color.saturation.Override(3);color.colorFilter.Override(new Color(1,0.985f,0.96f));
  var vignette=Override<Vignette>(profile);vignette.intensity.Override(0.12f);vignette.smoothness.Override(0.3f);
  var volume=Get<Volume>(juice);volume.isGlobal=true;volume.priority=10;volume.weight=1;volume.sharedProfile=profile;
  var camera=Camera.main.GetUniversalAdditionalCameraData();camera.renderPostProcessing=true;camera.volumeLayerMask=1;
  var post=Get<JuicePostProcessing>(juice);post.volume=volume;post.gameplayCamera=camera;
  var ui=Object.FindFirstObjectByType<AssignmentUI>();var parent=ui.menuPanel.transform;
  // Reuse existing panel and its fitter. Fit the new row without moving mobile controls.
  parent.GetComponent<RectTransform>().sizeDelta=new Vector2(650,710);
  Move(parent,"Title",0,317);Move(parent,"Progress",0,265);
  for(int i=0;i<3;i++)Move(parent,"Level"+(i+1),0,210-i*60);
  Move(parent,"VolumeLabel",0,45);Move(parent,"SoundVolume",0,10);Move(parent,"SfxVolumeLabel",0,-30);Move(parent,"SfxVolume",0,-65);
  Move(parent,"ResetProgress",-140,-180);Move(parent,"Resume",140,-180);Move(parent,"MainMenu",0,-243);Move(parent,"SaveStatus",0,-294);Move(parent,"AudioCredits",0,-333);
  if(ui.juiceToggle==null){
   var row=Rect("Juice Effects",parent,new Vector2(0,-122),new Vector2(360,40));
   var toggle=row.gameObject.AddComponent<Toggle>();
   var box=Rect("Box",row,new Vector2(-140,0),new Vector2(30,30)).gameObject.AddComponent<Image>();box.color=new Color(.15f,.23f,.3f);
   var check=Rect("Checkmark",box.transform,Vector2.zero,new Vector2(20,20)).gameObject.AddComponent<Image>();check.color=new Color(1,.8f,.35f);
   toggle.targetGraphic=box;toggle.graphic=check;toggle.isOn=true;
   var label=Object.Instantiate(ui.menuTitle,row);label.name="Label";label.text="Juice Effects";label.fontSize=23;label.alignment=TextAnchor.MiddleLeft;label.raycastTarget=false;
   label.rectTransform.anchoredPosition=new Vector2(35,0);label.rectTransform.sizeDelta=new Vector2(290,40);
   ui.juiceToggle=toggle;
  }
  Get<Image>(ui.juiceToggle.gameObject).color=Color.clear;
  ui.confirmationPanel.transform.Find("ConfirmExplanation").GetComponent<Text>().text="Levels, Music, SFX and Juice Effects return to defaults.";
  if(Object.FindFirstObjectByType<FpsCounter>()==null){
   var label=Object.Instantiate(ui.hud,ui.pauseButton.transform.parent);label.name="FPS Counter";label.text="FPS ...";label.fontSize=20;label.alignment=TextAnchor.MiddleRight;label.raycastTarget=false;
   var r=label.rectTransform;r.anchorMin=r.anchorMax=Vector2.one;r.pivot=Vector2.one;r.anchoredPosition=new Vector2(-18,-70);r.sizeDelta=new Vector2(150,30);
   label.gameObject.AddComponent<FpsCounter>().label=label;
  }
  EditorUserBuildSettings.development=true;EditorUserBuildSettings.connectProfiler=true;EditorUserBuildSettings.buildWithDeepProfilingSupport=false;
  EditorUtility.SetDirty(profile);EditorUtility.SetDirty(flash);EditorUtility.SetDirty(ui);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  File.WriteAllText("Library/Assignment13-setup.txt","Configured scene, prefabs, graph material, volume, camera, settings toggle, FPS and development profiling.\n");
 }
 static T Get<T>(GameObject go) where T:Component {var c=go.GetComponent<T>();return c==null?go.AddComponent<T>():c;}
 static void ConfigureFlash(GameObject go,Material material){Get<HitFlash>(go);go.GetComponent<SpriteRenderer>().sharedMaterial=material;}
 static T Override<T>(VolumeProfile profile) where T:VolumeComponent {
  if(profile.TryGet<T>(out var value))return value;
  value=profile.Add<T>(false);AssetDatabase.AddObjectToAsset(value,profile);return value;
 }
 static RectTransform Rect(string name,Transform parent,Vector2 position,Vector2 size){var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchoredPosition=position;r.sizeDelta=size;return r;}
 static void Move(Transform parent,string name,float x,float y){parent.Find(name).GetComponent<RectTransform>().anchoredPosition=new Vector2(x,y);}
 static ParticleSystem CreateDeath(){
  const string path="Assets/Prefab/VFX/EnemyDeath.prefab";
  var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(existing!=null)return existing.GetComponent<ParticleSystem>();
  var material=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
  material.SetFloat("_Surface",1);material.SetFloat("_Blend",0);material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);material.SetFloat("_ZWrite",0);material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");material.renderQueue=3000;
  AssetDatabase.CreateAsset(material,"Assets/VFX/DeathDust.mat");
  var root=new GameObject("EnemyDeath");var ps=root.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
  var main=ps.main;main.loop=false;main.duration=.55f;main.startLifetime=new ParticleSystem.MinMaxCurve(.25f,.55f);main.startSpeed=new ParticleSystem.MinMaxCurve(.5f,1.8f);main.startSize=new ParticleSystem.MinMaxCurve(.045f,.09f);main.startColor=new ParticleSystem.MinMaxGradient(new Color(.65f,.48f,.26f),new Color(1,.85f,.55f));main.gravityModifier=.15f;main.maxParticles=12;main.simulationSpace=ParticleSystemSimulationSpace.World;main.useUnscaledTime=true;
  var emission=ps.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(0,12)});
  var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Circle;shape.radius=.2f;
  var color=ps.colorOverLifetime;color.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(0,1)});color.color=gradient;
  var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=material;renderer.sortingOrder=20;
  root.AddComponent<JuiceVisual>();root.AddComponent<RealtimeEffectLifetime>();
  var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab.GetComponent<ParticleSystem>();
 }
 [MenuItem("Pirate Bombs/Assignment 13/Prepare Development Profiling")]
 public static void PrepareProfiler(){EditorUserBuildSettings.development=true;EditorUserBuildSettings.connectProfiler=true;EditorUserBuildSettings.buildWithDeepProfilingSupport=false;}
}
