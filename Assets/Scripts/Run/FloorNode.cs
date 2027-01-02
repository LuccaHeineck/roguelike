using System.Collections.Generic;

// Um ponto do mapa do andar
public class FloorNode
{
    public int Layer { get; }
    // De 0 (esquerda) a 1 (direita), para desenhar o mapa
    public float Position { get; }
    public RoomType Type { get; }
    // Pontos da fileira seguinte que o player pode escolher daqui
    public List<FloorNode> Next { get; } = new();

    public FloorNode(int layer, float position, RoomType type)
    {
        Layer = layer;
        Position = position;
        Type = type;
    }
}
