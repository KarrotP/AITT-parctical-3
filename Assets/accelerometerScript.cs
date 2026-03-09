using UnityEngine;
using UnityEngine.UI;

public class accelerometerScript : MonoBehaviour
{
    public Text accelValue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 dir = Vector3.zero;

        dir.x = -Input.acceleration.y;
        dir.z = Input.acceleration.x;

        accelValue.text = dir.x + " " + dir.z;
    }
}
