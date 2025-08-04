using UnityEngine;

public class PeasantChat : MonoBehaviour
{
    public GameObject chatBox;
    public int counter = 1;

    public void Start()
    {
        transform.eulerAngles = new Vector3(-36.38f, 0, 0);
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            print("Player has entered the trigger area.");
            if (chatBox != null)
            {
                if (!chatBox.activeInHierarchy)
                    GameObject.Find("AudioManager").GetComponent<AudioManager>().Play("peasant_chat");
                chatBox.SetActive(true);
            }
        }
    }

    public void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && chatBox.activeInHierarchy)
        {
            if (chatBox != null)
            {
                if (gameObject.name != "Peasant")
                {
                    if (counter != 0)
                        chatBox.transform.GetChild(0).GetChild(counter - 1).gameObject.SetActive(false);
                    if (counter == 6)
                    {
                        chatBox.SetActive(false);
                        Destroy(chatBox);
                    }
                    chatBox.transform.GetChild(0).GetChild(counter).gameObject.SetActive(true);
                    counter++;
                }
                else
                {
                    chatBox.SetActive(false);
                }
            }
        }
    }
}
