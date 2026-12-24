using UnityEngine;

[CreateAssetMenu(fileName = "NewFaction", menuName = "Game/Faction")]
public class FactionData : ScriptableObject
{
    [Header("Info")]
    public string factionName = "Humano";

    [TextArea(3, 6)]
    public string description = "Descrição da facção.";

    public Sprite image;

    [Header("Abilities")]
    public AbilityData[] abilities; // até 9

    [Header("Characters — 3 at most")]
    public CharacterData[] characters;
}