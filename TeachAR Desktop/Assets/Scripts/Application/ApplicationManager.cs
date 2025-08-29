using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System;
using TMPro;
using System.Collections;
using System.Reflection;

public class ApplicationManager : MonoBehaviour
{
    public GameObject groundFloor;
    public GameObject generationModeBar;
    public GameObject buildingModeBar;
    public GameObject behaviorsModeBar;
    public GameObject simulationModeBar;
    public GameObject defineRolesPanel;
    public GameObject placeObjectsPanel;
    public GameObject defineAgentsPanel;
    public GameObject defineBehaviorPanel;
    public GameObject selectedNodeAttributesPanel;
    public GameObject buildingsContainer;
    public GameObject itemCategoriesContainer;
    public GameObject behaviorRolesContainer;
    public GameObject agentListContainer;
    public GameObject saveLoadPanel;
    public GameObject saveLoadContainer;
    public GameObject saveLoadButton;
    public Text saveLoadTitle;
    public InputField saveLoadInputField;
    public GameObject saveLoadLabel;
    public GameObject saveLoadConfirm;
    public GameObject saveLoadCancel;

    public Button generationModeButton;
    public Button buildingModeButton;
    public Button behaviorModeButton;
    public Button simulationModeButton;

    public Button drawTransitionButton;
    public Button drawTransitionTrueButton;
    public Button drawTransitionFalseButton;

    public Text timeText;
    public Text fpsText;

    public Dropdown itemCategoryDropdown;
    public Text categoryItem;

    public Dropdown targetItemDropdown;
    public InputField activityDurationField;

    public GameObject junctionPrefab;
    public GameObject linkPrefab;
    public GameObject wallPrefab;
    public GameObject edgePrefab;
    public GameObject windowPrefab;
    public GameObject doorPrefab;
    public GameObject linePrefab;
    public GameObject behaviorNodePrefab;
    public GameObject behaviorTransitionPrefab;
    public GameObject agentPrefab;
    public GameObject stairsPrefab;
    public GameObject elevatorPrefab;
    public GameObject controlPointPrefab;
    public GameObject interestPointPrefab;
    public GameObject fileButtonSavePrefab;
    public GameObject fileButtonLoadPrefab;
    public GameObject itemListButtons;
    public GameObject roleListButtons;
    public GameObject agentListButtons;

    public Sprite activityTransitionHeadSprite;
    public Sprite activityTransitionTailSprite;
    public Sprite decisionTransitionTrueHeadSprite;
    public Sprite decisionTransitionTrueTailSprite;
    public Sprite decisionTransitionFalseHeadSprite;
    public Sprite decisionTransitionFalseTailSprite;

    public Sprite startNodeSprite;
    public Sprite stopNodeSprite;
    public Sprite activityNodeSprite;
    public Sprite decisionNodeSprite;

    public Sprite sprite1;
    public Sprite sprite2;
    public Sprite sprite3;
    public Sprite sprite4;
    public Sprite sprite5;
    public Sprite sprite6;

    public Junction junctionPrev;
    public Junction junctionCurr;
    public Wall wallCurr;
    public Door doorCurr;
    public Window windowCurr;
    public Item itemCurr;
    public Edge edgeCurr;
    public ItemCategory itemCategoryCurr;
    public BehaviorRole behaviorRolePrev;
    public BehaviorRole behaviorRoleCurr;
    public BehaviorNode behaviorNodeCurr;

    public Material buildingGhostMaterial;
    public Material buildingNormalMaterial;
    public Material doorNormalMaterial;
    public Material windowNormalMaterial;
    public Material itemNormalMaterial;

    public List<Junction> junctions = new List<Junction>();
    public List<Wall> walls = new List<Wall>();
    public List<Door> doors = new List<Door>();
    public List<Window> windows = new List<Window>();
    public List<BehaviorRole> behaviorRoles = new List<BehaviorRole>();
    public List<ItemCategory> itemCategories = new List<ItemCategory>();
    public List<Sprite> itemCategorySprites = new List<Sprite>();
    public List<Line> lines = new List<Line>();
    public List<Edge> edges = new List<Edge>();
    public Graph graph = new Graph();

    public Dictionary<BehaviorTransitionType, Sprite> behaviorTransitionHeadSprites;
    public Dictionary<BehaviorTransitionType, Sprite> behaviorTransitionTailSprites;
    public Dictionary<BehaviorNodeType, Sprite> behaviorNodeSprites;

    public StreamWriter streamWriter;
    public TimeSpan timeSpan;
    public int timestamp;

