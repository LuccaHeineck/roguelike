using UnityEngine;

/*
 * Base para as telas que seguem o player atual.
 * Ela cuida de achar o player e de trocar quando ele muda.
 * Cada tela só diz o que fazer quando ele chega (Bind) e quando sai (Unbind).
 */
public abstract class PlayerBoundUI : MonoBehaviour
{
    [SerializeField] private PlayerReference playerReference;

    private PlayerControl currentPlayer;

    // Se uma tela precisar do próprio OnEnable ou OnDisable, deve usar override e chamar o da base
    protected virtual void OnEnable()
    {
        playerReference.OnPlayerChanged += HandlePlayerChanged;
        HandlePlayerChanged(playerReference.Player);
    }

    protected virtual void OnDisable()
    {
        playerReference.OnPlayerChanged -= HandlePlayerChanged;
        HandlePlayerChanged(null);
    }

    private void HandlePlayerChanged(PlayerControl player)
    {
        // solta o player antigo
        if (currentPlayer != null)
            Unbind(currentPlayer);

        currentPlayer = player;

        // segue o player novo
        if (currentPlayer != null)
            Bind(currentPlayer);
    }

    protected abstract void Bind(PlayerControl player);

    protected abstract void Unbind(PlayerControl player);
}
