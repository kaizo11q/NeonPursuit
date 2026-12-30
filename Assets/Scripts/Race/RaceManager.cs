using UnityEngine;

// Runs the race: the countdown, the race time, who is in front, and who wins.
// Sits on the Race object of each track scene. Unity calls Update every frame.
// PlayerHud, RaceMessages and ResultScreen read its values.
public class RaceManager : MonoBehaviour
{
    [SerializeField] private int lapsToWin = 3;
    [SerializeField] private float countdownSeconds = 3f;
    [SerializeField] private bool versusComputer;   // used only when the track is started without the menu
    [SerializeField] private RacePath path;

    [Header("Player 1 and Player 2")]
    [SerializeField] private PlayerProgress[] players;
    [SerializeField] private PlayerCarInput[] inputs;
    [SerializeField] private ComputerDriver computer;

    public int LapsToWin => lapsToWin;
    public float CountdownLeft { get; private set; }
    public float RaceTime { get; private set; }
    public bool Started => CountdownLeft <= 0f;
    public PlayerProgress Winner { get; private set; }
    public PlayerProgress[] Players => players;
    public bool VersusComputer => GameChoice.MadeInMenu ? GameChoice.VersusComputer : versusComputer;

    private void Start()
    {
        CountdownLeft = countdownSeconds;
        RaceTime = 0f;
        Winner = null;
        SetDriving(false);
    }

    private void Update()
    {
        if (!Started)
        {
            CountdownLeft -= Time.deltaTime;
            if (Started)
            {
                SetDriving(true);
            }
            return;
        }

        if (Winner != null)
        {
            return;
        }

        RaceTime += Time.deltaTime;

        // Lap 4 begins when three laps are finished.
        foreach (PlayerProgress player in players)
        {
            if (player.Lap > lapsToWin)
            {
                Winner = player;
                SetDriving(false);
                return;
            }
        }
    }

    // 1 for the car in front, 2 for the other one.
    public int GetPlace(PlayerProgress player)
    {
        PlayerProgress other = player == players[0] ? players[1] : players[0];
        float difference = Distance(player) - Distance(other);
        if (difference == 0f)
        {
            return player == players[0] ? 1 : 2;
        }
        return difference > 0f ? 1 : 2;
    }

    // How far a player is in the whole race, counted in points of the path.
    private int Distance(PlayerProgress player)
    {
        int point = path.ClosestPoint(player.CarPosition);

        // Next to the finish line the closest point can belong to the lap before or after.
        if (player.CheckpointsPassed == 0 && point > path.Count / 2)
        {
            point = 0;
        }
        if (player.AllCheckpointsPassed && point < path.Count / 2)
        {
            point = path.Count;
        }
        return player.Lap * path.Count + point;
    }

    // Before the start and after the finish nobody drives. The cars then roll to a stop.
    private void SetDriving(bool driving)
    {
        inputs[0].enabled = driving;
        inputs[1].enabled = driving && !VersusComputer;
        computer.enabled = driving && VersusComputer;
    }
}
