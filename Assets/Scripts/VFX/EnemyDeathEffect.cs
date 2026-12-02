using UnityEngine;
public sealed class EnemyDeathEffect : MonoBehaviour {
 public ParticleSystem prefab;
 public void Play(){if(JuiceSettings.Enabled&&prefab!=null)Instantiate(prefab,transform.position,Quaternion.identity);}
}
