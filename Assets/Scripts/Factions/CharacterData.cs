using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Game/Character")]
public class CharacterData : ScriptableObject
{
    [Header("Info")]
    public string characterName;

    [TextArea(3, 6)]
    public string description;

    public Sprite image;

    [Header("Weapon / Ability")]
    public string weaponName;

    [TextArea(2, 4)]
    public string weaponDescription;

    public Sprite weaponIcon;

    [Header("Gameplay")]
    public AbilityData primaryAbility;

    [Tooltip("Skills que as recompensas oferecem para este personagem. Vazio = lista geral")]
    public AbilityPool abilityPool;
}