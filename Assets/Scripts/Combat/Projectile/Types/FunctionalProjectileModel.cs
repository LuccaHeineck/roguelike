using UnityEngine;

public class FunctionalProjectileModel : Projectile
{
    [CurveRange(0f, -1f, 1f, 1f)]
    [Tooltip("Sempre inicie o grafico em (0,0), pois ele representa a posicao do FirePoint.\n\n" +
    "(1, 0) representa a posicao do cursor caso ele esteja dentro de [MinDistance, Range].\n" +
    "Terminar o grafico fora de (1,0) fara o projetil terminar a trajetoria em uma posicao diferente do cursor.")]
    [SerializeField] private AnimationCurve Curve;
    [SerializeField] private float Amplitude = 1;
    [SerializeField] private float MinDistance = 3;

    private Vector2 startPoint;
    private Vector2 endPoint;
    float progress = 0;
    float progressPerSecond = 0;


    private Vector2 EvaluateRealPosition(float t)
    {
        Vector2 linePoint = Vector2.Lerp(startPoint, endPoint, t);

        float height = Curve.Evaluate(t) * Amplitude;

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

    public override void Launch(Rigidbody2D owner, int shotDamage, float speed, float range, Vector2 target)
    {
        base.Launch(owner, shotDamage, speed, range, target);

        startPoint = transform.position;
        Vector2 offset = target - startPoint;

        Vector2 direction = Vector2.Dot(offset, transform.right) > 0f ? offset.normalized : (Vector2)transform.right;

        float effectiveMin = Mathf.Min(MinDistance, range);
        float length = Mathf.Clamp(offset.magnitude, effectiveMin, range);
        endPoint = startPoint + direction * length;

        progress = 0f;
        progressPerSecond = speed / Mathf.Max(length, 0.01f);
    }
}
