using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenMicrophone : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = Microphone.Start(null, true, 10, 44100);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            audioSource.Play();
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            Microphone.End(null);
        }
    }
}
