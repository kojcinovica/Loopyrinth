using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public Animator animator;
    public Animator jumpAnimator;
    public Slider energySlider;
    public float energy = 1;

    public float timer = 3;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI startTimerText;
    public TextMeshProUGUI energyText;
    public AudioManager audioManager;
    AudioSource s;

    public float speed = 50f;

    public float startTimer = 2f;
    public int takenCount = 0;

    public Image winScreen;
    public Image loseScreen;
    bool lost = false;
    bool musicStopped = false;
    public GameObject music;

    Vector2 movement;
    Rigidbody rb;

    void Start()
    {
        jumpAnimator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();
        GameObject.Find("AudioManager").GetComponent<AudioManager>().Play("entrance");
        GameObject.Find("AudioManager").GetComponent<AudioManager>().Play("music");
    }

    void Update()
    {
        if (startTimer > 0)
        {
            startTimer -= Time.deltaTime;
            if (startTimer < 0.75f)
            {
                animator.Play("Player_Idle");
            }
            else
                animator.Play("Player_Walk_Down");
        }
        else
        {
            GetComponent<Animator>().enabled = false;
            startTimer = 0;
        }
            



            movement.x = Input.GetAxisRaw("Horizontal");
                movement.y = Input.GetAxisRaw("Vertical");

                animator.SetFloat("Horizontal", movement.x);
                animator.SetFloat("Vertical", movement.y);
                animator.SetFloat("Speed", movement.sqrMagnitude);

        Vector2 input = Vector2.zero;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            input.y += 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            input.y -= 1;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            input.x -= 1;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            input.x += 1;

        if (input != Vector2.zero)
            input = input.normalized;

        if(input == Vector2.zero)
        {
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
        else
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        Vector3 move = new Vector3(input.x, input.y, 0f);
        transform.position += move * speed * Time.deltaTime;



        /*                if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.DownArrow))
                            s.enabled = true;
                        else
                            s.enabled = false;
        */
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
