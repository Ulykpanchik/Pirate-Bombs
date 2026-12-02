using UnityEngine;
public sealed class RealtimeEffectLifetime : MonoBehaviour {
 public float lifetime=0.8f;double expires;
 void OnEnable(){expires=Time.realtimeSinceStartupAsDouble+lifetime;}
 void Update(){if(Time.realtimeSinceStartupAsDouble>=expires)Destroy(gameObject);}
}
