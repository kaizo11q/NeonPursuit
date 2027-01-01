using UnityEngine;

// The rules of the chase. The police know where the player is only while one of them sees the car.
// Out of sight for some seconds: the player has escaped. Standing still next to a police car: busted.
// Sits on Chase/Police. Its PoliceDriver cars read the state. Unity calls FixedUpdate before every physics step.
public class PolicePursuit : MonoBehaviour
{
    // Patrol: the police drive around. Pursuit: they see the player. Search: they lost the player a moment ago.
    public enum State { Patrol, Pursuit, Search, Busted }

    [SerializeField] private PlayerCars player;

    // Change only this number for more or fewer police cars. Set it before you press Play.
    [SerializeField, Range(1, 10)] private int howManyCars = 6;
    [SerializeField] private PoliceDriver[] police;         // all ten cars that stand in the scene

    [Header("What the police see")]
    [SerializeField] private float sightDistance = 100f;
    [SerializeField] private LayerMask walls;               // houses hide the player: Obstacle
    [SerializeField] private float borderX = -368.75f;      // nobody can see through the time gates

    [Header("The end of a pursuit")]
    [SerializeField] private float escapeSeconds = 10f;     // this long out of sight
    [SerializeField] private float bustSeconds = 3f;        // this long stopped by the police
    [SerializeField] private float bustDistance = 9f;

    private float hiddenTime;
    private float stoppedTime;

    public State Now { get; private set; }
    public Transform PlayerCar => player.Current.transform;
    public Vector3 PlayerVelocity => player.Current.Velocity;

    // Where a police car saw the player last, and how the player was moving there.
    public Vector3 LastPlace { get; private set; }
    public Vector3 LastVelocity { get; private set; }

    // BustedScreen shows these two: seconds with the police behind the player, and how often the player got away.
    public float WantedTime { get; private set; }
    public int Escapes { get; private set; }

    // From 0 to 1. PursuitHud shows them as bars.
    public float EscapeShare => Now == State.Search ? hiddenTime / escapeSeconds : 0f;
    public float BustShare => stoppedTime / bustSeconds;

    private void Awake()
    {
        Now = State.Patrol;

        // The cars are placed in the scene by hand. The first ones of the list take part, the others are switched off.
        for (int i = 0; i < police.Length; i++)
        {
            police[i].gameObject.SetActive(i < howManyCars);
        }
    }

    private void FixedUpdate()
    {
        if (Now == State.Busted)
        {
            return;     // BustedScreen offers a new chase
        }
        if (Now != State.Patrol)
        {
            WantedTime += Time.fixedDeltaTime;
        }

        if (SomebodySeesPlayer())
        {
            Now = State.Pursuit;
            hiddenTime = 0f;
            LastPlace = PlayerCar.position;
            LastVelocity = PlayerVelocity;
        }
        else if (Now != State.Patrol)
        {
            Now = State.Search;
            hiddenTime += Time.fixedDeltaTime;
            if (hiddenTime > escapeSeconds)
            {
                Now = State.Patrol;
                Escapes++;
            }
        }

        CheckBusted();
    }

    private bool SomebodySeesPlayer()
    {
        foreach (PoliceDriver car in police)
        {
            if (Sees(car, sightDistance))
            {
                return true;
            }
        }
        return false;
    }

    // Near enough, in the same time, and no house between the two cars.
    private bool Sees(PoliceDriver car, float distance)
    {
        if (!car.gameObject.activeSelf)
        {
            return false;   // this car does not take part
        }

        Vector3 eyes = car.transform.position + Vector3.up * 1.4f;
        Vector3 playerRoof = PlayerCar.position + Vector3.up;
        bool sameTime = (eyes.x < borderX) == (playerRoof.x < borderX);
        return sameTime && Vector3.Distance(eyes, playerRoof) < distance && !Physics.Linecast(eyes, playerRoof, walls);
    }

    private void CheckBusted()
    {
        bool stopped = Now == State.Pursuit && PlayerVelocity.magnitude < 3f && PoliceNextToPlayer();
        // A player who gets away in time is not free at once: the bar goes down as slowly as it went up.
        stoppedTime = Mathf.Clamp(stoppedTime + (stopped ? 1f : -1f) * Time.fixedDeltaTime, 0f, bustSeconds);
        if (stoppedTime < bustSeconds)
        {
            return;
        }

        Now = State.Busted;
        player.GetComponent<PlayerCarInput>().enabled = false;
    }

    private bool PoliceNextToPlayer()
    {
        foreach (PoliceDriver car in police)
        {
            if (Sees(car, bustDistance))
            {
                return true;
            }
        }
        return false;
    }
}
