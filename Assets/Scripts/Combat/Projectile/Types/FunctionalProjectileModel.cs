using UnityEngine;

public class FunctionalProjectileModel : Projectile
{
    [CurveRange(0f, -1f, 1f, 1f)]
    [Tooltip("Sempre inicie o grafico em (0,0), pois ele representa a posicao do FirePoint.\n\n" +
    "(1, 0) representa a posicao do cursor caso ele esteja dentro de [MinDistance, Range].\n" +
    "Terminar o grafico fora de (1,0) fara o projetil terminar a trajetoria em uma posicao diferente do cursor.")]
    [SerializeField] private AnimationCurve Curve;

    [Tooltip("Define o comprimento minimo da trajetoria para casos em que o cursor esta muito proximo do personagem.")]
    [SerializeField] private float MinDistance = 3;
    [SerializeField] private float Amplitude = 1;

    [Header("Randomization")]
    [SerializeField] private bool RandomInversion = false;
    [SerializeField] private bool RandomAmplitude = false;
    [SerializeField, Range(0f, 1f)] private float AmplitudeMargin = 0;
    private float currentAmplitude;

    private Vector2 startPoint;
    private Vector2 endPoint;
    float progress = 0;
    float progressPerSecond = 0;


    private Vector2 EvaluateRealPosition(float t)
    {
        Vector2 linePoint = Vector2.Lerp(startPoint, endPoint, t);

        float height = Curve.Evaluate(t) * currentAmplitude;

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

        currentAmplitude = Amplitude;
        if (RandomAmplitude) currentAmplitude *= Random.Range(1f - AmplitudeMargin, 1f + AmplitudeMargin);
        if (RandomInversion && Random.value < 0.5f) currentAmplitude = -currentAmplitude;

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
