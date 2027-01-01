using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// One half of the car selection screen: one player looks through the cars and picks one.
// Sits on the Player 1 and Player 2 objects of the car selection panel.
// MainMenu calls Open. The buttons call Next, Previous and Confirm. Unity calls Update every frame.
public class CarSelector : MonoBehaviour
{
    [System.Serializable]
    private class CarInfo
    {
        public string name;
        public GameObject model;                        // stands on the stage in the menu scene
        public float topSpeed;                          // km/h, measured on Track1
        public float secondsTo100;
    }

    [SerializeField] private CarInfo[] cars;            // in the same order as in PlayerCars
    [SerializeField] private int chosen;
    [SerializeField] private float turnSpeed = 30f;     // degrees per second on the stage

    [Header("Keys: the same as in the race")]
    [SerializeField] private InputActionReference steerAction;
    [SerializeField] private InputActionReference nitroAction;

    [Header("Screen")]
    [SerializeField] private Text ownerText;            // "PLAYER 1", "PLAYER 2" or "COMPUTER"
    [SerializeField] private string playerName = "PLAYER 1";
    [SerializeField] private Text nameText;
    [SerializeField] private Text speedText;
    [SerializeField] private Text accelerationText;
    [SerializeField] private Slider speedBar;
    [SerializeField] private Slider accelerationBar;
    [SerializeField] private GameObject controls;       // the buttons and the key hints
    [SerializeField] private GameObject readyText;
    [SerializeField] private AudioSource clickSound;

    public int Chosen => chosen;
    public bool Ready { get; private set; }

    private int[] offered;                              // the numbers of the cars to choose from; empty for all cars

    // The computer does not press keys: it takes a random car and is ready at once.
    public void Open(bool computer, int[] offeredCars)
    {
        offered = offeredCars;
        if (!IsOffered(chosen))
        {
            chosen = offered[0];
        }

        Ready = computer;
        ownerText.text = computer ? "COMPUTER" : playerName;
        if (computer)
        {
            chosen = Random.Range(0, cars.Length);
        }
        ShowCar();
    }

    private void OnEnable()
    {
        steerAction.action.Enable();
        nitroAction.action.Enable();
    }

    private void OnDisable()
    {
        steerAction.action.Disable();
        nitroAction.action.Disable();
    }

    private void Update()
    {
        cars[chosen].model.transform.Rotate(0f, turnSpeed * Time.deltaTime, 0f);

        if (Ready)
        {
            return;
        }

        if (steerAction.action.WasPressedThisFrame())
        {
            if (steerAction.action.ReadValue<float>() > 0f)
            {
                Next();
            }
            else
            {
                Previous();
            }
        }

        if (nitroAction.action.WasPressedThisFrame())
        {
            Confirm();
        }
    }

    public void Next()
    {
        Change(1);
    }

    public void Previous()
    {
        Change(-1);
    }

    public void Confirm()
    {
        clickSound.Play();
        Ready = true;
        ShowCar();
    }

    private void Change(int step)
    {
        // After the last car comes the first one again. Cars that are not offered are left out.
        do
        {
            chosen = (chosen + step + cars.Length) % cars.Length;
        }
        while (!IsOffered(chosen));

        clickSound.Play();
        ShowCar();
    }

    private bool IsOffered(int car)
    {
        return offered.Length == 0 || System.Array.IndexOf(offered, car) >= 0;
    }

    private void ShowCar()
    {
        for (int i = 0; i < cars.Length; i++)
        {
            cars[i].model.SetActive(i == chosen);
        }

        CarInfo car = cars[chosen];
        nameText.text = car.name;
        speedText.text = car.topSpeed + " km/h";
        accelerationText.text = "0-100 in " + car.secondsTo100.ToString("0.0") + " s";
        speedBar.value = car.topSpeed;
        accelerationBar.value = 1f / car.secondsTo100;

        controls.SetActive(!Ready);
        readyText.SetActive(Ready);
    }
}
