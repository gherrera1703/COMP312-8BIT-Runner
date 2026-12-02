using UnityEngine;

public class ArenaPreparation : MonoBehaviour
{
    private bool offered;
    void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerHealth>();
        if (offered || player == null || player.IsGameOver) return;
        var menu = Object.FindAnyObjectByType<GameFlow>();
        if (menu == null) return;
        offered = true;
        menu.ShowArenaPreparation(secret => player.PrepareArena(secret));
    }
}
