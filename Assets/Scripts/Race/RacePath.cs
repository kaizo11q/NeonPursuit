using UnityEngine;

// The line through the middle of the race, as points placed along the road.
// Sits on Race/Race Path. Its children are the points, in driving order, starting at the start gate.
// ComputerDriver follows the points. RaceManager uses them to see who is in front.
public class RacePath : MonoBehaviour
{
    [SerializeField] private bool closedLoop;       // on for Track1, off for Track2

    private Vector3[] points;

    public int Count => points.Length;

    private void Awake()
    {
        points = new Vector3[transform.childCount];
        for (int i = 0; i < points.Length; i++)
        {
            points[i] = transform.GetChild(i).position;
        }
    }

    // After the last point, a closed road goes on with the first one.
    public Vector3 GetPoint(int index)
    {
        return points[closedLoop ? index % points.Length : Mathf.Min(index, points.Length - 1)];
    }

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
}
