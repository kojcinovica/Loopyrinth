using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ending : MonoBehaviour
{
    public GameObject endingUI;
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            endingUI.SetActive(true);

            GameObject.Find("AudioManager").GetComponent<AudioManager>().Play("win");
            //Instantiate the ending UI
            StartCoroutine("ToMenu");
        }



    }


    IEnumerator ToMenu()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("Menu");
    }
}
