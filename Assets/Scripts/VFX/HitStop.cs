using UnityEngine;
// Lifecycle owners cancel this freeze BEFORE assigning their own time scale.
public sealed class HitStop : MonoBehaviour {
 public float duration=0.05f;
 public static HitStop Instance {get;private set;}
 public static bool Active => Instance!=null && Instance.active;
 bool active; float previousScale; double endsAt;
 void Awake(){Instance=this;}
 public static void Request(){
  var s=LevelSession.Instance;var h=Instance;
  if(h==null||h.active||!JuiceSettings.Enabled||Time.timeScale<=0||s==null||s.Paused||s.Completed||s.Failed||s.InMainMenu)return;
  h.previousScale=Time.timeScale;h.endsAt=Time.realtimeSinceStartupAsDouble+h.duration;
  h.active=true;Time.timeScale=0;
 }
 void Update(){if(active&&Time.realtimeSinceStartupAsDouble>=endsAt)Cancel();}
 public static void Cancel(){var h=Instance;if(h==null||!h.active)return;h.active=false;if(Time.timeScale==0)Time.timeScale=h.previousScale;}
 void OnDisable(){Cancel();}
 void OnDestroy(){Cancel();if(Instance==this)Instance=null;}
}
