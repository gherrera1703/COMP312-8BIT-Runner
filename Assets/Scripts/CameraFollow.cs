
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // The player that the camera will follow
    public Transform target;

    // How smoothly the camera moves
    public float smoothSpeed = 5f;

    // Controls the camera's position relative to the player
    public Vector3 offset = new Vector3(0f, 1f, -10f);

    [SerializeField] private bool limitRightEdge;
    [SerializeField] private float rightEdge;

    private Camera view;
    private Vector3? lockedPosition;

    void Awake()
    {
        if (limitRightEdge) view = GetComponent<Camera>();
    }

    public void LockAt(Vector3 position)
    {
        lockedPosition = position;
        transform.position = Constrain(position);
    }

    private Vector3 Constrain(Vector3 position)
    {
        if (view != null && view.orthographic)
            position.x = Mathf.Min(position.x, rightEdge - view.orthographicSize * view.aspect);
        return position;
    }

    // Runs after the player's movement each frame
    void LateUpdate()
    {
        if (lockedPosition.HasValue)
        {
            transform.position = Constrain(lockedPosition.Value);
            return;
        }

        // Stop if no player has been assigned
        if (target == null)
        {
            return;
        }

        // Calculate where the camera should move
        Vector3 desiredPosition = target.position + offset;

        // Move the camera smoothly toward the player
        transform.position = Constrain(Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        ));
    }
}
