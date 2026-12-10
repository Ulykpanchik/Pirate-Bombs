using UnityEngine;
using UnityEngine.UI;

/// <summary>One of the three language buttons (Қазақша / Русский / English). The selected one is highlighted.</summary>
[RequireComponent(typeof(Button))]
public sealed class LanguageButton : MonoBehaviour
{
    static readonly Color Selected = new Color(.85f, .42f, .08f); // orange, readable with the white label
    public Language language;
    Button button;
    Image image;
    Color normalColor;

    void Awake()
    {
        button = GetComponent<Button>();
        image = button.targetGraphic as Image;
        if (image != null) normalColor = image.color;
        button.onClick.AddListener(() => Loc.Set(language));
    }
    void OnEnable() { Loc.Changed += Apply; Apply(); }
    void OnDisable() { Loc.Changed -= Apply; }
    void Apply()
    {
        Loc.EnsureInitialized();
        bool on = Loc.Current == language;
        if (image != null) image.color = on ? Selected : normalColor;
    }
}
