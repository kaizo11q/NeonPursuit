using UnityEngine;

// The finish line. It ends the lap.
// Sits on Race/Finish, next to its trigger box.
// Unity calls OnTriggerEnter when a car drives into the box.
public class FinishGate : MonoBehaviour
{
    // Off on Track1, where the road comes back to the start by itself.
    // On on Track2, where the road ends here, so the gate works like a portal.
    [SerializeField] private bool sendsCarToStart = true;

    private void OnTriggerEnter(Collider other)
    {
        PlayerProgress player = other.GetComponentInParent<PlayerProgress>();
        if (player != null)
        {
            player.ReachFinish(sendsCarToStart);
        }
    }
}
