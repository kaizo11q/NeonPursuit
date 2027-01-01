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

    private RaceManager race;
    private int checkpointCount;
    private int lastCheckpoint;

    // The HUD shows the lap. RacePath uses the last checkpoint to find the right road.
    public int Lap { get; private set; }
    public int CheckpointsPassed => lastCheckpoint;
    public bool AllCheckpointsPassed => lastCheckpoint == checkpointCount;
    public Vector3 CarPosition => cars.Current.transform.position;

    private void Start()
    {
        race = GetComponentInParent<RaceManager>();

        // The checkpoint and respawn sounds must travel with the selected car.
        sound.transform.SetParent(cars.Current.transform, false);
        sound.transform.localPosition = Vector3.zero;
        checkpointCount = FindObjectsByType<Checkpoint>(FindObjectsInactive.Exclude).Length;
        lastCheckpoint = 0;
        Lap = 1;
    }

    public void ReachCheckpoint(Checkpoint checkpoint)
    {
        // Only the next checkpoint counts, so nobody can skip a part of the road or drive it backwards.
        if (race.Winner != null || checkpoint.Number != lastCheckpoint + 1)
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
        if (!race.Started || race.Winner != null || !AllCheckpointsPassed)
        {
            return;
        }

        // Keep the final lap on the results screen, even in a very close finish.
        if (Lap == race.LapsToWin)
        {
            race.FinishRace(this);
        }
        else
        {
            Lap++;
            lastCheckpoint = 0;
        }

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
