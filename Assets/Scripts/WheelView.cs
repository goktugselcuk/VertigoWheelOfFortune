
using System;
using UnityEngine;
using DG.Tweening;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class WheelView : MonoBehaviour
{

    [Header("Scene References")]
    [SerializeField] private RectTransform wheelRectRef;
    [SerializeField] Image[] UI_SlotIconRefs;
    [SerializeField] TMP_Text[] UI_SlotTextRefs;
    [SerializeField] private Image UI_Wheel_BaseSprite;
    [SerializeField] private Image UI_Wheel_IndicatorSprite;
    [SerializeField] TMP_Text UI_ZoneText;
    [SerializeField] TMP_Text UI_ZoneNumberText;

    [Header("Spin Config")]
    [SerializeField] private float defaultDuration = 3f;
    [SerializeField] private Ease ease = Ease.OutCubic;


    [Header("Sprites")]
    [SerializeField] private Sprite UI_Coin_Icon;
    [SerializeField] private Sprite UI_Cash_Icon;
    [SerializeField] private Sprite UI_Points_Icon;
    [SerializeField] private Sprite UI_Item_Icon;
    [SerializeField] private Sprite UI_Chest_Icon;
    [SerializeField] private Sprite UI_Bomb_Icon;


    Dictionary<RewardType, Sprite> rewardIconMap = new();

    private Tween activeTween;

    Color zoneTextColor;

    private void Awake()
    {
        rewardIconMap[RewardType.Coin] = UI_Coin_Icon;
        rewardIconMap[RewardType.Cash] = UI_Cash_Icon;
        rewardIconMap[RewardType.Points] = UI_Points_Icon;
        rewardIconMap[RewardType.Item] = UI_Item_Icon;
        rewardIconMap[RewardType.Chest] = UI_Chest_Icon;
    }

    //Spin to the target angle and call back onComplete

    public void Spin(float angle, Action onComplete, float? durationOverride = null)
    {
        if(wheelRectRef == null)
        {
            Debug.LogError("wheelRect is null");
            return;
        }

        float duration = durationOverride ?? defaultDuration ;

        

        activeTween= wheelRectRef
                                .DOLocalRotate( new Vector3(0,0,angle) , duration, RotateMode.FastBeyond360)
                                .SetEase(ease)
                                .OnComplete( () => {
                                    activeTween = null;
                                    onComplete?.Invoke();

                                } );

    }


    //Get current angle for calculations in WheelMath

    public float GetCurrentAngle()
    {
        return wheelRectRef.eulerAngles.z;
    }


    public void RenderWheel(WheelDefinition activeWheel, WheelSlice[] displayedSlices)
    {
        UI_Wheel_BaseSprite.sprite = activeWheel.wheelSprite;
        UI_Wheel_IndicatorSprite.sprite = activeWheel.indicatorSprite;

        for(int i=0 ; i<displayedSlices.Length ; i++)
        {
            WheelSlice currentSlice = displayedSlices[i];
            if (currentSlice.kind == SliceKind.Bomb)
            {
                UI_SlotIconRefs[i].sprite = UI_Bomb_Icon;
                UI_SlotTextRefs[i].gameObject.SetActive(false);
            }

            else
            {
                UI_SlotTextRefs[i].gameObject.SetActive(true);
                UI_SlotIconRefs[i].sprite = rewardIconMap[currentSlice.rewardType];
                UI_SlotTextRefs[i].text = "x"+ currentSlice.amount; 
            }
           
        }
    }

    public void RenderTexts(int level)
    {
        UI_ZoneText.color = zoneTextColor;
        UI_ZoneNumberText.color = zoneTextColor;
        UI_ZoneNumberText.text = ""+ level;
    }

    public void ResetWheelRotation() // when the game is reset
    {
        wheelRectRef.localRotation = Quaternion.identity;
    }

    internal void SetZoneTextColor(Color color)
    {
        zoneTextColor = color;
    }
}
