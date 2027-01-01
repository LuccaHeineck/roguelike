using System;
using System.Collections.Generic;
using UnityEngine;

// Todos que já Fui: enquanto ativa, cada golpe do combo chama ecos que golpeiam em volta do alvo
public class ShadowEchoGroup : MonoBehaviour
{
    // Segundos para a aura acender e para apagar no fim
    private const float AuraRiseTime = 0.2f;
    private const float AuraFadeTime = 1f;

    // Um golpe do player e os ecos que ainda vão sair dele
    private class PendingStrike
    {
        public StrikeInfo Strike;
        public Health Target;
        public Collider2D Hurtbox;
        public float Elapsed;
        public int NextEcho;
        public readonly List<Vector2> Used = new List<Vector2>();
    }

    private readonly List<PendingStrike> pending = new List<PendingStrike>();
    private readonly Stack<PendingStrike> pool = new Stack<PendingStrike>();

    private PlayerControl player;
    private Health playerHealth;
    private DamageSource source;
    private ShadowEchoSettings settings;
    private ShadowAura aura;

    private float timer;
    private bool hasEnded;
    private bool isDismissed;
    private bool holdsEchoesFlag;

    // Uma vez só: no fim do tempo, na troca de sala ou no OnDestroy. Nunca no Dismiss
    public event Action Ended;

    public void Show(PlayerControl player, ShadowEchoSettings settings)
    {
        this.player = player;
        this.settings = settings;
        timer = 0f;
        source = player.GetComponent<DamageSource>();
        AudioManager.TryPlay(settings.activateSound);

        if (settings.auraPrefab != null)
        {
            // Filha do grupo, e não do player: segue a posição dele no LateUpdate. Fica atrás do player
            aura = Instantiate(settings.auraPrefab, transform);
            aura.SetPosition(player.transform.position);
            aura.Show(player.SpriteRenderer.sortingLayerID, player.SpriteRenderer.sortingOrder - 1,
                player.FacingCardinal);
            aura.SetAlpha(0f);
        }

        player.HasActiveEchoes = true;
        holdsEchoesFlag = true;

        player.OnComboStrike += HandleComboStrike;
        player.OnTeleported += HandleTeleported;
        playerHealth = player.Health;
        if (playerHealth != null)
            playerHealth.OnDeath += HandleDeath;
    }

    // Some na hora sem o Ended: na troca de skill, a recarga cairia na habilidade nova
    public void Dismiss()
    {
        isDismissed = true;
        enabled = false;
        pending.Clear();
        ReleaseEchoesFlag();
        Destroy(gameObject);
    }

    // Depois do Update do player, para seguir a posição já atualizada
    private void LateUpdate()
    {
        if (player == null) return;

        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f) return;

        if (!hasEnded)
        {
            timer += deltaTime;
            UpdateAura();

            if (timer >= settings.duration)
                End();
        }

        UpdatePending(deltaTime);

