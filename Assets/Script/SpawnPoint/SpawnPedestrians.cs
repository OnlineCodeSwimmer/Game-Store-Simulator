using UnityEngine;
using System.Collections;

public class SpawnPedestrians : MonoBehaviour
{
    //Point
    public Transform pointA;
    public Transform pointB;

    //Prefab
    [Header("Pedestrian Prefabs")]
    public Pedestrian[] pedestrians;

    //Spawn Interval
    [Header("Spawn Interval")]
    public float spawnInterval = 8f;

    private void Start()
    {
        RestartSpawning();
    }

    public void RestartSpawning()
    {
        StopAllCoroutines();
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnPedestrian();

            yield return new WaitForSeconds(spawnInterval);
        }
    }


    private void SpawnPedestrian()
    {
        bool fromA = Random.value < 0.5f;

        int randomIndex = Random.Range(0, pedestrians.Length);
        Pedestrian pedestrianPrefab = pedestrians[randomIndex];


        Transform start = fromA ? pointA : pointB;
        Transform end = fromA ? pointB : pointA;

        Vector3 direction = end.position - start.position;
        direction.y = 0f;

        GameObject personObject = PoolManager.instance.Get(pedestrianPrefab.gameObject);

        Pedestrian person = personObject.GetComponent<Pedestrian>();

        person.SpawnAndWalk(start.position, Quaternion.LookRotation(direction), end.position);
            }
}
