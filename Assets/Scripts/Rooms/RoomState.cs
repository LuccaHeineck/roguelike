using System;
using System.Collections.Generic;
using UnityEngine;

// Situação da sala carregada: inimigos vivos, saída, recompensa e limite da câmera
[CreateAssetMenu(fileName = "RoomState", menuName = "Game/Room State")]
public class RoomState : ScriptableObject
{
    private readonly HashSet<RoomEnemy> aliveEnemies = new();

    public int AliveEnemyCount => aliveEnemies.Count;
    public bool IsExitOpen { get; private set; } = true;
    public bool IsRewardReleased { get; private set; } = true;

    public event Action OnEnemyDefeated;
    public event Action OnExitOpened;
    public event Action OnRewardReleased;

    // Até onde a câmera pode mostrar. null: a sala não tem limite
    public Collider2D CameraBounds { get; private set; }
    public event Action<Collider2D> OnCameraBoundsChanged;

    // O asset pode guardar os valores do Play anterior no Editor: começa sempre limpo
    private void OnEnable()
    {
        aliveEnemies.Clear();
        CameraBounds = null;
        Unlock();
    }

    // Lock e Unlock não avisam ninguém: a porta e a recompensa leem o estado no Start
    public void Lock()
    {
        IsExitOpen = false;
        IsRewardReleased = false;
    }

    public void Unlock()
    {
        IsExitOpen = true;
        IsRewardReleased = true;
    }

    public void OpenExit()
    {
        if (IsExitOpen) return;

        IsExitOpen = true;
        OnExitOpened?.Invoke();
    }

    public void ReleaseReward()
    {
        if (IsRewardReleased) return;

        IsRewardReleased = true;
        OnRewardReleased?.Invoke();
    }

    public void SetCameraBounds(Collider2D bounds)
    {
        CameraBounds = bounds;
        OnCameraBoundsChanged?.Invoke(bounds);
    }

    // Só limpa o próprio limite: na troca, a sala nova pode já ter posto o dela
    public void ClearCameraBounds(Collider2D bounds)
    {
        if (CameraBounds == bounds)
            SetCameraBounds(null);
    }

    public void AddEnemy(RoomEnemy enemy) => aliveEnemies.Add(enemy);

    // Saiu da sala sem morrer, como na troca de cena: não conta como derrota
    public void RemoveEnemy(RoomEnemy enemy) => aliveEnemies.Remove(enemy);

    public void DefeatEnemy(RoomEnemy enemy)
    {
        if (aliveEnemies.Remove(enemy))
            OnEnemyDefeated?.Invoke();
    }
}
