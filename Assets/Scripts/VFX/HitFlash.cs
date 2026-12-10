using UnityEngine;
[RequireComponent(typeof(SpriteRenderer))]
public sealed class HitFlash : MonoBehaviour {
 public float duration=0.10f;
 static readonly int Amount=Shader.PropertyToID("_FlashAmount");
 SpriteRenderer sprite;MaterialPropertyBlock properties;double endsAt;
 public bool IsFlashing {get;private set;}
 void Awake(){sprite=GetComponent<SpriteRenderer>();properties=new MaterialPropertyBlock();}
 void OnEnable(){JuiceSettings.Changed+=ResetFlash;}
 void OnDisable(){JuiceSettings.Changed-=ResetFlash;ResetFlash();}
 public void Play(){if(!JuiceSettings.Enabled)return;endsAt=Time.realtimeSinceStartupAsDouble+duration;IsFlashing=true;Apply(1);}
 void Update(){if(IsFlashing&&Time.realtimeSinceStartupAsDouble>=endsAt)ResetFlash();}
 void ResetFlash(){IsFlashing=false;if(sprite!=null)Apply(0);}
 void Apply(float amount){sprite.GetPropertyBlock(properties);properties.SetFloat(Amount,amount);sprite.SetPropertyBlock(properties);}
}
