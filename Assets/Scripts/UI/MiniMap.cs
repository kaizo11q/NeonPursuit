using UnityEngine;

// Shows the cars on the map: the gold arrow is this player, the pink one is the rival, the blue ones are the police.
// Sits on the route image. Its child arrows point up in the artwork.
// Unity calls LateUpdate after the cars have moved.
public class MiniMap : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private RectTransform arrow;
    [SerializeField] private RectTransform rivalArrow;

    [Header("Only in the chase")]
    [SerializeField] private Transform[] police;            // the police cars
    [SerializeField] private RectTransform[] policeArrows;  // one for each of them

    [Header("World X and Z at the corners of the map, in metres")]
    [SerializeField] private Vector2 bottomLeft;
    [SerializeField] private Vector2 topRight;

    private PlayerCars rival;
    private RectTransform map;

    private void Start()
    {
        map = GetComponent<RectTransform>();
        RaceManager race = GetComponentInParent<RaceManager>();
        rivalArrow.gameObject.SetActive(race != null);

        // The chase city has no race and no rival.
        if (race == null)
        {
            return;
        }

        foreach (PlayerProgress player in race.Players)
        {
            PlayerCars team = player.GetComponent<PlayerCars>();
            if (team != cars)
            {
                rival = team;
            }
        }
    }

    private void LateUpdate()
    {
        for (int i = 0; i < police.Length; i++)
        {
            // PolicePursuit switches off the police cars that do not take part.
            policeArrows[i].gameObject.SetActive(police[i].gameObject.activeSelf);
            PlaceArrow(policeArrows[i], police[i]);
        }

        PlaceArrow(arrow, cars.Current.transform);
        if (rival == null)
        {
            return;
        }

        PlaceArrow(rivalArrow, rival.Current.transform);

        // When the cars are close, move only the rival icon enough to see both tips.
        Vector2 gap = Vector2.Scale(rivalArrow.anchorMin - arrow.anchorMin, map.rect.size);
        if (gap.sqrMagnitude < 18f * 18f)
        {
            Vector2 direction = gap.sqrMagnitude < 0.01f ? Vector2.right : gap.normalized;
            rivalArrow.anchoredPosition = direction * 18f - gap;
        }
    }

    private void PlaceArrow(RectTransform marker, Transform car)
    {
        // Anchors go from (0, 0) at the bottom left to (1, 1) at the top right.
        Vector3 position = car.position;
        float x = Mathf.InverseLerp(bottomLeft.x, topRight.x, position.x);
        float y = Mathf.InverseLerp(bottomLeft.y, topRight.y, position.z);
        marker.anchorMin = new Vector2(x, y);
        marker.anchorMax = marker.anchorMin;
        marker.anchoredPosition = Vector2.zero;

        // Positive yaw turns right in the world. On the canvas a right turn is negative.
        marker.localRotation = Quaternion.Euler(0f, 0f, -car.eulerAngles.y);
    }
}
