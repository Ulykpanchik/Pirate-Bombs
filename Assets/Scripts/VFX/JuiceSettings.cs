using System;
using UnityEngine;
public static class JuiceSettings {
 public static bool Enabled => LevelSession.Store == null || !LevelSession.Store.Data.juiceDisabled;
 public static event Action Changed;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics(){Changed=null;}
 public static void SetEnabled(bool enabled){
  if(LevelSession.Store==null)return;
  LevelSession.Store.Data.juiceDisabled=!enabled;
  LevelSession.Store.Save("juice effects setting");
  if(!enabled)HitStop.Cancel();
  Changed?.Invoke();
 }
}
