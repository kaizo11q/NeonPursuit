using UnityEngine;
using UnityEngine.UI;

// Shows the lap of one player, and a short message for a new lap or a nitro.
// Sits on the HUD canvas inside Player1. Unity calls Update every frame.
public class PlayerHud : MonoBehaviour
{
    [SerializeField] private PlayerProgress progress;
    [SerializeField] private CarController car;
    [SerializeField] private Text lapText;
    [SerializeField] private Text messageText;
    [SerializeField] private float messageSeconds = 1.5f;

    private int shownLap;
    private float messageTimeLeft;

    private void Start()
    {
        shownLap = 1;
        messageTimeLeft = 0f;
        lapText.text = "LAP 1";
    }

    private void Update()
    {
        if (progress.Lap != shownLap)
        {
            shownLap = progress.Lap;
            lapText.text = "LAP " + shownLap;
            messageText.text = lapText.text;
            messageTimeLeft = messageSeconds;
        }

        messageTimeLeft -= Time.deltaTime;
        if (messageTimeLeft <= 0f)
        {
            messageText.text = car.HasNitro ? "NITRO" : "";
        }
    }
}
