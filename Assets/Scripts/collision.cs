using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class collision : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 2.0f;
    [SerializeField] AudioClip success;
    [SerializeField] AudioClip crash;
    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;
    
    AudioSource audioSource;
    bool controllable = true;
    bool collidable = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        RespondToDegugKeys();
    }

    private void RespondToDegugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadNestLevel();
        }
        else if(Keyboard.current.cKey.wasPressedThisFrame)
        {
            collidable = !collidable;
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!controllable || !collidable) {return;}
        switch (other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Everything is looking good!");
                break;
            case "Finish":
                StartSuccessSequence();
                break;
            default:
                StrartCrashSuquance();
                break;

        }
    }

    private void StartSuccessSequence()
    {
        controllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(success);
        successParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNestLevel", levelLoadDelay);
        
    }

    private void StrartCrashSuquance()
    {
        controllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(crash);
        crashParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel", levelLoadDelay);
    }

    void LoadNestLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextscene = currentScene + 1;
        if (nextscene == SceneManager.sceneCountInBuildSettings) 
        {
            nextscene = 0;
        }
        SceneManager.LoadScene(nextscene);
    }

    void ReloadLevel() 
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
    }

