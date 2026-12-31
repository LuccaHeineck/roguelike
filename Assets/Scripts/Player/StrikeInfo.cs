using UnityEngine;

// Um golpe de espada do player, para outro objeto repetir igual
public readonly struct StrikeInfo
{
    public Vector3 Position { get; }
    // Direção exata da mira
    public Vector2 Direction { get; }
    // Direção do desenho, em 4 lados
    public Vector2 Cardinal { get; }
    public bool FlipX { get; }
    public int ComboStep { get; }
    public MeleeAttackData AttackData { get; }
    // Último golpe do combo, que tem a animação mais longa
    public bool IsFinisher { get; }

    public StrikeInfo(Vector3 position, Vector2 direction, Vector2 cardinal, bool flipX, int comboStep,
        MeleeAttackData attackData, bool isFinisher)
    {
        Position = position;
        Direction = direction;
        Cardinal = cardinal;
        FlipX = flipX;
        ComboStep = comboStep;
        AttackData = attackData;
        IsFinisher = isFinisher;
    }
}
