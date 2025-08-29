using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class QuestBuilding : MonoBehaviour
{
    public class QuestJunction
    {
        public Vector2 position;
        public float rotationAngle;
        public GameObject gameObject;
    }

    public class QuestWall
    {
        public int junctionOne;
        public int junctionTwo;
        public GameObject gameObject;
    }

    public class QuestWindow
    {
        public Vector2 position;
        public float rotationAngle;
        public float width;
        public GameObject gameObject;
    }

    public class QuestDoor
    {
        public Vector2 position;
        public float rotationAngle;
        public float width;
        public int floor;
        public GameObject gameObject;
    }

    public class QuestItem
    {
        public Vector2 position;
        public Quaternion rotation;
        public float width;
        public float length;
        public string audioId;
        public string videoId;
        public int floor;
        public GameObject gameObject;
    }

    public class QuestItemCategory
    {
        public string name;
        public List<QuestItem> items;
    }

    public class QuestEdge
    {
        public Vector2 positionOne;
        public Vector2 positionTwo;
        public string nameOne;
        public string nameTwo;
        public int floorOne;
        public int floorTwo;
        public GameObject gameObject;
    }

    public class QuestFloor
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
        public List<QuestJunction> junctions;
        public List<QuestWall> walls;
        public List<QuestWindow> windows;
        public List<QuestDoor> doors;
        public List<QuestEdge> edges;
        public List<QuestItemCategory> itemCategories;
        public List<GameObject> journey;
    }

    public List<QuestFloor> floors;
    public TMP_Dropdown floorSelector;
    public int currentFloor;

    public GameObject junctionPrefab;
    public GameObject wallPrefab;
    public GameObject windowPrefab;
    public GameObject doorPrefab;
    public GameObject controlPointPrefab;
    public GameObject interestPointPrefab;
    public GameObject elevatorPrefab;
    public GameObject stairsPrefab;

    public Material buildingNormalMaterial;
    public Material doorNormalMaterial;
    public Material windowNormalMaterial;
    public Material controlPointNormalMaterial;
    public Material interestPointNormalMaterial;
    public Material elevatorPointNormalMaterial;
    public Material stairsPointNormalMaterial;

    public static QuestBuilding Instance { get; private set; }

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

        floors = new List<QuestFloor>();
        currentFloor = 0;

        floorSelector.onValueChanged.AddListener(delegate
        {
            StartCoroutine(SelectFloor(floorSelector));
        });
    }

    // Start is called before the first frame update
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator SelectFloor(TMP_Dropdown change)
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

        for (int i = 0; i < floors[currentFloor].edges.Count; i++)
        {
            floors[currentFloor].edges[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < floors[currentFloor].itemCategories.Count; i++)
        {
            for (int j = 0; j < floors[currentFloor].itemCategories[i].items.Count; j++)
            {
                floors[currentFloor].itemCategories[i].items[j].gameObject.SetActive(false);
            }
        }

        for (int i = 0; i < floors[currentFloor].journey.Count; i++)
        {
            floors[currentFloor].journey[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < floors.Count; i++)
        {
            if (floors[i].level.ToString() == change.options[change.value].text)
            {
                if (floors[i].map != null && floors[i].map != "")
                {
                    Task<byte[]> downloadTask = http.Instance.fileUploader.DownloadFileInChunksAsync(floors[i].map);
                    yield return new WaitUntil(() => downloadTask.IsCompleted);
                    byte[] fileData = downloadTask.Result;
                    Texture2D texture = new Texture2D(2, 2);
                    texture.LoadImage(fileData);
                    Renderer renderer = MenuButtons.Instance.ground.GetComponent<Renderer>();
                    renderer.material.SetTexture("_MainTex", texture);
                }
                else
                {
                    Renderer renderer = MenuButtons.Instance.ground.GetComponent<Renderer>();
                    renderer.material.SetTexture("_MainTex", new Texture2D(1, 1));
                }

                MenuButtons.Instance.ground.transform.localScale = new Vector3(floors[i].width, MenuButtons.Instance.ground.transform.localScale.y, floors[i].length);
                MenuButtons.Instance.ground.transform.position = floors[i].position;
                MenuButtons.Instance.ground.transform.rotation = floors[i].rotation;

                for (int j = 0; j < floors[i].junctions.Count; j++)
                {
                    floors[i].junctions[j].gameObject.SetActive(true);
                }

                for (int j = 0; j < floors[i].walls.Count; j++)
                {
                    floors[i].walls[j].gameObject.SetActive(true);
                }

                for (int j = 0; j < floors[i].windows.Count; j++)
                {
                    floors[i].windows[j].gameObject.SetActive(true);
                }

                for (int j = 0; j < floors[i].doors.Count; j++)
                {
                    floors[i].doors[j].gameObject.SetActive(true);
                }

                for (int j = 0; j < floors[i].edges.Count; j++)
                {
                    floors[i].edges[j].gameObject.SetActive(true);
                }

                for (int j = 0; j < floors[i].itemCategories.Count; j++)
                {
                    for (int k = 0; k < floors[i].itemCategories[j].items.Count; k++)
                    {
                        floors[i].itemCategories[j].items[k].gameObject.SetActive(true);
                    }
                }

                for (int j = 0; j < floors[i].journey.Count; j++)
                {
                    floors[i].journey[j].gameObject.SetActive(true);
                }

                currentFloor = i;
                break;
            }
        }
    }
}
