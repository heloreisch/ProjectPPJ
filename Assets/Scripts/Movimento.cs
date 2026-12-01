using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movimento : MonoBehaviour
{
    public float magnitude;
    private bool x;
    private bool y;
    private bool z;
 
    // Start is called before the first frame update
    void Start()
    {
        while (!x && !y && !z)
        {
            x = (Random.value > 0.5);
            y = (Random.value > 0.5);
            z = (Random.value > 0.5);
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (x) { 
        gameObject.transform.Translate
                    (Vector3.right * (Mathf.Cos(Time.timeSinceLevelLoad)) * magnitude * Time.deltaTime, Space.World);
        }
        if (y)
        {
            gameObject.transform.Translate
                        (Vector3.up * (Mathf.Cos(Time.timeSinceLevelLoad)) * magnitude * Time.deltaTime, Space.World);
        }
        if (z)
        {
            gameObject.transform.Translate
                        (Vector3.back * (Mathf.Cos(Time.timeSinceLevelLoad)) * magnitude * Time.deltaTime, Space.World);
        }
    }
}
