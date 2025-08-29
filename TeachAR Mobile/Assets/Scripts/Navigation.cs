using System.Collections.Generic;
using TMPro;
using System.Collections;
using UnityEngine;
using System.IO;
using Unity.IO.LowLevel.Unsafe;
using System;

public class Navigation : MonoBehaviour
{
    public static Navigation Instance { get; private set; }
    public string destination;
    public int destinationFloor;
    public int destinationNode = -1;
    public int currentParent = -1;
    public int currentPosition = -1;
    public int targetId = -1;
    public int floor = 100;
    public float climbing = 0.0f;
    public float angle = 0.0f;
    public bool firstFloor = true;
    public string currentDirection = "";
    public string previousDirection = "";
    public bool end = true;
    public bool reachFloor = false;
    public Graph graph = new Graph();
    public List<GameObject> graphEdges = new List<GameObject>();
    public GameObject direction;
    bool beginStairs = true;
    Vector3 stairsEnd = new Vector3(0, 0, 0);
    DateTime start;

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
        destination = null;
        destinationFloor = -1;
        end = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (end == false)
        {
            if (climbing > 0.0f)
            {
                if (beginStairs == true)
                {
                    Vector3 stairsBegin1 = new Vector3(graph.graphList[targetId].position.x, 0.0f, graph.graphList[targetId].position.y) +
                    graph.graphList[targetId].length / 2 * (graph.graphList[targetId].mesh.transform.localRotation * Vector3.right);
                    float distance1 = Vector2.Distance(new Vector2(stairsBegin1.x, stairsBegin1.z),
                                 new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z));

                    Vector3 stairsBegin2 = new Vector3(graph.graphList[targetId].position.x, 0.0f, graph.graphList[targetId].position.y) -
                        graph.graphList[targetId].length / 2 * (graph.graphList[targetId].mesh.transform.localRotation * Vector3.right);
                    float distance2 = Vector2.Distance(new Vector2(stairsBegin2.x, stairsBegin2.z),
                                 new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z));

                    float distance = distance1;

                    if (distance2 < distance1)
                    {
                        distance = distance2;
                    }

                    if (distance < 5.0f)
                    {
                        beginStairs = false;

                        if (distance == distance1)
                        {
                            stairsEnd = stairsBegin2;
                        }
                        else
                        {
                            stairsEnd = stairsBegin1;
                        }
                    }
                }
                else
                {
                    //Vector3 stairsEnd1 = new Vector3(graph.graphList[targetId].position.x, 0.0f, graph.graphList[targetId].position.y) -
                    //    graph.graphList[targetId].length / 2 * (graph.graphList[targetId].mesh.transform.localRotation * Vector3.right);
                    //float distance1 = Vector2.Distance(new Vector2(stairsEnd1.x, stairsEnd1.z),
                    //             new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z));

                    //Vector3 stairsEnd2 = new Vector3(graph.graphList[targetId].position.x, 0.0f, graph.graphList[targetId].position.y) +
                    //    graph.graphList[targetId].length / 2 * (graph.graphList[targetId].mesh.transform.localRotation * Vector3.right);
                    //float distance2 = Vector2.Distance(new Vector2(stairsEnd2.x, stairsEnd2.z),
                    //             new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z));

                    //float distance = distance1;

                    //if (distance2 > distance1)
                    //{
                    //    distance = distance2;
                    //}
                    //Debug.Log($"{distance} {distance1} {distance2}");
                    float distance = Vector2.Distance(new Vector2(stairsEnd.x, stairsEnd.z),
                        new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z));

