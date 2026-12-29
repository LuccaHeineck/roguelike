using UnityEngine;

/* 
 * PassiveEffect é uma classe base para efeitos passivos que têm comportamento em tempo real no jogo, como efeitos que precisam ser atualizados a cada frame ou que reagem a eventos como causar dano.
 * Ela é um ScriptableObject que pode ser criado como um asset no Unity, e tem um método abstrato para criar uma instância do efeito (PassiveEffectInstance).
 * 
 * A classe PassiveEffectInstance define os métodos para aplicar, remover, atualizar a cada frame (OnTick) e reagir a eventos:
 * dar um golpe (OnHitDealt), apanhar (OnHitTaken) e matar um inimigo (OnEnemyKilled).
 * Há uma instância por efeito e por quem deu o efeito (item, deus, raça); Copies diz quantas cópias o player tem.
 * Esses efeitos são usados para criar comportamentos dinâmicos e interativos, como buffs temporários, efeitos de área, etc. Hoje vêm dos itens; depois, também de deuses e raças.
 */

/*
 * Efeito novo (veja o HealOnPickupEffect):
 * 1. Classe que herda de PassiveEffect, com [CreateAssetMenu] e os campos com [Min] ou [Range].
 * 2. Description monta o texto a partir dos campos.
 * 3. Uma classe de instância dentro dela, que recebe o efeito no construtor e sobrescreve só os avisos que usa.
 * 4. Crie o asset na Unity e coloque no item.
 */
public abstract class PassiveEffect : ScriptableObject
{
    // Texto do efeito mostrado no jogo, montado a partir dos valores do próprio efeito
    public abstract string Description { get; }

    public abstract PassiveEffectInstance CreateInstance();
}

public abstract class PassiveEffectInstance
{
    // Quantas cópias o player tem; só o PassiveEffectController altera
    public int Copies { get; internal set; }

    // Na primeira cópia, antes do OnCopiesChanged
    public virtual void OnApply(PassiveEffectContext context) { }

    // Quando a última cópia sai
    public virtual void OnRemove(PassiveEffectContext context) { }

    // Sempre que Copies muda, inclusive na primeira; change é positivo ao ganhar e negativo ao perder
    public virtual void OnCopiesChanged(PassiveEffectContext context, int change) { }

    public virtual void OnTick(PassiveEffectContext context, float deltaTime) { }

    public virtual void OnHitDealt(PassiveEffectContext context, HitEventData hitData) { }

    public virtual void OnHitTaken(PassiveEffectContext context, HitInfo hit) { }

    public virtual void OnEnemyKilled(PassiveEffectContext context, Health enemy) { }
}
