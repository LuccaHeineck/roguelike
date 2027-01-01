using Cinemachine;
using UnityEngine;

// Prende a câmera virtual no limite da sala atual. Sem limite na sala, a câmera fica livre.
[RequireComponent(typeof(CinemachineVirtualCamera), typeof(CinemachineConfiner2D))]
public class CameraConfiner : MonoBehaviour
{
    [SerializeField] private RoomState roomState;

    private CinemachineConfiner2D confiner;

    private void Awake()
    {
        confiner = GetComponent<CinemachineConfiner2D>();
    }

    // A Cinemachine roda as extensões na ordem em que entraram. Pôr o limite de novo, depois de
    // todos os Awake, deixa ele por último: assim conta também o desvio da mira (CameraAimOffset)
    private void Start() => GetComponent<CinemachineVirtualCamera>().AddExtension(confiner);

    private void OnEnable()
    {
        roomState.OnCameraBoundsChanged += Confine;
        Confine(roomState.CameraBounds);
    }

    private void OnDisable()
    {
        roomState.OnCameraBoundsChanged -= Confine;
        Confine(null);
    }

    private void Confine(Collider2D bounds)
    {
        confiner.m_BoundingShape2D = bounds;
        confiner.InvalidateCache();
    }
}
