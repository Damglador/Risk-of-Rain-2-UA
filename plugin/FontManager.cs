using System;
using System.Reflection;
using MonoMod.RuntimeDetour;
using TMPro;
using UnityEngine;

namespace Risk_of_Rain_2_Ukrainian;

public class FontManager
{
    public static AssetBundle assetBundle = AssetBundle.LoadFromStream(Assembly.GetExecutingAssembly().GetManifestResourceStream("Risk_of_Rain_2_Ukrainian.ukrainianfont"));
    public static TMP_FontAsset tmpBomb;
    public static Material tmpBombDropshadowMat;
    public static Material tmpBombHologramMat;
    public static TMP_FontAsset tmpSquaresBold;
    public static Material tmpSquaresBoldHUDMat;

    public FontManager()
    {
        tmpBomb = assetBundle.LoadAsset<TMP_FontAsset>("Assets/BOMBARD+Ukrainian.asset");
        tmpBombDropshadowMat = assetBundle.LoadAsset<Material>("Assets/BOMBARD+Ukrainian.dropshadow.mat");
        tmpBombHologramMat = assetBundle.LoadAsset<Material>("Assets/BOMBARD+Ukrainian.hologram.mat");

        tmpSquaresBold = assetBundle.LoadAsset<TMP_FontAsset>("Assets/SquaresBold+Ukrainian.asset");
        tmpSquaresBoldHUDMat = assetBundle.LoadAsset<Material>("Assets/SquaresBold+Ukrainian.HUD.mat");


        On.RoR2.UI.HGTextMeshProUGUI.OnCurrentLanguageChanged += HGTextMeshProUGUI_OnCurrentLanguageChanged;
        _ = new Hook(typeof(TextMeshProUGUI).GetMethod("LoadFontAsset", (BindingFlags)(-1)), OnLoadFontAsset);
        _ = new Hook(typeof(TextMeshPro).GetMethod("LoadFontAsset", (BindingFlags)(-1)), OnLoadFontAsset);
    }

    public void OnLoadFontAsset(Action<TMP_Text> orig, TMP_Text self)
    {
        orig(self);
        if (self.font.name == "tmpBombDropshadow")
        {
            self.font = tmpBomb;
            if (self is TextMeshProUGUI)
                self.fontMaterial = tmpBombDropshadowMat;
            if (self is TextMeshPro)
                self.fontMaterial = tmpBombHologramMat;
        }
        else if (self.font.name == "tmpSquaresBold")
        {
            self.font = tmpSquaresBold;
        }
        else if (self.font.name == "tmpSquaresBoldHUD")
        {
            self.font = tmpSquaresBold;
            self.fontSharedMaterial = tmpSquaresBoldHUDMat;
        }
    }

    public void HGTextMeshProUGUI_OnCurrentLanguageChanged(On.RoR2.UI.HGTextMeshProUGUI.orig_OnCurrentLanguageChanged orig)
    {
        orig.Invoke();
        if (tmpBomb)
            RoR2.UI.HGTextMeshProUGUI.defaultLanguageFont = tmpBomb;
    }
}
