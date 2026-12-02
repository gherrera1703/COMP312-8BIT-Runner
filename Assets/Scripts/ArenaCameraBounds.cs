using UnityEngine;

[DefaultExecutionOrder(90)]
public class ArenaCameraBounds : MonoBehaviour
{
    public Transform player;
    public float entranceX;
    public float endX;
    public float floorY;
    private Camera view;
    void Awake() { view = GetComponent<Camera>(); }
    void LateUpdate()
    {
        if (view == null || player == null || player.position.x < entranceX + 0.5f) return;
        float halfWidth = view.orthographicSize * view.aspect;
        var position = transform.position;
        position.x = endX - entranceX <= halfWidth * 2f ? (entranceX + endX) * 0.5f :
            Mathf.Clamp(position.x, entranceX + halfWidth, endX - halfWidth);
        position.y = Mathf.Lerp(position.y, floorY + 3f, Time.deltaTime * 5f);
        transform.position = position;
    }
}
