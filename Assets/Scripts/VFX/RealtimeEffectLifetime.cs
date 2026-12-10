using UnityEngine;
// Returns a pooled effect after a fixed real-time lifetime (works while the results screen is frozen).
public sealed class RealtimeEffectLifetime : MonoBehaviour {
 public float lifetime=0.8f;double expires;
 void OnEnable(){expires=Time.realtimeSinceStartupAsDouble+lifetime;}
 void Update(){if(Time.realtimeSinceStartupAsDouble>=expires)EffectPool.Release(gameObject);}
}
