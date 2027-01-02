using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RunState", menuName = "Game/Run State")]
public class RunState : ScriptableObject
{
    [Tooltip("Sala onde toda run nova começa")]
    [SerializeField] private RoomData firstRoom;
    [Tooltip("Regras e salas do andar")]
    [SerializeField] private FloorData floor;

    public FloorData Floor => floor;

    public RoomData CurrentRoom { get; private set; }
    public string ArrivalDoorId { get; private set; }

    // Posição da sala atual no andar, começando em 1
    public int RoomNumber { get; private set; }

    // Salas com objetivo concluído nesta run
    public int ClearedRoomCount { get; private set; }

    // A recompensa da sala atual já foi pega
    public bool IsRewardClaimed { get; private set; }

    public event Action<RoomData> OnRoomChanged;

    // Mapa do andar atual e onde o player está nele
    public FloorMap Map { get; private set; }
    public FloorNode CurrentNode { get; private set; }
    // Ponto escolhido para a próxima sala, antes de sair pela porta
    public FloorNode NextNode { get; private set; }

    public event Action OnNextNodeChosen;

    // Salas já usadas neste andar, para o sorteio não repetir
    private readonly HashSet<RoomData> visitedRooms = new HashSet<RoomData>();

    // Ofertas de itens da sala atual, para ela não sortear de novo ao reabrir
    private readonly Dictionary<string, ItemOffer> itemOffers = new Dictionary<string, ItemOffer>();

    // O asset pode guardar os valores do Play anterior no Editor: começa sempre limpo
    private void OnEnable()
    {
        CurrentRoom = null;
        ArrivalDoorId = "";
        RoomNumber = 0;
        ClearedRoomCount = 0;
        ClearRoomMemory();
        ClearFloor();
    }

    public void StartNewRun()
    {
        RoomNumber = 0;
        ClearedRoomCount = 0;
        ClearFloor();
        GoTo(firstRoom);
    }

    public void ClaimReward() => IsRewardClaimed = true;

    public void GoTo(RoomData room, string doorId = "")
    {
        // Criar aqui faz o mapa existir também no Play direto numa sala
        if (Map == null && floor != null)
        {
            Map = new FloorMap(floor);
            CurrentNode = Map.Start;
        }

        NextNode = null;
        visitedRooms.Add(room);

        ArrivalDoorId = doorId;
        CurrentRoom = room;

        ClearRoomMemory();
        RoomNumber++;
        LogProgress();

        OnRoomChanged?.Invoke(room);
    }

    // Só aceita um ponto ligado ao atual
    public void ChooseNext(FloorNode node)
    {
        if (CurrentNode == null || node == null || !CurrentNode.Next.Contains(node)) return;

        NextNode = node;
        OnNextNodeChosen?.Invoke();
    }

    // Vai para o ponto escolhido, com uma sala sorteada do tipo dele
    public void GoToNext()
    {
        if (NextNode == null) return;

        RoomData room = floor.PickRoom(NextNode.Type, visitedRooms);
        if (room == null) return;

        CurrentNode = NextNode;
        GoTo(room);
    }

    public void CountClearedRoom()
    {
        ClearedRoomCount++;
        LogProgress();
    }

    public bool TryGetItemOffer(string pointId, out ItemOffer offer)
    {
        return itemOffers.TryGetValue(pointId, out offer);
    }

    public void SaveItemOffer(string pointId, ItemOffer offer)
    {
        itemOffers[pointId] = offer;
    }

    // Não se volta para uma sala, então só a atual precisa ser lembrada
    private void ClearRoomMemory()
    {
        IsRewardClaimed = false;
        itemOffers.Clear();
    }

    private void ClearFloor()
    {
        Map = null;
        CurrentNode = null;
        NextNode = null;
        visitedRooms.Clear();
    }

    // Provisório, até o mapa mostrar o progresso
    private void LogProgress()
    {
        Debug.Log($"[RunState] Room {RoomNumber}, cleared {ClearedRoomCount}");
    }
}