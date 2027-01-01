using UnityEngine;

// Crates charge the nitro. Holding the key spends the charge, releasing it saves the rest.
// Sits on the root object of the car prefab, next to CarController.
// PickupCrate calls AddCharge. PlayerCarInput calls Use or Stop. Teleport also stops the nitro.
// Unity calls FixedUpdate before every physics step.
public class CarNitro : MonoBehaviour
{
    [SerializeField] private float fullSeconds = 4f;        // how long a full charge lasts

    [Header("Effects (children of the car)")]
    [SerializeField] private ParticleSystem chargeEffect;   // one burst for every crate
    [SerializeField] private GameObject flames;             // flames and a light behind the car

    private CarController car;
    private float secondsLeft;

    // CarController drives faster while this is true.
    public bool IsActive { get; private set; }

    // From 0 (empty) to 1 (full). PlayerHud shows it as a bar.
    public float Charge => secondsLeft / fullSeconds;

    private void Awake()
    {
        car = GetComponent<CarController>();
        secondsLeft = 0f;
        Stop();
    }

    public void AddCharge(float seconds)
    {
        secondsLeft = Mathf.Min(secondsLeft + seconds, fullSeconds);
        chargeEffect.Play();
        GetComponent<CarAudio>().PlayCharge(seconds);
    }

    // This car takes the place of another one, so it gets the rest of that charge.
    public void TakeCharge(CarNitro other)
    {
        secondsLeft = other.secondsLeft;
        other.Stop();
        Stop();
    }

    // A burn pad can drain charge even when the player is saving it.
    public void Drain(float seconds)
    {
        secondsLeft = Mathf.Max(0f, secondsLeft - seconds);
        if (secondsLeft == 0f)
        {
            Stop();
        }
    }

    // Only on the road. In the air the key does nothing and the charge is saved.
    public void Use()
    {
        if (!IsActive && secondsLeft > 0f && car.Grounded)
        {
            IsActive = true;
            flames.SetActive(true);
        }
    }

    // The rest of the charge stays for later.
    public void Stop()
    {
        IsActive = false;
        flames.SetActive(false);
    }

    private void FixedUpdate()
    {
        if (!IsActive)
        {
            return;
        }

        // The wheels left the road: the rest of the charge stays for after the landing.
        if (!car.Grounded)
        {
            Stop();
            return;
        }

        Drain(Time.fixedDeltaTime);
    }
}
