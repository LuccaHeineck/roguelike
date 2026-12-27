using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Scripting.APIUpdating;

public class SlimeControl : MonoBehaviour
{
    [SerializeField] private PlayerReference playerReference;
    public Transform Target => playerReference.Player != null ? playerReference.Player.transform : null;
    public bool HasPatrolPoint => CurrentPointIndex < patrolPoints.Length && patrolPoints[CurrentPointIndex] != null;
    public float walkMoveSpeed = 3f;
    public float chaseMoveSpeed = 7f;
    public Vector2 MoveDirection { get; private set; }
    public Rigidbody2D Rb { get; private set; }
    public Animator Animator { get; private set; }
    public StateMachine StateMachine { get; private set; }
    public Collider2D BodyCollider { get; private set; }
    public Transform[] patrolPoints;
    public NavMeshAgent Agent { get; private set; }
    public CircleCollider2D attackHitbox;
    public float detectionRange = 6f;
    [Tooltip("Distância até o player para começar o ataque")]
    public float attackRange = 1.5f;
    public float chasingRange = 10f;
    public Health Health { get; private set; }
    [HideInInspector] public bool IsAttacking { get; set; }
    [HideInInspector] public int CurrentPointIndex { get; set; }

    public SlimeIdleState IdleState { get; private set; }
    public SlimeWalkState WalkState { get; private set; }
    public SlimeChaseState ChaseState { get; private set; }
    public SlimeAttackState AttackState { get; private set; }
    public SlimeHurtState HurtState { get; private set; }
    public SlimeDeadState DeadState { get; private set; }

    private void Awake()
    {
        Health = GetComponent<Health>();
        Agent = GetComponent<NavMeshAgent>();
        Rb = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
        BodyCollider = GetComponent<Collider2D>();

        StateMachine = new StateMachine();

        IdleState = new SlimeIdleState(this);
        WalkState = new SlimeWalkState(this);
        ChaseState = new SlimeChaseState(this);
        AttackState = new SlimeAttackState(this);
        HurtState = new SlimeHurtState(this);
        DeadState = new SlimeDeadState(this);
    }
    void Start()
    {
        Agent.updateRotation = false;
        Agent.updateUpAxis = false;
        CurrentPointIndex = 0;

        StateMachine.ChangeState(IdleState);
    }

    void Update()
    {
        StateMachine.Update();
    }

    public void StartIdle()
    {
        StateMachine.ChangeState(IdleState);
    }

    public void StartWalk()
    {
        StateMachine.ChangeState(WalkState);
    }

    public void StartChase()
    {
        StateMachine.ChangeState(ChaseState);
    }

    public void StartAttack()
    {
        StateMachine.ChangeState(AttackState);
    }

    public void StartHurt(HitInfo hit)
    {
        // Só não interrompe no instante em que o golpe dele está saindo
        if (attackHitbox.enabled || Health.IsDead) return;

        StateMachine.ChangeState(HurtState);
    }

    // Chamado pela animação. Se o ataque foi interrompido, a hitbox não liga
    private void EnableHitbox() => attackHitbox.enabled = IsAttacking;
    private void DisableHitbox() => attackHitbox.enabled = false;

    public bool CloseToPlayer()
    {
        if (Target == null) return false;

        float distance = Vector2.Distance(Target.position, transform.position);
        return distance <= attackRange;
    }

    public bool CanSeePlayer()
    {
        NavMeshPath path = new NavMeshPath();

        if (DoesPathExist(path))
            if (PathLenght(path) != -1f)
                return true;
        return false;
    }

    public bool DoesPathExist(NavMeshPath path)
    {
        if (Target == null) return false;

        if (Agent.CalculatePath(Target.position, path))
            if (path.status == NavMeshPathStatus.PathComplete)
                return true;
        return false;
    }

    public float PathLenght(NavMeshPath path)
    {
        float pathDistanceAcc = 0f;

        for (int i = 0; i < path.corners.Length - 1; i++)
        {
            pathDistanceAcc += Vector3.Distance(path.corners[i], path.corners[i + 1]);

            if (pathDistanceAcc > detectionRange)
                return -1f;
        }

        return pathDistanceAcc;
    }

    private void OnEnable()
    {
        Health.OnDeath += Die;
        Health.OnHit += StartHurt;
    }

    private void OnDisable()
    {
        Health.OnDeath -= Die;
        Health.OnHit -= StartHurt;
    }

    public void Die()
    {
        StateMachine.ChangeState(DeadState);
    }

    public void DestroySlime() => Destroy(gameObject, 0.5f);
}
