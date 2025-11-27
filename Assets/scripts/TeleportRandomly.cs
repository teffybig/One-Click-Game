using UnityEngine;
using System.Collections;

public class TeleportRandomly : MonoBehaviour
{
    public float minX = 400f;
    public float maxX = 650f;
    public float minY = 350f;
    public float maxY = 200f;
    public float teleportInterval = 0.1f;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
        StartCoroutine(TeleportContinuously());
    }

    public void Teleport()
    {
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        transform.position = new Vector3(randomX, randomY, transform.position.z);
    }

    private IEnumerator TeleportContinuously()
    {
        while (true)
        {
            Teleport();
            yield return new WaitForSeconds(teleportInterval);
        }
    }
}
