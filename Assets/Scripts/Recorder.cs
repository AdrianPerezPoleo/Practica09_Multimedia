using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Recorder : MonoBehaviour
{
    //Declaración de una variable de tipo AudioSource para usar en el código
    public AudioClip clip;
    private AudioSource audioSource;
    private Ejercicio01_Notificador notifier;  // El sonido se lanzará cuando el jugador choque con el cilindro.

    // Start is called before the first frame update
    void Start()
    {
        //Recuperar el componente AudioSource que se agrega a los altavoces, se asigna a la variable de este tipo declarada anteriormente.
       audioSource = GetComponent<AudioSource>();
       audioSource.clip = clip;
       notifier = GameObject.FindWithTag("Cylinder").GetComponent<Ejercicio01_Notificador>();
       if (notifier == null) return;
       notifier.OnFollow += PlaySound;
    }


    // Update is called once per frame
    void PlaySound()
    {
        Debug.Log("Mostrando sonido");
        audioSource.Play();
    }

    void OnDestroy()
    {
        notifier.OnFollow -= PlaySound;
    }


}
