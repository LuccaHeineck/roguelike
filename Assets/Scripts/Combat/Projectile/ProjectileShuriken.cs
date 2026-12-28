using Unity.VisualScripting;
using UnityEditor.EditorTools;
using UnityEngine;

public class ShurikenProjectile : Projectile
{
    [Tooltip("Graus por segundo. Horario(+)/Antihorario(-).")]
    [SerializeField] private float AngularVelocity;
    public override void Launch(float speed, float lifeTime, Rigidbody2D owner)
    {
        base.Launch(speed, lifeTime, owner);
        rBody.angularVelocity = AngularVelocity;
    }
}