using UnityEngine;

/* 
 * PassiveEffect é uma classe base para efeitos passivos que têm comportamento em tempo real no jogo, como efeitos que precisam ser atualizados a cada frame ou que reagem a eventos como causar dano.
 * Ela é um ScriptableObject que pode ser criado como um asset no Unity, e tem um método abstrato para criar uma instância do efeito (PassiveEffectInstance).
 * 
 * A classe PassiveEffectInstance define os métodos para aplicar, remover, atualizar a cada frame (OnTick) e reagir a eventos de hit (OnHitDealt) para o efeito passivo.
 * Esses efeitos são usados para criar comportamentos dinâmicos e interativos, como buffs temporários, efeitos de área, etc. Hoje vêm dos itens; depois, também de deuses e raças.
 */

public abstract class PassiveEffect : ScriptableObject
{
    // Texto do efeito mostrado no jogo, montado a partir dos valores do próprio efeito
    public abstract string Description { get; }

    public abstract PassiveEffectInstance CreateInstance();
}

public abstract class PassiveEffectInstance
{
    public virtual void OnApply(PassiveEffectContext context) { }

    public virtual void OnRemove(PassiveEffectContext context) { }

    public virtual void OnTick(PassiveEffectContext context, float deltaTime) { }

    public virtual void OnHitDealt(PassiveEffectContext context, HitEventData hitData) { }
}
