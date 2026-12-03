
using UnityEngine;

public class LevelComplete : MonoBehaviour
{
    // Tracks whether the level has been completed
    private bool levelFinished = false;

    // Runs when something touches the finish flag
    void OnTriggerEnter2D(Collider2D other) => TryFinish(other);

    internal void TryFinish(Collider2D other)
    {
        if (levelFinished || other.gameObject.name != "Player") return;
        GameObject player = other.gameObject;
        if (player.GetComponent<PlayerHealth>()?.IsGameOver == true) return;

        var flow = FindAnyObjectByType<GameFlow>();
        if (flow != null && flow.UsesScientistConclusion)
        {
            levelFinished = flow.TryStartLaboratoryConversation(transform);
            return;
        }

        levelFinished = true;
        FinishLevel(player, flow);
    }

    private void FinishLevel(GameObject player, GameFlow flow)
    {
        if (player == null || player.GetComponent<PlayerHealth>()?.IsGameOver == true) return;
        Debug.Log("LEVEL COMPLETE!");

        var movement = player.GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;
        var attack = player.GetComponent<PlayerAttack>();
        if (attack != null) attack.enabled = false;
        var body = player.GetComponent<Rigidbody2D>();
        if (body != null) body.linearVelocity = new Vector2(0f, body.linearVelocity.y);

        StopEnemies();
        if (flow != null) flow.CompleteLevel();
    }

    // Stops enemy movement and attacks
    void StopEnemies()
    {
        // Remove shots already in flight when the player wins.
        foreach (var projectile in FindObjectsByType<EnemyProjectile>())
            Destroy(projectile.gameObject);
        foreach (var projectile in FindObjectsByType<PlayerProjectile>())
            Destroy(projectile.gameObject);

        // Find all active enemies with patrol scripts
        EnemyPatrol[] enemies =
            FindObjectsByType<EnemyPatrol>(
                FindObjectsSortMode.None
            );

        // Go through each enemy in the level
        foreach (EnemyPatrol enemy in enemies)
        {
            // Disable enemy patrolling and chasing
            enemy.enabled = false;

            // Disable enemy attacks
            EnemyAttack attack =
                enemy.GetComponent<EnemyAttack>();

            if (attack != null)
            {
                attack.enabled = false;
            }

            // Stop horizontal enemy movement
            Rigidbody2D enemyRb =
                enemy.GetComponent<Rigidbody2D>();

            if (enemyRb != null)
            {
                enemyRb.linearVelocity = new Vector2(
                    0f,
                    enemyRb.linearVelocity.y
                );
            }
        }
    }

    // Displays the victory message on screen
    void OnGUI()
    {
        // Only display the message after winning
        if (levelFinished && FindAnyObjectByType<GameFlow>() == null)
        {
            // Create the victory message style
            GUIStyle style = new GUIStyle(GUI.skin.label);

            style.fontSize = 40;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = Color.yellow;

            // Display LEVEL COMPLETE at the top
            GUI.Label(
                new Rect(0, 60, Screen.width, 100),
                "LEVEL COMPLETE!",
                style
            );
        }
    }
}
