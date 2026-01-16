using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class CamFeed : MonoBehaviour
{
    public RawImage targetImage;
    private WebCamTexture webcamTexture;

    void Start()
    {
        WebCamDevice[] devices = WebCamTexture.devices;
        if  (devices.Length == 0)
        {
            Debug.Log("No Camera devices found");
            return;
        }
        string deviceName = "ASUS FHD webcam";
        webcamTexture = new WebCamTexture(deviceName);
        targetImage.texture = webcamTexture;
        webcamTexture.Play();
    }

    private void OnDisable()
    {
        if (webcamTexture != null && webcamTexture.isPlaying)
        {
            webcamTexture.Stop();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (webcamTexture.isPlaying)
            {
                webcamTexture.Stop();
            }
            else
            {
                webcamTexture.Play();
            }
        }
        
    }
}

