using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using UnityEngine;
using UnityEngine.UI;

public class Statistics : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject buildingsMenu;
    public GameObject linePrefab;

    string currentLine = null;
    string previousLine = null;

    //public GameObject
    public static Statistics Instance { get; private set; }

    void Awake()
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
        for (int i = 0; i < http.Instance.currentUser.buildings.Count; i++)
        {
            StartCoroutine(http.Instance.GetBuildings("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                http.Instance.currentUser.buildings[i], buildingsMenu.transform, null, MenuButtons.Instance.buildingPanel, i, 0, true, null, true));
        }
        // GameObject prefab, int index, int userIndex, bool user, List<string> buildingNames
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowUserStats(string building)
    {
        int childCount = buildingsMenu.transform.childCount;

        for (int i = childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(buildingsMenu.transform.GetChild(i).gameObject);
        }

        var info = new DirectoryInfo(Application.persistentDataPath);
        var fileInfo = info.GetFiles();
        int index = 0;

        foreach (FileInfo file in fileInfo)
        {
            if (file.Name.StartsWith(building))
            {
                GameObject buildingButton = GameObject.Instantiate(MenuButtons.Instance.buildingPanel, new Vector3(0, 0, 0), Quaternion.identity, buildingsMenu.transform);
                buildingButton.transform.localPosition = new Vector3(190, -20 - index * 30, 0);
                buildingButton.transform.GetChild(0).GetComponent<Text>().text = file.Name;
                buildingButton.transform.GetChild(1).GetComponent<Text>().text = file.Name;
                string buildingId = building;
                string fileName = file.Name;

                buildingButton.transform.GetComponent<Button>().onClick.AddListener(delegate
                {
                    StartCoroutine(LoadBuildingStatistics(building, fileName));
                });

                buildingButton.transform.GetChild(2).gameObject.SetActive(false);
                buildingButton.transform.GetChild(3).gameObject.SetActive(false);
                buildingButton.transform.GetChild(4).gameObject.SetActive(false);
                index += 1;
            }
        }
    }

    public IEnumerator LoadBuildingStatistics(string building, string fileName)
    {
        mainMenu.SetActive(false);
        MenuButtons.Instance.building.SetActive(true);
        MenuButtons.Instance.ground.SetActive(true);
        QuestBuilding.Instance.floorSelector.gameObject.transform.parent.gameObject.SetActive(true);

        yield return StartCoroutine(http.Instance.GetBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", building, false, true));

        FileInfo theSourceFile = new FileInfo(Application.persistentDataPath + "/" + fileName);
        StreamReader reader = theSourceFile.OpenText();

        do
        {
            currentLine = reader.ReadLine();
            
            if (previousLine != null && currentLine != null)
            {
                if (int.Parse(currentLine.Split(",")[1]) == int.Parse(previousLine.Split(",")[1]))
                {
                    GameObject line = Instantiate(linePrefab);
                    line.transform.position = new Vector3(float.Parse(currentLine.Split(",")[2]) + (float.Parse(previousLine.Split(",")[2]) - float.Parse(currentLine.Split(",")[2])) / 2,
                        1.0f, float.Parse(currentLine.Split(",")[3]) + (float.Parse(previousLine.Split(",")[3]) - float.Parse(currentLine.Split(",")[3])) / 2);
                    GameObject aux = new GameObject();
                    aux.transform.position = new Vector3(float.Parse(currentLine.Split(",")[2]), 1.0f, float.Parse(currentLine.Split(",")[3]));
                    GameObject aux2 = new GameObject();
                    aux2.transform.position = new Vector3(float.Parse(previousLine.Split(",")[2]), 1.0f, float.Parse(previousLine.Split(",")[3]));
                    line.transform.LookAt(aux.transform.transform);
                    line.transform.localScale = new Vector3(0.5f, 0.5f, Vector3.Distance(aux.transform.position, aux2.transform.position));
                    Destroy(aux);
                    Destroy(aux2);

                    QuestBuilding.Instance.floors[int.Parse(currentLine.Split(",")[1])].journey.Add(line);
                }
            }

            previousLine = currentLine;
            Debug.Log(currentLine);
        } while (currentLine != null);
    }
}
