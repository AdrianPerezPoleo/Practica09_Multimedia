using System.Collections;
using System.Collections.Generic;
using System.IO; // Necesario para guardar archivos con File.WriteAllBytes
using UnityEngine;


public class TV : MonoBehaviour
{
    private Material tvMaterial;
    private WebCamTexture webCamTexture;
    int captureCounter = 1;

    // Start is called before the first frame update
    void Start()
    {
        tvMaterial = GetComponent<Renderer>().material;
        webCamTexture = new WebCamTexture();
    }


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("s")) {
            tvMaterial.mainTexture = webCamTexture;
            Debug.Log("Cámara activa: " + webCamTexture.deviceName);
            webCamTexture.Play();
        }
        if (Input.GetKeyDown("p")) {
            webCamTexture.Stop();
        }
        if (Input.GetKeyDown("x")) {
            if (webCamTexture.isPlaying) {
                //Tomar fotogramas
                Texture2D snapshot = new Texture2D(webCamTexture.width, webCamTexture.height);
                snapshot.SetPixels(webCamTexture.GetPixels());
                snapshot.Apply();

                byte[] bytes = snapshot.EncodeToPNG();
                string filePath = Application.dataPath + "/CapturedFrames/frame_" + captureCounter + ".png";
                System.IO.File.WriteAllBytes(filePath, bytes);

                Debug.Log("Frame capturado y guardado en: " + filePath);
                captureCounter++;
            }

        }
    }
}
