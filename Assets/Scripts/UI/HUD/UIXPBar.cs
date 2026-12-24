using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIXPBar : PlayerBoundUI
{
    [Header("References")]
    private Experience experience;
    public Image xpBarFill;
    public TextMeshProUGUI txtXP;
    public TextMeshProUGUI txtLevel;

    protected override void Bind(PlayerControl player)
    {
        experience = player.GetComponent<Experience>();
        experience.OnLevelUp += UpdateLevel;
        UpdateLevel(experience.Level);
    }

    protected override void Unbind(PlayerControl player)
    {
        experience.OnLevelUp -= UpdateLevel;
        experience = null;
    }

    private void Update()
    {
        UpdateBar();
    }

    private void UpdateBar()
    {
        if (experience == null) return;

        float progress = (float)experience.CurrentXp / experience.RequiredXp;
        xpBarFill.fillAmount = progress;

        txtXP.text = $"{experience.CurrentXp}/{experience.RequiredXp}";
    }


    public void UpdateLevel(int newLevel)
    {
        txtLevel.text = $"{newLevel}";
    }

    private void Start()
    {
        UpdateBar();
    }
}