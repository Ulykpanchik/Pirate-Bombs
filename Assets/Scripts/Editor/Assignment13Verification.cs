using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;

[InitializeOnLoad]
public static class Assignment13Verification {
 const string Folder="Library/Assignment13Tests", Report=Folder+"/verification.txt";
 static IEnumerator routine;static double deadline;static bool failed;
 static Assignment13Verification(){
  EditorApplication.update+=Tick;
  EditorApplication.update+=Poll;
  EditorApplication.playModeStateChanged+=state=>{
   if(SessionState.GetBool("Assignment13.Tests",false)&&state==PlayModeStateChange.EnteredPlayMode){routine=PlayTests();deadline=EditorApplication.timeSinceStartup+180;}
   if(SessionState.GetBool("Assignment13.Finish",false)&&state==PlayModeStateChange.EnteredEditMode){SessionState.SetBool("Assignment13.Finish",false);if(Application.isBatchMode)EditorApplication.Exit(failed?1:0);}
  };
  Application.logMessageReceived+=(message,stack,type)=>{if(SessionState.GetBool("Assignment13.Tests",false)&&(type==LogType.Exception||type==LogType.Error||type==LogType.Assert))File.AppendAllText(Folder+"/runtime-errors.txt",message+"\n"+stack+"\n");};
 }
 static void Poll(){
  const string command="Library/Assignment13-command.txt";
  if(EditorApplication.isCompiling||EditorApplication.isUpdating||!File.Exists(command))return;
  string action=File.ReadAllText(command).Trim();File.Delete(command);
  try {
   if(action=="tests")Run();
   else if(action=="setup")Assignment13Setup.Configure();
   else if(action=="audio-tests")Assignment12Verification.Run();
   else if(action=="save-tests")Assignment11Verification.Run();
   else if(action=="stop") {SessionState.SetBool("Assignment13.Tests",false);EditorApplication.isPlaying=false;}
   else if(action=="refresh")AssetDatabase.Refresh();
   else Assignment13VisualVerification.Handle(action);
   File.WriteAllText("Library/Assignment13-command-result.txt","OK "+action);
  }catch(Exception e){File.WriteAllText("Library/Assignment13-command-result.txt",e.ToString());Debug.LogException(e);}
 }
 static void Check(bool ok,string name){File.AppendAllText(Report,(ok?"PASS ":"FAIL ")+name+"\n");if(!ok)throw new Exception(name);}
 [MenuItem("Pirate Bombs/Assignment 13/Run Verification")]
 public static void Run(){
  failed=false;
  Directory.CreateDirectory(Folder);File.WriteAllText(Report,"Assignment 13 automated Unity verification\n");File.WriteAllText(Folder+"/runtime-errors.txt","");
  EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();int missing=0;
  foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true))missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
  Check(missing==0,"Scene contains no missing scripts");
  var flash=AssetDatabase.LoadAssetAtPath<Material>("Assets/VFX/HitFlash.mat");
  Check(flash!=null&&flash.HasProperty("_FlashAmount")&&!ShaderUtil.ShaderHasError(flash.shader),"Hit Flash Shader Graph imports with exposed property and no shader errors");
  Check(Object.FindObjectsByType<HitFlash>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length==Object.FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length+1,"Player and every enemy have HitFlash assigned");
  foreach(var h in Object.FindObjectsByType<HitFlash>(FindObjectsInactive.Include,FindObjectsSortMode.None))Check(h.GetComponent<SpriteRenderer>().sharedMaterial==flash,"Graph material used by "+h.name);
  foreach(var e in Object.FindObjectsByType<EnemyDeathEffect>(FindObjectsInactive.Include,FindObjectsSortMode.None))Check(e.prefab!=null,"Death particle reference: "+e.name);
  var profile=Object.FindFirstObjectByType<Volume>().sharedProfile;
  Check(profile.TryGet<Bloom>(out var bloom)&&bloom.intensity.value>0&&profile.TryGet<ColorAdjustments>(out _)&&profile.TryGet<Vignette>(out _),"Global volume has all three overrides");
  Check(Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing,"Gameplay camera enables post-processing");
  var ui=Object.FindFirstObjectByType<AssignmentUI>();Check(ui.juiceToggle!=null&&Object.FindFirstObjectByType<FpsCounter>().label!=null,"Toggle and FPS Inspector references assigned");
  var old=JsonUtility.ToJson(ProgressStore.Defaults()).Replace("\"juiceDisabled\":false,","");
  string migration=Path.GetFullPath(Folder+"/migration.json");File.WriteAllText(migration,old);var store=new ProgressStore(migration);
  Check(!store.Data.juiceDisabled&&store.Data.highestUnlockedLevel==1,"Old v2 save defaults to juice ON without progression loss");
  store.Data.juiceDisabled=true;store.Save("test");Check(new ProgressStore(migration).Data.juiceDisabled,"Juice setting round-trips through JSON");
  File.WriteAllText(Path.GetFullPath(Folder+"/play-progress.json"),JsonUtility.ToJson(ProgressStore.Defaults()));
  SessionState.SetBool("Assignment13.Tests",true);EditorApplication.isPlaying=true;
 }
 static void Tick(){if(routine==null)return;try{if(EditorApplication.timeSinceStartup>deadline)throw new TimeoutException();if(!routine.MoveNext())routine=null;}catch(Exception e){File.AppendAllText(Report,"FAIL "+e+"\n");failed=true;Finish();}}
 static void Finish(){routine=null;SessionState.SetBool("Assignment13.Tests",false);SessionState.SetBool("Assignment13.Finish",true);EditorApplication.isPlaying=false;}
 static IEnumerator Wait(float duration){double end=EditorApplication.timeSinceStartup+duration;while(EditorApplication.timeSinceStartup<end)yield return null;}
 static void Call(object obj,string name,params object[] args){obj.GetType().GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(obj,args);}
 static void Neutralize(){foreach(var e in Object.FindObjectsByType<EnemyHealth>()){foreach(var ai in e.GetComponents<MonoBehaviour>().Where(c=>c is Enemy1_Kicker||c is EnemyBehaviorAI))ai.enabled=false;var body=e.GetComponent<Rigidbody2D>();body.simulated=true;body.gravityScale=0;body.constraints=RigidbodyConstraints2D.FreezeAll;}Object.FindFirstObjectByType<PlayerHealth>().GetComponent<Rigidbody2D>().simulated=false;}
 static IEnumerator PlayTests(){
  var w=Wait(.5f);while(w.MoveNext())yield return null;
  var session=LevelSession.Instance;
  Check(session.InMainMenu&&Time.timeScale==0,"Startup menu remains paused");
  Check(LevelSession.Store.FilePath.Replace('\\','/').Contains("Assignment13Tests"),"Tests use isolated save");
  session.ui.resumeButton.onClick.Invoke();Neutralize();
  Check(!session.Paused&&Time.timeScale==1,"Play resumes original gameplay");
  for(int round=1;round<=3;round++){
   if(round>1){session.LoadLevel(round);w=Wait(.4f);while(w.MoveNext())yield return null;session=LevelSession.Instance;Neutralize();}
   Check(LevelSession.ActiveData.levelNumber==round&&session.RemainingEnemies==LevelSession.ActiveData.enemyCount,"Round "+round+" configured enemies and progression intact");
   var player=Object.FindFirstObjectByType<PlayerHealth>();var enemy=Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None).First();
   var post=Object.FindFirstObjectByType<JuicePostProcessing>();var fps=Object.FindFirstObjectByType<FpsCounter>();
   session.ui.juiceToggle.isOn=false;
   Check(!JuiceSettings.Enabled&&!post.volume.enabled&&!post.gameplayCamera.renderPostProcessing,"Round "+round+" toggle OFF disables volume and camera post-processing");
   HitStop.Request();Check(!HitStop.Active&&Time.timeScale==1,"OFF suppresses hit stop");
   player.GetComponent<HitFlash>().Play();Check(!player.GetComponent<HitFlash>().IsFlashing,"OFF suppresses flash");
   Vector3 cameraPosition=Camera.main.transform.localPosition;CameraShake.Instance.Shake();Check(Camera.main.transform.localPosition==cameraPosition,"OFF suppresses shake");
   var dust=player.GetComponent<CharacterDust>();Call(dust,"SpawnDust",dust.runDustPrefab);Check(!Object.FindObjectsByType<JuiceVisual>().Any(v=>v.name.StartsWith("RunDust")),"OFF suppresses new movement dust");
   Check(new ProgressStore(LevelSession.Store.FilePath).Data.juiceDisabled,"OFF setting saved");
   session.ui.juiceToggle.isOn=true;Check(post.volume.enabled&&post.gameplayCamera.renderPostProcessing,"ON restores volume and camera");
   foreach(var prefab in new[]{dust.runDustPrefab,dust.jumpDustPrefab,dust.landingDustPrefab}){Call(dust,"SpawnDust",prefab);Check(Object.FindObjectsByType<JuiceVisual>().Any(v=>v.name==prefab.name+"(Clone)"&&v.GetComponent<Renderer>().enabled),"Round "+round+" emits "+prefab.name);}
   session.ui.juiceToggle.isOn=false;Check(Object.FindObjectsByType<JuiceVisual>().All(v=>v.GetComponentsInChildren<Renderer>().All(r=>!r.enabled)),"Live effects hidden without disabling their objects");session.ui.juiceToggle.isOn=true;
   var sprite=player.GetComponent<SpriteRenderer>();var original=sprite.sprite;var tint=sprite.color;var material=sprite.sharedMaterial;
   player.TakeDamage(1);Check(player.GetComponent<HitFlash>().IsFlashing,"Accepted player damage triggers flash");
   w=Wait(.15f);while(w.MoveNext())yield return null;
   Check(!player.GetComponent<HitFlash>().IsFlashing&&sprite.color==tint&&sprite.sharedMaterial==material,"Flash restores property without replacing tint/material");
   // A real bomb explosion calls real damage and hit stop; isolate position from other actors.
   enemy.transform.position=new Vector3(-100,0,0);Physics2D.SyncTransforms();int health=enemy.CurrentHealth;
   var bomb=Object.Instantiate(player.GetComponent<PlayerBomb>().bombPrefab,enemy.transform.position,Quaternion.identity);
   bomb.SendMessage("Explode");
   Check(enemy.CurrentHealth<health&&HitStop.Active&&Time.timeScale==0,"Round "+round+" real bomb hit damages and freezes");
   Check(Object.FindObjectsByType<ExplosionEffect>().Length>0,"Bomb explosion animation instantiated");
   double begin=Time.realtimeSinceStartupAsDouble;HitStop.Request();
   w=Wait(.09f);while(w.MoveNext())yield return null;
   Check(!HitStop.Active&&Time.timeScale==1,"Hit stop restores after real-time deadline without stacking");
   HitStop.Request();session.SetPaused(true);w=Wait(.1f);while(w.MoveNext())yield return null;
   Check(Time.timeScale==0&&!HitStop.Active,"Pause overrides in-flight hit stop");
   Check(fps.MeasuredFps>0&&!float.IsInfinity(fps.MeasuredFps)&&fps.label.text.StartsWith("FPS "),"Measured FPS remains functional while paused");
   Canvas.ForceUpdateCanvases();var corners=new Vector3[4];fps.label.rectTransform.GetWorldCorners(corners);
   Check(corners[0].x>=-1&&corners[0].y>=-1&&corners[2].x<=Screen.width+1&&corners[2].y<=Screen.height+1,"FPS lies inside screen safe-area canvas");
   session.SetPaused(false);HitStop.Request();JuiceSettings.SetEnabled(false);Check(Time.timeScale==1&&!HitStop.Active,"Disabling juice cancels hit stop");
   session.LoadLevel(round);w=Wait(.3f);while(w.MoveNext())yield return null;session=LevelSession.Instance;Neutralize();
   Check(!JuiceSettings.Enabled&&!session.ui.juiceToggle.isOn,"Setting persists across restart of round "+round);
   JuiceSettings.SetEnabled(true);session.ui.Refresh();
   HitStop.Request();session.OpenMainMenu();w=Wait(.1f);while(w.MoveNext())yield return null;Check(Time.timeScale==0&&session.InMainMenu,"Menu cannot be unfrozen by hit stop");session.StartGame();
   foreach(var e in Object.FindObjectsByType<EnemyHealth>())e.TakeDamage(999,e.transform.position);
   Check(Object.FindObjectsByType<ParticleSystem>().Any(p=>p.name=="EnemyDeath(Clone)"),"Enemy death emits fifth distinct effect event");
   w=Wait(.15f);while(w.MoveNext())yield return null;
   Check(session.Completed&&Time.timeScale==0&&LevelSession.Store.Data.completedLevels[round-1],"Round "+round+" defeat of enemies saves completion and freezes result");
   w=Wait(.8f);while(w.MoveNext())yield return null;Check(!Object.FindObjectsByType<RealtimeEffectLifetime>().Any(),"Death particles clean up even on frozen result");
  }
  session.LoadLevel(1);w=Wait(.3f);while(w.MoveNext())yield return null;session=LevelSession.Instance;Neutralize();
  HitStop.Request();Object.FindFirstObjectByType<PlayerHealth>().TakeDamage(999);
  w=Wait(.2f);while(w.MoveNext())yield return null;
  Check(session.Failed&&Time.timeScale==0&&!HitStop.Active,"Player death overrides active hit stop safely");
  Check(Object.FindObjectsByType<AudioManager>().Length==1&&Object.FindObjectsByType<MusicManager>().Length==1,"Audio managers remain singletons across all rounds");
  Check(File.ReadAllText(Folder+"/runtime-errors.txt").Length==0,"No runtime exceptions/errors during tested flows");
  File.AppendAllText(Report,"COMPLETE: automated checks only; no physical-device FPS or Profiler claim.\n");Finish();
 }
}
