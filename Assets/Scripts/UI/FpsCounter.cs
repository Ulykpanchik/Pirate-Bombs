using UnityEngine;
using UnityEngine.UI;
public sealed class FpsCounter : MonoBehaviour {
 public Text label;public float MeasuredFps {get;private set;}
 float elapsed,frameTime;
 void Update(){float dt=Time.unscaledDeltaTime;if(dt<=0)return;
  frameTime=frameTime<=0?dt:Mathf.Lerp(frameTime,dt,1-Mathf.Exp(-dt/0.5f));
  MeasuredFps=1/frameTime;elapsed+=dt;if(elapsed<0.25f)return;elapsed=0;
  // Pool stats prove reuse in the video: "created" stops growing while "reused" keeps counting.
  label.text="FPS "+Mathf.RoundToInt(MeasuredFps)+"\nFX pool "+EffectPool.Created+"/"+EffectPool.Reused;
 }
}
