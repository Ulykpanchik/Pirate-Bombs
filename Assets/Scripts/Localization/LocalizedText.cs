using UnityEngine;
using UnityEngine.UI;

/// <summary>Static UI label: shows Loc.T(key) and updates when the language changes.</summary>
[RequireComponent(typeof(Text))]
public sealed class LocalizedText : MonoBehaviour
{
    public string key;
    Text label;

    void Awake() { label = GetComponent<Text>(); }
    void OnEnable() { Loc.Changed += Apply; Apply(); }
    void OnDisable() { Loc.Changed -= Apply; }
    void Apply() { if (label != null && !string.IsNullOrEmpty(key)) label.text = Loc.T(key); }
}
