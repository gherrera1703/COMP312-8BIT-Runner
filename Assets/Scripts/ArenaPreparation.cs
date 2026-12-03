using UnityEngine;

public class ArenaPreparation : MonoBehaviour
{
    public bool leadsToShuMission;
    private bool offered;
    void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerHealth>();
        if (offered || player == null || player.IsGameOver) return;
        var menu = Object.FindAnyObjectByType<GameFlow>();
        if (menu == null) return;
        offered = true;
        if (leadsToShuMission)
        {
            menu.EnterShuMission();
            return;
        }
        menu.ShowArenaPreparation(secret => player.PrepareArena(secret));
    }
}
