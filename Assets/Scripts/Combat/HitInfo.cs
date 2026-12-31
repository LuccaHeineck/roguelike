using UnityEngine;

// O que um golpe conta para quem apanha
public readonly struct HitInfo
{
    public int Damage { get; }
    public Vector2 Direction { get; }
    public Vector2 Point { get; }
    // Golpe de uma sombra: dá dano, mas não empurra, não interrompe e não ativa itens
    public bool IsShadow { get; }

    public HitInfo(int damage, Vector2 direction, Vector2 point, bool isShadow = false)
    {
        Damage = damage;
        Direction = direction;
        Point = point;
        IsShadow = isShadow;
    }
}