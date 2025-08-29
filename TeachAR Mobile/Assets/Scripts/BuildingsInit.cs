using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class BuildingsInit : MonoBehaviour
{
    public static BuildingsInit Instance { get; private set; }
    public GameObject building;
    public GameObject buildingList;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        http.Instance.buildings.documents.Clear();

        for (int i = 0; i < http.Instance.currentUser.buildings.Count; i++)
        {
            StartCoroutine(http.Instance.GetBuildings("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                http.Instance.currentUser.buildings[i], i, true));
        }
    }

    public void GetBuilding(string id)
    {
        Debug.Log(id);
        StartCoroutine(http.Instance.GetBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", id));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
