using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;
using Google.XR.ARCoreExtensions;

[RequireComponent(typeof(ARRaycastManager))]
public class CloudAnchorObjectPlacement : MonoBehaviour
{
    /// <summary>
    /// The object instantiated as a result of a successful raycast intersection with a plane.
    /// </summary>
    public GameObject spawnedObject { get; private set; }

    /// <summary>
    /// The first-person camera being used to render the passthrough camera image (i.e. AR
    /// background).
    /// </summary>
    public Camera FirstPersonCamera;

    /// <summary>
    /// A prefab to place an object when a raycast from a user touch hits a plane.
    /// </summary>
    public GameObject prefab;

    public List<GameObject> anchors { get; private set; }
    public List<GameObject> minimapAnchors { get; private set; }

    ARControls controls;
    bool isPressed;
    public bool reset;
    bool init;

    public static CloudAnchorObjectPlacement Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }

        m_RaycastManager = GetComponent<ARRaycastManager>();
        anchors = new List<GameObject>();
        minimapAnchors = new List<GameObject>();
        spawnedObject = null;
        controls = new ARControls();
        reset = false;
        init = true;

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

    bool TryGetTouchPosition(out Vector2 touchPosition)
    {
        if (Pointer.current == null || isPressed == false)
        {
            touchPosition = default;
            return false;
        }

        touchPosition = Pointer.current.position.ReadValue();
        return true;
        //Touch touch;
        //if (Input.touchCount < 1 || (touch = Input.GetTouch(0)).phase != TouchPhase.Began)
        //{
        //    touchPosition = default;
        //    return false;
        //}

        //if (Input.touchCount > 0)
        //{
        //    if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
        //    {
        //        touchPosition = default;
        //        return false;
        //    }

        //    touchPosition = Input.GetTouch(0).position;
        //    return true;
        //}

        //touchPosition = default;
        //return false;
    }

    // Update is called once per frame
    void Update()
    {
        /* Add only one cube on scene */
        if (spawnedObject != null)
            return;

        if (!TryGetTouchPosition(out Vector2 touchPosition))
            return;

        if (Building.Instance.mapSaved == false)
            return;

        if (m_RaycastManager.Raycast(touchPosition, s_Hits, TrackableType.PlaneWithinPolygon))
        {
            var hitPose = s_Hits[0].pose;

            /* Instantiate a new prefab on scene */
            spawnedObject = Instantiate(prefab, hitPose.position, hitPose.rotation);

            /* Attach an anchor to the prefab */
            ARAnchor anchor = spawnedObject.AddComponent<ARAnchor>();
            spawnedObject.transform.parent = anchor.transform;

            /* Send the anchor to ARCloudAnchorManager */
            CloudAnchorManager.Instance.QueueAnchor(anchor);

            var minimapAnchor = Instantiate(prefab, hitPose.position * 10 + UserMovement.Instance.displacement, hitPose.rotation);
            //minimapAnchor.transform.SetParent(Building.Instance.world.transform);
            //minimapAnchor.transform.localPosition = new Vector3(minimapAnchor.transform.localPosition.x, 0, minimapAnchor.transform.localPosition.z);
            minimapAnchor.transform.position = new Vector3(minimapAnchor.transform.position.x, 1001, minimapAnchor.transform.position.z);
            minimapAnchor.transform.localScale *= 10;
        }
    }

    /* Add the object on scene after the anchor has been resolved */
    public void RecreatePlacement(ARCloudAnchor anchor, int index)
    {
        CloudAnchorManager.Instance.anchors[index].instance = Instantiate(prefab, anchor.transform.position, anchor.transform.rotation);
        CloudAnchorManager.Instance.anchors[index].instance.transform.parent = anchor.transform;
        CloudAnchorManager.Instance.anchors[index].anchor = anchor;
        anchors.Add(CloudAnchorManager.Instance.anchors[index].instance);
        UserMovement.Instance.user.SetActive(true);

        if (init == false)
        {
            if (/*Building.Instance.createMinimap == true &&*/ Navigation.Instance.climbing == 0.0f)
            {
                for (int i = 0; i < Building.Instance.floors.Count; i++)
                {
                    if (Building.Instance.floors[i]._id == http.Instance.cloudAnchors[index].floorId)
                    {
                        if (Navigation.Instance.reachFloor == true /*|| ExploreBuilding.Instance.isInElevator == true*/)
                        {
                            if (i != Building.Instance.currentFloor)
                            {
                                if (reset == false)
                                {
                                    reset = true;
                                    Building.Instance.currentFloor = i;
                                    StartCoroutine(ExploreBuilding.Instance.ResetSession());
                                }
                                else
                                {
                                    Navigation.Instance.currentParent += 1;
                                    Navigation.Instance.targetId = Navigation.Instance.graph.path[Navigation.Instance.currentParent];
                                    Navigation.Instance.currentPosition = Navigation.Instance.targetId;
                                    Navigation.Instance.reachFloor = false;
                                    Building.Instance.currentFloor = i;
                                    //ExploreBuilding.Instance.isInElevator = false;
                                    MenuButtons.Instance.info.SetActive(false);
                                    Navigation.Instance.direction.SetActive(true);
                                    reset = false;
                                }
                            }
                            else
                            {
                                if (reset == true)
                                {
                                    Navigation.Instance.currentParent += 1;
                                    Navigation.Instance.targetId = Navigation.Instance.graph.path[Navigation.Instance.currentParent];
                                    Navigation.Instance.currentPosition = Navigation.Instance.targetId;
                                    Navigation.Instance.reachFloor = false;
                                    Building.Instance.currentFloor = i;
                                    //ExploreBuilding.Instance.isInElevator = false;
                                    MenuButtons.Instance.info.SetActive(false);
                                    Navigation.Instance.direction.SetActive(true);
                                    reset = false;
                                }
                            }
                        }
                        else
                        {
                            if (reset == false)
                            {
                                if (Building.Instance.currentFloor != i)
                                {
                                    reset = true;
                                    Building.Instance.currentFloor = i;
                                    StartCoroutine(ExploreBuilding.Instance.ResetSession());
                                }
                            }
                            else
                            {
                                reset = false;
                                MenuButtons.Instance.info.SetActive(false);
                            }
                            //ExploreBuilding.Instance.GetClosestStairsElevator();
                        }
                    }
                }
            }
        }
        else
        {
            init = false;
        }

        if (Building.Instance.mapSaved == true)
        {
            CloudAnchorManager.Instance.anchors[index].minimapInstance = Instantiate(prefab, anchor.transform.position, anchor.transform.rotation);
            
            CloudAnchorManager.Instance.anchors[index].minimapInstance.transform.position = new Vector3(CloudAnchorManager.Instance.anchors[index].minimapInstance.transform.position.x,
                1001, CloudAnchorManager.Instance.anchors[index].minimapInstance.transform.position.z);

            CloudAnchorManager.Instance.anchors[index].minimapInstance.transform.localScale *= 10;
            //Building.Instance.world.transform.SetParent(CloudAnchorManager.Instance.anchors[index].minimapInstance.transform);
        }
    }

    public void RemovePlacement()
    {
        /* Remove the cube from screen */
        for (int i = 0; i < anchors.Count; i++)
        {
            Destroy(anchors[i]);
        }

        anchors.Clear();

        if (spawnedObject != null)
        {
            Destroy(spawnedObject);
        }
    }

    static List<ARRaycastHit> s_Hits = new List<ARRaycastHit>();
    ARRaycastManager m_RaycastManager;
}
