using UnityEngine;

public class FunctionalProjectileModel : Projectile
{
    [CurveRange(0f, -1f, 1f, 1f)]
    [Tooltip("Sempre inicie e termine o grafico em y=0.")]
    [SerializeField] private AnimationCurve curve;
    [SerializeField] private float amplitude = 1;
    [SerializeField] private float minDistance = 3;
    [SerializeField] private float maxDistance = 8;

    private Vector2 startPoint;
    private Vector2 endPoint;
    float progress = 0;
    float progressPerSecond = 0;


    private Vector2 EvaluateRealPosition(float t)
    {
        Vector2 linePoint = Vector2.Lerp(startPoint, endPoint, t);

        float height = curve.Evaluate(t) * amplitude;

        Vector2 direction = (endPoint - startPoint).normalized;
        Vector2 normal = Vector2.Perpendicular(direction);

        return linePoint + normal * height;
    }

    private void FixedUpdate()
    {
        if (progress >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        progress = Mathf.Min(progress + progressPerSecond * Time.fixedDeltaTime, 1f);

        Vector2 nextPosition = EvaluateRealPosition(progress);
        rBody.linearVelocity = (nextPosition - rBody.position) / Time.fixedDeltaTime;
    }

    public override void Launch(Rigidbody2D owner, int shotDamage, float speed, float lifeTime, Vector2 target)
    {
        base.Launch(owner, shotDamage, speed, lifeTime, target);

        startPoint = transform.position;
        Vector2 offset = target - startPoint;

        Vector2 direction = Vector2.Dot(offset, transform.right) > 0f ? offset.normalized : (Vector2)transform.right;

        float length = Mathf.Clamp(offset.magnitude, minDistance, maxDistance);
        endPoint = startPoint + direction * length;

        progress = 0f;
        progressPerSecond = speed / Mathf.Max(length, 0.01f);
    }
}
