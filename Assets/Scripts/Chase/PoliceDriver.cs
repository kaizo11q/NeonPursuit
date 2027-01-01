using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

// Drives one police car. It asks the NavMesh for the way through the streets and follows it.
// It uses the same SetInput and SetHandbrake as a player, so it has no extra speed, and it never appears out of nowhere.
// Sits on the root object of the police car, next to CarController. Unity calls FixedUpdate before every physics step.
public class PoliceDriver : MonoBehaviour
{
    [SerializeField] private PolicePursuit pursuit;         // says if the police see the player
    [SerializeField] private NavMeshSurface streets;        // on the Collision object: where a car can drive
    [SerializeField] private Transform posts;               // its children are the places for patrols and searches

    [Header("Driving")]
    [SerializeField] private Vector3 place;                 // where it wants to be, seen from the player's car
    [SerializeField] private float patrolSpeed = 14f;       // m/s while nobody is wanted
    [SerializeField] private float pursuitSpeed = 40f;      // m/s. All the cars of the player are a little faster
    [SerializeField] private float searchSpeed = 22f;       // m/s while it looks for a player who is out of sight
    [SerializeField] private float pushSpeed = 6f;          // m/s. It reaches the player this much faster than the player drives
    [SerializeField] private float lookAheadTime = 0.45f;   // seconds
    [SerializeField] private float fullSteerAngle = 14f;    // degrees to the target for full steering
    [SerializeField] private float cornerSpeed = 10f;       // m/s in a right-angled corner
    [SerializeField] private float cornerBraking = 20f;     // m/s² that it counts on before a corner

    [Header("The gap in both bridges")]
    [SerializeField] private float gapX = -368.75f;
    [SerializeField] private float runUp = 55f;             // a car needs this much road before the gap

    private CarController car;
    private NavMeshPath path;
    private Vector3[] way = new Vector3[0];                 // the corners of the path, from the car to the goal
    private NavMeshQueryFilter filter;
    private PolicePursuit.State lastState;
    private Vector3 goal;
    private float nextSearch;
    private float stuckTime;
    private float reverseLeft;
    private float helplessTime;
    private float nextSave;
    private Vector3 safePosition;
    private Quaternion safeRotation;

    private void Awake()
    {
        car = GetComponent<CarController>();
        path = new NavMeshPath();
        filter.agentTypeID = streets.agentTypeID;
        filter.areaMask = NavMesh.AllAreas;
    }

    private void Start()
    {
        goal = pursuit.PlayerCar.position;      // the chase begins with a call: somebody saw the player here
        safePosition = transform.position;
        safeRotation = transform.rotation;
    }

    private void OnDisable()
    {
        car.SetInput(0f, 0f);
        car.SetHandbrake(false);
    }

    private void FixedUpdate()
    {
        ChooseGoal();
        if (Time.time >= nextSearch)
        {
            nextSearch = Time.time + 0.1f;
            FindWay();
        }

        if (reverseLeft > 0f)
        {
            reverseLeft -= Time.fixedDeltaTime;
        }
        else
        {
            Drive();
        }

        ComeBackAfterAccident();
    }

    private void ChooseGoal()
    {
        PolicePursuit.State state = pursuit.Now;
        if (state == PolicePursuit.State.Pursuit || state == PolicePursuit.State.Busted)
        {
            // Not to where the player is now, but to where the player will be in a moment.
            float distance = Vector3.Distance(transform.position, pursuit.PlayerCar.position);
            goal = pursuit.PlayerCar.position + pursuit.PlayerVelocity * Mathf.Min(distance / 60f, 0.8f);
            if (distance < 40f)
            {
                goal += pursuit.PlayerCar.rotation * place;
            }
        }
        else if (state != lastState)
        {
            // Just lost the player: go to the last known place and a little further. Gave up: go back on patrol.
            goal = state == PolicePursuit.State.Search
                ? pursuit.LastPlace + pursuit.LastVelocity * 1.5f
                : RandomPost(pursuit.PlayerCar.position, 300f);
        }
        else if (Vector3.Distance(transform.position, goal) < 20f)
        {
            // Nobody here. Look in another street. A patrol stays in the part of the city where the player drives,
            // but it does not know the street.
            goal = state == PolicePursuit.State.Search
                ? RandomPost(pursuit.LastPlace, 180f)
                : RandomPost(pursuit.PlayerCar.position, 300f);
        }
        lastState = state;
    }

    // One of the posts around this place, in the same city as the place. Each car chooses for itself, so they spread out.
    private Vector3 RandomPost(Vector3 around, float distance)
    {
        for (int i = 0; i < 30; i++)
        {
            Vector3 post = posts.GetChild(Random.Range(0, posts.childCount)).position;
            bool sameCity = (post.x < gapX) == (around.x < gapX);
            if (sameCity && Vector3.Distance(post, around) < distance && Vector3.Distance(post, transform.position) > 40f)
            {
                return post;
            }
        }
        return transform.position;
    }

