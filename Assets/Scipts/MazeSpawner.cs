using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MazeSpawner : MonoBehaviour
{
    public enum Direction
    {
        Right,
        Left,
        Top,
        Bottom
    }

    public Direction entranceDirection;
    public Direction exitDirection;

    public Transform entrancePoint;
    public Transform exitPoint;

    public GameObject mazeTwo;
    public GameObject mazeThree;

    public bool finalExit = false;


    Direction GetEntranceSide(Vector2 center, Vector2 entrance)
    {
        Vector2 dir = (entrance - center).normalized;

        float up = Vector2.Dot(dir, Vector2.up);
        float down = Vector2.Dot(dir, Vector2.down);
        float left = Vector2.Dot(dir, Vector2.left);
        float right = Vector2.Dot(dir, Vector2.right);

        float max = Mathf.Max(up, down, left, right);

        if (Mathf.Approximately(max, up)) return Direction.Top;
        if (Mathf.Approximately(max, down)) return Direction.Bottom;
        if (Mathf.Approximately(max, left)) return Direction.Left;
        return Direction.Right;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        exitPoint = this.transform;
        entranceDirection = GetEntranceSide(transform.parent.position, entrancePoint.position);
        exitDirection = GetEntranceSide(transform.parent.position, exitPoint.position);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            print("Player has entered the trigger area.");
            GameObject.Find("PlayerLight").GetComponent<Animator>().Play("light_maze_generate");
            StartCoroutine("SpawnMazeIE");
            GetComponent<SphereCollider>().enabled = false;
        }
    }

    private void SpawnMaze()
    {
        GameObject prevMaze = transform.parent.gameObject;
        Vector3 spawnPosition = new Vector3();
        Vector3 spawnRotation = new Vector3();

        GameObject newMaze;

        if (gameObject.name == "TrueExit")
        {
            if (!finalExit)
            {
                if (transform.parent.name.StartsWith("1"))
                {
                    GameObject.Find("AudioManager").GetComponent<AudioManager>().Play("gate1");
                    newMaze = Instantiate(mazeTwo, spawnPosition, Quaternion.identity);
                }
                else
                if (transform.parent.name.StartsWith("2"))
                {
                    GameObject.Find("AudioManager").GetComponent<AudioManager>().Play("gate2");
                    newMaze = Instantiate(mazeThree, spawnPosition, Quaternion.identity);
                }
                else
                if (transform.parent.name.StartsWith("3"))
                {
                    GameObject.Find("AudioManager").GetComponent<AudioManager>().Play("gate3");
                    return;
                }
                else
                    return;
                foreach (Transform transform in newMaze.transform)
                {
                    if (transform.gameObject.tag == "Exit")
                    {
                        transform.gameObject.GetComponent<SphereCollider>().enabled = true;
                    }
                }
                if (newMaze.transform.GetChild(0).GetComponent<MeshRenderer>().enabled == true)
                {
                    newMaze.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = false;
                    newMaze.transform.GetChild(0).GetComponent<BoxCollider>().enabled = false;
                }
            }
            else
            {
                // Win screen
                return;
            }
        }
        else
        {
            newMaze = Instantiate(prevMaze, spawnPosition, Quaternion.identity);
            if (transform.parent.name.StartsWith("1"))
            {
                Destroy(newMaze.transform.Find("zak").GetComponent<PeasantChat>().chatBox);
            }
            foreach (Transform transform in newMaze.transform)
            {
                if (transform.gameObject.tag == "Exit")
                {
                    transform.gameObject.GetComponent<SphereCollider>().enabled = true;
                }
            }
            if (newMaze.transform.GetChild(0).GetComponent<MeshRenderer>().enabled == true)
            {
                newMaze.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = false;
                newMaze.transform.GetChild(0).GetComponent<BoxCollider>().enabled = false;
            }
        }

        Transform newEntrance = newMaze.transform.GetChild(0);

        Vector2 exitDir = (transform.position - transform.parent.position).normalized;
        Vector2 snappedExitDir = SnapDirectionToCardinal(exitDir);

        Vector2 rawEntranceDir = (newEntrance.position - newMaze.transform.position).normalized;
        Vector2 snappedEntranceDir = SnapDirectionToCardinal(rawEntranceDir);

        float angle = Vector2.SignedAngle(snappedEntranceDir, -snappedExitDir);

        float snappedAngle = Mathf.Round(angle / 90f) * 90f;
        newMaze.transform.Rotate(Vector3.forward, snappedAngle);
        Vector3 rotatedEntranceWorld = newEntrance.position;

        
        Vector3 moveOffset = transform.position - rotatedEntranceWorld;

        newMaze.transform.position += moveOffset;

        Debug.Log($"Spawned maze rotated {snappedAngle}° to match exit.");

    }

    Vector2 SnapDirectionToCardinal(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
            return dir.x > 0 ? Vector2.right : Vector2.left;
        else
            return dir.y > 0 ? Vector2.up : Vector2.down;
    }

    IEnumerator SpawnMazeIE()
    {
        yield return new WaitForSeconds(0.5f);
        SpawnMaze();
    }
}
