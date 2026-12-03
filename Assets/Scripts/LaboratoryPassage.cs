using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class LaboratoryPassage : MonoBehaviour
{
    [SerializeField] private Collider2D playerCollider;

    void Awake()
    {
        // The divider stops guards and their swept projectiles. The player can walk through.
        Physics2D.IgnoreCollision(GetComponent<BoxCollider2D>(), playerCollider);
    }
}
