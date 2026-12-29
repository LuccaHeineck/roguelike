// Conclui a sala quando todos os inimigos hostis forem derrotados
public class DefeatAllEnemies : RoomObjective
{
    protected override void OnEnable()
    {
        base.OnEnable();
        roomState.OnEnemyDefeated += CheckEnemies;
    }

    protected override void OnDisable()
    {
        roomState.OnEnemyDefeated -= CheckEnemies;
        base.OnDisable();
    }

    private void Start()
    {
        CheckEnemies();
    }

    private void CheckEnemies()
    {
        if (roomState.AliveEnemyCount > 0) return;

        roomState.OpenExit();
        roomState.ReleaseReward();
    }
}
