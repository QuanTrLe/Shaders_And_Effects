using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinny : MonoBehaviour
{
    public float spinSpeed = 0.05f;
    private GameObject currentGameObject;
    
    // Start is called before the first frame update
    void Start()
    {
        currentGameObject = this.gameObject;    
    }

    // Update is called once per frame
    void Update()
    {
        float newRotation = currentGameObject.transform.eulerAngles.y + spinSpeed;
        Mathf.Repeat(newRotation, 360);
        currentGameObject.transform.eulerAngles = new Vector3(
            currentGameObject.transform.eulerAngles.x,
            newRotation,
            currentGameObject.transform.eulerAngles.z
        );
    }
}
