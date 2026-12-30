using Unity.Cinemachine;
using UnityEngine;

// Holds all the race cars of one player. All of them stand on the same start place, and only the chosen one is switched on.
// Sits on Player1 and Player2. The other scripts of the player ask it for the car with Current.
// Unity calls Awake once, before the first frame.
public class PlayerCars : MonoBehaviour
{
    // The order is Black, Rusty, Pink, DeLorean, Neon, Camo, Black GT, Magma, Muscle, Circuit, Stag, Terzo.
    [SerializeField] private CarController[] cars;
    [SerializeField, Range(0, 11)] private int chosenCar;    // used only when the track is started without the menu
    [SerializeField, Range(1, 2)] private int playerNumber = 1;
    [SerializeField] private CinemachineCamera followCamera;

    public CarController Current => cars[ChosenCar];

    private int ChosenCar => GameChoice.MadeInMenu ? GameChoice.Cars[playerNumber - 1] : chosenCar;

    private void Awake()
    {
        for (int i = 0; i < cars.Length; i++)
        {
            cars[i].gameObject.SetActive(i == ChosenCar);
        }

        followCamera.Follow = Current.transform;
        followCamera.LookAt = Current.transform;
    }
}
