using UnityEngine;

// One checkpoint on the road.
// Sits on every object under Race/Checkpoints, next to its trigger box.
// Unity calls OnTriggerEnter when a car drives into the box.
public class Checkpoint : MonoBehaviour
{
    // The checkpoints stand in driving order in the Hierarchy, so the first one is number 1.
    public int Number => transform.GetSiblingIndex() + 1;

    private void OnTriggerEnter(Collider other)
    {
        // The collider belongs to the car, and the car is a child of its player.
        PlayerProgress player = other.GetComponentInParent<PlayerProgress>();
        if (player != null)
        {
            player.ReachCheckpoint(this);
        }
    }
}
