using UnityEngine;

// The line through the middle of the race, as points placed along the road.
// Sits on Race/Race Path. Its children are the points, in driving order, starting at the start gate.
// ComputerDriver follows the points. RaceManager uses them to see who is in front.
public class RacePath : MonoBehaviour
{
    [SerializeField] private bool closedLoop;       // on for Track1, off for Track2

    private Vector3[] points;
    private int[] boundaries;   // start, checkpoints in order, then finish

    public bool ClosedLoop => closedLoop;
    public int Count => points.Length;

    private void Awake()
    {
        points = new Vector3[transform.childCount];
        for (int i = 0; i < points.Length; i++)
        {
            points[i] = transform.GetChild(i).position;
        }

        // On a bridge two distant sections can occupy the same place on the map.
        Checkpoint[] gates = FindObjectsByType<Checkpoint>(FindObjectsInactive.Exclude);
        boundaries = new int[gates.Length + 2];
        foreach (Checkpoint gate in gates)
        {
            boundaries[gate.Number] = ClosestPoint(gate.transform.position);
        }
        boundaries[boundaries.Length - 1] = closedLoop ? points.Length : points.Length - 1;
    }

    // After the last point, a closed road goes on with the first one.
    public Vector3 GetPoint(int index)
    {
        return points[closedLoop ? index % points.Length : Mathf.Min(index, points.Length - 1)];
    }

    // Used only to locate stationary gates. Moving cars use Progress to stay on the right road.
    public int ClosestPoint(Vector3 position)
    {
        int closest = 0;
        for (int i = 1; i < points.Length; i++)
        {
            if ((points[i] - position).sqrMagnitude < (points[closest] - position).sqrMagnitude)
            {
                closest = i;
            }
        }
        return closest;
    }

    // A result of 12.4 means 40% of the way from point 12 to point 13.
    public float Progress(PlayerProgress player)
    {
        // Overlap by one segment because a gate can sit between two points.
        int section = player.CheckpointsPassed;
        int first = Mathf.Max(0, boundaries[section] - 1);
        int last = Mathf.Min(boundaries[section + 1] + 1, boundaries[boundaries.Length - 1]);
        Vector3 position = player.CarPosition;
        float bestDistance = float.MaxValue;
        float progress = first;

        for (int i = first; i < last; i++)
        {
            Vector3 segment = GetPoint(i + 1) - points[i];
            if (segment.sqrMagnitude == 0f)
            {
                continue;
            }

            // Project the car onto this segment. The grid is just before point zero.
            Vector3 offset = position - points[i];
            float fraction = Vector3.Dot(offset, segment) / segment.sqrMagnitude;
            fraction = Mathf.Clamp(fraction, i == 0 ? -1f : 0f, 1f);
            float distance = (offset - segment * fraction).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                progress = i + fraction;
            }
        }
        return progress;
    }
}
