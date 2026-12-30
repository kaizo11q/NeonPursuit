using UnityEngine;

// Sits on the route image. Its child arrow points up in the artwork.
// Unity calls LateUpdate after the car has moved.
public class MiniMap : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private RectTransform arrow;

    [Header("World X and Z at the corners of the map, in metres")]
    [SerializeField] private Vector2 bottomLeft;
    [SerializeField] private Vector2 topRight;

    private void LateUpdate()
    {
        // Anchors go from (0, 0) at the bottom left to (1, 1) at the top right.
        Transform car = cars.Current.transform;
        Vector3 position = car.position;
        float x = Mathf.InverseLerp(bottomLeft.x, topRight.x, position.x);
        float y = Mathf.InverseLerp(bottomLeft.y, topRight.y, position.z);
        Vector2 point = new Vector2(x, y);
        arrow.anchorMin = point;
        arrow.anchorMax = point;
        arrow.anchoredPosition = Vector2.zero;

        // Positive yaw turns right in the world. On the canvas a right turn is negative.
        arrow.localRotation = Quaternion.Euler(0f, 0f, -car.eulerAngles.y);
    }
}
