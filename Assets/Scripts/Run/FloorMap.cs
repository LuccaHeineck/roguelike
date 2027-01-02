using System.Collections.Generic;
using UnityEngine;

// Um andar sorteado: fileiras de pontos ligados, do começo até o chefe
public class FloorMap
{
    private readonly List<List<FloorNode>> layers = new();

    public IReadOnlyList<IReadOnlyList<FloorNode>> Layers => layers;
    // O ponto da primeira fileira
    public FloorNode Start { get; }

    public FloorMap(FloorData data)
    {
        int layerCount = data.LayerCount;
        int minWidth = Mathf.Min(data.MinWidth, data.MaxWidth);
        int maxWidth = Mathf.Max(data.MinWidth, data.MaxWidth);

        for (int layer = 0; layer < layerCount; layer++)
        {
            if (layer == 0)
                layers.Add(CreateLayer(layer, 1, RoomType.Combat));
            else if (layer == layerCount - 2)
                layers.Add(CreateLayer(layer, 1, RoomType.Safe));
            else if (layer == layerCount - 1)
                layers.Add(CreateLayer(layer, 1, RoomType.Boss));
            else
                layers.Add(CreateMiddleLayer(data, layer, Random.Range(minWidth, maxWidth + 1)));
        }

        for (int layer = 0; layer < layerCount - 1; layer++)
            Connect(layers[layer], layers[layer + 1]);

        Start = layers[0][0];
    }

    private static List<FloorNode> CreateLayer(int layer, int width, RoomType type)
    {
        List<FloorNode> nodes = new(width);
        for (int i = 0; i < width; i++)
            nodes.Add(new FloorNode(layer, (i + 1) / (float)(width + 1), type));

        return nodes;
    }

    // Pontos de combate; da terceira fileira até a antepenúltima, um pode virar sala segura
    private static List<FloorNode> CreateMiddleLayer(FloorData data, int layer, int width)
    {
        int safeIndex = -1;
        if (layer >= 2 && layer <= data.LayerCount - 3 && Random.value < data.SafeRoomChance)
            safeIndex = Random.Range(0, width);

        List<FloorNode> nodes = new(width);
        for (int i = 0; i < width; i++)
        {
            RoomType type = i == safeIndex ? RoomType.Safe : RoomType.Combat;
            nodes.Add(new FloorNode(layer, (i + 1) / (float)(width + 1), type));
        }

        return nodes;
    }

    // Assim todo ponto tem pelo menos duas opções e nenhum fica sem entrada;
    // só perto do chefe há uma opção
    private static void Connect(List<FloorNode> from, List<FloorNode> to)
    {
        int a = from.Count;
        int b = to.Count;

        for (int i = 0; i < a; i++)
        {
            FloorNode node = from[i];

            if (a == 1 || b <= 2)
            {
                node.Next.AddRange(to);
                continue;
            }

            int start = Mathf.RoundToInt(i / (float)(a - 1) * (b - 2));
            node.Next.Add(to[start]);
            node.Next.Add(to[start + 1]);
        }
    }
}
