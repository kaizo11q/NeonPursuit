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

    // Nobody drives any more. Against the computer that is the first finish, with two players the second one.
    public bool Over { get; private set; }

    public PlayerProgress[] Players => players;
    public bool VersusComputer => GameChoice.MadeInMenu ? GameChoice.VersusComputer : versusComputer;

    private void Start()
    {
        CountdownLeft = countdownSeconds;
        RaceTime = 0f;
        Winner = null;
        Over = false;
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

        if (Over)
        {
            return;
        }

        RaceTime += Time.deltaTime;
    }

    // PlayerProgress calls this inside the finish trigger, before the next frame.
    public void FinishRace(PlayerProgress player)
    {
        if (!Started || Over)
        {
            return;
        }

        if (Winner == null)
        {
            Winner = player;
        }

        // Track2 has only 10 metres after the line. Slow the car even if it jumps across.
        if (!path.ClosedLoop)
        {
            player.CarBody.attachedRigidbody.linearDamping = 10f;
            if (VersusComputer)
            {
                PlayerProgress other = player == players[0] ? players[1] : players[0];
                other.CarBody.attachedRigidbody.linearDamping = 10f;
            }
        }

        if (VersusComputer)
        {
            Over = true;
            SetDriving(false);
            return;
        }

        // Only this player stops. The other one drives on to the finish line,
        // and the two cars do not touch any more, because one of them now stands on the road.
        inputs[player == players[0] ? 0 : 1].enabled = false;
        Physics.IgnoreCollision(players[0].CarBody, players[1].CarBody);
        Over = players[0].Finished && players[1].Finished;
    }

    // 1 for the car in front, 2 for the other one.
    public int GetPlace(PlayerProgress player)
    {
        if (Winner != null)
        {
            return player == Winner ? 1 : 2;
        }

        PlayerProgress other = player == players[0] ? players[1] : players[0];
        if (player.Lap != other.Lap)
        {
            return player.Lap > other.Lap ? 1 : 2;
        }

        float difference = path.Progress(player) - path.Progress(other);
        if (difference == 0f)
        {
            return player == players[0] ? 1 : 2;
        }
        return difference > 0f ? 1 : 2;
    }

    // Before the start and after the finish nobody drives. PlayerProgress then brakes the cars.
    private void SetDriving(bool driving)
    {
        inputs[0].enabled = driving;
        inputs[1].enabled = driving && !VersusComputer;
        computer.enabled = driving && VersusComputer;
    }
}
