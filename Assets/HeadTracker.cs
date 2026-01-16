using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Transform xrCamera;
    
    public double headX, headY;

    public float minLimitX = -85, maxLimitX = 85;
    public float minLimitY = -10, maxLimitY = 20;
    
    // Update is called once per frame
    void Update()
    {
        if (xrCamera == null)
            return;
        
        
        headX = Mathf.DeltaAngle(0,Mathf.Round(xrCamera.eulerAngles.x));
        headY = -1*Mathf.DeltaAngle(0,Mathf.Round(xrCamera.eulerAngles.y));

        headX = Mathf.Clamp((float)headX, minLimitX, maxLimitX);
        headY = Mathf.Clamp((float)headY, minLimitY, maxLimitY);
        
    }
}
