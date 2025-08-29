using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class test : MonoBehaviour
{
    public GameObject testPrefab;
    public bool draw = true;
    public GameObject line2;
    public Vector3 target;
    public static test Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //LineRenderer lineRenderer = gameObject.transform.GetComponent<LineRenderer>();
        //lineRenderer.SetVertexCount(2);
        //lineRenderer.SetPosition(0, UserMovement.Instance.user.transform.position);
        //lineRenderer.SetPosition(1, UserMovement.Instance.user.transform.right * 20 + UserMovement.Instance.user.transform.position);

        //LineRenderer lineRenderer2 = line2.transform.GetComponent<LineRenderer>();
        //lineRenderer2.SetVertexCount(2);
        //lineRenderer2.SetPosition(0, UserMovement.Instance.user.transform.position);
        //lineRenderer2.SetPosition(1, target * 20 + UserMovement.Instance.user.transform.position);

    }
}
