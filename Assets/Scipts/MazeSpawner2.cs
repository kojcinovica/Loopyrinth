using UnityEngine;

public class MazeSpawner2 : MonoBehaviour
{
    public GameObject mazePrefab;
    public Transform entrancePoint; // Yellow point on THIS maze
    public Transform[] exitPoints;  // Red points on THIS maze
    public float triggerDistance = 1.5f;
    public Transform player;

    private bool[] hasSpawned;

    void Start()
    {
        hasSpawned = new bool[exitPoints.Length];
    }

    void Update()
    {
        for (int i = 0; i < exitPoints.Length; i++)
        {
            if (hasSpawned[i]) continue;

            float distance = Vector3.Distance(GameObject.FindGameObjectWithTag("Player").transform.position, exitPoints[i].position);
            if (distance <= triggerDistance)
            {
                SpawnMazeAt(exitPoints[i]);
                hasSpawned[i] = true;
            }
        }
    }

    void SpawnMazeAt(Transform exit)
    {
        // Instantiate new maze
        GameObject newMaze = Instantiate(mazePrefab);
        Transform newEntrance = newMaze.GetComponent<MazeSpawner>().entrancePoint;

        // STEP 1: Calculate rotation needed so entrance faces opposite of exit direction
        Vector2 exitDir = (exit.position - transform.position).normalized;
        Vector2 entranceDir = (newEntrance.position - newMaze.transform.position).normalized;

        float angle = Vector2.SignedAngle(entranceDir, -exitDir); // rotate so entrance faces exit
        newMaze.transform.Rotate(Vector3.forward, angle);

        // STEP 2: After rotation, entrance position has changed — recalculate and align
        Vector3 entranceWorldPos = newEntrance.position;
        Vector3 offset = exit.position - entranceWorldPos;
        newMaze.transform.position += offset;

        Debug.Log("Spawned maze aligned to exit: " + exit.name);
    }
}
