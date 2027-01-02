using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Regras de um andar e as salas de cada tipo
[CreateAssetMenu(fileName = "FloorData", menuName = "Game/Floor Data")]
public class FloorData : ScriptableObject
{
    [Tooltip("Fileiras do andar, contando o começo, a sala segura e o chefe")]
    [SerializeField, Min(4)] private int layerCount = 10;
    [Tooltip("Menor quantidade de pontos numa fileira do meio")]
    [SerializeField, Range(2, 4)] private int minWidth = 2;
    [Tooltip("Maior quantidade de pontos numa fileira do meio")]
    [SerializeField, Range(2, 4)] private int maxWidth = 3;
    [Tooltip("Chance de uma fileira do meio ter uma sala segura")]
    [SerializeField, Range(0, 1)] private float safeRoomChance = 0.15f;
    [Tooltip("Quantas fileiras à frente o player vê no mapa")]
    [SerializeField, Min(1)] private int visibleLayers = 2;

    [SerializeField] private List<RoomData> combatRooms = new();
    [SerializeField] private List<RoomData> safeRooms = new();
    [SerializeField] private List<RoomData> bossRooms = new();

    public int LayerCount => layerCount;
    public int MinWidth => minWidth;
    public int MaxWidth => maxWidth;
    public float SafeRoomChance => safeRoomChance;
    public int VisibleLayers => visibleLayers;

    // Prefere salas ainda não visitadas; se todas já foram, sorteia entre todas
    public RoomData PickRoom(RoomType type, ICollection<RoomData> visitedRooms)
    {
        List<RoomData> rooms = GetRooms(type);

        int unvisitedCount = 0;
        int validCount = 0;
        foreach (RoomData room in rooms)
        {
            if (room == null) continue;

            validCount++;
            if (!IsVisited(room, visitedRooms))
                unvisitedCount++;
        }

        if (validCount == 0)
        {
            Debug.LogWarning($"[FloorData] No {type} rooms in '{name}'.", this);
            return null;
        }

        bool onlyUnvisited = unvisitedCount > 0;
        int pick = Random.Range(0, onlyUnvisited ? unvisitedCount : validCount);

        foreach (RoomData room in rooms)
        {
            if (room == null) continue;
            if (onlyUnvisited && IsVisited(room, visitedRooms)) continue;

            if (pick == 0) return room;
            pick--;
        }

        return null;
    }

    private List<RoomData> GetRooms(RoomType type)
    {
        return type switch
        {
            RoomType.Safe => safeRooms,
            RoomType.Boss => bossRooms,
            _ => combatRooms
        };
    }

    private static bool IsVisited(RoomData room, ICollection<RoomData> visitedRooms)
        => visitedRooms != null && visitedRooms.Contains(room);

    // Sorteia um andar e mostra no Console, para conferir as regras sem jogar
    [ContextMenu("Log Sample Map")]
    private void LogSampleMap()
    {
        FloorMap map = new FloorMap(this);
        StringBuilder builder = new StringBuilder();
        builder.AppendLine($"[FloorData] Sample map of '{name}'");

        for (int layer = 0; layer < map.Layers.Count; layer++)
        {
            IReadOnlyList<FloorNode> nodes = map.Layers[layer];
            IReadOnlyList<FloorNode> nextLayer = layer + 1 < map.Layers.Count ? map.Layers[layer + 1] : null;

            builder.Append($"Layer {layer}: ");
            for (int i = 0; i < nodes.Count; i++)
            {
                if (i > 0) builder.Append(" | ");

                FloorNode node = nodes[i];
                builder.Append($"[{i}] {node.Type}");

                for (int n = 0; n < node.Next.Count; n++)
                {
                    builder.Append(n == 0 ? " -> " : ", ");
                    builder.Append(IndexOf(nextLayer, node.Next[n]));
                }
            }

            builder.AppendLine();
        }

        Debug.Log(builder.ToString(), this);
    }

    private static int IndexOf(IReadOnlyList<FloorNode> nodes, FloorNode node)
    {
        if (nodes == null) return -1;

        for (int i = 0; i < nodes.Count; i++)
        {
            if (nodes[i] == node) return i;
        }

        return -1;
    }
}
