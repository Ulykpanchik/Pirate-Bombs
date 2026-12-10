using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
public sealed class JuicePostProcessing : MonoBehaviour {
 public Volume volume;public UniversalAdditionalCameraData gameplayCamera;
 void OnEnable(){JuiceSettings.Changed+=Apply;Apply();}
 void OnDisable(){JuiceSettings.Changed-=Apply;}
 void Apply(){if(volume!=null)volume.enabled=JuiceSettings.Enabled;if(gameplayCamera!=null)gameplayCamera.renderPostProcessing=JuiceSettings.Enabled;}
}
