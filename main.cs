using BepInEx;
using HarmonyLib;
using UnityEngine;
using AmongUs.GameOptions;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Il2CppInterop.Runtime;
using InnerNet;
using TMPro;
using Unity.Services.Analytics.Internal;
using UnityEngine.Events;
using Object = System.Object;

namespace HostOnlyMasterKey;

[BepInPlugin("com.Limeau.HostOnlyMasterKey", "HostOnlyMasterKey", "1.0.0")]
[BepInProcess("Among Us.exe")]
public class Main : BasePlugin
{
    public static Main Instance;
    public static ManualLogSource Logger;
    public static Harmony harmony = new Harmony("com.Limeau.HostOnlyMasterKey");
        
    public override void Load()
    {
        Instance = this;
        Logger = BepInEx.Logging.Logger.CreateLogSource("Start");
        
        Logger.LogInfo($"{Application.version} Among Us Version");
        
        var basemethod = typeof(MainMenuManager).GetMethod(nameof(MainMenuManager.Start));
        var postfix = typeof(Main).GetMethod(nameof(Main.Postfix));
        harmony.Patch(basemethod, new HarmonyMethod(postfix));
    }
    private static PassiveButton template;
    public static List<PassiveButton> buttons = [];
    public static void Postfix(MainMenuManager __instance)
    {
        template = __instance.quitButton;
        SetEhrButton();
        SetTohoButton();
        SetLotusButton();
    }

    public static void SetEhrButton()
    {
        var button = CreateButton("EhrButton", new Vector3(2, 1, template.transform.localPosition.z), new Color32(0, 180, 180, byte.MaxValue), new Color32(0, 180, 180, byte.MaxValue), (UnityAction)(() => { }), "Launch EHR", new Vector2(3, 1));
        buttons.Add(button);
        button.activeTextColor = Color.white;
        button.inactiveTextColor = Color.white;
        button.selectedTextColor = Color.white;
        button.selectedInactiveTextColor = Color.white;
        button.disabledTextColor = Color.white;
        button.OnClick.RemoveAllListeners();
        button.OnClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            harmony.UnpatchSelf();
            foreach (var btn in buttons) UnityEngine.Object.Destroy(btn.gameObject);
        }));
        button.SetPassiveButtonHoverStateInactive();
    }
    public static void SetTohoButton()
    {
        var button = CreateButton("TohoButton", new Vector3(2, 0, template.transform.localPosition.z), new Color32(180, 126, 222, byte.MaxValue), new Color32(180, 126, 222, byte.MaxValue), (UnityAction)(() => { }), "Launch TOHO", new Vector2(3, 1));
        buttons.Add(button);
        button.activeTextColor = Color.white;
        button.inactiveTextColor = Color.white;
        button.selectedTextColor = Color.white;
        button.selectedInactiveTextColor = Color.white;
        button.disabledTextColor = Color.white;
        button.OnClick.RemoveAllListeners();
        button.OnClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            harmony.UnpatchSelf();
            foreach (var btn in buttons) UnityEngine.Object.Destroy(btn.gameObject);
        }));
        button.SetPassiveButtonHoverStateInactive();
    }
    public static void SetLotusButton()
    {
        var button = CreateButton("LotusButton", new Vector3(2, -1, template.transform.localPosition.z), new Color32(210, 100, 120, byte.MaxValue), new Color32(210, 100, 120, byte.MaxValue), (UnityAction)(() => { }), "Launch Lotus", new Vector2(3, 1));
        buttons.Add(button);
        button.activeTextColor = Color.white;
        button.inactiveTextColor = Color.white;
        button.selectedTextColor = Color.white;
        button.selectedInactiveTextColor = Color.white;
        button.disabledTextColor = Color.white;
        button.OnClick.RemoveAllListeners();
        button.OnClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            harmony.UnpatchSelf();
            foreach (var btn in buttons) UnityEngine.Object.Destroy(btn.gameObject);
        }));
        button.SetPassiveButtonHoverStateInactive();
    }
    public static PassiveButton CreateButton(string name, Vector3 localPosition, Color32 normalColor, Color32 hoverColor, UnityEngine.Events.UnityAction action, string label, Vector2? scale = null)
    {
        var button = UnityEngine.Object.Instantiate(template);
        button.name = name;
        UnityEngine.Object.Destroy(button.GetComponent<AspectPosition>());
        button.transform.localPosition = localPosition;

        button.OnClick = new();
        button.OnClick.AddListener(action);

        var buttonText = button.transform.Find("FontPlacer/Text_TMP").GetComponent<TMP_Text>();
        var translator = buttonText.GetComponent<TextTranslatorTMP>();
        if (translator != null)
        {
            UnityEngine.Object.Destroy(translator);
        }
        buttonText.fontSize = buttonText.fontSizeMax = buttonText.fontSizeMin = 3.5f;
        buttonText.enableWordWrapping = false;
        buttonText.text = label;
        var normalSprite = button.inactiveSprites.GetComponent<SpriteRenderer>();
        var hoverSprite = button.activeSprites.GetComponent<SpriteRenderer>();
        normalSprite.color = normalColor;
        hoverSprite.color = hoverColor;

        var container = buttonText.transform.parent;
        UnityEngine.Object.Destroy(container.GetComponent<AspectPosition>());
        UnityEngine.Object.Destroy(buttonText.GetComponent<AspectPosition>());
        container.SetLocalX(0f);
        buttonText.transform.SetLocalX(0f);
        buttonText.horizontalAlignment = HorizontalAlignmentOptions.Center;

        var buttonCollider = button.GetComponent<BoxCollider2D>();
        if (scale.HasValue)
        {
            normalSprite.size = hoverSprite.size = buttonCollider.size = scale.Value;
        }

        buttonCollider.offset = new(0f, 0f);

        return button;
    }
}
