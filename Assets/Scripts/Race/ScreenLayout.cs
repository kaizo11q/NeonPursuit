using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

// Two players share the screen, one above the other. Against the computer, Player 1 gets the whole screen.
// Sits on the Race object, next to RaceManager. Unity calls Start once.
public class ScreenLayout : MonoBehaviour
{
    [Header("Player 1")]
    [SerializeField] private Camera firstCamera;
    [SerializeField] private CinemachineCamera firstFollowCamera;
    [SerializeField] private CanvasScaler firstHud;
    [SerializeField] private RectTransform firstScreenHalf;
    [SerializeField] private GameObject middleLine;

    [Header("Player 2")]
    [SerializeField] private Camera secondCamera;
    [SerializeField] private GameObject secondHud;
    [SerializeField] private GameObject secondPlayer;
    [SerializeField] private float computerSoundDistance = 6f;  // metres with full volume

    [Header("Whole screen")]
    [SerializeField] private float wholeScreenFieldOfView = 62f;
    [SerializeField] private Vector2 wholeScreenHudSize = new Vector2(1920f, 1080f);

    private void Start()
    {
        // The scene is saved with the split screen, so only the other case has something to change.
        if (!GetComponent<RaceManager>().VersusComputer)
        {
            return;
        }

        secondCamera.gameObject.SetActive(false);
        secondHud.SetActive(false);
        middleLine.SetActive(false);

        firstCamera.rect = new Rect(0f, 0f, 1f, 1f);
        firstFollowCamera.Lens.FieldOfView = wholeScreenFieldOfView;
        firstHud.referenceResolution = wholeScreenHudSize;
        firstScreenHalf.anchorMin = Vector2.zero;

        // The computer's car becomes a sound in the world: loud when it is near, silent when it is far away.
        foreach (AudioSource source in secondPlayer.GetComponentsInChildren<AudioSource>(true))
        {
            source.spatialBlend = 1f;
            source.minDistance = computerSoundDistance;
        }
    }
}
