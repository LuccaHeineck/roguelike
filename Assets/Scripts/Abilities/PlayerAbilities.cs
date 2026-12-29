using System;
using System.Collections.Generic;
using UnityEngine;

// Habilidades do player nesta run. Slot vazio = bloqueado
[RequireComponent(typeof(PlayerControl))]
public class PlayerAbilities : MonoBehaviour
{
    private class Slot
    {
        public AbilityData Ability;
        public PlayerAbilityState State;
        public bool Pressed;
        public float ReadyAt;
    }

    // Quando vários botões são apertados juntos, vale o primeiro desta lista
    private static readonly AbilitySlotType[] useOrder =
    {
        AbilitySlotType.Movement, AbilitySlotType.Special,
        AbilitySlotType.Secondary, AbilitySlotType.Primary
    };

    private const int choiceCount = 3;

    [Tooltip("De onde vem o M1 enquanto a run não guarda o personagem escolhido")]
    [SerializeField] private CharacterData defaultCharacter;

    [Header("Debug")]
    [Tooltip("Já começam desbloqueadas. Deixar vazio fora dos testes")]
    [SerializeField] private AbilityData[] debugAbilities;

    private readonly Slot[] slots = { new(), new(), new(), new() };
    private PlayerControl player;

    public event Action<AbilityData> OnAbilityUnlocked;
    public event Action<IReadOnlyList<AbilityData>> OnChoiceOffered;

    private void Awake()
    {
        player = GetComponent<PlayerControl>();

        if (defaultCharacter != null)
            Unlock(defaultCharacter.primaryAbility);

        foreach (AbilityData ability in debugAbilities)
            Unlock(ability);
    }

    public bool IsUnlocked(AbilitySlotType slot) => slots[(int)slot].State != null;

    // null se o slot estiver vazio
    public AbilityData GetAbility(AbilitySlotType slot) => slots[(int)slot].Ability;

    public void Unlock(AbilityData ability)
    {
        if (ability == null || ability.behaviour == null)
        {
            Debug.LogWarning("[PlayerAbilities] Ability or behaviour is missing.");
            return;
        }

        Slot slot = slots[(int)ability.slot];
        slot.Ability = ability;
        slot.State = ability.behaviour.CreateState(player, ability.slot);
        slot.Pressed = false;
        slot.ReadyAt = 0f;

        OnAbilityUnlocked?.Invoke(ability);
    }

    // Sorteia as opções e avisa a tela de escolha
    public void OfferChoice(AbilityPool pool)
    {
        List<AbilityData> options = pool.PickRandom(CanOffer, choiceCount);

        if (options.Count == 0)
        {
            Debug.LogWarning("[PlayerAbilities] The pool has no ability to offer.");
            return;
        }

        OnChoiceOffered?.Invoke(options);
    }

    // O M1 é do personagem, e a habilidade em uso não aparece de novo
    private bool CanOffer(AbilityData ability)
        => ability.slot != AbilitySlotType.Primary && GetAbility(ability.slot) != ability;

    // Guarda o aperto até o player poder agir. Bloqueada, em cooldown ou jogo pausado: ignora
    public void Press(AbilitySlotType slotType)
    {
        Slot slot = slots[(int)slotType];

        if (slot.State == null || Time.timeScale == 0f || Time.time < slot.ReadyAt)
            return;

        slot.Pressed = true;
    }

    public bool ConsumePress(AbilitySlotType slotType)
    {
        Slot slot = slots[(int)slotType];
        bool wasPressed = slot.Pressed;
        slot.Pressed = false;
        return wasPressed;
    }

    // Usa a habilidade apertada, se houver
    public bool TryUsePressed()
    {
        foreach (AbilitySlotType slotType in useOrder)
        {
            if (!ConsumePress(slotType)) continue;

            PlayerAbilityState state = slots[(int)slotType].State;
            state.Prepare();
            player.StateMachine.ChangeState(state);
            return true;
        }

        return false;
    }

    // Chamado pela habilidade quando termina. Descarta o que foi apertado durante ela
    public void StartCooldown(AbilitySlotType slotType, PlayerAbilityState state)
    {
        Slot slot = slots[(int)slotType];

        // Foi trocada enquanto ainda rodava: a nova não herda o cooldown
        if (slot.State != state) return;

        slot.Pressed = false;
        slot.ReadyAt = Time.time + slot.Ability.cooldown;
    }
}
