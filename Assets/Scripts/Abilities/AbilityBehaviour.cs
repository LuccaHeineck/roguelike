using UnityEngine;

// O que uma habilidade faz. O asset guarda os números e cria o estado que roda no player
public abstract class AbilityBehaviour : ScriptableObject
{
    public abstract PlayerAbilityState CreateState(PlayerControl player, AbilitySlotType slot);
}