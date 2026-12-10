using UnityEngine;

// Keep the expanded settings panel inside the existing safe-area canvas,
// and above the menu banner ad when one is showing.
[RequireComponent(typeof(RectTransform))]
public sealed class MenuPanelFitter : MonoBehaviour {
    RectTransform panel, parent;
    Vector2 lastAvailable, lastSize, basePosition;
    float lastReserve = -1;
    void Awake() { panel=(RectTransform)transform; parent=transform.parent as RectTransform; basePosition=panel.anchoredPosition; }
    void OnEnable() { lastAvailable=Vector2.zero; LateUpdate(); }
    void LateUpdate() {
        if(parent==null)return;
        Vector2 available=parent.rect.size, size=panel.rect.size;
        float reserve=Ads.BannerHeightFraction*available.y;
        if(available==lastAvailable&&size==lastSize&&Mathf.Approximately(reserve,lastReserve))return;
        lastAvailable=available;lastSize=size;lastReserve=reserve;
        if(size.x<=0||size.y<=0)return;
        float scale=Mathf.Clamp(Mathf.Min((available.x-24)/size.x,(available.y-24-reserve)/size.y),0.1f,1f);
        panel.localScale=new Vector3(scale,scale,1);
        panel.anchoredPosition=basePosition+new Vector2(0,reserve*0.5f);
    }
}
