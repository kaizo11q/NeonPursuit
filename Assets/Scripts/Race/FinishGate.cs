using UnityEngine;

// The finish line. It ends the lap, and the last lap ends the race of this player.
// Track1 is a closed road with three laps. Track2 is one drive from the start to the finish, so it has one lap.
// Sits on Race/Finish, next to its trigger box.
// Unity calls OnTriggerEnter when a car drives into the box.
public class FinishGate : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerProgress player = other.GetComponentInParent<PlayerProgress>();
        if (player != null)
        {
            player.ReachFinish();
        }
    }
}
