using Google.XR.ARCoreExtensions;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using UnityEngine.InputSystem;

public class Building : MonoBehaviour
{
    public class Multimedia
    {
        public string title;
        public string description;
        public string audio;
        public string video;
        public List<string> images;
        public List<string> models;
        public List<string> mtls;
        public List<List<string>> pngs;
        public int currentImage;
        public int current3DModel;
    }

    public class Item
    {
        public Vector2 position;
        public Quaternion rotation;
        public float width;
        public float length;
        public string audioId;
        public string videoId;
        public int floor;
        public GameObject gameObject;
        public GameObject worldGameObject;
        public Multimedia content;
    }

    public class ItemCategory
    {
        public string name;
        public List<Item> items;
    }

    public class Door
    {
        public Vector2 position;
        public float rotationAngle;
        public float width;
        public int floor;
        public GameObject gameObject;
        public GameObject worldGameObject;
        public Multimedia content;
    }

    public class Window
    {
        public Vector2 position;
        public float rotationAngle;
        public float width;
        public GameObject gameObject;
    }

    public class Wall
    {
        public int junctionOne;
        public int junctionTwo;
        public GameObject gameObject;
    }

    public class Junction
    {
        public Vector2 position;
        public float rotationAngle;
        public GameObject gameObject;
    }

    public class Edge
    {
        public Vector2 positionOne;
        public Vector2 positionTwo;
        public string nameOne;
        public string nameTwo;
        public int floorOne;
        public int floorTwo;
        public GameObject gameObject;
    }

    public class Floor
    {
        public string _id;
        public Vector3 position;
        public Vector3 anchorPosition;
        public Quaternion rotation;
        public Quaternion anchorRotation;
        public float yEulerAngle;
        public float width;
        public float length;
        public float height;
        public int level;
        public string map;
        public List<Junction> junctions;
        public List<Wall> walls;
        public List<Window> windows;
        public List<Door> doors;
        public List<ItemCategory> itemCategories;
        public List<Edge> edges;
        public List<Quest> quests;
        public List<Checkpoint> checkpoints;
    }

    public class Quest
    {
        public Vector2 position;
        public int floor;
        public int index;
        public GameObject gameObject;
        public GameObject worldGameObject;
    }

    public class Checkpoint
    {
        public Vector2 position;
        public int floor;
        public int index;
        public int questIndex;
        public GameObject gameObject;
        public GameObject worldGameObject;
    }

    public List<Floor> floors;

    public static Building Instance { get; private set; }
    
    public GameObject map;
    public GameObject world;
    public GameObject minimap;
    public GameObject canvas;
    public GameObject minimapCamera;
    public GameObject wallPrefab;
    public GameObject nodePrefab;
    public GameObject edgePrefab;
    public GameObject questPrefab;
    public GameObject questSignPrefab;
    public GameObject checkpointSignPrefab;

    public TMP_Dropdown floorSelector;
    public TMP_Text degrees;
    public Slider orientationSelector;

    public GameObject floorSelectorObject; 
    public GameObject orientationSelectorObject; 
    public GameObject positionSelectorObject;

    public int currentFloor;
    public bool questsDownloaded;
    bool switchFloor;

    public GameObject hostButton;
    public GameObject resolveButton;
    public GameObject deleteButton;
    public GameObject saveButton;

    public bool mapSaved;
    public bool explore = false;
    public bool setup;
    public bool setupAnchors;
    public bool setupBuildings;
    public bool downloadBuilding;
    public GameObject cameraCopy;
    public bool createMinimap;
    public GameObject initialPose;
    ARControls controls;
    bool isPressed;
    int currentAnchor;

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

        currentAnchor = -1;
        setup = false;
        setupAnchors = false;
        setupBuildings = false;
        createMinimap = false;
        downloadBuilding = false;
        questsDownloaded = false;
        controls = new ARControls();