        // Depois do fim, espera os ecos do último golpe saírem
        if (hasEnded && pending.Count == 0)
            Destroy(gameObject);
    }

    private void UpdateAura()
    {
        if (aura == null) return;

        // Copia a posição do player, sem suavizar, para não ficar para trás quando ele corre
        aura.SetPosition(player.transform.position);
        aura.SetDirection(player.FacingCardinal);

        // Surge no começo e some no último segundo
        float rise = Mathf.Clamp01(timer / AuraRiseTime);
        float fade = Mathf.Clamp01((settings.duration - timer) / AuraFadeTime);
        aura.SetAlpha(Mathf.Min(rise, fade));
    }

    private void HandleComboStrike(StrikeInfo strike)
    {
        if (hasEnded || isDismissed) return;

        PendingStrike entry = pool.Count > 0 ? pool.Pop() : new PendingStrike();
        entry.Strike = strike;
        entry.Elapsed = 0f;
        entry.NextEcho = 0;
        entry.Used.Clear();

        // O alvo é escolhido agora; a posição de cada eco, só quando ele surge
        EchoPlacement.TryFindTarget(player, strike.Direction, settings.targetRange,
            out entry.Target, out entry.Hurtbox);

        pending.Add(entry);
    }

    private void UpdatePending(float deltaTime)
    {
        // De trás para frente: os terminados saem da lista no meio do laço
        for (int i = pending.Count - 1; i >= 0; i--)
        {
            PendingStrike entry = pending[i];
            entry.Elapsed += deltaTime;

            while (entry.NextEcho < settings.echoCount
                && entry.Elapsed >= settings.firstDelay + settings.delayStep * entry.NextEcho)
            {
                SpawnEcho(entry, entry.NextEcho);
                entry.NextEcho++;

                // A morte do player limpa a lista
                if (pending.Count == 0) return;
            }

            if (entry.NextEcho >= settings.echoCount)
            {
                pending.RemoveAt(i);
                pool.Push(entry);
            }
        }
    }

    private void SpawnEcho(PendingStrike entry, int index)
    {
        if (settings.strikePrefab == null || source == null) return;
        if (playerHealth != null && playerHealth.IsDead) return;

        Vector2 strikeDirection = entry.Strike.Direction;

        // O alvo morreu ou sumiu: procura outro a partir de onde o player está agora
        if (entry.Target == null || entry.Target.IsDead || entry.Hurtbox == null)
        {
            EchoPlacement.TryFindTarget(player, strikeDirection, settings.targetRange,
                out entry.Target, out entry.Hurtbox);
        }

        bool hasTarget = entry.Target != null && entry.Hurtbox != null;
        Vector3 position;
        if (hasTarget && EchoPlacement.TryPlaceAroundTarget(player, entry.Hurtbox, strikeDirection, index,
            entry.Used, settings.targetGap, settings.maxTargetGap, settings.minTargetGap,
            settings.minEchoDistance, out Vector2 spot))
        {
            position = new Vector3(spot.x, spot.y, player.transform.position.z);
        }
        else
        {
            position = EchoPlacement.PlaceAroundPlayer(player, strikeDirection, index, entry.Used,
                settings.freeForward, settings.freeSide, settings.freeFront, settings.minEchoDistance);
        }

        entry.Used.Add(position);

        // Golpeia para o alvo; sem alvo, na direção do golpe do player
        Vector2 direction = strikeDirection;
        if (hasTarget)
        {
            Vector2 toTarget = (Vector2)entry.Hurtbox.bounds.center - (Vector2)position;
            if (toTarget.sqrMagnitude > 0.0001f)
                direction = toTarget.normalized;
        }

        Vector2 cardinal = PlayerControl.ToCardinal(direction);
        bool flipX = PlayerControl.GetStrikeFlipX(direction, cardinal);
        StrikeInfo echoStrike = new StrikeInfo(position, direction, cardinal, flipX,
            entry.Strike.ComboStep, entry.Strike.AttackData, entry.Strike.IsFinisher);

        int damage = Mathf.Max(1, Mathf.RoundToInt(source.Damage * settings.damagePercent));

        // Fora do grupo: o eco termina o golpe mesmo depois que o grupo some
        Instantiate(settings.strikePrefab).Show(player, echoStrike, damage, settings.echoLifetime, true);
    }

    // Troca de sala: some na hora, sem os ecos pendentes
    private void HandleTeleported()
    {
        pending.Clear();
        End();
        Destroy(gameObject);
    }

    // Na morte o tempo do jogo para: some na hora, sem fade nem ecos pendentes
    private void HandleDeath()
    {
        pending.Clear();
        enabled = false;
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (player != null)
        {
            player.OnComboStrike -= HandleComboStrike;
            player.OnTeleported -= HandleTeleported;
        }

        if (playerHealth != null)
            playerHealth.OnDeath -= HandleDeath;

        ReleaseEchoesFlag();

        if (!isDismissed)
            End();
    }

    // No fim do tempo, a aura some e o R pode recarregar. Os ecos pendentes ainda saem
    private void End()
    {
        if (hasEnded) return;

        hasEnded = true;
        ReleaseEchoesFlag();

        if (aura != null)
            Destroy(aura.gameObject);

        Ended?.Invoke();
    }

    // Só desliga se ainda for este grupo que ligou: um R novo pode já ter começado
    private void ReleaseEchoesFlag()
    {
        if (!holdsEchoesFlag) return;

        holdsEchoesFlag = false;
        if (player != null)
            player.HasActiveEchoes = false;
    }
}
