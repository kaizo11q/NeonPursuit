using UnityEngine;

// Makes the river flow: two wave pictures move over each other in different directions, so the water never looks the same.
// Sits on the River object of the Chase scene. Unity calls Update every frame.
public class RiverFlow : MonoBehaviour
{
    [SerializeField] private Vector2 bigWaves = new Vector2(0.006f, 0.010f);      // pictures per second
    [SerializeField] private Vector2 smallWaves = new Vector2(-0.030f, 0.022f);

    private Material water;

    private void Start()
    {
        water = GetComponent<Renderer>().material;
    }

    private void Update()
    {
        water.SetTextureOffset("_BaseMap", bigWaves * Time.time);
        water.SetTextureOffset("_DetailAlbedoMap", smallWaves * Time.time);
    }

    private void OnDestroy()
    {
        Destroy(water);
    }
}
