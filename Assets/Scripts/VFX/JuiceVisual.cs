using UnityEngine;
// Rendering only: animation events, coroutines and stop callbacks continue running.
public sealed class JuiceVisual : MonoBehaviour {
 Renderer[] visuals; bool[] original;
 void Awake(){visuals=GetComponentsInChildren<Renderer>(true);original=new bool[visuals.Length];for(int i=0;i<visuals.Length;i++)original[i]=visuals[i].enabled;}
 void OnEnable(){JuiceSettings.Changed+=Apply;Apply();}
 void OnDisable(){JuiceSettings.Changed-=Apply;}
 void Apply(){for(int i=0;i<visuals.Length;i++)if(visuals[i]!=null)visuals[i].enabled=original[i]&&JuiceSettings.Enabled;}
}