    private void FindWay()
    {
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit start, 15f, filter)
            && NavMesh.SamplePosition(goal, out NavMeshHit end, 30f, filter))
        {
            NavMesh.CalculatePath(start.position, end.position, filter, path);
            way = path.corners;
        }
    }

    private void Drive()
    {
        float speed = car.ForwardSpeed;
        float distance = Vector3.Distance(transform.position, pursuit.PlayerCar.position);
        bool playerIsSeen = pursuit.Now == PolicePursuit.State.Pursuit || pursuit.Now == PolicePursuit.State.Busted;
        bool playerStands = playerIsSeen && pursuit.PlayerVelocity.magnitude < 3f;
        if (way.Length < 2 || (distance < 8f && playerStands))
        {
            // The player has stopped: brake, stand next to the car and wait.
            car.SetInput(speed > 2f ? -1f : 0f, 0f);
            car.SetHandbrake(speed <= 2f);
            stuckTime = 0f;
            return;
        }

        // Aim at a point of the way in front of the car. Behind the corner of a house, take a closer point.
        float lookAhead = Mathf.Clamp(speed * lookAheadTime, 8f, 24f);
        Vector3 aim = PointOnWay(lookAhead);
        while (lookAhead > 4f && NavMesh.Raycast(way[0], aim, out _, filter))
        {
            lookAhead *= 0.7f;
            aim = PointOnWay(lookAhead);
        }

        Vector3 local = transform.InverseTransformPoint(aim);
        float angle = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
        float wantedSpeed = Mathf.Min(SpeedForCorners(), TopSpeed());
        if (pursuit.Now == PolicePursuit.State.Pursuit)
        {
            // It pushes the player, but it does not crash into the car at full speed.
            float brakeSpeed = Mathf.Sqrt(2f * cornerBraking * Mathf.Max(0f, distance - 8f));
            wantedSpeed = Mathf.Min(wantedSpeed, pursuit.PlayerVelocity.magnitude + pushSpeed + brakeSpeed);
        }

        float throttle = speed < wantedSpeed ? 1f : (speed > wantedSpeed + 3f ? -1f : 0f);
        car.SetInput(throttle, Mathf.Clamp(angle / fullSteerAngle, -1f, 1f));
        car.SetHandbrake(Mathf.Abs(angle) > 40f && speed > 12f);

        // Against a wall: drive back for a moment, with the wheels turned the other way.
        stuckTime = Mathf.Abs(speed) < 1.5f ? stuckTime + Time.fixedDeltaTime : 0f;
        if (stuckTime > 0.8f)
        {
            stuckTime = 0f;
            reverseLeft = 1.3f;
            car.SetHandbrake(false);
            car.SetInput(-1f, angle > 0f ? -1f : 1f);
        }
    }

    private float TopSpeed()
    {
        // On a bridge even a patrol drives fast, because the car has to jump over the gap.
        bool onBridge = Mathf.Abs(transform.position.x - gapX) < 80f;
        if (onBridge || pursuit.Now == PolicePursuit.State.Pursuit)
        {
            return pursuitSpeed;
        }
        return pursuit.Now == PolicePursuit.State.Search ? searchSpeed : patrolSpeed;
    }

    // The place on the way, this many metres in front of the car.
    private Vector3 PointOnWay(float metres)
    {
        for (int i = 1; i < way.Length; i++)
        {
            float length = Vector3.Distance(way[i - 1], way[i]);
            if (metres <= length)
            {
                return Vector3.Lerp(way[i - 1], way[i], metres / length);
            }
            metres -= length;
        }
        return way[way.Length - 1];
    }

    // Looks along the way. The sharper the bend, the slower the car must be there; far away there is still time to brake.
    private float SpeedForCorners()
    {
        float slowest = 100f;
        for (float metres = 0f; metres <= 75f; metres += 15f)
        {
            Vector3 direction = PointOnWay(metres + 15f) - PointOnWay(metres);
            if (direction.sqrMagnitude < 1f)
            {
                break;      // the end of the way
            }

            float bend = Mathf.Clamp(Vector3.Angle(transform.forward, direction), 0f, 90f);
            float speedThere = Mathf.Lerp(60f, cornerSpeed, bend / 70f);
            slowest = Mathf.Min(slowest, Mathf.Sqrt(speedThere * speedThere + 2f * cornerBraking * metres));
        }
        return slowest;
    }

    // The same help as for the player: after a fall or on its roof, the car comes back to the last good place it passed.
    private void ComeBackAfterAccident()
    {
        bool upright = transform.up.y > 0.9f;
        bool nearGap = Mathf.Abs(transform.position.x - gapX) < runUp;
        if (upright && !nearGap && car.Grounded && car.ForwardSpeed > 5f && Time.time > nextSave)
        {
            nextSave = Time.time + 1f;
            safePosition = transform.position + Vector3.up * 0.5f;
            safeRotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        }

        bool fell = transform.position.y < -6f;
        helplessTime = transform.up.y < 0.3f ? helplessTime + Time.fixedDeltaTime : 0f;
        if (fell || helplessTime > 3f)
        {
            car.Teleport(safePosition, safeRotation, 0f);
            helplessTime = 0f;
            reverseLeft = 0f;
        }
    }
}
