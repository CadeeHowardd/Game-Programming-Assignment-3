using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartupTest : MonoBehaviour
{
    void Awake()
    {
        Debug.Log("Awake called on " + gameObject.name);
    }
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("start called on " + gameObject.name);
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Update running on " + gameObject.name);
    }
}
