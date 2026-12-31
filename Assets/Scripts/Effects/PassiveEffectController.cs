using System;
using UnityEngine;

/* 
 * PassiveEffectController é um componente que gerencia os efeitos passivos do player.
 * Não depende de itens: cada efeito vem de um source (hoje um item, depois um deus ou uma raça).
 * Há uma instância por par de efeito e source, que conta quantas cópias o player tem.
 * O controlador repassa aos efeitos ativos o tick, os golpes dados, os golpes recebidos e as mortes de inimigos.
 */

public class PassiveEffectController : MonoBehaviour
{
    private class ActiveEntry
    {
        public PassiveEffect Effect;
        public object Source;
        public PassiveEffectInstance Instance;
        public bool IsActive;
    }

    // Trocado por um array novo a cada mudança: um efeito pode adicionar ou remover outros durante um aviso
    private ActiveEntry[] activeEntries = Array.Empty<ActiveEntry>();

    private PassiveEffectContext context;
    private Health ownerHealth;

    // O controller fica no próprio objeto do player; cria se ainda não houver
    public static PassiveEffectController GetOrCreate(GameObject owner)
    {
        if (owner == null)
            return null;

        if (owner.TryGetComponent(out PassiveEffectController controller))
            return controller;

        return owner.AddComponent<PassiveEffectController>();
    }

    private void Awake()
    {
        context = new PassiveEffectContext(gameObject);
        ownerHealth = context.Health;
    }

    private void OnEnable()
    {
        if (ownerHealth != null)
            ownerHealth.OnHit += HandleHitTaken;
    }

    private void OnDisable()
    {
        if (ownerHealth != null)
            ownerHealth.OnHit -= HandleHitTaken;
    }

    private void Update()
    {
        ActiveEntry[] entries = activeEntries;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].IsActive)
                entries[i].Instance.OnTick(context, Time.deltaTime);
        }
    }

    public void Add(PassiveEffect effect, object source, int copies)
    {
        if (effect == null || copies <= 0)
            return;

        ActiveEntry entry = FindEntry(effect, source);
        if (entry == null)
        {
            PassiveEffectInstance instance = effect.CreateInstance();
            if (instance == null)
                return;

            entry = new ActiveEntry { Effect = effect, Source = source, Instance = instance, IsActive = true };
            AddEntry(entry);
            instance.OnApply(context);
        }

        entry.Instance.Copies += copies;
        entry.Instance.OnCopiesChanged(context, copies);
    }

    public void Remove(PassiveEffect effect, object source, int copies)
    {
        if (effect == null || copies <= 0)
            return;

        ActiveEntry entry = FindEntry(effect, source);
        if (entry == null)
            return;

        int removed = Mathf.Min(copies, entry.Instance.Copies);
        entry.Instance.Copies -= removed;
        entry.Instance.OnCopiesChanged(context, -removed);

        if (entry.Instance.Copies > 0)
            return;

        entry.IsActive = false;
        RemoveEntry(entry);
        entry.Instance.OnRemove(context);
    }

    public void NotifyHitDealt(HitEventData hitData)
    {
        ActiveEntry[] entries = activeEntries;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].IsActive)
                entries[i].Instance.OnHitDealt(context, hitData);
        }
    }

    public void NotifyEnemyKilled(Health enemy)
    {
        ActiveEntry[] entries = activeEntries;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].IsActive)
                entries[i].Instance.OnEnemyKilled(context, enemy);
        }
    }

    private void HandleHitTaken(HitInfo hit)
    {
        // O golpe que matou o dono não dispara efeitos
        if (ownerHealth.IsDead)
            return;

        ActiveEntry[] entries = activeEntries;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].IsActive)
                entries[i].Instance.OnHitTaken(context, hit);
        }
    }

    private ActiveEntry FindEntry(PassiveEffect effect, object source)
    {
        for (int i = 0; i < activeEntries.Length; i++)
        {
            ActiveEntry entry = activeEntries[i];
            if (entry.Effect == effect && Equals(entry.Source, source))
                return entry;
        }

        return null;
    }

    private void AddEntry(ActiveEntry entry)
    {
        ActiveEntry[] entries = new ActiveEntry[activeEntries.Length + 1];
        Array.Copy(activeEntries, entries, activeEntries.Length);
        entries[activeEntries.Length] = entry;
        activeEntries = entries;
    }

    private void RemoveEntry(ActiveEntry entry)
    {
        int index = Array.IndexOf(activeEntries, entry);
        if (index < 0)
            return;

        ActiveEntry[] entries = new ActiveEntry[activeEntries.Length - 1];
        Array.Copy(activeEntries, 0, entries, 0, index);
        Array.Copy(activeEntries, index + 1, entries, index, activeEntries.Length - index - 1);
        activeEntries = entries;
    }
}
