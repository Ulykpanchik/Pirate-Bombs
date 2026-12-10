using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;

public static class Assignment13VisualVerification {
 const string Folder="Library/Assignment13Tests";
 public static void Handle(string command){
  if(command=="visual"){
   Directory.CreateDirectory(Folder);
   File.WriteAllText(Path.GetFullPath(Folder+"/play-progress.json"),JsonUtility.ToJson(ProgressStore.Defaults()));
   SessionState.SetBool("Assignment13.Visual",true);
   EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
   var type=typeof(Editor).Assembly.GetType("UnityEditor.GameView");var view=EditorWindow.GetWindow(type);view.maximized=true;view.Focus();
   EditorApplication.isPlaying=true;
  } else if(command=="visual-play"){
   LevelSession.Instance.StartGame();
   foreach(var ai in Object.FindObjectsByType<MonoBehaviour>())if(ai is Enemy1_Kicker||ai is EnemyBehaviorAI)ai.enabled=false;
  } else if(command=="visual-off")JuiceSettings.SetEnabled(false);
  else if(command=="visual-on")JuiceSettings.SetEnabled(true);
  else if(command=="visual-menu")LevelSession.Instance.SetPaused(true);
  else if(command=="visual-capture")ScreenCapture.CaptureScreenshot(Folder+"/editor-"+(LevelSession.Instance.Paused?"menu":JuiceSettings.Enabled?"on":"off")+".png");
  else if(command=="render-check")RenderCheck();
  else if(command=="visual-stop") {EditorApplication.isPlaying=false;SessionState.SetBool("Assignment13.Visual",false);}
 }
 static Texture2D Render(Camera camera,string name){
  var rt=RenderTexture.GetTemporary(1280,720,24,RenderTextureFormat.ARGB32);
  var previous=RenderTexture.active;
  try{
   RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest {destination=rt});
   RenderTexture.active=rt;
   var texture=new Texture2D(1280,720,TextureFormat.RGBA32,false);texture.ReadPixels(new Rect(0,0,1280,720),0,0);texture.Apply();
   File.WriteAllBytes(Folder+"/"+name+".png",texture.EncodeToPNG());return texture;
  }finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}
 }
 public static void RenderCheck(){
  var player=Object.FindAnyObjectByType<PlayerHealth>();var sr=player.GetComponent<SpriteRenderer>();var material=sr.sharedMaterial;
  var camera=Camera.main;var data=camera.GetUniversalAdditionalCameraData();bool post=data.renderPostProcessing;data.renderPostProcessing=false;
  var position=player.transform.position;player.transform.position=new Vector3(camera.transform.position.x,camera.transform.position.y,0);
  Texture2D baseline=null,normal=null,white=null;
  try {
   sr.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat");
   baseline=Render(camera,"shader-original");sr.sharedMaterial=material;
   normal=Render(camera,"shader-normal");player.GetComponent<HitFlash>().Play();
   white=Render(camera,"shader-flash");
   var a=baseline.GetPixels32();var b=normal.GetPixels32();var c=white.GetPixels32();int normalChanges=0,flashChanges=0;long error=0;
   for(int i=0;i<a.Length;i++){
    int delta=Math.Abs(a[i].r-b[i].r)+Math.Abs(a[i].g-b[i].g)+Math.Abs(a[i].b-b[i].b);error+=delta;if(delta>9)normalChanges++;
    if(Math.Abs(c[i].r-b[i].r)+Math.Abs(c[i].g-b[i].g)+Math.Abs(c[i].b-b[i].b)>30)flashChanges++;
   }
   File.WriteAllText(Folder+"/render-check.txt","Original versus graph normal changed pixels (>9 RGB sum): "+normalChanges+"\nAverage RGB absolute error: "+((double)error/(a.Length*3))+"\nFlash changed pixels (>30 RGB sum): "+flashChanges+"\nGPU rendered 1280x720 in Editor; not mobile evidence.\n");
   if(flashChanges==0)throw new Exception("Flash did not change rendered pixels");
  }finally{sr.sharedMaterial=material;player.transform.position=position;data.renderPostProcessing=post;Object.DestroyImmediate(baseline);Object.DestroyImmediate(normal);Object.DestroyImmediate(white);}
 }
}
