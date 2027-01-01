using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Changes between the screens of the main menu and starts the race or the chase.
// Sits on the Menu Canvas in the MainMenu scene. The buttons call the public methods.
public class MainMenu : MonoBehaviour
{
    [Header("Screens")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private GameObject trackPanel;
    [SerializeField] private GameObject carPanel;

    [Header("First button of each screen, for the keyboard")]
    [SerializeField] private GameObject mainFirstButton;
    [SerializeField] private GameObject howToPlayFirstButton;
    [SerializeField] private GameObject trackFirstButton;

    [Header("Cameras")]
    [SerializeField] private GameObject menuCamera;
    [SerializeField] private GameObject carCameras;         // one camera for each half of the screen

    [Header("Car selection, Player 1 and Player 2")]
    [SerializeField] private CarSelector[] selectors;
    [SerializeField] private GameObject chaseInfo;          // in the chase, the rules stand in the place of Player 2
    [SerializeField] private int[] raceCars;                // empty: all the cars
    [SerializeField] private int[] chaseCars;               // only the cars that have a neon version, see CarChange

    [SerializeField] private AudioSource clickSound;

    private string sceneToLoad;
    private bool chase;                                     // one player against the police

    private void Start()
    {
        ShowMain();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !mainPanel.activeSelf)
        {
            Back();
        }

        if (carPanel.activeSelf)
        {
            // A button stays selected after a mouse click, and the arrow keys of Player 2 would move from it.
            EventSystem.current.SetSelectedGameObject(null);

            if (selectors[0].Ready && (chase || selectors[1].Ready))
            {
                StartGame();
            }
        }
    }

    public void ShowMain()
    {
        Show(mainPanel, mainFirstButton);
    }

    public void ShowHowToPlay()
    {
        clickSound.Play();
        Show(howToPlayPanel, howToPlayFirstButton);
    }

    public void ChooseVersusComputer()
    {
        GameChoice.VersusComputer = true;
        clickSound.Play();
        Show(trackPanel, trackFirstButton);
    }

    public void ChooseTwoPlayers()
    {
        GameChoice.VersusComputer = false;
        clickSound.Play();
        Show(trackPanel, trackFirstButton);
    }

    // The two track buttons call this with the name of their scene.
    public void ChooseTrack(string sceneName)
    {
        chase = false;
        OpenCarSelection(sceneName);
        selectors[1].Open(GameChoice.VersusComputer, raceCars);
    }

    public void ChooseChase()
    {
        chase = true;
        OpenCarSelection("Chase");
    }

    private void OpenCarSelection(string sceneName)
    {
        sceneToLoad = sceneName;
        clickSound.Play();
        Show(carPanel, null);
        selectors[0].Open(false, chase ? chaseCars : raceCars);
        selectors[1].gameObject.SetActive(!chase);
        chaseInfo.SetActive(chase);
    }

    public void Back()
    {
        clickSound.Play();
        if (carPanel.activeSelf && !chase)
        {
            Show(trackPanel, trackFirstButton);
        }
        else
        {
            ShowMain();
        }
    }

    public void Quit()
    {
        // Works in the finished game. The Editor ignores it.
        Application.Quit();
    }

    private void Show(GameObject panel, GameObject firstButton)
    {
        mainPanel.SetActive(panel == mainPanel);
        howToPlayPanel.SetActive(panel == howToPlayPanel);
        trackPanel.SetActive(panel == trackPanel);
        carPanel.SetActive(panel == carPanel);

        menuCamera.SetActive(panel != carPanel);
        carCameras.SetActive(panel == carPanel);

        // The selected button can be used with the arrow keys and Enter.
        EventSystem.current.SetSelectedGameObject(firstButton);
    }

    private void StartGame()
    {
        GameChoice.Cars[0] = selectors[0].Chosen;
        GameChoice.Cars[1] = selectors[1].Chosen;
        GameChoice.MadeInMenu = true;
        SceneManager.LoadScene(sceneToLoad);
    }
}
