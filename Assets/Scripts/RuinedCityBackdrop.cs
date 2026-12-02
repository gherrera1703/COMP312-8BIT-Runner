using UnityEngine;

// Three repeating skyline panels keep the distant city behind the scrolling camera.
[DefaultExecutionOrder(100)]
public class RuinedCityBackdrop : MonoBehaviour
{
    public Camera view;
    public float scrollFactor = 0.2f;
    public float panelWidth = 32f;
    public float verticalOffset = 1f;
    public Transform[] panels;

    void LateUpdate()
    {
        if (view == null || panels == null || panelWidth <= 0f) return;
        Vector3 cameraPosition = view.transform.position;
        float anchor = cameraPosition.x * scrollFactor;
        int nearest = Mathf.FloorToInt((cameraPosition.x - anchor) / panelWidth + 0.5f);
        transform.position = new Vector3(anchor, cameraPosition.y + verticalOffset, 10f);
        for (int i = 0; i < panels.Length; i++)
            if (panels[i] != null)
                panels[i].localPosition = new Vector3((nearest + i - 1) * panelWidth, 0f, 0f);
    }
}
