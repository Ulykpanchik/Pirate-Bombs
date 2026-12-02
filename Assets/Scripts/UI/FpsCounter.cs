using UnityEngine;
using UnityEngine.UI;
public sealed class FpsCounter : MonoBehaviour {
 public Text label;public float MeasuredFps {get;private set;}
 float elapsed,frameTime;
 void Update(){float dt=Time.unscaledDeltaTime;if(dt<=0)return;
  frameTime=frameTime<=0?dt:Mathf.Lerp(frameTime,dt,1-Mathf.Exp(-dt/0.5f));
  MeasuredFps=1/frameTime;elapsed+=dt;if(elapsed<0.25f)return;elapsed=0;
  label.text="FPS "+Mathf.RoundToInt(MeasuredFps);
 }
}
