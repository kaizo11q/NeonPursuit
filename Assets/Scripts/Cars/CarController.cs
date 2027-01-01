using UnityEngine;

// Drives one car: speed, steering and side grip.
// Sits on the root object of the car prefab, next to the Rigidbody.
// PlayerCarInput calls SetInput and SetHandbrake with the player's keys. Unity calls FixedUpdate before every physics step
// and OnCollisionEnter or OnCollisionStay after it, when the car touches something.
// CarRespawn calls Teleport. PlayerCars calls TakeOver. BoostPad calls StartPadBoost. HazardPad calls HitPad. PlayerCarInput calls Jump.
public class CarController : MonoBehaviour
{
    [Header("Speed in metres per second (10 m/s = 36 km/h)")]
    [SerializeField] private float maxSpeed = 35f;
    [SerializeField] private float maxReverseSpeed = 10f;
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float braking = 30f;
    [SerializeField] private float coasting = 5f;           // slowing down with no key pressed

    [Header("While the nitro runs")]
    [SerializeField] private float nitroSpeed = 42f;        // replaces maxSpeed
    [SerializeField] private float nitroAcceleration = 25f; // replaces acceleration

    [Header("After a boost pad")]
    [SerializeField] private float padSpeed = 39f;          // between maxSpeed and nitroSpeed

    [Header("Steering")]
    [SerializeField] private float turnSpeed = 80f;         // degrees per second at low speed
    [SerializeField] private float turnSpeedAtMax = 55f;    // degrees per second at maxSpeed
    [SerializeField] private float speedForFullSteering = 10f; // m/s needed for full steering
    [SerializeField] private float steerResponse = 5f;      // how quickly the wheels follow the keys
    [SerializeField] private float grip = 12f;              // how quickly a sideways slide stops

    [Header("While the handbrake is held")]
    [SerializeField] private float handbrakeSlowing = 8f;   // m/s² that the locked rear wheels take away
    [SerializeField] private float handbrakeGrip = 3.5f;    // replaces grip, so the back of the car slides out
    [SerializeField] private float handbrakeTurn = 1.7f;    // the car turns this many times faster
    [SerializeField] private float gripReturnTime = 0.7f;   // seconds until the tyres hold again after the key

    [Header("After a hit")]
    [SerializeField] private float maxBounceSpeed = 12f;    // m/s upwards

    private Rigidbody body;
    private BoxCollider box;
    private int solid;                                      // the layers that can stop a car
    private Vector3 velocityBefore;                         // the movement of the car just before a hit
    private Vector3 spinBefore;
    private CarWheel[] wheels;
    private float throttleInput;
    private float steerInput;
    private bool handbrakeInput;
    private float looseTyres;                               // 1 while the handbrake is held, then back to 0
    private float padTimeLeft;
    private float jumpTimeLeft;
    private float burnLeft;                                 // seconds until the effect of a hazard pad ends
    private float stickyLeft;
    private float iceLeft;

    // CarWheel reads these two to spin and turn the wheel models.
    public float ForwardSpeed { get; private set; }
    public float Steer { get; private set; }

    // True while at least one wheel touches the road. In the air the keys do nothing. CarNitro reads it too.
    public bool Grounded { get; private set; }

    // The rear wheels are locked. CarWheel stops them, CarSkidMarks draws their marks.
    public bool Handbrake => handbrakeInput && Grounded;

    // PlayerHud shows these three.
    public bool Burning => burnLeft > 0f;
    public bool Stuck => stickyLeft > 0f;
    public bool OnIce => iceLeft > 0f;

    // CarAudio reads these three.
    public float MaxSpeed => maxSpeed * SpeedFactor;
    public bool PadActive => padTimeLeft > 0f;

    // True in a physics step where the edge between two pieces of a wall stopped the car by mistake. It makes no crash sound.
    public bool FalseStop { get; private set; }

    // During a jump and for a moment after the landing, the tyres do not pull the car to the road.
    public bool LeavingRoad => jumpTimeLeft > 0f;

    // A negative product means that the key points against the movement.
    // With the key fully pressed, -10 means braking above 10 m/s (36 km/h).
    public bool Braking => throttleInput * ForwardSpeed < -10f;

    // The player holds the key for driving back, and the car really goes back. ReverseCamera reads it.
    public bool Reversing => throttleInput < 0f && ForwardSpeed < -1f;

    // 1 is normal. CarChange makes the cars of 2087 a little faster.
    public float SpeedFactor { get; set; }

    // Metres per second, with the direction. SpeedDial and the police read it.
    public Vector3 Velocity => body.linearVelocity;

    // PlayerCarInput and PlayerHud reach the nitro of this car through here.
    public CarNitro Nitro { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        box = GetComponent<BoxCollider>();
        solid = LayerMask.GetMask("Road", "Obstacle", "Car");
        wheels = GetComponentsInChildren<CarWheel>();
        Nitro = GetComponent<CarNitro>();
        SpeedFactor = 1f;
    }

