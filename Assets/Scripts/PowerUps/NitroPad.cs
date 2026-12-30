using UnityEngine;

// A nitro pad fills half of the nitro bar. The player spends it with the nitro key.
// Sits on the Pad_Nitro prefab, next to its trigger box. Unity calls OnTriggerEnter when a car drives over it.
public class NitroPad : MonoBehaviour
{
    [SerializeField] private float seconds = 2f;           // half of a full charge

    private void OnTriggerEnter(Collider other)
    {
        CarNitro nitro = other.GetComponentInParent<CarNitro>();
        if (nitro != null)
        {
            nitro.AddCharge(seconds);
        }
    }
}
