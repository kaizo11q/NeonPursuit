using UnityEngine;

// On the car root. The seven AudioSources are children in the Car Sounds prefab.
// Unity calls LateUpdate after input, OnCollisionEnter when the body hits something and
// OnCollisionStay in every physics step while it keeps touching.
public class CarAudio : MonoBehaviour
{
    [Header("Looping sounds")]
    [SerializeField] private AudioSource idle;
    [SerializeField] private AudioSource engine;
    [SerializeField] private AudioSource tyres;
    [SerializeField] private AudioSource nitro;
    [SerializeField] private AudioSource wind;
    [SerializeField] private AudioSource scrape;       // the body slides along a wall or a rail
    [SerializeField] private float enginePitch = 1f;   // each car has a different tone

    [Header("Short sounds")]
    [SerializeField] private AudioSource effects;
    [SerializeField] private AudioClip pickup;
    [SerializeField] private AudioClip boostPad;
    [SerializeField] private AudioClip impact;
    [SerializeField] private AudioClip lightImpact;
    [SerializeField] private AudioClip alternateImpact;
    [SerializeField] private AudioClip jump;

    private CarController car;
    private CarSkidMarks[] rearTyres;
    private CarWheel[] wheels;
    private float revs;                                // engine pitch before the small wobble
    private float engineLoudness;
    private bool wasOnBoost;
    private float nextImpactTime;
    private bool useAlternateImpact;
    private float scrapeSpeed;                         // how fast the body slides along the wall
    private float lastScrapeTime;

    private void Awake()
    {
        car = GetComponent<CarController>();
        rearTyres = GetComponentsInChildren<CarSkidMarks>();
        wheels = GetComponentsInChildren<CarWheel>();
    }

    private void OnEnable()
    {
        engine.volume = 0f;
        tyres.volume = 0f;
        nitro.volume = 0f;
        wind.volume = 0f;
        scrape.volume = 0f;
        scrapeSpeed = 0f;
        lastScrapeTime = -1f;
        revs = 0.5f * enginePitch;
        engineLoudness = 0.44f;
        wasOnBoost = false;
        nextImpactTime = 0f;
        useAlternateImpact = false;
    }

    private void LateUpdate()
    {
        float speed = Mathf.Abs(car.ForwardSpeed);
        UpdateEngine(speed);
        UpdateTyres(speed);
        UpdateScrape();

        // A held key gives a continuous rush. A pad plays once, even across two lanes.
        float rush = car.Nitro.IsActive ? 0.32f : 0f;
        nitro.volume = Mathf.MoveTowards(nitro.volume, rush, 4f * Time.deltaTime);
        if (car.PadActive && !wasOnBoost)
        {
            effects.PlayOneShot(boostPad, 0.48f);
        }
        wasOnBoost = car.PadActive;
    }

    private void UpdateEngine(float speed)
    {
        // Simulate four gears by dropping the pitch a little at each quarter of the top speed.
        float share = speed / car.MaxSpeed;
        int shifts = Mathf.Min(3, Mathf.FloorToInt(share * 4f));
        float pitch = (0.5f + share - shifts * 0.19f) * enginePitch;
        revs = Mathf.MoveTowards(revs, pitch, 2.5f * Time.deltaTime);

        // A real engine is never perfectly steady. PerlinNoise changes smoothly between 0 and 1.
        float wobble = (Mathf.PerlinNoise(Time.time * 4f, 0f) - 0.5f) * 0.024f;
        engine.pitch = revs * (1f + wobble);

        // At top speed the engine relaxes, so a long straight does not become a drone.
        bool pushed = car.Nitro.IsActive || car.PadActive;
        bool cruising = share > 0.97f && !pushed;
        engineLoudness = Mathf.MoveTowards(engineLoudness, cruising ? 0.30f : 0.44f, 0.2f * Time.deltaTime);

        // Fade from the low rumble into the running engine as the car pulls away.
        float moving = Mathf.InverseLerp(1f, 18f, speed);
        idle.pitch = enginePitch * Mathf.Lerp(0.86f, 1.8f, moving);
        idle.volume = Mathf.Lerp(0.37f, 0.08f, moving);
        engine.volume = engineLoudness * moving;

        // The wind grows with the square of the speed.
        float air = Mathf.Min(share, 1.2f);
        wind.volume = 0.18f * air * air;
        wind.pitch = 0.8f + 0.35f * air;
    }

    private void UpdateTyres(float speed)
    {
        bool grounded = false;
        foreach (CarWheel wheel in wheels)
        {
            if (wheel.IsGrounded) grounded = true;
        }

        float volume = grounded && car.Braking ? 0.14f : 0f;
        foreach (CarSkidMarks tyre in rearTyres)
        {
            if (tyre.Sliding) volume = 0.23f;
        }
        tyres.pitch = Mathf.Lerp(0.78f, 1.05f, speed / car.MaxSpeed);
        tyres.volume = Mathf.MoveTowards(tyres.volume, volume, 2f * Time.deltaTime);
    }

    private void UpdateScrape()
    {
        // A sliding body jumps a little, so a contact counts for a moment after it ends.
        bool touching = Time.time - lastScrapeTime < 0.06f && scrapeSpeed > 2f;
        float share = Mathf.Clamp01(scrapeSpeed / 45f);
        float volume = touching ? 0.32f * share : 0f;
        scrape.volume = Mathf.MoveTowards(scrape.volume, volume, 6f * Time.deltaTime);
        scrape.pitch = Mathf.Lerp(0.8f, 1.2f, share);
    }

    // CarNitro calls this on the car, because a collected bottle disappears.
    public void PlayCharge(float seconds)
    {
        effects.PlayOneShot(pickup, seconds >= 4f ? 0.52f : 0.37f);
    }

    // CarController calls this when the player presses the jump key.
    public void PlayJump()
    {
        effects.PlayOneShot(jump, 0.5f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.contactCount == 0 || Time.time < nextImpactTime || car.FalseStop)
        {
            return;
        }

        // A contact that points up is the road under the car, not a wall or a rail.
        Vector3 normal = collision.GetContact(0).normal;
        if (normal.y > 0.7f)
        {
            return;
        }

        // Only the speed into the wall matters here. OnCollisionStay measures the sliding along it.
        float speed = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, normal));
        if (speed > 3f)
        {
            float volume = Mathf.Lerp(0.20f, 0.72f, speed / 22f);
            // A glancing hit below 36 km/h sounds lighter. Alternate the heavy hits.
            AudioClip clip = impact;
            if (speed < 10f && lightImpact != null)
            {
                clip = lightImpact;
            }
            else if (alternateImpact != null)
            {
                if (useAlternateImpact)
                {
                    clip = alternateImpact;
                }
                useAlternateImpact = !useAlternateImpact;
            }
            effects.PlayOneShot(clip, volume);
            nextImpactTime = Time.time + 0.20f;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.contactCount == 0)
        {
            return;
        }

        // The road under the car does not scrape.
        Vector3 normal = collision.GetContact(0).normal;
        if (normal.y > 0.7f)
        {
            return;
        }

        Vector3 alongWall = Vector3.ProjectOnPlane(collision.relativeVelocity, normal);
        scrapeSpeed = alongWall.magnitude;
        lastScrapeTime = Time.time;
    }
}