    // Both values go from -1 to 1. Throttle: back to forward. Steer: left to right.
    public void SetInput(float throttle, float steer)
    {
        throttleInput = throttle;
        steerInput = steer;
    }

    public void SetHandbrake(bool held)
    {
        handbrakeInput = held;
    }

    // Moves the car at once to another place. It drives on straight ahead with the given speed, or stands still with 0.
    public void Teleport(Vector3 position, Quaternion rotation, float speed)
    {
        Place(position, rotation);
        body.linearVelocity = rotation * Vector3.forward * speed;
        body.angularVelocity = Vector3.zero;
        jumpTimeLeft = 0f;
        Nitro.Stop();
    }

    // PlayerCars calls this when the player changes to this car in the middle of the drive:
    // the same place, the same movement and the same nitro as the other car.
    public void TakeOver(CarController other)
    {
        Place(other.body.position, other.body.rotation);
        body.linearVelocity = other.body.linearVelocity;
        body.angularVelocity = other.body.angularVelocity;
        jumpTimeLeft = other.jumpTimeLeft;
        ForwardSpeed = other.ForwardSpeed;
        Grounded = other.Grounded;
        SetInput(other.throttleInput, other.steerInput);
        SetHandbrake(other.handbrakeInput);
        Nitro.TakeCharge(other.Nitro);
    }

    private void Place(Vector3 position, Quaternion rotation)
    {
        // Both the model and the physics body move now. The wheels use both in the next step.
        transform.SetPositionAndRotation(position, rotation);
        body.position = position;
        body.rotation = rotation;

        // Nothing is left from before.
        Steer = 0f;
        looseTyres = 0f;
        padTimeLeft = 0f;
        burnLeft = 0f;
        stickyLeft = 0f;
        iceLeft = 0f;
    }

    // A fresh pad restarts the timer. Touching two pads together cannot double it.
    public void StartPadBoost(float duration)
    {
        padTimeLeft = duration;
    }

    // HazardPad calls this. Each effect ends by itself after its time.
    // A car can touch two neighbouring burn pads at once, so the nitro is drained only by the first one.
    public void HitPad(HazardPad.Kind effect)
    {
        if (effect == HazardPad.Kind.Burn)
        {
            if (!Burning)
            {
                Nitro.Drain(1f);
            }
            burnLeft = 0.75f;
        }
        else if (effect == HazardPad.Kind.Sticky)
        {
            stickyLeft = 1.6f;
        }
        else if (effect == HazardPad.Kind.Ice)
        {
            iceLeft = 2.2f;
        }
    }

    // Throws the car up. It works only on the road, so nobody can jump again in the air or at the moment of landing.
    public void Jump(float upSpeed)
    {
        if (!Grounded || LeavingRoad)
        {
            return;
        }

        jumpTimeLeft = 0.3f;
        Vector3 velocity = body.linearVelocity;
        velocity.y = upSpeed;
        body.linearVelocity = velocity;
        GetComponent<CarAudio>().PlayJump();
    }

    private void FixedUpdate()
    {
        velocityBefore = body.linearVelocity;
        spinBefore = body.angularVelocity;
        FalseStop = false;

        ForwardSpeed = Vector3.Dot(body.linearVelocity, transform.forward);
        // Check all four springs before deciding which forces to apply this step.
        Grounded = false;
        foreach (CarWheel wheel in wheels)
        {
            wheel.ApplySuspension();
            if (wheel.IsGrounded)
            {
                Grounded = true;
            }
        }

        // In the air the front wheels go back to straight, so a held key cannot turn the car at the moment of landing.
        float wantedSteer = Grounded ? steerInput : 0f;
        Steer = Mathf.MoveTowards(Steer, wantedSteer, steerResponse * Time.fixedDeltaTime);

        // The tyres let go at once, but they need a moment to hold the road again. In that moment the car drifts.
        looseTyres = Handbrake ? 1f : Mathf.MoveTowards(looseTyres, 0f, Time.fixedDeltaTime / gripReturnTime);
        Turn();

        // Only the tyres can accelerate, brake or resist a sideways slide.
        if (Grounded)
        {
            ChangeSpeed();
            ApplySideGrip();
        }

        if (Burning) burnLeft -= Time.fixedDeltaTime;
        if (Stuck) stickyLeft -= Time.fixedDeltaTime;
        if (OnIce) iceLeft -= Time.fixedDeltaTime;

        if (padTimeLeft > 0f)
        {
            padTimeLeft -= Time.fixedDeltaTime;
        }
        // The timer waits while the car is in the air, so the tyres also do not pull it down hard when it lands.
        if (jumpTimeLeft > 0f && Grounded)
        {
            jumpTimeLeft -= Time.fixedDeltaTime;
        }
    }

