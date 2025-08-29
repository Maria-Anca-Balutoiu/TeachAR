using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;

public class UserMovement : MonoBehaviour
{
    public Camera FirstPersonCamera;
    public Camera OrthoGraphicCamera;
    public Vector3 displacement = new Vector3(0, 0, 0);
    public GameObject user;
    public TMP_Text debug;
    public List<ARRaycastHit> m_Hits;
    bool isPressed;
    ARControls controls;

    public static UserMovement Instance { get; private set; }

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
        m_Hits = new List<ARRaycastHit>();

        if (http.Instance.userType == 2)
        {
           StartCoroutine(DownloadClasses());
        }
    }

    public IEnumerator DownloadClasses()
    {
        yield return StartCoroutine(http.Instance.GetClasses("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find"));
        Building.Instance.questsDownloaded = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Building.Instance.mapSaved == true)
        {
            if (http.Instance.userType == 0)
            {
                user.transform.rotation = Quaternion.Euler(90, 270, -Building.Instance.cameraCopy.transform.localRotation.eulerAngles.y);
                OrthoGraphicCamera.transform.position = displacement + new Vector3(Building.Instance.cameraCopy.transform.localPosition.x * 10,
                                                      0, Building.Instance.cameraCopy.transform.localPosition.z * 10);
            }
            else
            {
                if (http.Instance.userType == 2)
                {
                    user.transform.rotation = Quaternion.Euler(90, 270, -Building.Instance.cameraCopy.transform.rotation.eulerAngles.y);
                    OrthoGraphicCamera.transform.position = displacement + new Vector3(Building.Instance.cameraCopy.transform.localPosition.x * 10,
                                                            0, Building.Instance.cameraCopy.transform.localPosition.z * 10);
                }
            }
            
            if (http.Instance.userType == 2)
            {
                for (int i = 0; i < Building.Instance.floors[Building.Instance.currentFloor].doors.Count; i++)
                {
                    Building.Instance.floors[Building.Instance.currentFloor].doors[i].worldGameObject.transform.LookAt(2 * Building.Instance.floors[Building.Instance.currentFloor].doors[i].worldGameObject.transform.position - CloudAnchorObjectPlacement.Instance.FirstPersonCamera.transform.position);
                }

                for (int i = 0; i < Building.Instance.floors[Building.Instance.currentFloor].itemCategories.Count; i++)
                {
                    if (Building.Instance.floors[Building.Instance.currentFloor].itemCategories[i].name == "Interest Point")
                    {
                        for (int j = 0; j < Building.Instance.floors[Building.Instance.currentFloor].itemCategories[i].items.Count; j++)
                        {
                            Building.Instance.floors[Building.Instance.currentFloor].itemCategories[i].items[j].worldGameObject.transform.LookAt(2 * Building.Instance.floors[Building.Instance.currentFloor].itemCategories[i].items[j].worldGameObject.transform.position - CloudAnchorObjectPlacement.Instance.FirstPersonCamera.transform.position);
                        }
                    }
                }

                if (Pointer.current == null || isPressed == false)
                {
                    return;
                }

                Vector2 touchPosition = Pointer.current.position.ReadValue();
                RaycastHit hit;
                Ray ray = CloudAnchorManager.Instance.arCamera.ScreenPointToRay(touchPosition);

                
                if (Physics.Raycast(ray, out hit))
                {
                    if (EventSystem.current.IsPointerOverGameObject() == false)
                    {
                        if (hit.collider.gameObject.tag == "QuestStart")
                        {
                            StartCoroutine(MenuButtons.Instance.ViewQuest(int.Parse(hit.collider.gameObject.name), false, -1, false));
                        }
                        else
                        {
                            if (hit.collider.gameObject.tag == "CheckpointStart")
                            {
                                Debug.Log(hit.collider.gameObject.name);
                                MenuButtons.Instance.ViewCheckpoint(int.Parse(hit.collider.gameObject.name.Split("-")[1]), int.Parse(hit.collider.gameObject.name.Split("-")[0]), true);
                            }
                        }
                    }
                }
            }
        }
    }
}
