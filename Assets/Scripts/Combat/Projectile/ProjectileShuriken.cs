using UnityEngine;

public class ShurikenProjectile : Projectile
{
    [Tooltip("Graus por segundo. Horario(+)/Antihorario(-).")]
    [SerializeField] private float AngularVelocity;
    public override void Launch(Rigidbody2D owner, int shotDamage, float speed, float lifeTime)
    {
        base.Launch(owner, shotDamage, speed, lifeTime);
        rBody.angularVelocity = AngularVelocity;
    }
}