    public Vector2 mousePositionWorld = Vector2.zero;

    public int elevatorCount = 0;
    public int stairsCount = 0;
    public int controlPointCount = 0;
    public int interestPointCount = 0;
    public bool reselect = false;
    public bool reselectPlacement = false;
    public Vector3 oldPosition = Vector3.zero;
    public Vector3 tempPosition = Vector3.zero;
    public Vector3 oldForward = Vector3.forward;
    public Quaternion oldRotation = Quaternion.identity;

    public Item nodeCurr = null;
    public bool drawGraph = false;
    public GameObject connectedComponentsPanel;
    public bool load = false;

    public static ApplicationManager Instance { get; private set; }

    public void UpdateItemListButtons()
    {
        //for (int i = 0; i < Instance.itemCategories.Count; i++)
        //{
        //    Instance.itemCategories[i].buttonsGameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -35f * i);
        //}
    }

    public void UpdateRoleListButtons()
    {
        for (int i = 0; i < Instance.behaviorRoles.Count; i++)
        {
            Instance.behaviorRoles[i].buttonsGameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -35f * i);
        }
    }

    public void UpdateAgentListButtons(BehaviorRole behaviorRole)
    {
        for (int i = 0; i < behaviorRole.agents.Count; i++)
        {
            behaviorRole.agents[i].buttonsGameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -35f * i);
        }
    }

    public void UpdateValidity()
    {
        foreach (BehaviorRole behaviorRole in behaviorRoles)
        {
            foreach (BehaviorNode behaviorNode in behaviorRole.behaviorNodes)
            {
                behaviorNode.UpdateValidity();
            }
        }
    }

    public static string[] hoverableEntities = new string[] { "BehaviorNode", "Link", "Window", "Door", "Junction", "Wall", "Elevator", "Stairs", "InterestPoint", "ControlPoint", "Ground" };
    public static string[] hoverableEntities2D = new string[] { "BehaviorNode", "BehaviorPanel" };

    void Start()
    {
        behaviorTransitionHeadSprites = new Dictionary<BehaviorTransitionType, Sprite>() {
            { BehaviorTransitionType.ACTIVITY_TRANSITION, Instance.activityTransitionHeadSprite },
            { BehaviorTransitionType.DECISION_TRANSITION_TRUE, Instance.decisionTransitionTrueHeadSprite },
            { BehaviorTransitionType.DECISION_TRANSITION_FALSE, Instance.decisionTransitionFalseHeadSprite },
        };

        behaviorTransitionTailSprites = new Dictionary<BehaviorTransitionType, Sprite>() {
            { BehaviorTransitionType.ACTIVITY_TRANSITION, Instance.activityTransitionTailSprite },
            { BehaviorTransitionType.DECISION_TRANSITION_TRUE, Instance.decisionTransitionTrueTailSprite },
            { BehaviorTransitionType.DECISION_TRANSITION_FALSE, Instance.decisionTransitionFalseTailSprite },
        };

        behaviorNodeSprites = new Dictionary<BehaviorNodeType, Sprite>() {
            { BehaviorNodeType.START_NODE, Instance.startNodeSprite },
            { BehaviorNodeType.STOP_NODE, Instance.stopNodeSprite },
            { BehaviorNodeType.ACTIVITY_NODE, Instance.activityNodeSprite },
            { BehaviorNodeType.DECISION_NODE, Instance.decisionNodeSprite }
        };

        itemCategorySprites.Add(sprite1);
        itemCategorySprites.Add(sprite2);
        itemCategorySprites.Add(sprite3);
        itemCategorySprites.Add(sprite4);

        itemCategoryDropdown.options.Add(new Dropdown.OptionData(sprite1));
        itemCategoryDropdown.options.Add(new Dropdown.OptionData(sprite2));
        itemCategoryDropdown.options.Add(new Dropdown.OptionData(sprite3));
        itemCategoryDropdown.options.Add(new Dropdown.OptionData(sprite4));

        _ = ApplicationState.Instance;

        //ApplicationManager.Instance.targetItemDropdown.options.Add(new Dropdown.OptionData("None"));
    }

    public bool startGeneration = false;

    void Update()
    {
        if (itemCategoryDropdown.value == 0)
        {
            categoryItem.text = "New Item";
        }
        else
        {
            if (itemCategoryDropdown.value == 1)
            {
                categoryItem.text = "Elevator";
            }
            else
            {
                if (itemCategoryDropdown.value == 2)
                {
                    categoryItem.text = "Stairs";
                }
                else
                {
                    if (itemCategoryDropdown.value == 3)
                    {
                        categoryItem.text = "Control Point";
                    }
                    else
                    {
                        categoryItem.text = "Interest Point";
                    }
                }
            }
        }

        if (startGeneration)
        {
            timeSpan = TimeSpan.FromSeconds(21600 + timestamp);

            timeText.text = "<b>" + timeSpan.ToString(@"hh\:mm") + "</b>:" + timeSpan.ToString(@"ss") + " <b>" + ((timeSpan.Hours < 12) ? "AM" : "PM") + "</b>";

            foreach (BehaviorRole role in ApplicationManager.Instance.behaviorRoles)
            {
                foreach (Agent agent in role.agents)
                {
                    agent.UpdateAgent();
                }
            }

            timestamp++;
        }
    }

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

    public void SaveNewBuilding(string buildingName)
    {
        if (buildingName != "")
        {
            //if (http.Instance.currentBuildingId != "")
            //{
            //    FloorList.Instance.ClearFloors();
            //}

            // TODO e in else sau nu
            if (FloorList.Instance.floors.Count == 1)
            {
                FloorList.Instance.ResetMap(-1, 0);
            }
            else
            {
                if (FloorList.Instance.floors.Count != 0)
                {
                    FloorList.Instance.ResetMap(FloorList.Instance.edit, 0);
                    FloorList.Instance.ResetMap(0, FloorList.Instance.edit);
                }
            }

            StartCoroutine(http.Instance.AddBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", buildingName, FloorList.Instance.floors.Count));
        }
        else
        {
            StartCoroutine(Error("Please write down a name!"));
        }
    }

    public void SaveConfiguration(string fileName)
    {
        if (fileName.Length < 4)
        {
            LogMessage.LogError("File name is too short.");
        }

        if (FloorList.Instance.floors.Count == 1)
        {
            FloorList.Instance.ResetMap(-1, 0);
        }
        else
        {
            FloorList.Instance.ResetMap(FloorList.Instance.edit, 0);
            FloorList.Instance.ResetMap(0, FloorList.Instance.edit);
        }

        List<string> writeData = new List<string>();

        writeData.Add("TeachAR configuration file - schema version 2024.08.08/15:15");
        writeData.Add(FloorList.Instance.floors.Count.ToString());

        for (int i = 0; i < FloorList.Instance.floors.Count; i++)
        {
            foreach (Wall wall in FloorList.Instance.floors[i].walls)
            {
                Debug.Log($"{wall.junctionOne.id} {wall.junctionTwo.id}");
            }

            File.WriteAllBytes(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + 
                "\\TeachAR\\" + fileName.Split('.')[0] + i.ToString() + ".png", FloorList.Instance.floors[i].map.EncodeToPNG());
            writeData.Add(i.ToString() + "," + FloorList.Instance.floors[i].mapPosition.x + "," + FloorList.Instance.floors[i].mapPosition.y + "," + FloorList.Instance.floors[i].mapPosition.z + "," +
                          FloorList.Instance.floors[i].mapRotation.x + "," + FloorList.Instance.floors[i].mapRotation.y + "," + FloorList.Instance.floors[i].mapRotation.z + "," +
                          FloorList.Instance.floors[i].mapRotation.w + "," + FloorList.Instance.floors[i].dimensionWidth + "," + FloorList.Instance.floors[i].dimensionHeight + "," + 
                          FloorList.Instance.floors[i].level + "," + FloorList.Instance.floors[i].height + "," + FloorList.Instance.floors[i].mapPath);

            SaveJunctions(writeData, i);
            SaveWalls(writeData, i);
            SaveDoors(writeData, i);
            SaveWindows(writeData, i);
            SaveItems(writeData, i);
            SaveGraph(writeData, i);
        }

        string directioryPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "\\TeachAR";

        if (!Directory.Exists(directioryPath))
        {
            Directory.CreateDirectory(directioryPath);
        }

        string path = directioryPath + "\\" + fileName;

        if (writeData.Count > 0)
        {
            File.WriteAllLines(path, writeData);
        }

        StartCoroutine(http.Instance.AddBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", fileName, FloorList.Instance.floors.Count));
    }

    public void LoadMenu()
    {
        for (int i = 0; i < http.Instance.currentUser.buildings.Count; i++)
        {
            StartCoroutine(http.Instance.GetBuildings("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", 
                http.Instance.currentUser.buildings[i], saveLoadContainer.transform, null, fileButtonLoadPrefab, i, 0, false, null, false));
        }
        //StartCoroutine(http.Instance.GetBuildings("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", null));
    }

    public void UpdateBuildingName(Text nameView, string newName)
    {
        if (FloorList.Instance.floors.Count == 1)
        {
            FloorList.Instance.ResetMap(-1, 0);
        }
        else
        {
            FloorList.Instance.ResetMap(FloorList.Instance.edit, 0);
            FloorList.Instance.ResetMap(0, FloorList.Instance.edit);
        }

        nameView.text = newName;
    }

    public void DeleteBuilding(string id, GameObject building)
    {
        StartCoroutine(http.Instance.DeleteBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", id, building));
    }

    public void UpdateBuilding(string id, string name)
    {
        if (FloorList.Instance.floors.Count == 1)
        {
            FloorList.Instance.ResetMap(-1, 0);
        }
        else
        {
            FloorList.Instance.ResetMap(FloorList.Instance.edit, 0);
            FloorList.Instance.ResetMap(0, FloorList.Instance.edit);
        }

        StartCoroutine(http.Instance.UpdateBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", id, name, true));
    }

    public void LoadBuilding(string id)
    {
        StartCoroutine(http.Instance.GetBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", id, false, false));
    }

    public void LoadConfiguration(string fileName)
    {
        if (fileName.Length < 4)
        {
            LogMessage.LogError("File name is too short.");
        }

        FloorList.Instance.ClearFloors();
        string directioryPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "\\TeachAR";

        string path = directioryPath + "\\" + fileName;

        string[] readData = File.ReadAllLines(path);

        int currentLineIndex = 1;
        int floorCount = int.Parse(readData[currentLineIndex]);

        ApplicationManager.Instance.graph.DestroyGraph();
        ApplicationManager.Instance.graph.graphList.Clear();
        ApplicationManager.Instance.graph.nodeNumber = 0;
        load = true;

        for (int i = 0; i < floorCount; i++)
        {
            currentLineIndex++;
            string[] currentLineContent = readData[currentLineIndex].Split(',');

            FloorList.Instance.AddLevel();
            FloorList.Instance.floors[i].mapPosition = new Vector3(float.Parse(currentLineContent[1]), float.Parse(currentLineContent[2]), float.Parse(currentLineContent[3]));
            FloorList.Instance.floors[i].mapRotation = new Quaternion(float.Parse(currentLineContent[4]), float.Parse(currentLineContent[5]), float.Parse(currentLineContent[6]), float.Parse(currentLineContent[7]));
            FloorList.Instance.floors[i].dimensionWidth = float.Parse(currentLineContent[8]);
            FloorList.Instance.floors[i].dimensionHeight = float.Parse(currentLineContent[9]);
            FloorList.Instance.floors[i].level = int.Parse(currentLineContent[10]);
            FloorList.Instance.floors[i].height = float.Parse(currentLineContent[11]);
            FloorList.Instance.floors[i].mapPath = currentLineContent[12];

            currentLineIndex++;
            currentLineContent = readData[currentLineIndex].Split(',');
            
            FloorList.Instance.floors[i].map = new Texture2D(1, 1);
            FloorList.Instance.floors[i].map.LoadImage(File.ReadAllBytes(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) +
                "\\TeachAR\\" + fileName.Split('.')[0] + i.ToString() + ".png"));
            Renderer renderer = FloorList.Instance.ground.GetComponent<Renderer>();
            renderer.material.SetTexture("_MainTex", FloorList.Instance.floors[i].map);


            FloorList.Instance.ground.transform.localScale = new Vector3(FloorList.Instance.floors[i].dimensionWidth,
                FloorList.Instance.ground.transform.localScale.y, FloorList.Instance.floors[i].dimensionHeight);
            FloorList.Instance.ground.transform.position = FloorList.Instance.floors[i].mapPosition;
            FloorList.Instance.ground.transform.rotation = FloorList.Instance.floors[i].mapRotation;

            FloorList.Instance.floors[i].editPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().text = FloorList.Instance.floors[i].level.ToString();
            FloorList.Instance.floors[i].editPanel.transform.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>().text = FloorList.Instance.floors[i].height.ToString();
            FloorList.Instance.floors[i].viewPanel.transform.Find("FloorNumberLabel").gameObject.GetComponent<TMP_Text>().text = "Floor number: " + FloorList.Instance.floors[i].level.ToString();
            FloorList.Instance.floors[i].viewPanel.transform.Find("FloorHeightLabel").gameObject.GetComponent<TMP_Text>().text = "Floor height: " + FloorList.Instance.floors[i].height.ToString();

            //currentLineIndex = LoadJunctions(readData, currentLineIndex);
            //currentLineIndex = LoadWalls(readData, currentLineIndex);
            //currentLineIndex = LoadDoors(readData, currentLineIndex);
            //currentLineIndex = LoadWindows(readData, currentLineIndex);
            //currentLineIndex = LoadItems(readData, currentLineIndex);
            //currentLineIndex = LoadGraph(readData, currentLineIndex);
            currentLineIndex += 5;
        }

        ApplicationManager.Instance.graph.DestroyGraph();
        int previous = floorCount - 1;

        for (int i = 0; i < floorCount; i++)
        {
            FloorList.Instance.ResetMap(previous, i);
            ApplicationManager.Instance.graph.CreateGraph();
            previous = i;
        }

        FloorList.Instance.EditLevel(0);
        load = false;
    }

    public void SaveJunctions(List<string> writeData, int count)
    {
        writeData.Add(FloorList.Instance.floors[count].junctions.Count + ",-----JUNCTIONS-----");

        int id = 0;

        foreach (Junction junction in FloorList.Instance.floors[count].junctions)
        {
            junction.id = id;
            id++;
            
            writeData.Add(junction.position.x + "," + junction.position.y + "," + junction.rotationAngle + "," + junction.isLink);
        }
    }

    public void SaveWalls(List<string> writeData, int count)
    {
        writeData.Add(FloorList.Instance.floors[count].walls.Count + ",-----WALLS-----");

        foreach (Wall wall in FloorList.Instance.floors[count].walls)
        {
            writeData.Add(wall.junctionOne.id + "," + wall.junctionTwo.id);
        }
    }

    public void SaveDoors(List<string> writeData, int count)
    {
        writeData.Add(FloorList.Instance.floors[count].doors.Count + ",-----DOORS-----");

        foreach (Door door in FloorList.Instance.floors[count].doors)
        {
            writeData.Add(door.position.x + "," + door.position.y + "," + door.rotationAngle + "," + door.width + "," +
                door.info.title + "," + door.info.description + "," + door.info.audio + "," + door.info.video + "," + 
                door.info.images.Count + "," + door.info.obj.Count + "," + door.info.mtl + "," + door.info.png);

            foreach (string image in door.info.images)
            {
                writeData.Add(image);
            }

            foreach (string obj in door.info.obj)
            {
                writeData.Add(obj);
            }

            foreach (string mtl in door.info.mtl)
            {
                writeData.Add(mtl);
            }

            foreach (List<string> png in door.info.png)
            {
                writeData.Add(png.Count.ToString());

                foreach (string img in png)
                {
                    writeData.Add(img);
                }
            }
        }
    }

    public void SaveWindows(List<string> writeData, int count)
    {
        writeData.Add(FloorList.Instance.floors[count].windows.Count + ",-----WINDOWS-----");

        foreach (Window window in FloorList.Instance.floors[count].windows)
        {
            writeData.Add(window.position.x + "," + window.position.y + "," + window.rotationAngle + "," + window.width);
        }
    }

    public void SaveItems(List<string> writeData, int count)
    {
        writeData.Add(FloorList.Instance.floors[count].items.Count + ",-----ITEMS-----");

        int id = 0;

        foreach (ItemCategory itemCategory in FloorList.Instance.floors[count].items)
        {
            itemCategory.id = id;
            id++;

            writeData.Add(itemCategory.id + "," + itemCategory.itemCategoryName + "," + itemCategory.spriteId + "," + itemCategory.items.Count);

            foreach (Item item in itemCategory.items)
            {
                writeData.Add(item.position.x + "," + item.position.y + "," + item.rotation.x + "," + item.rotation.y + "," + item.rotation.z + "," + item.rotation.w + "," +
                    item.width + "," + item.length + "," + item.label + "," + item.floor + "," + item.connectionName + "," + item.connectionFloor + "," + item.info.title + "," +
                    item.info.description + "," + item.info.audio + "," + item.info.video + "," + item.info.images.Count + "," + item.info.obj.Count + "," + item.info.mtl + "," + item.info.png);

                foreach (string image in item.info.images)
                {
                    writeData.Add(image);
                }

                foreach (string obj in item.info.obj)
                {
                    writeData.Add(obj);
                }

                foreach (string mtl in item.info.mtl)
                {
                    writeData.Add(mtl);
                }

                foreach (List<string> png in item.info.png)
                {
                    writeData.Add(png.Count.ToString());

                    foreach (string img in png)
                    {
                        writeData.Add(img);
                    }
                }
            }
        }
    }

    public void SaveGraph(List<string> writeData, int count)
    {
        writeData.Add(FloorList.Instance.floors[count].edges.Count + ",-----EDGES-----");

        foreach (Edge edge in FloorList.Instance.floors[count].edges)
        {
            writeData.Add(edge.positionOne.x + "," + edge.positionOne.y + "," + edge.positionTwo.x + "," + edge.positionTwo.y + "," + edge.nameOne + "," + edge.nameTwo + "," + edge.floorOne + "," + edge.floorTwo);
        }
    }

    public void SaveRoles(List<string> writeData)
    {
        writeData.Add(Instance.behaviorRoles.Count + ",-----ROLES-----");

        foreach (BehaviorRole behaviorRole in Instance.behaviorRoles)
        {
            writeData.Add(behaviorRole.behaviorRoleName + "," + behaviorRole.behaviorNodes.Count + "," + behaviorRole.behaviorTransitions.Count + "," + behaviorRole.agents.Count);

            int id = 0;

            foreach (BehaviorNode node in behaviorRole.behaviorNodes)
            {
                node.id = id;
                id++;

                int targetItemId = (node.itemTarget == null) ? -1 : node.itemTarget.id;

                writeData.Add(node.id + "," + node.position.x + "," + node.position.y + "," + (int)node.type + "," + targetItemId + "," + node.activityDuration);
            }

            foreach (BehaviorTransition transition in behaviorRole.behaviorTransitions)
            {
                writeData.Add(transition.fromNode.id + "," + transition.toNode.id + "," + (int)transition.type);
            }

            foreach (Agent agent in behaviorRole.agents)
            {
                writeData.Add(agent.agentName);
            }
        }
    }

    public int LoadJunctions(string[] readData, int currentLineIndex)
    {
        currentLineIndex++;

        string[] currentLineContent = readData[currentLineIndex].Split(',');

        int junctionsCount = int.Parse(currentLineContent[0]);

        for (int i = 0; i < junctionsCount; i++)
        {
            currentLineIndex++;

            currentLineContent = readData[currentLineIndex].Split(',');

            Vector2 position = new Vector2(float.Parse(currentLineContent[0]), float.Parse(currentLineContent[1]));

            float rotationAngle = float.Parse(currentLineContent[2]);

            bool isLink = bool.Parse(currentLineContent[3]);

            //new Junction(position, rotationAngle, true, isLink);
        }

        return currentLineIndex;
    }

    public int LoadWalls(string[] readData, int currentLineIndex)
    {
        currentLineIndex++;

        string[] currentLineContent = readData[currentLineIndex].Split(',');

        int wallsCount = int.Parse(currentLineContent[0]);

        for (int i = 0; i < wallsCount; i++)
        {
            currentLineIndex++;

            currentLineContent = readData[currentLineIndex].Split(',');

            int idOne = int.Parse(currentLineContent[0]);
            int idTwo = int.Parse(currentLineContent[1]);

            //new Wall(ApplicationManager.Instance.junctions[idOne], ApplicationManager.Instance.junctions[idTwo], true);
        }

        return currentLineIndex;
    }

    public int LoadDoors(string[] readData, int currentLineIndex)
    {
        currentLineIndex++;

        string[] currentLineContent = readData[currentLineIndex].Split(',');

        int doorsCount = int.Parse(currentLineContent[0]);

        for (int i = 0; i < doorsCount; i++)
        {
            currentLineIndex++;

            currentLineContent = readData[currentLineIndex].Split(',');

            Vector2 position = new Vector2(float.Parse(currentLineContent[0]), float.Parse(currentLineContent[1]));

            float rotationAngle = float.Parse(currentLineContent[2]);
            float width = float.Parse(currentLineContent[3]);

            //new Door(position, rotationAngle, width, true);
        }

        return currentLineIndex;
    }

    public int LoadWindows(string[] readData, int currentLineIndex)
    {
        currentLineIndex++;

        string[] currentLineContent = readData[currentLineIndex].Split(',');

        int windowsCount = int.Parse(currentLineContent[0]);

        for (int i = 0; i < windowsCount; i++)
        {
            currentLineIndex++;

            currentLineContent = readData[currentLineIndex].Split(',');

            Vector2 position = new Vector2(float.Parse(currentLineContent[0]), float.Parse(currentLineContent[1]));

            float rotationAngle = float.Parse(currentLineContent[2]);
            float width = float.Parse(currentLineContent[3]);

            //new Window(position, rotationAngle, width, true);
        }

        return currentLineIndex;
    }

    public int LoadItems(string[] readData, int currentLineIndex)
    {
        currentLineIndex++;

        string[] currentLineContent = readData[currentLineIndex].Split(',');

        int itemCategoriesCount = int.Parse(currentLineContent[0]);

        for (int i = 0; i < itemCategoriesCount; i++)
        {
            currentLineIndex++;

            currentLineContent = readData[currentLineIndex].Split(',');

            int itemCategoryId = int.Parse(currentLineContent[0]);
            string itemCategoryName = currentLineContent[1];
            Sprite sprite = ApplicationManager.Instance.itemCategorySprites[int.Parse(currentLineContent[2])];
            int itemsCount = int.Parse(currentLineContent[3]);

            ItemCategory itemCategory = new ItemCategory(itemCategoryName, sprite, ApplicationManager.Instance.itemCategorySprites.IndexOf(sprite), "");
            itemCategory.id = itemCategoryId;

            for (int j = 0; j < itemsCount; j++)
            {
                currentLineIndex++;

                currentLineContent = readData[currentLineIndex].Split(',');

                Vector2 position = new Vector2(float.Parse(currentLineContent[0]), float.Parse(currentLineContent[1]));
                Quaternion rotation = new Quaternion(float.Parse(currentLineContent[2]), float.Parse(currentLineContent[3]), float.Parse(currentLineContent[4]), float.Parse(currentLineContent[5]));
                String label = currentLineContent[6];
                String description = currentLineContent[7];
                String floor = currentLineContent[8];
                String connectionName = currentLineContent[9];
                float width = float.Parse(currentLineContent[10]);
                float length = float.Parse(currentLineContent[11]);
                int connectionFloor = int.Parse(currentLineContent[12]);
                //new Item(itemCategory, position, rotation, width, length, connectionFloor, label, floor, connectionName, true);
                //newItem.rotation = new Quaternion(float.Parse(currentLineContent[2]), float.Parse(currentLineContent[3]), float.Parse(currentLineContent[4]), float.Parse(currentLineContent[5]));
                //newItem.label = currentLineContent[6];
                //newItem.description = currentLineContent[7];
            }
        }

        ApplicationManager.Instance.UpdateItemListButtons();

        return currentLineIndex;
    }

    public int LoadGraph(string[] readData, int currentLineIndex)
    {
        currentLineIndex++;

        string[] currentLineContent = readData[currentLineIndex].Split(',');

        int edgesCount = int.Parse(currentLineContent[0]);

        for (int i = 0; i < edgesCount; i++)
        {
            currentLineIndex++;

            currentLineContent = readData[currentLineIndex].Split(',');

            Vector2 positionOne = new Vector2(float.Parse(currentLineContent[0]), float.Parse(currentLineContent[1]));
            Vector2 positionTwo = new Vector2(float.Parse(currentLineContent[2]), float.Parse(currentLineContent[3]));

            bool isReal = true;

            if (int.Parse(currentLineContent[6]) != int.Parse(currentLineContent[7]))
            {
                isReal = false;
                //edges.Add(new Edge(positionOne, positionTwo, currentLineContent[4], currentLineContent[5], int.Parse(currentLineContent[6]), int.Parse(currentLineContent[7]), isReal));
            }
            else
            {
                //new Edge(positionOne, positionTwo, currentLineContent[4], currentLineContent[5], int.Parse(currentLineContent[6]), int.Parse(currentLineContent[7]), isReal);
            }

        }

        return currentLineIndex;
    }

    public int LoadRoles(string[] readData, int currentLineIndex)
    {
        currentLineIndex++;

        string[] currentLineContent = readData[currentLineIndex].Split(',');

        int behaviorRolesCount = int.Parse(currentLineContent[0]);

        for (int i = 0; i < behaviorRolesCount; i++)
        {
            currentLineIndex++;

            currentLineContent = readData[currentLineIndex].Split(',');

            string behaviorRoleName = currentLineContent[0];
            int behaviorNodesCount = int.Parse(currentLineContent[1]);
            int behaviorTransitionsCount = int.Parse(currentLineContent[2]);
            int behaviorAgentsCount = int.Parse(currentLineContent[3]);

            BehaviorRole behaviorRole = new BehaviorRole(behaviorRoleName);

            for (int j = 0; j < behaviorNodesCount; j++)
            {
                currentLineIndex++;

                currentLineContent = readData[currentLineIndex].Split(',');

                int id = int.Parse(currentLineContent[0]);
                Vector2 position = new Vector2(float.Parse(currentLineContent[1]), float.Parse(currentLineContent[2]));
                BehaviorNodeType behaviorNodeType = (BehaviorNodeType)int.Parse(currentLineContent[3]);
                int targetItemId = int.Parse(currentLineContent[4]);
                int activityDuration = int.Parse(currentLineContent[5]);

                BehaviorNode behaviorNode;

                if (behaviorNodeType == BehaviorNodeType.START_NODE)
                {
                    behaviorNode = behaviorRole.startNode;
                    behaviorNode.UpdateGameObject(position);
                }
                else if (behaviorNodeType == BehaviorNodeType.STOP_NODE)
                {
                    behaviorNode = behaviorRole.stopNode;
                    behaviorNode.UpdateGameObject(position);
                }
                else
                {
                    behaviorNode = new BehaviorNode(behaviorRole, BehaviorNodeType.ACTIVITY_NODE, position);
                }

                behaviorNode.gameObject.SetActive(false);
                behaviorNode.id = id;
                behaviorNode.itemTarget = (targetItemId == -1) ? null : ApplicationManager.Instance.itemCategories[targetItemId]; ;
                behaviorNode.activityDuration = activityDuration;
                if (targetItemId != -1) behaviorNode.UpdateSprite(behaviorNode.itemTarget.sprite);
            }

            for (int j = 0; j < behaviorTransitionsCount; j++)
            {
                currentLineIndex++;

                currentLineContent = readData[currentLineIndex].Split(',');

                int idOne = int.Parse(currentLineContent[0]);
                int idTwo = int.Parse(currentLineContent[1]);
                BehaviorTransitionType behaviorTransitionType = (BehaviorTransitionType)int.Parse(currentLineContent[2]);

                BehaviorTransition behaviorTransition = new BehaviorTransition(behaviorRole, behaviorTransitionType, behaviorRole.behaviorNodes[idOne], behaviorRole.behaviorNodes[idTwo]);
                behaviorTransition.gameObject.SetActive(false);
            }

            for (int j = 0; j < behaviorAgentsCount; j++)
            {
                currentLineIndex++;

                currentLineContent = readData[currentLineIndex].Split(',');

                string agentName = currentLineContent[0];

                new Agent(behaviorRole, agentName);
            }
        }

        ApplicationManager.Instance.UpdateRoleListButtons();
        ApplicationManager.Instance.UpdateValidity();

        return currentLineIndex;
    }

    public void NewConfiguration()
    {
        foreach (BehaviorRole behaviorRole in Instance.behaviorRoles)
        {
            foreach (Agent agent in behaviorRole.agents)
            {
                GameObject.Destroy(agent.gameObject);
                GameObject.Destroy(agent.buttonsGameObject);
            }

            behaviorRole.agents.Clear();

            foreach (BehaviorTransition transition in behaviorRole.behaviorTransitions)
            {
                GameObject.Destroy(transition.gameObject);
            }

            behaviorRole.behaviorTransitions.Clear();

            foreach (BehaviorNode node in behaviorRole.behaviorNodes)
            {
                GameObject.Destroy(node.gameObject);
                GameObject.Destroy(node.gameObject);
            }

            behaviorRole.behaviorNodes.Clear();

            GameObject.Destroy(behaviorRole.buttonsGameObject);
        }

        Instance.behaviorRoles.Clear();

        foreach (ItemCategory itemCategory in Instance.itemCategories)
        {
            foreach(Item item in itemCategory.items)
            {
                GameObject.Destroy(item.gameObject);
            }

            itemCategory.items.Clear();

            GameObject.Destroy(itemCategory.buttonsGameObject);
        }

        Instance.itemCategories.Clear();

        foreach (Window window in Instance.windows)
        {
            GameObject.Destroy(window.gameObject);
        }

        Instance.windows.Clear();

        foreach (Door door in Instance.doors)
        {
            GameObject.Destroy(door.gameObject);
        }

        Instance.doors.Clear();

        foreach (Wall wall in Instance.walls)
        {
            GameObject.Destroy(wall.gameObject);
        }

        Instance.walls.Clear();

        foreach (Junction junction in Instance.junctions)
        {
            GameObject.Destroy(junction.gameObject);
        }

        Instance.junctions.Clear();

        foreach (Line line in Instance.lines)
        {
            GameObject.Destroy(line.gameObject);
        }

        Instance.lines.Clear();
    }


    /* === OK === */
    public IEnumerator Error(string errorMessage)
    {
        connectedComponentsPanel.transform.GetChild(0).gameObject.GetComponent<TMP_Text>().text = errorMessage;
        connectedComponentsPanel.SetActive(true);
        yield return new WaitForSeconds(3);
        connectedComponentsPanel.SetActive(false);
    }
}
