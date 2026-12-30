using UnityEngine;

// A crate or bottle that charges the nitro of the car that drives into it, and comes back a few seconds later.
// Sits on the Pickup_Crate and Nitro_Bottle prefabs, next to the trigger sphere.
// Unity calls OnTriggerEnter when a car touches the sphere, and Update every frame.
public class PickupCrate : MonoBehaviour
{
    [SerializeField] private float nitroSeconds = 2f;      // half of a full charge
    [SerializeField] private float comesBackAfter = 5f;    // seconds

    [Header("Idle animation")]
    [SerializeField] private float rotateSpeed = 90f;      // degrees per second
    [SerializeField] private float bobHeight = 0.2f;       // metres up and down
    [SerializeField] private float bobSpeed = 2f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        // Spin around the vertical axis and float up and down.
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
        transform.position = startPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
    }

    private void OnTriggerEnter(Collider other)
    {
        CarNitro nitro = other.GetComponentInParent<CarNitro>();
        if (nitro == null)
        {
            return;
        }

        nitro.AddCharge(nitroSeconds);

        // Invoke still runs while the crate is switched off. A coroutine would stop.
        Invoke(nameof(ComeBack), comesBackAfter);
        gameObject.SetActive(false);
    }

    private void ComeBack()
    {
        gameObject.SetActive(true);
    }
}
