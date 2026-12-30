using UnityEngine;

// Remembers how far one player is on the track, and counts the laps.
// Sits on Player1 and Player2. Checkpoint calls ReachCheckpoint, and FinishGate calls ReachFinish.
public class PlayerProgress : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private CarRespawn respawn;
    [SerializeField] private float sideOffset = -4f;    // metres from the middle of the road, minus is left
    [SerializeField] private AudioSource sound;
    [SerializeField] private AudioClip checkpointSound;

    private int checkpointCount;
    private int lastCheckpoint;

    // PlayerHud shows the lap. RaceManager uses all four to find the place and the winner.
    public int Lap { get; private set; }
    public int CheckpointsPassed => lastCheckpoint;
    public bool AllCheckpointsPassed => lastCheckpoint == checkpointCount;
    public Vector3 CarPosition => cars.Current.transform.position;

    private void Start()
    {
        checkpointCount = FindObjectsByType<Checkpoint>(FindObjectsInactive.Exclude).Length;
        lastCheckpoint = 0;
        Lap = 1;
    }

    public void ReachCheckpoint(Checkpoint checkpoint)
    {
        // Only the next checkpoint counts, so nobody can skip a part of the road or drive it backwards.
        if (checkpoint.Number != lastCheckpoint + 1)
        {
            return;
        }

        lastCheckpoint = checkpoint.Number;
        sound.PlayOneShot(checkpointSound, 0.4f);

        // Each player comes back on his own side of the road, so two cars never land on each other.
        Transform place = checkpoint.transform;
        Vector3 position = place.position + place.right * sideOffset + Vector3.up * 0.5f;
        respawn.SaveCheckpoint(position, place.rotation);
    }

    public void ReachFinish(bool sendToStart)
    {
        // The lap counts only after every checkpoint.
        if (lastCheckpoint < checkpointCount)
        {
            return;
        }

        Lap++;
        lastCheckpoint = 0;

        if (sendToStart)
        {
            respawn.GoToStart();
        }
        else
        {
            respawn.SaveStart();
        }
    }
}
