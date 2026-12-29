using UnityEngine;

public class StraightProjectileModel : Projectile
{

    public override void Launch(Rigidbody2D owner, int shotDamage, float speed, float lifeTime, Vector2 target)
    {
        base.Launch(owner, shotDamage, speed, lifeTime, target);
        rBody.linearVelocity = transform.right * speed;
        Destroy(gameObject, lifeTime);
    }

}
