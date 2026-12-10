using UnityEngine;
public sealed class EnemyDeathEffect : MonoBehaviour {
 public ParticleSystem prefab;
 public void Play(){if(JuiceSettings.Enabled&&prefab!=null)EffectPool.Spawn(prefab.gameObject,transform.position,Quaternion.identity);}
}
