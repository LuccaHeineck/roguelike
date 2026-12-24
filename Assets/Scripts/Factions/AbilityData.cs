using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAbility", menuName = "Game/Ability")]
public class AbilityData : ScriptableObject
{
    public string abilityName;

    [TextArea(2, 4)]
    public string description;

    public Sprite icon;

    [Header("Locked state")]
    public bool isLocked = false;

    [TextArea(2, 4)]
    public string lockedDescription;

    public Sprite lockedIcon;

}