        controls.AR.Touch.performed += _ => isPressed = true;
        controls.AR.Touch.canceled += _ => isPressed = false;
    }

    private void OnEnable()
    {
        controls.AR.Enable();
    }

    private void OnDisable()
    {
        controls.AR.Disable();
    }

    // Start is called before the first frame update
    void Start()
    {
        initialPose = new GameObject("Origin");
        cameraCopy = new GameObject();
        mapSaved = false;
        switchFloor = false;
        floors = new List<Floor>();

        if (floorSelector != null)
        {
            floorSelector.onValueChanged.AddListener(delegate
            {
                SelectFloor(floorSelector);
            });

            StartCoroutine(DownloadBuilding(0));
        }
        else
        {
            
        }
    }

    void Update()
    {
        if (questsDownloaded == true)
        {
            StartCoroutine(ConfigureBuilding());
            questsDownloaded = false;
        }

        //if (Input.GetKeyDown(KeyCode.Q))
        //{
            //if (ExploreBuilding.Instance.currentAnchor == -1)
            //{
            //    ExploreBuilding.Instance.currentAnchor = 1;
            //}
            //else
            //{
            //    ExploreBuilding.Instance.currentAnchor += 1;
            //}
            //Debug.Log(ExploreBuilding.Instance.currentAnchor);
            //Debug.Log(http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].floorId);
            //if (ExploreBuilding.Instance.currentAnchor == 12)
            //{
            //    ExploreBuilding.Instance.oldAnchor = -2;
            //    //StartCoroutine(UpdateAnchor());
            //}
            //if (ExploreBuilding.Instance.currentAnchor == 0)
            //{
            //    ExploreBuilding.Instance.currentAnchor = 1;
            //    DrawNewFloor(1);
            //}
            //else
            //{
            //    if (ExploreBuilding.Instance.currentAnchor == 1)
            //    {
            //        ExploreBuilding.Instance.currentAnchor = 0;
            //        DrawNewFloor(0);
            //    }
            //}
        //}

        if (mapSaved == true)
        {
            cameraCopy.transform.localPosition = CloudAnchorManager.Instance.arCamera.transform.position - initialPose.transform.position;
            cameraCopy.transform.rotation = CloudAnchorManager.Instance.arCamera.transform.rotation;
        }

        if (setupAnchors == true && setupBuildings == true)
        {
            setup = true;
            setupAnchors = false;
            setupBuildings = false;
        }
        else
        {
            if (setup == true)
            {
                StartCoroutine(UpdateAnchor());
            }
        }
    }

    public IEnumerator ConfigureBuilding()
    {
        int buildingIndex = -1;

        yield return StartCoroutine(DownloadBuildings());

        for (int i = 0; i < http.Instance.buildings.documents.Count; i++)
        {
            if (http.Instance.buildings.documents[i]._id == http.Instance.currentUser.buildings[0])
            {
                buildingIndex = i;
                break;
            }
        }

        yield return StartCoroutine(DownloadCurrentBuilding(buildingIndex));
        yield return StartCoroutine(GetAnchors());
        MenuButtons.Instance.info.SetActive(false);
    }

    public IEnumerator GetAnchors()
    {
        for (int i = 0; i < CloudAnchorManager.Instance.anchors.Count; i++)
        {
            if (CloudAnchorManager.Instance.anchors[i].instance != null)
            {
                Destroy(CloudAnchorManager.Instance.anchors[i].instance);
            }

            if (CloudAnchorManager.Instance.anchors[i].minimapInstance != null)
            {
                Destroy(CloudAnchorManager.Instance.anchors[i].minimapInstance);
            }
        }

        CloudAnchorManager.Instance.anchorIdToResolve.Clear();
        CloudAnchorManager.Instance.anchors.Clear();
        http.Instance.cloudAnchors.Clear();
        yield return new WaitForSeconds(5);

        for (int i = 0; i < http.Instance.currentUser.buildings.Count; i++)
        {
            yield return StartCoroutine(http.Instance.GetAnchor("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", http.Instance.currentUser.buildings[i]));
        }

        CloudAnchorManager.Instance.Resolve(); //TODO UNCOMMENT THIS
        //TODO DELETE THIS FOR
        //for (int i = 0; i < CloudAnchorManager.Instance.anchors.Count; i++)
        //{
        //    CloudAnchorManager.Instance.anchors[i].instance = Instantiate(CloudAnchorObjectPlacement.Instance.prefab, new Vector3(1, 0, 1), Quaternion.identity);
        //    CloudAnchorManager.Instance.anchors[i].minimapInstance = Instantiate(CloudAnchorObjectPlacement.Instance.prefab, transform.position, transform.rotation);
        //    CloudAnchorManager.Instance.anchors[i].minimapInstance.transform.position = new Vector3(CloudAnchorManager.Instance.anchors[i].minimapInstance.transform.position.x,
        //    1001, CloudAnchorManager.Instance.anchors[i].minimapInstance.transform.position.z);

        //    CloudAnchorManager.Instance.anchors[i].minimapInstance.transform.localScale *= 10;
        //}

        setupAnchors = true;
    }

    public IEnumerator UpdateAnchor()
    {
        setup = false;
        ExploreBuilding.Instance.GetClosestAnchor();
        //ExploreBuilding.Instance.currentAnchor = 0;
        if (ExploreBuilding.Instance.currentAnchor != -1)
        {
            //MenuButtons.Instance.info.SetActive(false);

            if (createMinimap == false)
            {
                Debug.Log($"{floors[currentFloor]._id} {http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].floorId} {currentFloor} {ExploreBuilding.Instance.currentAnchor}");
                if (floors[currentFloor]._id != http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].floorId)
                {
                    cameraCopy.transform.SetParent(null);
                    map.transform.SetParent(null);
                    world.transform.SetParent(null);


                    for (int i = 0; i < floors[currentFloor].junctions.Count; i++)
                    {
                        floors[currentFloor].junctions[i].gameObject.SetActive(false);
                    }

                    for (int i = 0; i < floors[currentFloor].walls.Count; i++)
                    {
                        floors[currentFloor].walls[i].gameObject.SetActive(false);
                    }

                    for (int i = 0; i < floors[currentFloor].windows.Count; i++)
                    {
                        floors[currentFloor].windows[i].gameObject.SetActive(false);
                    }

                    for (int i = 0; i < floors[currentFloor].doors.Count; i++)
                    {
                        floors[currentFloor].doors[i].gameObject.SetActive(false);

                        if (floors[currentFloor].doors[i].worldGameObject != null)
                        {
                            floors[currentFloor].doors[i].worldGameObject.SetActive(false);
                        }
                    }

                    for (int i = 0; i < floors[currentFloor].itemCategories.Count; i++)
                    {
                        for (int j = 0; j < floors[currentFloor].itemCategories[i].items.Count; j++)
                        {
                            floors[currentFloor].itemCategories[i].items[j].gameObject.SetActive(false);

                            if (floors[currentFloor].itemCategories[i].items[j].worldGameObject != null)
                            {
                                floors[currentFloor].itemCategories[i].items[j].worldGameObject.SetActive(false);
                            }
                        }
                    }

                    for (int i = 0; i < floors[currentFloor].edges.Count; i++)
                    {
                        floors[currentFloor].edges[i].gameObject.SetActive(false);
                    }

                    for (int i = 0; i < floors[currentFloor].quests.Count; i++)
                    {
                        floors[currentFloor].quests[i].gameObject.SetActive(false);

                        if (floors[currentFloor].quests[i].worldGameObject != null)
                        {
                            floors[currentFloor].quests[i].worldGameObject.SetActive(false);
                        }
                    }

                    for (int i = 0; i < floors[currentFloor].checkpoints.Count; i++)
                    {
                        floors[currentFloor].checkpoints[i].gameObject.SetActive(false);

                        if (floors[currentFloor].checkpoints[i].worldGameObject != null)
                        {
                            floors[currentFloor].checkpoints[i].worldGameObject.SetActive(false);
                        }
                    }
                }

                for (int i = 0; i < floors.Count; i++)
                {
                    if (floors[i]._id == http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].floorId)
                    {
                        currentAnchor = ExploreBuilding.Instance.currentAnchor;

                        if (i != currentFloor)
                        {
                            if (floors[i].map != null && floors[i].map != "")
                            {
                                StartCoroutine(GetGroundMap(i));
                            }
                            else
                            {
                                Renderer renderer = map.GetComponent<Renderer>();
                                renderer.material.SetTexture("_MainTex", new Texture2D(1, 1));
                            }
                        }

                        initialPose.transform.SetParent(CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform);
                        initialPose.transform.localPosition = new Vector3(http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].initialPositionX,
                                                                          http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].initialPositionY,
                                                                          http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].initialPositionZ);
                        initialPose.transform.localRotation = new Quaternion(http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].initialRotationX,
                                                                     http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].initialRotationY,
                                                                     http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].initialRotationZ,
                                                                     http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].initialRotationW);
                        initialPose.transform.SetParent(null);

                        float heightDifference = 1000 - initialPose.transform.position.y;
                        map.transform.localScale = new Vector3(floors[i].width, map.transform.localScale.y, floors[i].length);
                        map.transform.SetParent(initialPose.transform);
                        map.transform.localPosition = new Vector3(floors[i].position.x, heightDifference, floors[i].position.z);
                        map.transform.localRotation = new Quaternion(http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].rotationX,
                                                                                 http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].rotationY,
                                                                                 http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].rotationZ,
                                                                                 http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].rotationW);

                        map.transform.Rotate(Vector3.up, floors[i].yEulerAngle);


                        GameObject auxCamera = new GameObject();
                        auxCamera.transform.position = world.transform.GetChild(0).position;
                        auxCamera.transform.rotation = world.transform.GetChild(0).rotation;
                        Quaternion auxRotation = world.transform.GetChild(0).rotation;
                        auxCamera.transform.SetParent(initialPose.transform);
                        auxCamera.transform.localRotation = auxRotation;

                        world.transform.SetParent(initialPose.transform);
                        world.transform.localRotation = new Quaternion(0, 0, 0, 1);
                        world.transform.localPosition = new Vector3(0, heightDifference + 1, 0);
                        Quaternion angleQuat = new Quaternion(http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].rotationX,
                                                                     http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].rotationY,
                                                                     http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].rotationZ,
                                                                     http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].rotationW);

                        RotateAroundOriginInLocalSpace(initialPose.transform, map.transform, world.transform, angleQuat.eulerAngles.y);
                        world.transform.GetChild(0).rotation = auxCamera.transform.rotation;
                        Destroy(auxCamera);

                        GameObject auxDisplacement = new GameObject();
                        auxDisplacement.transform.SetParent(initialPose.transform);
                        auxDisplacement.transform.localPosition = new Vector3(http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].positionX,
                                                                              heightDifference + 5,
                                                                              http.Instance.cloudAnchors[ExploreBuilding.Instance.currentAnchor].positionZ);
                        UserMovement.Instance.displacement = auxDisplacement.transform.position;
                        Destroy(auxDisplacement);

                        cameraCopy.transform.SetParent(initialPose.transform);
                        mapSaved = true;

                        GameObject yGameObject = new GameObject();
                        yGameObject.transform.SetParent(initialPose.transform);
                        yGameObject.transform.localPosition = new Vector3(yGameObject.transform.localPosition.x, 1.5f, yGameObject.transform.localPosition.z);
                        float y = yGameObject.transform.position.y;
                        Destroy(yGameObject);

                        for (int j = 0; j < floors[i].junctions.Count; j++)
                        {
                            floors[i].junctions[j].gameObject.SetActive(true);
                            floors[i].junctions[j].gameObject.transform.position = new Vector3(floors[i].junctions[j].gameObject.transform.position.x, 
                                1001, floors[i].junctions[j].gameObject.transform.position.z);
                        }

                        for (int j = 0; j < floors[i].walls.Count; j++)
                        {
                            floors[i].walls[j].gameObject.SetActive(true);
                            floors[i].walls[j].gameObject.transform.position = new Vector3(floors[i].walls[j].gameObject.transform.position.x,
                                1001, floors[i].walls[j].gameObject.transform.position.z);
                        }

                        for (int j = 0; j < floors[i].windows.Count; j++)
                        {
                            floors[i].windows[j].gameObject.SetActive(true);
                            floors[i].windows[j].gameObject.transform.position = new Vector3(floors[i].windows[j].gameObject.transform.position.x,
                                1001, floors[i].windows[j].gameObject.transform.position.z);
                        }

                        for (int j = 0; j < floors[i].doors.Count; j++)
                        {
                            floors[i].doors[j].gameObject.SetActive(true);
                            floors[i].doors[j].gameObject.transform.position = new Vector3(floors[i].doors[j].gameObject.transform.position.x,
                                1001, floors[i].doors[j].gameObject.transform.position.z);

                            if (downloadBuilding == false)
                            {
                                floors[i].doors[j].worldGameObject = Instantiate(MultimediaContent.Instance.infoPointMenu);
                                MultimediaContent.Instance.EnableInfoPoint(floors[i].doors[j].worldGameObject, i, -1, -1, j, true);
                            }
                            else
                            {
                                floors[i].doors[j].worldGameObject.SetActive(true);
                            }

                            floors[i].doors[j].worldGameObject.transform.SetParent(CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform);
                            floors[i].doors[j].worldGameObject.transform.position = new Vector3((
                                floors[i].doors[j].gameObject.transform.position.x - UserMovement.Instance.displacement.x) / 10 + initialPose.transform.position.x,
                                y,
                                (floors[i].doors[j].gameObject.transform.position.z - UserMovement.Instance.displacement.z) / 10 + initialPose.transform.position.z);
                            floors[i].doors[j].worldGameObject.transform.localRotation = Quaternion.identity;
                            floors[i].doors[j].worldGameObject.transform.LookAt(2 * floors[i].doors[j].worldGameObject.transform.position - CloudAnchorObjectPlacement.Instance.FirstPersonCamera.transform.position);
                        }

                        for (int j = 0; j < floors[i].itemCategories.Count; j++)
                        {
                            for (int k = 0; k < floors[i].itemCategories[j].items.Count; k++)
                            {
                                floors[i].itemCategories[j].items[k].gameObject.SetActive(true);
                                floors[i].itemCategories[j].items[k].gameObject.transform.position = new Vector3(floors[i].itemCategories[j].items[k].gameObject.transform.position.x,
                                    1001, floors[i].itemCategories[j].items[k].gameObject.transform.position.z);

                                if (floors[i].itemCategories[j].name == "Interest Point")
                                {
                                    if (downloadBuilding == false)
                                    {
                                        floors[i].itemCategories[j].items[k].worldGameObject = Instantiate(MultimediaContent.Instance.infoPointMenu);
                                        MultimediaContent.Instance.EnableInfoPoint(floors[i].itemCategories[j].items[k].worldGameObject, i, j, k, -1, false);
                                    }
                                    else
                                    {
                                        floors[i].itemCategories[j].items[k].worldGameObject.SetActive(true);
                                    }

                                    floors[i].itemCategories[j].items[k].worldGameObject.transform.SetParent(CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform);
                                    floors[i].itemCategories[j].items[k].worldGameObject.transform.position = new Vector3(
                                        (floors[i].itemCategories[j].items[k].gameObject.transform.position.x - UserMovement.Instance.displacement.x) / 10 + initialPose.transform.position.x,
                                        y,
                                        (floors[i].itemCategories[j].items[k].gameObject.transform.position.z - UserMovement.Instance.displacement.z) / 10 + initialPose.transform.position.z);
                                    floors[i].itemCategories[j].items[k].worldGameObject.transform.localRotation = Quaternion.identity;
                                    floors[i].itemCategories[j].items[k].worldGameObject.transform.LookAt(2 * floors[i].itemCategories[j].items[k].worldGameObject.transform.position - CloudAnchorObjectPlacement.Instance.FirstPersonCamera.transform.position);
                                }
                            }
                        }

                        for (int j = 0; j < floors[i].quests.Count; j++)
                        {
                            bool completed = false;
                            bool ongoing = false;
                            bool request = false;

                            for (int k = 0; k < http.Instance.currentUser.completedQuests.Count; k++)
                            {
                                if (http.Instance.currentUser.completedQuests[k] == http.Instance.quests.documents[floors[i].quests[j].index]._id)
                                {
                                    completed = true;
                                    break;
                                }
                            }

                            for (int k = 0; k < http.Instance.currentUser.ongoingQuests.Count; k++)
                            {
                                bool found = false;

                                for (int ii = 0; ii < http.Instance.ongoingQuests.Count; ii++)
                                {
                                    if (http.Instance.currentUser.ongoingQuests[k] == http.Instance.ongoingQuests[ii]._id)
                                    {
                                        if (http.Instance.quests.documents[floors[i].quests[j].index]._id == http.Instance.ongoingQuests[ii].questId)
                                        {
                                            ongoing = true;
                                            found = true;
                                            break;
                                        }
                                    }
                                }

                                if (found == true)
                                {
                                    break;
                                }
                            }

                            for (int k = 0; k < http.Instance.requests.documents.Count; k++)
                            {
                                if (http.Instance.quests.documents[floors[i].quests[j].index]._id == http.Instance.requests.documents[k].questId)
                                {
                                    if (http.Instance.requests.documents[k].player1 == http.Instance.currentUser._id ||
                                        (http.Instance.requests.documents[k].player2 == http.Instance.currentUser._id && http.Instance.requests.documents[k].status2 == 1) ||
                                        (http.Instance.requests.documents[k].player3 == http.Instance.currentUser._id && http.Instance.requests.documents[k].status3 == 1) ||
                                        (http.Instance.requests.documents[k].player4 == http.Instance.currentUser._id && http.Instance.requests.documents[k].status4 == 1))
                                    {
                                        request = true;
                                        break;
                                    }
                                }

                                if (request == true)
                                {
                                    break;
                                }
                            }

                            if (completed == false && ongoing == false && request == false)
                            {
                                if (downloadBuilding == false)
                                {
                                    floors[i].quests[j].worldGameObject = Instantiate(questSignPrefab);
                                    floors[i].quests[j].worldGameObject.name = floors[i].quests[j].index.ToString();
                                }
                                else
                                {
                                    floors[i].quests[j].worldGameObject.SetActive(true);
                                }
                                
                                floors[i].quests[j].worldGameObject.transform.SetParent(CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform);
                                floors[i].quests[j].worldGameObject.transform.position = new Vector3(
                                    (floors[i].quests[j].gameObject.transform.position.x - UserMovement.Instance.displacement.x) / 10 + initialPose.transform.position.x,
                                    y - 1.5f,
                                    (floors[i].quests[j].gameObject.transform.position.z - UserMovement.Instance.displacement.z) / 10 + initialPose.transform.position.z);
                            }
                        }

                        for (int j = 0; j < floors[i].checkpoints.Count; j++)
                        {
                            if (downloadBuilding == false)
                            {
                                floors[i].checkpoints[j].worldGameObject = Instantiate(checkpointSignPrefab);
                                floors[i].checkpoints[j].worldGameObject.name = floors[i].checkpoints[j].index.ToString() + "-" + floors[i].checkpoints[j].questIndex.ToString();
                                floors[i].checkpoints[j].worldGameObject.SetActive(false);

                                for (int ii = 0; ii < http.Instance.ongoingQuests.Count; ii++)
                                {
                                    if ((http.Instance.ongoingQuests[ii].player1 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player1OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id) ||
                                        (http.Instance.ongoingQuests[ii].player2 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player2OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id) ||
                                        (http.Instance.ongoingQuests[ii].player3 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player3OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id) ||
                                        (http.Instance.ongoingQuests[ii].player4 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player4OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id))
                                    {
                                        floors[i].checkpoints[j].worldGameObject.SetActive(true);
                                    }
                                }
                            }
                            else
                            {
                                floors[i].checkpoints[j].worldGameObject.SetActive(false);

                                for (int ii = 0; ii < http.Instance.ongoingQuests.Count; ii++)
                                {
                                    if ((http.Instance.ongoingQuests[ii].player1 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player1OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id) ||
                                        (http.Instance.ongoingQuests[ii].player2 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player2OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id) ||
                                        (http.Instance.ongoingQuests[ii].player3 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player3OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id) ||
                                        (http.Instance.ongoingQuests[ii].player4 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player4OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id))
                                    {
                                        floors[i].checkpoints[j].worldGameObject.SetActive(true);
                                    }
                                }
                            }

                            floors[i].checkpoints[j].worldGameObject.transform.SetParent(CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform);
                            floors[i].checkpoints[j].worldGameObject.transform.position = new Vector3(
                                (floors[i].checkpoints[j].gameObject.transform.position.x - UserMovement.Instance.displacement.x) / 10 + initialPose.transform.position.x,
                                y - 1.5f,
                                (floors[i].checkpoints[j].gameObject.transform.position.z - UserMovement.Instance.displacement.z) / 10 + initialPose.transform.position.z);
                        }

                        for (int j = 0; j < floors[i].edges.Count; j++)
                        {
                            floors[i].edges[j].gameObject.SetActive(true);
                            floors[i].edges[j].gameObject.transform.position = new Vector3(floors[i].edges[j].gameObject.transform.position.x,
                                1001, floors[i].edges[j].gameObject.transform.position.z);
                        }

                        currentFloor = i;
                    }
                    else
                    {
                        GameObject yGameObject = new GameObject();
                        yGameObject.transform.SetParent(initialPose.transform);
                        yGameObject.transform.localPosition = new Vector3(yGameObject.transform.localPosition.x, 1.5f, yGameObject.transform.localPosition.z);
                        float y = yGameObject.transform.position.y;
                        Destroy(yGameObject);

                        for (int j = 0; j < floors[i].doors.Count; j++)
                        {
                            if (downloadBuilding == false)
                            {
                                floors[i].doors[j].worldGameObject = Instantiate(MultimediaContent.Instance.infoPointMenu);
                                MultimediaContent.Instance.EnableInfoPoint(floors[i].doors[j].worldGameObject, i, -1, -1, j, true);
                            }

                            floors[i].doors[j].worldGameObject.transform.SetParent(CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform);
                            floors[i].doors[j].worldGameObject.transform.position = new Vector3((
                                floors[i].doors[j].gameObject.transform.position.x - UserMovement.Instance.displacement.x) / 10 + initialPose.transform.position.x,
                                y,
                                (floors[i].doors[j].gameObject.transform.position.z - UserMovement.Instance.displacement.z) / 10 + initialPose.transform.position.z);
                            floors[i].doors[j].worldGameObject.transform.localRotation = Quaternion.identity;
                            floors[i].doors[j].worldGameObject.transform.LookAt(2 * floors[i].doors[j].worldGameObject.transform.position - CloudAnchorObjectPlacement.Instance.FirstPersonCamera.transform.position);

                            floors[i].doors[j].gameObject.SetActive(false);
                            floors[i].doors[j].worldGameObject.SetActive(false);
                        }

                        for (int j = 0; j < floors[i].itemCategories.Count; j++)
                        {
                            for (int k = 0; k < floors[i].itemCategories[j].items.Count; k++)
                            {
                                floors[i].itemCategories[j].items[k].gameObject.SetActive(false);

                                if (floors[i].itemCategories[j].name == "Interest Point")
                                {
                                    if (downloadBuilding == false)
                                    {
                                        floors[i].itemCategories[j].items[k].worldGameObject = Instantiate(MultimediaContent.Instance.infoPointMenu);
                                        MultimediaContent.Instance.EnableInfoPoint(floors[i].itemCategories[j].items[k].worldGameObject, i, j, k, -1, false);
                                    }

                                    floors[i].itemCategories[j].items[k].worldGameObject.transform.SetParent(CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform);
                                    floors[i].itemCategories[j].items[k].worldGameObject.transform.position = new Vector3(
                                        (floors[i].itemCategories[j].items[k].gameObject.transform.position.x - UserMovement.Instance.displacement.x) / 10 + initialPose.transform.position.x,
                                        y,
                                        (floors[i].itemCategories[j].items[k].gameObject.transform.position.z - UserMovement.Instance.displacement.z) / 10 + initialPose.transform.position.z);
                                    floors[i].itemCategories[j].items[k].worldGameObject.transform.localRotation = Quaternion.identity;
                                    floors[i].itemCategories[j].items[k].worldGameObject.transform.LookAt(2 * floors[i].itemCategories[j].items[k].worldGameObject.transform.position - CloudAnchorObjectPlacement.Instance.FirstPersonCamera.transform.position);
                                    floors[i].itemCategories[j].items[k].worldGameObject.SetActive(false);
                                }
                            }
                        }

                        for (int j = 0; j < floors[i].quests.Count; j++)
                        {
                            bool completed = false;
                            bool ongoing = false;
                            bool request = false;

                            for (int k = 0; k < http.Instance.currentUser.completedQuests.Count; k++)
                            {
                                if (http.Instance.currentUser.completedQuests[k] == http.Instance.quests.documents[floors[i].quests[j].index]._id)
                                {
                                    completed = true;
                                    break;
                                }
                            }

                            for (int k = 0; k < http.Instance.currentUser.ongoingQuests.Count; k++)
                            {
                                bool found = false;

                                for (int ii = 0; ii < http.Instance.ongoingQuests.Count; ii++)
                                {
                                    if (http.Instance.currentUser.ongoingQuests[k] == http.Instance.ongoingQuests[ii]._id)
                                    {
                                        if (http.Instance.quests.documents[floors[i].quests[j].index]._id == http.Instance.ongoingQuests[ii].questId)
                                        {
                                            ongoing = true;
                                            found = true;
                                            break;
                                        }
                                    }
                                }

                                if (found == true)
                                {
                                    break;
                                }
                            }

                            for (int k = 0; k < http.Instance.requests.documents.Count; k++)
                            {
                                if (http.Instance.quests.documents[floors[i].quests[j].index]._id == http.Instance.requests.documents[k].questId)
                                {
                                    if (http.Instance.requests.documents[k].player1 == http.Instance.currentUser._id ||
                                        (http.Instance.requests.documents[k].player2 == http.Instance.currentUser._id && http.Instance.requests.documents[k].status2 == 1) ||
                                        (http.Instance.requests.documents[k].player3 == http.Instance.currentUser._id && http.Instance.requests.documents[k].status3 == 1) ||
                                        (http.Instance.requests.documents[k].player4 == http.Instance.currentUser._id && http.Instance.requests.documents[k].status4 == 1))
                                    {
                                        request = true;
                                        break;
                                    }
                                }

                                if (request == true)
                                {
                                    break;
                                }
                            }

                            if (completed == false && ongoing == false && request == false)
                            {
                                if (downloadBuilding == false)
                                {
                                    floors[i].quests[j].worldGameObject = Instantiate(questSignPrefab);
                                    floors[i].quests[j].worldGameObject.name = floors[i].quests[j].index.ToString();
                                }

                                floors[i].quests[j].worldGameObject.transform.SetParent(CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform);
                                floors[i].quests[j].worldGameObject.transform.position = new Vector3(
                                    (floors[i].quests[j].gameObject.transform.position.x - UserMovement.Instance.displacement.x) / 10 + initialPose.transform.position.x,
                                    y - 1.5f,
                                    (floors[i].quests[j].gameObject.transform.position.z - UserMovement.Instance.displacement.z) / 10 + initialPose.transform.position.z);
                                floors[i].quests[j].worldGameObject.SetActive(false);
                            }
                        }

                        for (int j = 0; j < floors[i].checkpoints.Count; j++)
                        {
                            if (downloadBuilding == false)
                            {
                                floors[i].checkpoints[j].worldGameObject = Instantiate(checkpointSignPrefab);
                                floors[i].checkpoints[j].worldGameObject.name = floors[i].checkpoints[j].index.ToString() + "-" + floors[i].checkpoints[j].questIndex.ToString(); ;
                            }

                            floors[i].checkpoints[j].worldGameObject.transform.SetParent(CloudAnchorManager.Instance.anchors[ExploreBuilding.Instance.currentAnchor].instance.transform);
                            floors[i].checkpoints[j].worldGameObject.transform.position = new Vector3(
                                (floors[i].checkpoints[j].gameObject.transform.position.x - UserMovement.Instance.displacement.x) / 10 + initialPose.transform.position.x,
                                y - 1.5f,
                                (floors[i].checkpoints[j].gameObject.transform.position.z - UserMovement.Instance.displacement.z) / 10 + initialPose.transform.position.z);
                            floors[i].checkpoints[j].worldGameObject.SetActive(false);
                        }
                    }
                }

                createMinimap = true;
                downloadBuilding = true;
            }
        }

        if (ExploreBuilding.Instance.reset == false)
        {
            if (createMinimap == false)
            {
                yield return new WaitForSeconds(3);
                setup = true;
            }
            else
            {
                yield return new WaitForSeconds(3);
                setup = true;
                createMinimap = false;
            }
        }
    }

    public void DrawNewFloor(int newFloor)
    {
        for (int i = 0; i < floors[currentFloor].junctions.Count; i++)
        {
            floors[currentFloor].junctions[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < floors[currentFloor].walls.Count; i++)
        {
            floors[currentFloor].walls[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < floors[currentFloor].windows.Count; i++)
        {
            floors[currentFloor].windows[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < floors[currentFloor].doors.Count; i++)
        {
            floors[currentFloor].doors[i].gameObject.SetActive(false);

            if (floors[currentFloor].doors[i].worldGameObject != null)
            {
                floors[currentFloor].doors[i].worldGameObject.SetActive(false);
            }
        }

        for (int i = 0; i < floors[currentFloor].itemCategories.Count; i++)
        {
            for (int j = 0; j < floors[currentFloor].itemCategories[i].items.Count; j++)
            {
                floors[currentFloor].itemCategories[i].items[j].gameObject.SetActive(false);

                if (floors[currentFloor].itemCategories[i].items[j].worldGameObject != null)
                {
                    floors[currentFloor].itemCategories[i].items[j].worldGameObject.SetActive(false);
                }
            }
        }

        for (int i = 0; i < floors[currentFloor].edges.Count; i++)
        {
            floors[currentFloor].edges[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < floors[currentFloor].quests.Count; i++)
        {
            floors[currentFloor].quests[i].gameObject.SetActive(false);

            if (floors[currentFloor].quests[i].worldGameObject != null)
            {
                floors[currentFloor].quests[i].worldGameObject.SetActive(false);
            }
        }

        for (int i = 0; i < floors[currentFloor].checkpoints.Count; i++)
        {
            floors[currentFloor].checkpoints[i].gameObject.SetActive(false);

            if (floors[currentFloor].checkpoints[i].worldGameObject != null)
            {
                floors[currentFloor].checkpoints[i].worldGameObject.SetActive(false);
            }
        }

        for (int i = 0; i < floors.Count; i++)
        {
            if (floors[i].level == newFloor)
            {
                if (floors[i].map != null && floors[i].map != "")
                {
                    StartCoroutine(GetGroundMap(i));
                }
                else
                {
                    Renderer renderer = map.GetComponent<Renderer>();
                    renderer.material.SetTexture("_MainTex", new Texture2D(1, 1));
                }
                
                float heightDifference = 1000 - initialPose.transform.position.y;
                map.transform.localScale = new Vector3(floors[i].width, map.transform.localScale.y, floors[i].length);
                map.transform.SetParent(world.transform);
                map.transform.localPosition = new Vector3(floors[i].position.x, -1, floors[i].position.z);
                map.transform.SetParent(initialPose.transform);
                map.transform.localRotation = new Quaternion(http.Instance.cloudAnchors[currentAnchor].rotationX,
                                                             http.Instance.cloudAnchors[currentAnchor].rotationY,
                                                             http.Instance.cloudAnchors[currentAnchor].rotationZ,
                                                             http.Instance.cloudAnchors[currentAnchor].rotationW);
                map.transform.Rotate(Vector3.up, floors[i].yEulerAngle);

                for (int j = 0; j < floors[i].junctions.Count; j++)
                {
                    floors[i].junctions[j].gameObject.SetActive(true);
                    Debug.Log("...");
                    Debug.Log(floors[i].junctions[j].gameObject.transform.position.y);
                    floors[i].junctions[j].gameObject.transform.position = new Vector3(floors[i].junctions[j].gameObject.transform.position.x,
                                1001, floors[i].junctions[j].gameObject.transform.position.z);
                    Debug.Log(floors[i].junctions[j].gameObject.transform.position.y);
                }

                for (int j = 0; j < floors[i].walls.Count; j++)
                {
                    floors[i].walls[j].gameObject.SetActive(true);
                    floors[i].walls[j].gameObject.transform.position = new Vector3(floors[i].walls[j].gameObject.transform.position.x,
                                1001, floors[i].walls[j].gameObject.transform.position.z);
                }

                for (int j = 0; j < floors[i].windows.Count; j++)
                {
                    floors[i].windows[j].gameObject.SetActive(true);
                    floors[i].windows[j].gameObject.transform.position = new Vector3(floors[i].windows[j].gameObject.transform.position.x,
                                1001, floors[i].windows[j].gameObject.transform.position.z);
                }

                for (int j = 0; j < floors[i].doors.Count; j++)
                {
                    floors[i].doors[j].gameObject.SetActive(true);
                    floors[i].doors[j].gameObject.transform.position = new Vector3(floors[i].doors[j].gameObject.transform.position.x,
                                1001, floors[i].doors[j].gameObject.transform.position.z);

                    if (downloadBuilding == false)
                    {
                        floors[i].doors[j].worldGameObject = Instantiate(MultimediaContent.Instance.infoPointMenu);
                        MultimediaContent.Instance.EnableInfoPoint(floors[i].doors[j].worldGameObject, i, -1, -1, j, true);
                    }

                    floors[i].doors[j].worldGameObject.SetActive(true);
                }

                for (int j = 0; j < floors[i].itemCategories.Count; j++)
                {
                    for (int k = 0; k < floors[i].itemCategories[j].items.Count; k++)
                    {
                        floors[i].itemCategories[j].items[k].gameObject.SetActive(true);
                        floors[i].itemCategories[j].items[k].gameObject.transform.position = new Vector3(floors[i].itemCategories[j].items[k].gameObject.transform.position.x,
                                1001, floors[i].itemCategories[j].items[k].gameObject.transform.position.z);

                        if (floors[i].itemCategories[j].name == "Interest Point")
                        {
                            if (downloadBuilding == false)
                            {
                                floors[i].itemCategories[j].items[k].worldGameObject = Instantiate(MultimediaContent.Instance.infoPointMenu);
                                MultimediaContent.Instance.EnableInfoPoint(floors[i].itemCategories[j].items[k].worldGameObject, i, j, k, -1, false);
                            }

                            floors[i].itemCategories[j].items[k].worldGameObject.SetActive(true);
                        }
                    }
                }

                for (int j = 0; j < floors[i].quests.Count; j++)
                {
                    bool completed = false;
                    bool ongoing = false;
                    bool request = false;

                    for (int k = 0; k < http.Instance.currentUser.completedQuests.Count; k++)
                    {
                        if (http.Instance.currentUser.completedQuests[k] == http.Instance.quests.documents[floors[i].quests[j].index]._id)
                        {
                            completed = true;
                            break;
                        }
                    }

                    for (int k = 0; k < http.Instance.currentUser.ongoingQuests.Count; k++)
                    {
                        bool found = false;

                        for (int ii = 0; ii < http.Instance.ongoingQuests.Count; ii++)
                        {
                            if (http.Instance.currentUser.ongoingQuests[k] == http.Instance.ongoingQuests[ii]._id)
                            {
                                if (http.Instance.quests.documents[floors[i].quests[j].index]._id == http.Instance.ongoingQuests[ii].questId)
                                {
                                    ongoing = true;
                                    found = true;
                                    break;
                                }
                            }
                        }

                        if (found == true)
                        {
                            break;
                        }
                    }

                    for (int k = 0; k < http.Instance.requests.documents.Count; k++)
                    {
                        if (http.Instance.quests.documents[floors[i].quests[j].index]._id == http.Instance.requests.documents[k].questId)
                        {
                            if (http.Instance.requests.documents[k].player1 == http.Instance.currentUser._id ||
                                (http.Instance.requests.documents[k].player2 == http.Instance.currentUser._id && http.Instance.requests.documents[k].status2 == 1) ||
                                (http.Instance.requests.documents[k].player3 == http.Instance.currentUser._id && http.Instance.requests.documents[k].status3 == 1) ||
                                (http.Instance.requests.documents[k].player4 == http.Instance.currentUser._id && http.Instance.requests.documents[k].status4 == 1))
                            {
                                request = true;
                                break;
                            }
                        }

                        if (request == true)
                        {
                            break;
                        }
                    }

                    if (completed == false && ongoing == false && request == false)
                    {
                        if (downloadBuilding == false)
                        {
                            floors[i].quests[j].worldGameObject = Instantiate(questSignPrefab);
                            floors[i].quests[j].worldGameObject.name = floors[i].quests[j].index.ToString();
                        }

                        floors[i].quests[j].worldGameObject.SetActive(true);
                    }
                }

                for (int j = 0; j < floors[i].checkpoints.Count; j++)
                {
                    for (int ii = 0; ii < http.Instance.ongoingQuests.Count; ii++)
                    {
                        if ((http.Instance.ongoingQuests[ii].player1 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player1OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id) ||
                            (http.Instance.ongoingQuests[ii].player2 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player2OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id) ||
                            (http.Instance.ongoingQuests[ii].player3 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player3OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id) ||
                            (http.Instance.ongoingQuests[ii].player4 == http.Instance.currentUser._id && http.Instance.ongoingQuests[ii].player4OngoingCheckpoint == http.Instance.checkpoints[floors[i].checkpoints[j].questIndex][floors[i].checkpoints[j].index]._id))
                        {
                            if (downloadBuilding == false)
                            {
                                floors[i].checkpoints[j].worldGameObject = Instantiate(checkpointSignPrefab);
                                floors[i].checkpoints[j].worldGameObject.name = floors[i].checkpoints[j].index.ToString() + "-" + floors[i].checkpoints[j].questIndex.ToString(); ;
                            }

                            floors[i].checkpoints[j].worldGameObject.SetActive(true);
                        }
                    }
                }

                for (int j = 0; j < floors[i].edges.Count; j++)
                {
                    floors[i].edges[j].gameObject.SetActive(true);
                    floors[i].edges[j].gameObject.transform.position = new Vector3(floors[i].edges[j].gameObject.transform.position.x,
                                1001, floors[i].edges[j].gameObject.transform.position.z);
                }

                currentFloor = i;
                break;
            }
        }
    }

    public IEnumerator DownloadBuilding(int buildingIndex)
    {
        Debug.Log(http.Instance.building.documents[buildingIndex]._id);
        if (!Directory.Exists(Application.persistentDataPath + "/" + http.Instance.building.documents[buildingIndex]._id))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/" + http.Instance.building.documents[buildingIndex]._id);

            for (int i = 0; i < http.Instance.building.documents[buildingIndex].floors; i++)
            {
                yield return StartCoroutine(http.Instance.GetFloor("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                    i, http.Instance.building.documents[buildingIndex]._id, -1, null));
            }
        }
        else
        {
            LoadBuilding(http.Instance.building.documents[buildingIndex]._id);
        }

        if (floorSelector != null)
        {
            floorSelector.value = 0;
        }

        currentFloor = 0;
        CloudAnchorManager.Instance.statusUpdate.text = "";
    }

    void LoadBuilding(string buildingIndex)
    {
        StreamReader reader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/floors.csv");
        string line = null;
        int i = 0;

        do
        {
            line = reader.ReadLine();

            if (line != null)
            {
                if (i == 0)
                {
                    if (line.Split(",")[11] != null && line.Split(",")[11] != "")
                    {
                        Renderer renderer = map.GetComponent<Renderer>();
                        Texture2D texture = http.Instance.LoadTextureFromFile(Application.persistentDataPath + "/" + buildingIndex + "/ground_" + line.Split(",")[11]);
                        renderer.material.SetTexture("_MainTex", texture);
                    }
                    else
                    {
                        Renderer renderer = map.GetComponent<Renderer>();
                        renderer.material.SetTexture("_MainTex", new Texture2D(1, 1));
                    }
                }

                floors.Add(new Floor());
                floors[i]._id = line.Split(",")[0];
                floors[i].position = new Vector3(float.Parse(line.Split(",")[1]), 1000, float.Parse(line.Split(",")[2]));
                floors[i].rotation = new Quaternion(float.Parse(line.Split(",")[3]), float.Parse(line.Split(",")[4]), float.Parse(line.Split(",")[5]), float.Parse(line.Split(",")[6]));
                floors[i].anchorPosition = new Vector3(floors[i].position.x, 1005, floors[i].position.z);
                floors[i].anchorRotation = new Quaternion(floors[i].rotation.x, floors[i].rotation.y, floors[i].rotation.z, floors[i].rotation.w);
                floors[i].yEulerAngle = floors[i].rotation.eulerAngles.y;
                floors[i].width = float.Parse(line.Split(",")[7]);
                floors[i].length = float.Parse(line.Split(",")[8]);
                floors[i].height = float.Parse(line.Split(",")[9]);
                floors[i].level = int.Parse(line.Split(",")[10]);
                floors[i].map = line.Split(",")[11];

                if (i == 0)
                {
                    map.transform.localScale = new Vector3(floors[i].width, map.transform.localScale.y, floors[i].length);
                    map.transform.position = floors[i].position;
                    map.transform.rotation = floors[i].rotation;
                }

                floors[i].junctions = new List<Junction>();
                floors[i].walls = new List<Wall>();
                floors[i].windows = new List<Window>();
                floors[i].doors = new List<Door>();
                floors[i].itemCategories = new List<ItemCategory>();
                floors[i].edges = new List<Edge>();
                floors[i].quests = new List<Quest>();
                floors[i].checkpoints = new List<Checkpoint>();

                for (int j = 0; j < http.Instance.quests.documents.Count; j++)
                {
                    if (http.Instance.quests.documents[j].floor != -100 && http.Instance.quests.documents[j].floor == floors[i].level)
                    {
                        Quest quest = new Quest();
                        quest.floor = http.Instance.quests.documents[j].floor;
                        quest.position = new Vector2(http.Instance.quests.documents[j].positionX, http.Instance.quests.documents[j].positionY);
                        quest.index = j;

                        quest.gameObject = Instantiate(questPrefab);
                        quest.gameObject.transform.position = new Vector3(http.Instance.quests.documents[j].positionX, map.transform.position.y + 1, http.Instance.quests.documents[j].positionY);
                        quest.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                        quest.gameObject.transform.SetParent(world.transform);
                        floors[i].quests.Add(quest);

                        if (http.Instance.quests.documents[j].floor != 0)
                        {
                            quest.gameObject.SetActive(false);
                        }
                    }

                    for (int k = 0; k < http.Instance.checkpoints[j].Count; k++)
                    {
                        if (http.Instance.checkpoints[j][k].floor == floors[i].level.ToString())
                        {
                            Checkpoint checkpoint = new Checkpoint();
                            checkpoint.floor = int.Parse(http.Instance.checkpoints[j][k].floor);
                            checkpoint.position = new Vector2(http.Instance.checkpoints[j][k].positionX, http.Instance.checkpoints[j][k].positionY);
                            checkpoint.index = k;
                            checkpoint.questIndex = j;

                            checkpoint.gameObject = Instantiate(questPrefab);
                            checkpoint.gameObject.transform.position = new Vector3(http.Instance.checkpoints[j][k].positionX, map.transform.position.y + 1, http.Instance.checkpoints[j][k].positionY);
                            checkpoint.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                            checkpoint.gameObject.transform.SetParent(world.transform);
                            floors[i].checkpoints.Add(checkpoint);

                            if (http.Instance.checkpoints[j][k].floor != "0")
                            {
                                checkpoint.gameObject.SetActive(false);
                            }
                        }
                    }
                }

                List<string> floorOptions = new List<string>();
                floorOptions.Add(floors[i].level.ToString());

                if (floorSelector != null)
                {
                    floorSelector.AddOptions(floorOptions);
                }

                i += 1;
            }
        }
        while (line != null);

        reader.Close();

        for (i = 0; i < floors.Count; i++)
        {
            StreamReader objectReader;

            if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/junctions.csv"))
            {

                objectReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/junctions.csv");
                line = null;

                do
                {
                    line = objectReader.ReadLine();

                    if (line != null)
                    {
                        Junction junction = new Junction();
                        junction.position = new Vector2(float.Parse(line.Split(",")[1]), float.Parse(line.Split(",")[2]));
                        junction.rotationAngle = float.Parse(line.Split(",")[3]);

                        junction.gameObject = Instantiate(wallPrefab);
                        junction.gameObject.transform.position = new Vector3(junction.position.x, map.transform.position.y + 1, junction.position.y);
                        junction.gameObject.transform.Rotate(Vector3.up, junction.rotationAngle);
                        junction.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                        junction.gameObject.transform.SetParent(world.transform);

                        if (i != 0)
                        {
                            junction.gameObject.SetActive(false);
                        }

                        floors[i].junctions.Add(junction);
                    }
                }
                while (line != null);

                objectReader.Close();
            }

            if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/walls.csv"))
            {
                objectReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/walls.csv");
                line = null;

                do
                {
                    line = objectReader.ReadLine();

                    if (line != null)
                    {
                        Wall wall = new Wall();
                        wall.junctionOne = int.Parse(line.Split(",")[1]);
                        wall.junctionTwo = int.Parse(line.Split(",")[2]);

                        wall.gameObject = Instantiate(wallPrefab);
                        wall.gameObject.transform.position = new Vector3(Building.Instance.floors[i].junctions[wall.junctionOne].position.x
                            + (floors[i].junctions[wall.junctionTwo].position.x
                            - floors[i].junctions[wall.junctionOne].position.x) / 2,
                            map.transform.position.y + 1,
                            floors[i].junctions[wall.junctionOne].position.y
                            + (floors[i].junctions[wall.junctionTwo].position.y
                            - floors[i].junctions[wall.junctionOne].position.y) / 2);
                        wall.gameObject.transform.LookAt(new Vector3(floors[i].junctions[wall.junctionOne].position.x,
                            wall.gameObject.transform.position.y, floors[i].junctions[wall.junctionOne].position.y));
                        wall.gameObject.transform.localScale = new Vector3(0.5f, 0.5f,
                            Vector2.Distance(floors[i].junctions[wall.junctionTwo].position,
                            floors[i].junctions[wall.junctionOne].position));
                        wall.gameObject.transform.SetParent(world.transform);

                        if (i != 0)
                        {
                            wall.gameObject.SetActive(false);
                        }

                        floors[i].walls.Add(wall);
                    }
                }
                while (line != null);

                objectReader.Close();
            }

            if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/windows.csv"))
            {
                objectReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/windows.csv");
                line = null;

                do
                {
                    line = objectReader.ReadLine();

                    if (line != null)
                    {
                        Window window = new Window();
                        window.position = new Vector2(float.Parse(line.Split(",")[1]), float.Parse(line.Split(",")[2]));
                        window.rotationAngle = float.Parse(line.Split(",")[3]);
                        window.width = float.Parse(line.Split(",")[4]);

                        window.gameObject = Instantiate(wallPrefab);
                        window.gameObject.transform.position = new Vector3(window.position.x, map.transform.position.y + 1, window.position.y);
                        window.gameObject.transform.Rotate(Vector3.up, window.rotationAngle);
                        window.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, window.width);
                        window.gameObject.transform.SetParent(world.transform);

                        if (i != 0)
                        {
                            window.gameObject.SetActive(false);
                        }

                        floors[i].windows.Add(window);
                    }
                }
                while (line != null);

                objectReader.Close();
            }

            if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/doors.csv"))
            {
                objectReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/doors.csv");
                line = null;

                do
                {
                    line = objectReader.ReadLine();

                    if (line != null)
                    {
                        Door door = new Door();
                        door.position = new Vector2(float.Parse(line.Split(",")[1]), float.Parse(line.Split(",")[2]));
                        door.rotationAngle = float.Parse(line.Split(",")[3]);
                        door.width = float.Parse(line.Split(",")[4]);
                        door.floor = int.Parse(line.Split(",")[5]);
                        door.worldGameObject = null;

                        door.content = new Multimedia();
                        door.content.title = line.Split(",")[6];
                        door.content.description = line.Split(",")[7];
                        door.content.audio = line.Split(",")[8];
                        door.content.video = line.Split(",")[9];
                        door.content.currentImage = 0;
                        door.content.current3DModel = 0;

                        door.gameObject = Instantiate(nodePrefab);
                        door.gameObject.transform.position = new Vector3(door.position.x, map.transform.position.y + 1, door.position.y);
                        door.gameObject.transform.Rotate(Vector3.up, door.rotationAngle);
                        door.gameObject.transform.localScale = new Vector3(door.gameObject.transform.localScale.x, door.gameObject.transform.localScale.y, door.width);
                        door.gameObject.transform.SetParent(world.transform);

                        door.content.images = new List<string>();
                        door.content.models = new List<string>();
                        door.content.mtls = new List<string>();
                        door.content.pngs = new List<List<string>>();

                        StreamReader attachmentReader;
                        string attachmentLine = null;

                        if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + line.Split(",")[0] + "/images.csv"))
                        {
                            attachmentReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + line.Split(",")[0] + "/images.csv");
                            attachmentLine = null;

                            do
                            {
                                attachmentLine = attachmentReader.ReadLine();

                                if (attachmentLine != null)
                                {
                                    door.content.images.Add(attachmentLine);
                                }
                            }
                            while (attachmentLine != null);

                            attachmentReader.Close();
                        }

                        if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + line.Split(",")[0] + "/models.csv"))
                        {
                            attachmentReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + line.Split(",")[0] + "/models.csv");
                            attachmentLine = null;

                            do
                            {
                                attachmentLine = attachmentReader.ReadLine();

                                if (attachmentLine != null)
                                {
                                    door.content.models.Add(attachmentLine);
                                }
                            }
                            while (attachmentLine != null);

                            attachmentReader.Close();
                        }

                        if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + line.Split(",")[0] + "/mtls.csv"))
                        {
                            attachmentReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + line.Split(",")[0] + "/mtls.csv");
                            attachmentLine = null;

                            do
                            {
                                attachmentLine = attachmentReader.ReadLine();

                                if (attachmentLine != null)
                                {
                                    door.content.mtls.Add(attachmentLine);
                                }
                            }
                            while (attachmentLine != null);

                            attachmentReader.Close();
                        }

                        if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + line.Split(",")[0] + "/textures.csv"))
                        {
                            attachmentReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + line.Split(",")[0] + "/textures.csv");
                            attachmentLine = null;
                            int currentModel = -1;

                            do
                            {
                                attachmentLine = attachmentReader.ReadLine();

                                if (attachmentLine != null)
                                {
                                    if (currentModel != int.Parse(attachmentLine.Split(",")[0]))
                                    {
                                        door.content.pngs.Add(new List<string>());
                                        currentModel = int.Parse(attachmentLine.Split(",")[0]);
                                    }

                                    door.content.pngs[currentModel].Add(attachmentLine.Split(",")[1]);
                                }
                            }
                            while (attachmentLine != null);

                            attachmentReader.Close();
                        }

                        if (i != 0)
                        {
                            door.gameObject.SetActive(false);
                        }

                        floors[i].doors.Add(door);
                    }
                }
                while (line != null);

                objectReader.Close();
            }

            if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/itemCategories.csv"))
            {
                objectReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/itemCategories.csv");
                line = null;

                do
                {
                    line = objectReader.ReadLine();

                    if (line != null)
                    {
                        ItemCategory itemCategory = new ItemCategory();
                        itemCategory.name = line.Split(",")[1];
                        itemCategory.items = new List<Item>();
                        string itemCategoryId = line.Split(",")[0];
                        itemCategory.items = new List<Building.Item>();

                        StreamReader itemReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + itemCategoryId + "/items.csv");
                        string itemLine = null;

                        do
                        {
                            itemLine = itemReader.ReadLine();

                            if (itemLine != null)
                            {
                                Item item = new Item();
                                item.position = new Vector2(float.Parse(itemLine.Split(",")[1]), float.Parse(itemLine.Split(",")[2]));
                                item.rotation = new Quaternion(float.Parse(itemLine.Split(",")[3]), float.Parse(itemLine.Split(",")[4]), float.Parse(itemLine.Split(",")[5]), float.Parse(itemLine.Split(",")[6]));
                                item.width = float.Parse(itemLine.Split(",")[7]);
                                item.length = float.Parse(itemLine.Split(",")[8]);
                                item.floor = int.Parse(itemLine.Split(",")[9]);
                                item.worldGameObject = null;

                                item.content = new Multimedia();
                                item.content.title = itemLine.Split(",")[10];
                                item.content.description = itemLine.Split(",")[11];
                                item.content.audio = itemLine.Split(",")[12];
                                item.content.video = itemLine.Split(",")[13];
                                item.content.currentImage = 0;
                                item.content.current3DModel = 0;

                                item.gameObject = Instantiate(nodePrefab);
                                item.gameObject.transform.position = new Vector3(item.position.x, map.transform.position.y + 1, item.position.y);
                                item.gameObject.transform.rotation = new Quaternion(item.rotation.x, item.rotation.y, item.rotation.z, item.rotation.w);
                                item.gameObject.transform.localScale = new Vector3(item.length, item.gameObject.transform.localScale.y, item.width);
                                item.gameObject.transform.SetParent(world.transform);

                                item.content.images = new List<string>();
                                item.content.models = new List<string>();
                                item.content.mtls = new List<string>();
                                item.content.pngs = new List<List<string>>();

                                StreamReader attachmentReader;
                                string attachmentLine = null;

                                if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + itemCategoryId + "/" + itemLine.Split(",")[0] + "/images.csv"))
                                {
                                    attachmentReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + itemCategoryId + "/" + itemLine.Split(",")[0] + "/images.csv");
                                    attachmentLine = null;

                                    do
                                    {
                                        attachmentLine = attachmentReader.ReadLine();

                                        if (attachmentLine != null)
                                        {
                                            item.content.images.Add(attachmentLine);
                                        }
                                    }
                                    while (attachmentLine != null);

                                    attachmentReader.Close();
                                }

                                if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + itemCategoryId + "/" + itemLine.Split(",")[0] + "/models.csv"))
                                {
                                    attachmentReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + itemCategoryId + "/" + itemLine.Split(",")[0] + "/models.csv");
                                    attachmentLine = null;

                                    do
                                    {
                                        attachmentLine = attachmentReader.ReadLine();

                                        if (attachmentLine != null)
                                        {
                                            item.content.models.Add(attachmentLine);
                                        }
                                    }
                                    while (attachmentLine != null);

                                    attachmentReader.Close();
                                }

                                if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + itemCategoryId + "/" + itemLine.Split(",")[0] + "/mtls.csv"))
                                {
                                    attachmentReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + itemCategoryId + "/" + itemLine.Split(",")[0] + "/mtls.csv");
                                    attachmentLine = null;

                                    do
                                    {
                                        attachmentLine = attachmentReader.ReadLine();

                                        if (attachmentLine != null)
                                        {
                                            item.content.mtls.Add(attachmentLine);
                                        }
                                    }
                                    while (attachmentLine != null);

                                    attachmentReader.Close();
                                }

                                if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + itemCategoryId + "/" + itemLine.Split(",")[0] + "/textures.csv"))
                                {
                                    attachmentReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/" + itemCategoryId + "/" + itemLine.Split(",")[0] + "/textures.csv");
                                    attachmentLine = null;
                                    int currentModel = -1;

                                    do
                                    {
                                        attachmentLine = attachmentReader.ReadLine();

                                        if (attachmentLine != null)
                                        {
                                            if (currentModel != int.Parse(attachmentLine.Split(",")[0]))
                                            {
                                                item.content.pngs.Add(new List<string>());
                                                currentModel = int.Parse(attachmentLine.Split(",")[0]);
                                            }

                                            item.content.pngs[currentModel].Add(attachmentLine.Split(",")[1]);
                                        }
                                    }
                                    while (attachmentLine != null);

                                    attachmentReader.Close();
                                }

                                if (i != 0)
                                {
                                    item.gameObject.SetActive(false);
                                }

                                itemCategory.items.Add(item);
                            }
                        }
                        while (itemLine != null);

                        itemReader.Close();
                        floors[i].itemCategories.Add(itemCategory);
                    }
                }
                while (line != null);
                objectReader.Close();
            }

            if (File.Exists(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/edges.csv"))
            { 
                objectReader = new StreamReader(Application.persistentDataPath + "/" + buildingIndex + "/" + floors[i]._id + "/edges.csv");
                line = null;

                do
                {
                    line = objectReader.ReadLine();

                    if (line != null)
                    {
                        Edge edge = new Edge();
                        edge.positionOne = new Vector2(float.Parse(line.Split(",")[1]), float.Parse(line.Split(",")[2]));
                        edge.positionTwo = new Vector2(float.Parse(line.Split(",")[3]), float.Parse(line.Split(",")[4]));
                        edge.nameOne = line.Split(",")[5];
                        edge.nameTwo = line.Split(",")[6];
                        edge.floorOne = int.Parse(line.Split(",")[7]);
                        edge.floorTwo = int.Parse(line.Split(",")[8]);

                        edge.gameObject = Instantiate(edgePrefab);
                        edge.gameObject.transform.position = new Vector3(edge.positionOne.x + (edge.positionTwo.x - edge.positionOne.x) / 2,
                            map.transform.position.y + 1, edge.positionOne.y + (edge.positionTwo.y - edge.positionOne.y) / 2);
                        edge.gameObject.transform.LookAt(new Vector3(edge.positionOne.x, edge.gameObject.transform.position.y, edge.positionOne.y));
                        edge.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, Vector2.Distance(edge.positionOne, edge.positionTwo));
                        edge.gameObject.transform.SetParent(world.transform);

                        if (i != 0 && edge.floorOne == edge.floorTwo)
                        {
                            edge.gameObject.SetActive(false);
                        }

                        string name = "";
                        float length = 0.0f;
                        int edgeFloor = 0;
                        GameObject instance = null;

                        for (int j = 0; j < floors.Count; j++)
                        {
                            if (floors[j].level == i)
                            {
                                for (int k = 0; k < floors[j].itemCategories.Count; k++)
                                {
                                    for (int ii = 0; ii < floors[j].itemCategories[k].items.Count; ii++)
                                    {
                                        if (floors[j].itemCategories[k].items[ii].position.x == edge.positionOne.x &&
                                            floors[j].itemCategories[k].items[ii].position.y == edge.positionOne.y)
                                        {
                                            if (floors[j].itemCategories[k].name == "Stairs")
                                            {
                                                length = floors[j].itemCategories[k].items[ii].length;
                                            }
                                            else
                                            {
                                                length = floors[j].itemCategories[k].items[ii].width;
                                            }

                                            name = floors[j].itemCategories[k].name + " " + (k + 1).ToString() + " " + (ii + 1).ToString();
                                            edgeFloor = floors[j].itemCategories[k].items[ii].floor;
                                            instance = floors[j].itemCategories[k].items[ii].gameObject;

                                            if (http.Instance.userType == 2)
                                            {
                                                Navigation.Instance.graph.AddNode(new Vector2(edge.positionOne.x, edge.positionOne.y), name, edgeFloor, length, instance);
                                            }
                                        }

                                        if (floors[j].itemCategories[k].items[ii].position.x == edge.positionTwo.x &&
                                            floors[j].itemCategories[k].items[ii].position.y == edge.positionTwo.y)
                                        {
                                            if (floors[j].itemCategories[k].name == "Stairs")
                                            {
                                                length = floors[j].itemCategories[k].items[ii].length;
                                            }
                                            else
                                            {
                                                length = floors[j].itemCategories[k].items[ii].width;
                                            }

                                            name = floors[j].itemCategories[k].name + " " + (k + 1).ToString() + " " + (ii + 1).ToString();
                                            edgeFloor = floors[j].itemCategories[k].items[ii].floor;
                                            instance = floors[j].itemCategories[k].items[ii].gameObject;

                                            if (http.Instance.userType == 2)
                                            {
                                                Navigation.Instance.graph.AddNode(new Vector2(edge.positionTwo.x, edge.positionTwo.y), name, edgeFloor, length, instance);
                                            }
                                        }
                                    }
                                }

                                for (int k = 0; k < floors[j].doors.Count; k++)
                                {
                                    if (floors[j].doors[k].position.x == edge.positionOne.x &&
                                        floors[j].doors[k].position.y == edge.positionOne.y)
                                    {
                                        length = floors[j].doors[k].width;
                                        name = "Door " + (k + 1).ToString();
                                        edgeFloor = floors[j].doors[k].floor;
                                        instance = floors[j].doors[k].gameObject;
                                        if (http.Instance.userType == 2)
                                        {
                                            Navigation.Instance.graph.AddNode(new Vector2(edge.positionOne.x, edge.positionOne.y), name, edgeFloor, length, instance);
                                        }
                                    }

                                    if (floors[j].doors[k].position.x == edge.positionTwo.x &&
                                        floors[j].doors[k].position.y == edge.positionTwo.y)
                                    {
                                        length = floors[j].doors[k].width;
                                        name = "Door " + (k + 1).ToString();
                                        edgeFloor = floors[j].doors[k].floor;
                                        instance = floors[j].doors[k].gameObject;

                                        if (http.Instance.userType == 2)
                                        {
                                            Navigation.Instance.graph.AddNode(new Vector2(edge.positionTwo.x, edge.positionTwo.y), name, edgeFloor, length, instance);
                                        }
                                    }
                                }
                            }
                        }

                        floors[i].edges.Add(edge);
                    }
                }
                while (line != null);

                objectReader.Close();
            }
        }
    }

    public IEnumerator DownloadCurrentBuilding(int buildingIndex)
    {
        if (!Directory.Exists(Application.persistentDataPath + "/" + http.Instance.buildings.documents[buildingIndex]._id))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/" + http.Instance.buildings.documents[buildingIndex]._id);

            for (int i = 0; i < http.Instance.buildings.documents[buildingIndex].floors; i++)
            {
                yield return StartCoroutine(http.Instance.GetFloor("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                    i, http.Instance.buildings.documents[buildingIndex]._id, -1, null));
            }
        }
        else
        {
            LoadBuilding(http.Instance.buildings.documents[buildingIndex]._id);
        }

        if (floorSelector != null)
        {
            floorSelector.value = 0;
        }

        currentFloor = 0;
    }
    public IEnumerator DownloadBuildings()
    {
        http.Instance.buildings.documents.Clear();
        for (int i = 0; i < http.Instance.currentUser.buildings.Count; i++)
        {
            yield return StartCoroutine(http.Instance.GetBuildings("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                http.Instance.currentUser.buildings[i], i, false));
        }

        currentFloor = 0;
        setupBuildings = true;
    }

    public void SelectFloor(TMP_Dropdown change)
    {
        for (int i = 0; i < floors[currentFloor].junctions.Count; i++)
        {
            floors[currentFloor].junctions[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < floors[currentFloor].walls.Count; i++)
        {
            floors[currentFloor].walls[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < floors[currentFloor].windows.Count; i++)
        {
            floors[currentFloor].windows[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < floors[currentFloor].doors.Count; i++)
        {
            floors[currentFloor].doors[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < floors[currentFloor].itemCategories.Count; i++)
        {
            for (int j = 0; j < floors[currentFloor].itemCategories[i].items.Count; j++)
            {
                floors[currentFloor].itemCategories[i].items[j].gameObject.SetActive(false);
            }
        }

        for (int i = 0; i < floors[currentFloor].edges.Count; i++)
        {
            floors[currentFloor].edges[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < floors.Count; i++)
        {
            if (floors[i].level.ToString() == change.options[change.value].text)
            {
                if (floors[i].map != null && floors[i].map != "")
                {
                    StartCoroutine(GetGroundMap(i));
                }
                else
                {
                    Renderer renderer = map.GetComponent<Renderer>();
                    renderer.material.SetTexture("_MainTex", new Texture2D(1, 1));
                }

                switchFloor = true;

                map.transform.localScale = new Vector3(floors[i].width, map.transform.localScale.y, floors[i].length);
                map.transform.position = floors[i].position;
                map.transform.rotation = floors[i].anchorRotation;
                degrees.text = map.transform.eulerAngles.y.ToString("0") + " degrees";
                orientationSelector.value = map.transform.eulerAngles.y;
                Quaternion auxRotation = world.transform.GetChild(0).rotation;

                world.transform.rotation = new Quaternion(0, 0, 0, 1);
                world.transform.position = new Vector3(0, 1001, 0);
                RotateAroundOrigin(map.transform, world.transform, orientationSelector.value - floors[currentFloor].yEulerAngle);
                world.transform.GetChild(0).rotation = auxRotation;
                minimapCamera.transform.position = floors[i].anchorPosition;

                for (int j = 0; j < floors[i].junctions.Count; j++)
                {
                    floors[i].junctions[j].gameObject.SetActive(true);
                    Debug.Log("!!!");
                    Debug.Log(floors[i].junctions[j].gameObject.transform.position.y);
                    floors[i].junctions[j].gameObject.transform.position = new Vector3(floors[i].junctions[j].gameObject.transform.position.x,
                                1001, floors[i].junctions[j].gameObject.transform.position.z);
                    Debug.Log(floors[i].junctions[j].gameObject.transform.position.y);
                }

                for (int j = 0; j < floors[i].walls.Count; j++)
                {
                    floors[i].walls[j].gameObject.SetActive(true);
                    floors[i].walls[j].gameObject.transform.position = new Vector3(floors[i].walls[j].gameObject.transform.position.x,
                                1001, floors[i].walls[j].gameObject.transform.position.z);
                }

                for (int j = 0; j < floors[i].windows.Count; j++)
                {
                    floors[i].windows[j].gameObject.SetActive(true);
                    floors[i].windows[j].gameObject.transform.position = new Vector3(floors[i].windows[j].gameObject.transform.position.x,
                                1001, floors[i].windows[j].gameObject.transform.position.z);
                }

                for (int j = 0; j < floors[i].doors.Count; j++)
                {
                    floors[i].doors[j].gameObject.SetActive(true);
                    floors[i].doors[j].gameObject.transform.position = new Vector3(floors[i].doors[j].gameObject.transform.position.x,
                                1001, floors[i].doors[j].gameObject.transform.position.z);
                }

                for (int j = 0; j < floors[i].itemCategories.Count; j++)
                {
                    for (int k = 0; k < floors[i].itemCategories[j].items.Count; k++)
                    {
                        floors[i].itemCategories[j].items[k].gameObject.SetActive(true);
                        floors[i].itemCategories[j].items[k].gameObject.transform.position = new Vector3(floors[i].itemCategories[j].items[k].gameObject.transform.position.x,
                                1001, floors[i].itemCategories[j].items[k].gameObject.transform.position.z);
                    }
                }

                for (int j = 0; j < floors[i].edges.Count; j++)
                {
                    floors[i].edges[j].gameObject.SetActive(true);
                    floors[i].edges[j].gameObject.transform.position = new Vector3(floors[i].edges[j].gameObject.transform.position.x,
                                1001, floors[i].edges[j].gameObject.transform.position.z);
                }

                currentFloor = i;
                break;
            }
        }
    }

    public IEnumerator GetGroundMap(int index)
    {
        yield return StartCoroutine(http.Instance.DownloadFile(floors[index].map, "ground"));
        Renderer renderer = Building.Instance.map.GetComponent<Renderer>();
        Texture2D texture = http.Instance.LoadTextureFromFile(Application.persistentDataPath + "/" + "ground");
        renderer.material.SetTexture("_MainTex", texture);
        File.Delete(Application.persistentDataPath + "/" + "ground");
    }

    public void SetStartingPoint()
    {
        Vector3[] corners = new Vector3[4];
        minimap.GetComponent<RectTransform>().GetWorldCorners(corners);
        Rect newRect = new Rect(corners[0], corners[2] - corners[0]);

        float xPositionDeltaPoint = Pointer.current.position.ReadValue().x - newRect.x;
        float yPositionDeltaPoint = Pointer.current.position.ReadValue().y - newRect.y;

        float compensateForScalingX = 200 * canvas.GetComponent<Canvas>().scaleFactor;
        float compensateForScalingY = 200 * canvas.GetComponent<Canvas>().scaleFactor;

        if (compensateForScalingY == 0)
        {
            compensateForScalingY = 200;
        }

        float xPositionCameraCoordinates = (xPositionDeltaPoint / compensateForScalingX);
        float yPositionCameraCoordinates = (yPositionDeltaPoint / compensateForScalingY);

        Ray mouseray1 = minimapCamera.transform.GetComponent<Camera>().ViewportPointToRay(new Vector3(xPositionCameraCoordinates, yPositionCameraCoordinates, 0));
        RaycastHit rayhitlocation1;

        if (Physics.Raycast(mouseray1, out rayhitlocation1))
        {
            if (newRect.Contains(Pointer.current.position.ReadValue()))
            {
                minimapCamera.transform.position = new Vector3(rayhitlocation1.point.x, minimapCamera.transform.position.y, rayhitlocation1.point.z);
                floors[currentFloor].anchorPosition = minimapCamera.transform.position;
            }
        }
    }

    void RotateAroundOriginInLocalSpace(Transform localSpace, Transform origin, Transform toRotate, float angleDegrees)
    {
        // Step 1: Compute offset in local space
        Vector3 offset = toRotate.position - origin.position; // world space
        offset = localSpace.InverseTransformVector(offset);   // now in local space

        // Step 2: Apply local Y-axis rotation
        Quaternion localRotation = Quaternion.AngleAxis(angleDegrees, Vector3.up); // local Y axis
        Vector3 rotatedOffset = localRotation * offset;

        // Step 3: Convert back to world space
        Vector3 finalOffset = localSpace.TransformVector(rotatedOffset);
        Vector3 finalPosition = origin.position + finalOffset;

        // Step 4: Apply position and rotation in world space
        toRotate.position = finalPosition;
        toRotate.rotation = localRotation * toRotate.rotation;
    }

    void RotateAroundOrigin(Transform origin, Transform toRotate, float angleDegrees)
    {
        // Step 1: Translate toRotate relative to origin
        Vector3 offset = toRotate.position - origin.position;

        // Step 2: Rotate the offset around Y axis
        Quaternion rotation = Quaternion.AngleAxis(angleDegrees, Vector3.up);
        Vector3 rotatedOffset = rotation * offset;

        // Step 3: Update position
        toRotate.position = origin.position + rotatedOffset;

        // Step 4: Rotate toRotate itself (so it looks rotated)
        toRotate.rotation = rotation * toRotate.rotation;
    }

    public void SetStartingOrientation()
    {
        if (switchFloor == false)
        {
            degrees.text = orientationSelector.value.ToString("0") + " degrees";
            map.transform.rotation = new Quaternion(0, 0, 0, 1);
            map.transform.Rotate(Vector3.up, orientationSelector.value);
            floors[currentFloor].anchorRotation = map.transform.rotation; 
            Quaternion auxRotation = world.transform.GetChild(0).rotation;
            world.transform.rotation = new Quaternion(0, 0, 0, 1);
            world.transform.position = new Vector3(0, 1001, 0);
            RotateAroundOrigin(map.transform, world.transform, orientationSelector.value - floors[currentFloor].yEulerAngle);
            world.transform.GetChild(0).rotation = auxRotation;
            floors[currentFloor].anchorPosition = minimapCamera.transform.position;
        }
        else
        {
            switchFloor = false;
        }
    }

    public Pose GetMapPose(Transform anchor)
    {
        Pose result = new Pose();
        GameObject tempRepresentation = new GameObject();
        tempRepresentation.transform.rotation = world.transform.rotation;
        tempRepresentation.transform.position = new Vector3(floors[currentFloor].anchorPosition.x, anchor.position.y, floors[currentFloor].anchorPosition.z);
        result.position = tempRepresentation.transform.position;
        result.rotation = tempRepresentation.transform.rotation;
        Destroy(tempRepresentation);

        return result;
    }

    public Pose GetInitialPose(Transform anchor)
    {
        Pose result = new Pose();
        GameObject tempRepresentation = new GameObject();
        tempRepresentation.transform.rotation = new Quaternion(0, 0, 0, 1);
        tempRepresentation.transform.position = new Vector3(0, 0, 0);
        tempRepresentation.transform.SetParent(anchor);
        result.position = tempRepresentation.transform.localPosition;
        result.rotation = tempRepresentation.transform.localRotation;
        Destroy(tempRepresentation);

        return result;
    }
}