                    if (distance < 10.0f)
                    {
                        climbing = 0.0f;
                        //UserMovement.Instance.displacement += graph.graphList[targetId].length / 2 * graph.graphList[targetId].mesh.transform.right;
                        //Building.Instance.DrawNewFloor(floor);
                        floor = 100;
                        direction.SetActive(true);
                        //currentParent += 1;
                        //targetId = graph.path[currentParent];
                        //currentPosition = targetId;
                    }
                }
            }
            else
            {
                if (reachFloor == false)
                {
                    ComputeGuidance();
                    direction.transform.localRotation = Quaternion.Euler(0.0f, 180.0f + angle, 0.0f);
                }
            }
        }
    }

    public void SetDestination(string destination, int destinationFloor, string name)
    {
        MenuButtons.Instance.searchMenu.SetActive(false);
        MenuButtons.Instance.searchButton.SetActive(true);
        this.destination = destination;
        this.destinationFloor = destinationFloor;
        end = false;
        AddCurrentPositionToGraph();
        ComputeRoute();
        direction.SetActive(true);

        string fileName = Application.persistentDataPath + "/" + http.Instance.currentUser._id + "_" + InfoLogger.Instance.fileStamp + "_navigation.csv";

        if (!File.Exists(fileName))
        {
            using (StreamWriter sw = File.CreateText(fileName))
            {
                start = DateTime.Now;
                string line = $"{name},{start}";
                sw.WriteLine(line);
                sw.Flush();
                sw.Close();
            }
        }
        else
        {
            using (StreamWriter sw = File.AppendText(fileName))
            {
                start = DateTime.Now;
                string line = $"{name},{start}";
                sw.WriteLine(line);
                sw.Flush();
                sw.Close();
            }
        }
    }

    public void AddCurrentPositionToGraph()
    {
        float minDistance = -1;
        int currentNode = -1;
        //graph.PrintGraph();
        //Debug.Log("===================================");
        graph.CreateGraph();
        //graph.PrintGraph();
        for (int i = 0; i < graph.graphList.Count; i++)
        {
            if (graph.graphList[i].floor == Building.Instance.floors[Building.Instance.currentFloor].level)
            {
                float distance = Vector2.Distance(new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z), graph.graphList[i].position);
                
                if (minDistance == -1)
                {
                    minDistance = distance;
                    currentNode = i;
                }
                else
                {
                    if (minDistance > distance)
                    {
                        minDistance = distance;
                        currentNode = i;
                    }
                }
            }
        }

        GameObject nodeInstance = Instantiate(Building.Instance.nodePrefab, Building.Instance.world.transform);
        nodeInstance.transform.position = UserMovement.Instance.OrthoGraphicCamera.transform.position;
        currentPosition = graph.AddNode(new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z), "Initial Position", Building.Instance.currentFloor, 0.0f, nodeInstance);

        graph.AddEdge(currentNode, currentPosition);
        graph.AddEdge(currentPosition, currentNode);
        graph.PrintGraph();
    }

    public void ComputeRoute()
    {
        destinationNode = -1;

        for (int i = 0; i < graph.graphList.Count; i++)
        {
            if (graph.graphList[i].name == destination && graph.graphList[i].floor == destinationFloor)
            {
                destinationNode = i;
                break;
            }
        }

        graph.Dijkstra(currentPosition, destinationNode, true);
        currentParent = 0;

        //Debug.Log("Path");
        //for (int i = 0; i < graph.path.Count; i++)
        //{
        //    Debug.Log(graph.path[i]);
        //}
    }

    public void ComputeGuidance()
    {
        if (end == false)
        {
            /* Update current checkpoint */
            if (currentPosition == graph.path[currentParent])
            {
                //previousDirection = "try again";
                direction.SetActive(true);
                MenuButtons.Instance.info.SetActive(false);
                currentParent += 1;
                targetId = graph.path[currentParent];

                if (firstFloor == false)
                {
                    currentParent += 1;
                    targetId = graph.path[currentParent];
                    firstFloor = true;
                }
            }

            /* Compute distance and direction movement */
            float distance = Vector2.Distance(graph.graphList[targetId].position,
                             new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z));

            GameObject aux = new GameObject();
            aux.transform.SetParent(Building.Instance.world.transform);
            aux.transform.localPosition = new Vector3(graph.graphList[targetId].position.x, 1, graph.graphList[targetId].position.y);
            Vector3 targetDir = aux.transform.position - 
                                new Vector3(UserMovement.Instance.OrthoGraphicCamera.transform.position.x, Building.Instance.world.transform.position.y + 1, UserMovement.Instance.OrthoGraphicCamera.transform.position.z);
            Destroy(aux);
            Vector3 forward = UserMovement.Instance.user.transform.right;
            angle = Vector3.SignedAngle(forward, targetDir, Vector3.up);
            float error = 30.0f;

            if (graph.graphList[targetId].name.Contains("Stairs"))
            {
                Vector3 stairsBegin = new Vector3(graph.graphList[targetId].position.x, 0.0f, graph.graphList[targetId].position.y) +
                    graph.graphList[targetId].length / 2 * (graph.graphList[targetId].mesh.transform.localRotation * Vector3.right);
                distance = Vector2.Distance(new Vector2(stairsBegin.x, stairsBegin.z),
                             new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z));
                Vector3 stairsBegin1 = new Vector3(graph.graphList[targetId].position.x, 0.0f, graph.graphList[targetId].position.y) +
                    graph.graphList[targetId].length / 2 * (graph.graphList[targetId].mesh.transform.localRotation * Vector3.right);
                float distance1 = Vector2.Distance(new Vector2(stairsBegin1.x, stairsBegin1.z),
                             new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z));

                Vector3 stairsBegin2 = new Vector3(graph.graphList[targetId].position.x, 0.0f, graph.graphList[targetId].position.y) -
                    graph.graphList[targetId].length / 2 * (graph.graphList[targetId].mesh.transform.localRotation * Vector3.right);
                float distance2 = Vector2.Distance(new Vector2(stairsBegin2.x, stairsBegin2.z),
                             new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z));

                distance = distance1;

                if (distance2 < distance1)
                {
                    distance = distance2;
                }

                //error = 5.0f;
            }

            // TODO Mai am nevoie de notificare pentru usi?
            //if (distance < 2.0f)
            //{
            //    message += CheckDoors();
            //}

            //if (message != "")
            //{
            //    //previousDirection = "try again";
            //}

            /* Check if destination was reached */
            if (distance < error)
            {
                currentPosition = targetId;

                if (currentPosition == destinationNode)
                {
                    StartCoroutine(DisplayMessage("Destination reached"));
                    direction.SetActive(false);
                    end = true;
                    graph.path.Clear();
                    string fileName = Application.persistentDataPath + "/" + http.Instance.currentUser._id + "_" + InfoLogger.Instance.fileStamp + "_navigation.csv";

                    using (StreamWriter sw = File.AppendText(fileName))
                    {
                        DateTime end = DateTime.Now;
                        string line = $"{end}, {(end - start).TotalSeconds}";
                        sw.WriteLine(line);
                        sw.Flush();
                        sw.Close();
                    }
                }

                /* Change floor if taking the elevator */
                //if (firstFloor == true)
                //{
                    
                //    firstFloor = false;
                //}

                /* Check elevator */
                CheckElevator();

                /* Check stairs */
                CheckStairs(distance);
            }
            else
            {
                // TODO nu cred ca imi trebuie
                /* Prepare direction message */
                //distance = Mathf.Round(distance * 100f) / 100f;

                //if (previousDirection != "try again")
                //{
                //    previousDirection = currentDirection;
                //}

                //TODO draw arrow
                //currentDirection = GetEightDirections(angle);
                //message += "Walk " + currentDirection + " for " + NumberToWords.ConvertAmount(distance) + " meters. ";
            }
        }
            // TODO nu cred ca am nevoie
            //if (directionMessage == false && PlayerPrefs.GetInt("announcements") != 3)
            //{
            //    if ((PlayerPrefs.GetInt("announcements") == 0 && message != "") ||
            //        (PlayerPrefs.GetInt("announcements") == 1 && message != "" && previousDirection != currentDirection) ||
            //        (PlayerPrefs.GetInt("announcements") == 1 && message != "" && tapCount == 1) ||
            //        (PlayerPrefs.GetInt("announcements") == 2 && message != ""))
            //    {
            //        Debug.Log(message);
            //        tts.Speak(message);
            //        directionMessage = true;
            //        previousDirection = currentDirection;
            //    }
            //}
    }

    public IEnumerator DisplayMessage(string message)
    {
        MenuButtons.Instance.info.transform.GetChild(0).GetComponent<TMP_Text>().text = message;
        MenuButtons.Instance.info.SetActive(true);
        yield return new WaitForSeconds(3.0f);
        MenuButtons.Instance.info.SetActive(false);
    }

    string CheckDoors()
    {
        if (graph.graphList[targetId].name.Contains("Door"))
        {
            return "Make sure the door is opened. ";
        }
        return "";
    }

    void CheckElevator()
    {
        if (graph.graphList[targetId].name.Contains("Elevator"))
        {
            if (graph.graphList[targetId].floor != graph.graphList[graph.path[currentParent + 1]].floor)
            {
                reachFloor = true;
                floor = graph.graphList[graph.path[currentParent + 1]].floor;
                MenuButtons.Instance.info.transform.GetChild(0).GetComponent<TMP_Text>().text = "Go to floor " + floor.ToString();
                MenuButtons.Instance.info.SetActive(true);
                direction.SetActive(false);
            }
        }
    }

    void CheckStairs(float distance)
    {
        if (graph.graphList[targetId].name.Contains("Stairs"))
        {
            if (graph.graphList[targetId].floor < graph.graphList[graph.path[currentParent + 1]].floor)
            {
                climbing = graph.graphList[targetId].length;
                beginStairs = true;
                MenuButtons.Instance.info.transform.GetChild(0).GetComponent<TMP_Text>().text = "Go up!";
                MenuButtons.Instance.info.SetActive(true);
                currentParent += 1;
                targetId = graph.path[currentParent];
                currentPosition = targetId;
                direction.SetActive(false);
                floor = graph.graphList[graph.path[currentParent + 1]].floor;
            }
            else
            {
                if (graph.graphList[targetId].floor > graph.graphList[graph.path[currentParent + 1]].floor)
                {
                    climbing = graph.graphList[targetId].length;
                    beginStairs = true;
                    MenuButtons.Instance.info.transform.GetChild(0).GetComponent<TMP_Text>().text = "Go down!";
                    MenuButtons.Instance.info.SetActive(true);
                    currentParent += 1;
                    targetId = graph.path[currentParent];
                    currentPosition = targetId;
                    direction.SetActive(false);
                    floor = graph.graphList[graph.path[currentParent + 1]].floor;
                }
                //else
                //{
                //    MenuButtons.Instance.info.transform.GetChild(0).GetComponent<TMP_Text>().text = "Take the stairs!";
                //    MenuButtons.Instance.info.SetActive(true);
                //    direction.SetActive(false);
                //}
            }

        }
    }
}
