using System;
using UnityEngine;

// Valores da Todos que já Fui
[Serializable]
public class ShadowEchoSettings
{
    [Tooltip("Eco que golpeia em volta do alvo")]
    public ShadowStrike strikePrefab;
    [Tooltip("Opcional: névoa escura atrás do player enquanto o R está ativo")]
    public ShadowAura auraPrefab;
    [Tooltip("Opcional: som ao ativar a Todos que já Fui")]
    public SoundData activateSound;
    [Tooltip("Quantos ecos surgem a cada golpe do combo")]
    [Min(1)] public int echoCount = 3;
    [Tooltip("Segundos com o R ativo")]
    [Min(0f)] public float duration = 6f;
    [Tooltip("Dano de cada eco, em fração do dano do player (0.3 = 30%)")]
    [Min(0f)] public float damagePercent = 0.3f;
    [Tooltip("Segundos entre o golpe do player e o primeiro eco")]
    [Min(0f)] public float firstDelay = 0.1f;
    [Tooltip("Segundos a mais de cada eco em relação ao anterior")]
    [Min(0f)] public float delayStep = 0.07f;
    [Tooltip("Segundos máximos de cada eco, com o fade no fim")]
    [Min(0.01f)] public float echoLifetime = 0.4f;
    [Tooltip("Distância máxima do player até o alvo")]
    [Min(0f)] public float targetRange = 4f;
    [Tooltip("Distância entre a borda do alvo e o eco")]
    [Min(0f)] public float targetGap = 1f;
    [Tooltip("Até onde o eco pode se afastar do alvo quando o lugar está ocupado")]
    [Min(0f)] public float maxTargetGap = 2f;
    [Tooltip("O mais perto do alvo que o eco fica quando falta espaço")]
    [Min(0f)] public float minTargetGap = 1f;
    [Tooltip("Distância mínima entre os ecos do mesmo golpe")]
    [Min(0f)] public float minEchoDistance = 1.2f;
    [Tooltip("Sem alvo ou sem lugar: quanto os ecos dos lados ficam à frente do player")]
    [Min(0f)] public float freeForward = 0.5f;
    [Tooltip("Sem alvo ou sem lugar: quanto os ecos dos lados se afastam para o lado do player")]
    [Min(0f)] public float freeSide = 1.8f;
    [Tooltip("Sem alvo ou sem lugar: quanto o terceiro eco fica à frente do player")]
    [Min(0f)] public float freeFront = 2.2f;
}
