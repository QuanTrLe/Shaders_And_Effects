using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinny : MonoBehaviour
{
    public float spinSpeed = 0.05f;
    private Transform currentTransform;
    
    // Start is called before the first frame update
    void Start()
    {
        currentTransform = this.gameObject.transform;    
    }

    // Update is called once per frame
    void Update()
    {
        float newRotation = currentTransform.eulerAngles.y + spinSpeed;
        Mathf.Repeat(newRotation, 360);

        currentTransform.eulerAngles = new Vector3(
            currentTransform.eulerAngles.x,
            newRotation,
            currentTransform.eulerAngles.z
        );
    }
}
