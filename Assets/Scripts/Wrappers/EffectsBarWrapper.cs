using System;
using UnityEngine;
using UnityEngine.UI;


[System.Serializable]
public class EffectsBarWrapper {
    public RectTransform iconsParent;

    public RectTransform shieldIcon;
    public RectTransform stunIcon;
    public RectTransform sprintIcon;
    public RectTransform currentIcon;
    public RectTransform timeIcon;
    public RectTransform poisonIcon;
    public RectTransform blindnessIcon;
    public RectTransform bleedingIcon;
    public RectTransform aggressIcon;

    public Image shieldIconImg;
    public Image stunIconImg;
    public Image sprintIconImg;
    public Image currentIconImg;
    public Image timeIconImg;
    public Image poisonIconImg;
    public Image blindnessIconImg;
    public Image bleedingIconImg;
    public Image aggressIconImg;

    private RectTransform[] _rectTransforms = null;
    private Image[] _iconImages = null;
    private bool _isRectTransformInitialized => _rectTransforms != null && _rectTransforms.Length > 0;
    private bool _isIconImagesInitialized => _iconImages != null && _iconImages.Length > 0;

    public RectTransform GetIconRectTransform(FishEffectType type) {
        if (!_isRectTransformInitialized)
            InitArrays();

        int i = (int)type;
        if (i < 0)
            Debug.LogWarning("Incorrect effect type for visualize");

        if (i < _rectTransforms.Length)
            return _rectTransforms[i];
        else {
            Debug.LogWarning("EffectsBar: index out of array  RectTransforms");
            return null;
        }
    }

    public Image GetIconImgFiller(FishEffectType type) {
        if (!_isIconImagesInitialized)
            InitArrays();

        int i = (int)type;
        if (i < 0)
            Debug.LogWarning("Incorrect effect type for visualize");

        if (i < _iconImages.Length)
            return _iconImages[i];
        else {
            Debug.LogWarning("EffectsBar: index out of array  IconImages");
            return null;
        }
    }

    public void SetIconProgress(FishEffectType type, float amount) =>
        GetIconImgFiller(type).fillAmount = amount;

    public void SetActivateIcon(FishEffectType type, bool isActivate) =>
        GetIconRectTransform(type).gameObject.SetActive(isActivate);

    public void DisableAllEffectIcons() {
        if (!_isRectTransformInitialized)
            InitArrays();

        for (int i = 0; i < _rectTransforms.Length; i++)
            _rectTransforms[i].gameObject.SetActive(false);
    }

    public void ResetEffectsProgress() {
        if (!_isIconImagesInitialized)
            InitArrays();

        for (int i = 0; i < _iconImages.Length; i++)
            _iconImages[i].fillAmount = 0;
    }

    private void InitArrays() {
        _rectTransforms = new RectTransform[GameStaticInfo.MAX_EFFECTS_CNT];
        //{
        //shieldIcon,
        //stunIcon,
        //sprintIcon,
        //currentIcon,
        //timeIcon,
        //poisonIcon,
        //blindnessIcon,
        //bleedingIcon,
        //aggressIcon
        //};
        _rectTransforms[(int)FishEffectType.Shield] = shieldIcon;
        _rectTransforms[(int)FishEffectType.CurrentSpeed] = currentIcon;
        _rectTransforms[(int)FishEffectType.Stun] = stunIcon;
        //_rectTransforms[(int)FishEffectType.StunInitiator] = stunI;
        _rectTransforms[(int)FishEffectType.SprintSpeed] = sprintIcon;
        _rectTransforms[(int)FishEffectType.FreezeTime] = timeIcon;
        _rectTransforms[(int)FishEffectType.Poison] = poisonIcon;
        _rectTransforms[(int)FishEffectType.Blindness] = blindnessIcon;
        _rectTransforms[(int)FishEffectType.Bleeding] = bleedingIcon;
        _rectTransforms[(int)FishEffectType.Aggressiveness] = aggressIcon;


        _iconImages = new Image[GameStaticInfo.MAX_EFFECTS_CNT];
        //        {
        //            shieldIconImg,
        //            stunIconImg,
        //            sprintIconImg,
        //            currentIconImg,
        //            timeIconImg,
        //            poisonIconImg,
        //            blindnessIconImg,
        //            bleedingIconImg,
        //            aggressIconImg
        //};
        _iconImages[(int)FishEffectType.Shield] = shieldIconImg;
        _iconImages[(int)FishEffectType.CurrentSpeed] = currentIconImg;
        _iconImages[(int)FishEffectType.Stun] = stunIconImg;
        _iconImages[(int)FishEffectType.SprintSpeed] = sprintIconImg;
        _iconImages[(int)FishEffectType.FreezeTime] = timeIconImg;
        _iconImages[(int)FishEffectType.Poison] = poisonIconImg;
        _iconImages[(int)FishEffectType.Blindness] = blindnessIconImg;
        _iconImages[(int)FishEffectType.Bleeding] = bleedingIconImg;
        _iconImages[(int)FishEffectType.Aggressiveness] = aggressIconImg;
    }
}