    private void ChangeSpeed()
    {
        bool boost = padTimeLeft > 0f;
        float topSpeed = boost ? padSpeed : maxSpeed;
        if (Nitro.IsActive)
        {
            topSpeed = nitroSpeed;
        }

        topSpeed *= SpeedFactor;

        // Limit the target speed without changing this car's saved settings.
        if (Burning) topSpeed *= 0.78f;
        if (Stuck) topSpeed *= 0.55f;

        // Both boosts push forward, but the brake still works.
        bool pushing = Nitro.IsActive || boost;
        float rate = pushing ? nitroAcceleration : acceleration;
        float throttle = pushing && throttleInput == 0f ? 1f : throttleInput;
        float wantedSpeed = throttle * (throttle > 0f ? topSpeed : maxReverseSpeed);

        if (throttle * ForwardSpeed < 0f)
        {
            rate = braking;     // the key points against the movement
        }
        else if ((Burning || Stuck) && ForwardSpeed > topSpeed)
        {
            rate = braking;     // the pad slows the car down quickly
        }
        else if (throttle == 0f || ForwardSpeed > topSpeed)
        {
            rate = coasting;    // no key, or still faster than the top speed after a nitro
        }

        // Locked wheels cannot push the car, so the other keys do not count.
        if (Handbrake)
        {
            wantedSpeed = 0f;
            rate = handbrakeSlowing;
        }

        float newSpeed = Mathf.MoveTowards(ForwardSpeed, wantedSpeed, rate * Time.fixedDeltaTime);
        body.AddForce(transform.forward * (newSpeed - ForwardSpeed), ForceMode.VelocityChange);
    }

    private void Turn()
    {
        // The faster the car, the wider it turns. A parked car cannot turn, and reverse turns the other way.
        float speedShare = Mathf.Abs(ForwardSpeed) / maxSpeed;
        float degreesPerSecond = Mathf.Lerp(turnSpeed, turnSpeedAtMax, speedShare);
        degreesPerSecond *= Steer * Mathf.Clamp(ForwardSpeed / speedForFullSteering, -1f, 1f);
        degreesPerSecond *= Mathf.Lerp(1f, handbrakeTurn, looseTyres);

        // Tyres steer only on the road. In the air the car keeps its direction, whatever the player presses.
        if (!Grounded)
        {
            degreesPerSecond = 0f;
        }

        float wantedTurn = degreesPerSecond * Mathf.Deg2Rad;
        float currentTurn = Vector3.Dot(body.angularVelocity, transform.up);
        body.AddTorque(transform.up * (wantedTurn - currentTurn), ForceMode.VelocityChange);
    }

    private void ApplySideGrip()
    {
        float sideSpeed = Vector3.Dot(body.linearVelocity, transform.right);
        float currentGrip = Mathf.Lerp(OnIce ? grip * 0.08f : grip, handbrakeGrip, looseTyres);
        body.AddForce(-transform.right * (sideSpeed * currentGrip * Time.fixedDeltaTime), ForceMode.VelocityChange);
    }

    private void OnCollisionEnter(Collision collision)
    {
        KeepSliding(collision);
        LimitBounce();
    }

    private void OnCollisionStay(Collision collision)
    {
        KeepSliding(collision);
        LimitBounce();
    }

    // When a car falls into a gap and its nose hits the edge of the road, the edge works like a steep ramp.
    // This limit is higher than any jump over our ramps, but a crash cannot throw the car into the sky.
    private void LimitBounce()
    {
        Vector3 velocity = body.linearVelocity;
        float limit = Mathf.Max(maxBounceSpeed, velocityBefore.y);
        if (velocity.y > limit)
        {
            velocity.y = limit;
            body.linearVelocity = velocity;
        }
    }

    // A wall is made of many pieces. At the edge between two of them, Unity sometimes stops a car that only slides along.
    // So after a big loss of speed we look at what is really in front of the car, and give the speed back if it was a mistake.
    private void KeepSliding(Collision collision)
    {
        float lostSpeed = velocityBefore.magnitude - body.linearVelocity.magnitude;
        if (collision.rigidbody != null || lostSpeed < 5f)
        {
            return;     // another car, or an ordinary scrape
        }

        // Three rays (left, middle, right) look along the movement, up to one metre in front of the car.
        // If one of them meets something, the car can only go on along it.
        // Nothing is left of the speed when a wall stands straight across the road.
        Vector3 slide = velocityBefore;
        float distance = box.size.z * 0.5f + 1f;
        for (int side = -1; side <= 1; side++)
        {
            Vector3 start = box.center;
            start.x += side * (box.size.x * 0.5f - 0.15f);
            start.y -= box.size.y * 0.5f - 0.1f;        // low enough to see a low block
            if (Physics.Raycast(transform.TransformPoint(start), velocityBefore, out RaycastHit hit, distance, solid, QueryTriggerInteraction.Ignore))
            {
                distance = hit.distance;                // from now on only something closer counts
                slide = Vector3.ProjectOnPlane(velocityBefore, hit.normal);
            }
        }

        // A real hit at an angle also takes some speed. Only a much bigger loss is a mistake.
        if (body.linearVelocity.magnitude < slide.magnitude * 0.75f)
        {
            body.linearVelocity = slide;
            body.angularVelocity = spinBefore;
            FalseStop = true;
        }
    }
}
