using UnityEngine;

// A jump pad throws the car up, so it flies over the next part of the road.
// Sits on the Pad_Jump prefab, next to its trigger box. Unity calls OnTriggerEnter when a car drives over it.
public class JumpPad : MonoBehaviour
{
    [SerializeField] private float upSpeed = 7f;            // metres per second

    private void OnTriggerEnter(Collider other)
    {
        CarController car = other.GetComponentInParent<CarController>();
        if (car != null)
        {
            car.Jump(upSpeed);
        }
    }
}
