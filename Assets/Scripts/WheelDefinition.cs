using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum WheelType
{

    Bronze,
    Silver,
    Gold
}

[CreateAssetMenu(fileName = "NewWheelDefinition", menuName = "Wheel/WheelDefinition")]
public class WheelDefinition : ScriptableObject
{

    public WheelType wheelType;
    public WheelSlice[] slices;

    [Header("Visuals")]

    public Sprite wheelSprite;
    public Sprite indicatorSprite;

}
