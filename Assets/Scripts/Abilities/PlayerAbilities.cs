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
        public float PressedAt = float.NegativeInfinity;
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

        if (slot.State != null)
            slot.State.OnReplaced();

        slot.Ability = ability;
        slot.State = ability.behaviour.CreateState(player, ability.slot);
        slot.PressedAt = float.NegativeInfinity;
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

    // Guarda o aperto por alguns instantes, até o player poder agir.
    // Bloqueada, em cooldown, sem poder ser usada ou jogo pausado: ignora
    public void Press(AbilitySlotType slotType)
    {
        Slot slot = slots[(int)slotType];

        if (slot.State == null || !slot.State.CanUse || !IsGameRunning() || Time.time < slot.ReadyAt)
            return;

        slot.PressedAt = Time.time;
    }

    // Pelo estado, e não pelo timeScale: quando um golpe acerta o tempo congela, e o clique ainda vale
    private static bool IsGameRunning()
        => GameManager.Instance.CurrentState is GameManager.GameState.Playing or GameManager.GameState.Inventory;

    public bool ConsumePress(AbilitySlotType slotType)
    {
        Slot slot = slots[(int)slotType];
        bool wasPressed = Time.time - slot.PressedAt <= player.InputBuffer;
        slot.PressedAt = float.NegativeInfinity;
        return wasPressed;
    }

    // Usa a primeira habilidade apertada, se houver
    public bool TryUsePressed()
    {
        foreach (AbilitySlotType slotType in useOrder)
        {
            if (TryUse(slotType)) return true;
        }

        return false;
    }

    // Usa a habilidade deste slot, se ela foi apertada
    public bool TryUse(AbilitySlotType slotType)
    {
        if (!ConsumePress(slotType)) return false;

        Slot slot = slots[(int)slotType];

        // Com cooldown, a habilidade em uso precisa terminar antes de repetir
        bool isInUse = player.StateMachine.CurrentState == slot.State;
        if (isInUse && slot.Ability.cooldown > 0f) return false;

        slot.State.Prepare();
        player.StateMachine.ChangeState(slot.State);
        return true;
    }

    // Chamado pela habilidade quando termina. Descarta o que foi apertado durante ela
    public void StartCooldown(AbilitySlotType slotType, PlayerAbilityState state)
    {
        Slot slot = slots[(int)slotType];

        // Foi trocada enquanto ainda rodava: a nova não herda o cooldown
        if (slot.State != state) return;

        slot.PressedAt = float.NegativeInfinity;
        slot.ReadyAt = Time.time + slot.Ability.cooldown;
    }
}
