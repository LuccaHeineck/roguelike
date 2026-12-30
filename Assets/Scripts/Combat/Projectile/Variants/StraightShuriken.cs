using UnityEngine;

public class StraightShuriken : StraightProjectileModel
{
    [Tooltip("Graus por segundo. Horario(+)/Antihorario(-).")]
    [SerializeField] private float AngularVelocity;
    public override void Launch(Rigidbody2D owner, int shotDamage, float speed, float lifeTime, Vector2 target)
    {
        base.Launch(owner, shotDamage, speed, lifeTime, target);
        rBody.angularVelocity = -AngularVelocity;
    }
}