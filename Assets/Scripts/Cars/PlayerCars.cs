using Unity.Cinemachine;
using UnityEngine;

// Holds all the race cars of one player. All of them stand on the same start place, and only the chosen one is switched on.
// Sits on Player1 and Player2. The other scripts of the player ask it for the car with Current.
// Unity calls Awake once, before the first frame. In the chase, CarChange calls ChangeTo at a time gate.
public class PlayerCars : MonoBehaviour
{
    // The order is Black, Rusty, Pink, DeLorean, Neon, Camo, Black GT, Magma, Muscle, Circuit, Stag, Terzo.
    [SerializeField] private CarController[] cars;
    [SerializeField, Range(0, 11)] private int chosenCar;    // used only when the track is started without the menu
    [SerializeField, Range(1, 2)] private int playerNumber = 1;
    [SerializeField] private CinemachineCamera followCamera;

    private int changedTo = -1;     // -1: the player drives the chosen car

    public CarController Current => cars[changedTo >= 0 ? changedTo : ChosenCar];
    public int ChosenCar => GameChoice.MadeInMenu ? GameChoice.Cars[playerNumber - 1] : chosenCar;

    private void Awake()
    {
        changedTo = -1;
        for (int i = 0; i < cars.Length; i++)
        {
            cars[i].gameObject.SetActive(i == ChosenCar);
        }

        FollowCar();
    }

    // CarChange calls this while the player drives. The new car goes on where the old one is, with the same speed.
    public void ChangeTo(int number)
    {
        CarController oldCar = Current;
        CarController newCar = cars[number];
        if (newCar == oldCar)
        {
            return;
        }

        newCar.gameObject.SetActive(true);
        newCar.TakeOver(oldCar);
        oldCar.gameObject.SetActive(false);
        changedTo = number;
        FollowCar();
    }

    private void FollowCar()
    {
        followCamera.Follow = Current.transform;
        followCamera.LookAt = Current.transform;
    }
}
