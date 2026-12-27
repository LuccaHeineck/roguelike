using UnityEngine;

// O que um golpe conta para quem apanha
public readonly struct HitInfo
{
    public int Damage { get; }
    public Vector2 Direction { get; }
    public Vector2 Point { get; }

    public HitInfo(int damage, Vector2 direction, Vector2 point)
    {
        Damage = damage;
        Direction = direction;
        Point = point;
    }
}