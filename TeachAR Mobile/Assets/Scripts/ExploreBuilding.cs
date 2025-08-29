using Google.XR.ARCoreExtensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ExploreBuilding : MonoBehaviour
{
    public ARSession session;
    public int currentAnchor;
    public int oldAnchor;
    public float minDistance;
    public bool reset;
    //public bool isInElevator;
    bool init;
    float timeoutDuration;

    public static ExploreBuilding Instance { get; private set; }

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
        oldAnchor = -1;
        Building.Instance.explore = true;
        init = true;
        reset = false;
        timeoutDuration = 2.0f;
        //isInElevator = false;
        minDistance = -1.0f;
    }

    // Start is called before the first frame update
    void Start()
    {
    //   StartCoroutine(CheckIfInElevator());
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(CloudAnchorManager.Instance.arCamera.transform.position);
        //if (Input.GetKeyDown(KeyCode.Q))
        //{
        //    if (currentAnchor == 0)
        //    {
        //        currentAnchor = 1;
        //        oldAnchor = -1;
        //    }
        //    else
        //    {
        //        if (currentAnchor == 1)
        //        {
        //            currentAnchor = 0;
        //            oldAnchor = -1;
        //        }
        //        else
        //        {
        //            if (oldAnchor == 0)
        //            {
        //                currentAnchor = 1;
        //            }
        //            else
        //            {
        //                currentAnchor = 0;
        //            }
        //        }
        //    }
        //}
        //for (int i = 0; i < CloudAnchorManager.Instance.anchors.Count; i++)
        //{
        //    Debug.Log($"{i} {CloudAnchorManager.Instance.anchors[i].resolvePromise.State}");
        //}
    }

    public void GetClosestAnchor()
    {
        if (reset == true)
        {
            currentAnchor = -1;
            return;
        }
        //if (oldAnchor == 13)
        //    currentAnchor = 12;
        //else
        //    currentAnchor = 13;

        ////if (oldAnchor == 1)
        ////{
        ////    currentAnchor = 1;
        ////}
        //////if (oldAnchor == currentAnchor)
        //////{
        //////    currentAnchor = -1;
        //////}
        //////if (currentAnchor != -1)
        //////{
        //////    oldAnchor = currentAnchor;
        //////}
        //return;

        //if (init == true)
        //{
        //    currentAnchor = 12;
        //    init = false;
        //    return;
        //}

        //if (oldAnchor == -2)
        //{
        //    currentAnchor = 11;
        //}
        //else
        //{

        if (currentAnchor != -1)
        {
            oldAnchor = currentAnchor;
        }

        minDistance = -1.0f;
        currentAnchor = -1;

        for (int i = 0; i < CloudAnchorManager.Instance.anchors.Count; i++)
        {
            if (CloudAnchorManager.Instance.anchors[i].resolvePromise.State == PromiseState.Done)
            {
                if (CloudAnchorManager.Instance.anchors[i].anchor.trackingState == UnityEngine.XR.ARSubsystems.TrackingState.Tracking)
                {
                    int anchorLevel = -1;

                    for (int j = 0; j < Building.Instance.floors.Count; j++)
                    {
                        if (Building.Instance.floors[j]._id == http.Instance.cloudAnchors[i].floorId)
                        {
                            anchorLevel = Building.Instance.floors[j].level;
                            break;
                        }
                    }

                    Debug.Log(Math.Abs(CloudAnchorManager.Instance.anchors[i].instance.transform.position.y - CloudAnchorManager.Instance.arCamera.transform.position.y));
                    if (init == true || Navigation.Instance.reachFloor == true ||
                       (init == false && Navigation.Instance.reachFloor == false && 
                       Math.Abs(Building.Instance.floors[Building.Instance.currentFloor].level - anchorLevel) < 2 &&
                       Math.Abs(CloudAnchorManager.Instance.anchors[i].instance.transform.position.y - CloudAnchorManager.Instance.arCamera.transform.position.y) < 2.0f))
                    {
                        float currentDistance = Vector3.Distance(CloudAnchorManager.Instance.anchors[i].instance.transform.position, CloudAnchorManager.Instance.arCamera.transform.position);

                        if (minDistance == -1.0f)
                        {
                            minDistance = currentDistance;
                            currentAnchor = i;
                        }
                        else
                        {
                            if (currentDistance < minDistance)
                            {
                                minDistance = currentDistance;
                                currentAnchor = i;
                            }
                        }
                    }
                }
            }
        }
        //}

        if (oldAnchor == currentAnchor)
        {
            currentAnchor = -1;
        }

        if (currentAnchor != -1)
        {
            init = false;

            //if (Navigation.Instance.reachFloor == true)
            //{
            //    StartCoroutine(ResetSession());
            //}

            //if (/*Building.Instance.createMinimap == true &&*/ Navigation.Instance.climbing == 0.0f)
            //{
            //    for (int i = 0; i < Building.Instance.floors.Count; i++)
            //    {
            //        if (Building.Instance.floors[i]._id == http.Instance.cloudAnchors[currentAnchor].floorId)
            //        {
            //            if (Navigation.Instance.reachFloor == true)
            //            {
            //                Navigation.Instance.currentParent += 1;
            //                Navigation.Instance.targetId = Navigation.Instance.graph.path[Navigation.Instance.currentParent];
            //                Navigation.Instance.currentPosition = Navigation.Instance.targetId;
            //                Navigation.Instance.reachFloor = false;
            //                MenuButtons.Instance.info.SetActive(false);
            //                Navigation.Instance.direction.SetActive(true);
            //            }
            //            else
            //            {
            //                //ExploreBuilding.Instance.GetClosestStairsElevator();
            //            }
            //        }
            //    }
            //}
        }
    }

    public IEnumerator ResetSession()
    {
        Building.Instance.setup = false;
        reset = true;

        for (int i = 0; i < Building.Instance.floors.Count; i++)
        {
            for (int j = 0; j < Building.Instance.floors[i].doors.Count; j++)
            {
                if (Building.Instance.floors[i].doors[j].worldGameObject != null)
                {
                    Building.Instance.floors[i].doors[j].worldGameObject.transform.SetParent(null);
                    Building.Instance.floors[i].doors[j].worldGameObject.SetActive(false);
                }
            }

            for (int j = 0; j < Building.Instance.floors[i].itemCategories.Count; j++)
            {
                for (int k = 0; k < Building.Instance.floors[i].itemCategories[j].items.Count; k++)
                {
                    if (Building.Instance.floors[i].itemCategories[j].items[k].worldGameObject != null)
                    {
                        Building.Instance.floors[i].itemCategories[j].items[k].worldGameObject.transform.SetParent(null);
                        Building.Instance.floors[i].itemCategories[j].items[k].worldGameObject.SetActive(false);
                    }
                }
            }

            for (int j = 0; j < Building.Instance.floors[i].quests.Count; j++)
            {
                if (Building.Instance.floors[i].quests[j].worldGameObject != null)
                {
                    Building.Instance.floors[i].quests[j].worldGameObject.transform.SetParent(null);
                    Building.Instance.floors[i].quests[j].worldGameObject.SetActive(false);
                }
            }

            for (int j = 0; j < Building.Instance.floors[i].checkpoints.Count; j++)
            {
                if (Building.Instance.floors[i].checkpoints[j].worldGameObject != null)
                {
                    Building.Instance.floors[i].checkpoints[j].worldGameObject.transform.SetParent(null);
                    Building.Instance.floors[i].checkpoints[j].worldGameObject.SetActive(false);
                }
            }
        }

        for (int i = 0; i < CloudAnchorManager.Instance.anchors.Count; i++)
        {
            Destroy(CloudAnchorManager.Instance.anchors[i].instance);
            Destroy(CloudAnchorManager.Instance.anchors[i].minimapInstance);
        }

        CloudAnchorManager.Instance.statusUpdate.text = "reset session 2";
        CloudAnchorManager.Instance.anchors.Clear();
        Navigation.Instance.direction.SetActive(false);
        UserMovement.Instance.user.SetActive(false);

        session.Reset();
        CloudAnchorManager.Instance.statusUpdate.text = "reset session 1";
        yield return new WaitForSeconds(5);

        CloudAnchorManager.Instance.Resolve();

        CloudAnchorManager.Instance.statusUpdate.text = "reset session 3";
        //TODO DELETE THIS FOR
        //for (int i = 0; i < CloudAnchorManager.Instance.anchors.Count; i++)
        //{
        //    CloudAnchorManager.Instance.anchors[i].instance = Instantiate(CloudAnchorObjectPlacement.Instance.prefab, new Vector3(1, 0, 1), Quaternion.identity);
        //    CloudAnchorManager.Instance.anchors[i].minimapInstance = Instantiate(CloudAnchorObjectPlacement.Instance.prefab, transform.position, transform.rotation);
        //    CloudAnchorManager.Instance.anchors[i].minimapInstance.transform.position = new Vector3(CloudAnchorManager.Instance.anchors[i].minimapInstance.transform.position.x,
        //    1001, CloudAnchorManager.Instance.anchors[i].minimapInstance.transform.position.z);

        //    CloudAnchorManager.Instance.anchors[i].minimapInstance.transform.localScale *= 10;
        //}
        //oldAnchor = -2;
        reset = false;
        oldAnchor = -1;
        Building.Instance.setup = true;
        CloudAnchorManager.Instance.statusUpdate.text = "reset session 4";
    }

    public IEnumerator CheckIfInElevator()
    {
        if (!Input.location.isEnabledByUser)
        {
            yield break;
        }

        Input.location.Start();
        float timer = 0;

        while (Input.location.status == LocationServiceStatus.Initializing && timer < timeoutDuration)
        {
            yield return new WaitForSeconds(1);
            timer++;
        }

        if (Input.location.status == LocationServiceStatus.Failed)
        {
            yield break;
        }

        while (true)
        {
            //Debug.Log("while");
            if (Input.location.status == LocationServiceStatus.Stopped)
            {
                Debug.LogWarning("GPS was stopped!");
                Input.location.Start();
            }

            if (Input.location.status == LocationServiceStatus.Failed)
            {
                //Debug.Log("No GPS");
                //if (!isInElevator)
                {
                    Debug.Log("No GPS detected!");
                    //isInElevator = true;
                }
            }
            else
            {
                //Debug.Log("GPS");
                //if (isInElevator)
                {
                    Debug.Log("GPS detected!");
                    //isInElevator = false;
                }
            }

            yield return new WaitForSeconds(1);
        }
    }

    IEnumerator CheckGPS()
    {
        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("Turn on your GPS!");
            yield break;
        }

        Input.location.Start();
        float timer = 0;

        while (Input.location.status == LocationServiceStatus.Initializing && timer < timeoutDuration)
        {
            yield return new WaitForSeconds(1);
            timer++;
        }

        if (Input.location.status == LocationServiceStatus.Failed || timer >= timeoutDuration)
        {
            Debug.Log("No GPS!");
            //isInElevator = true;
            //OnLiftDetected?.Invoke();
        }
        else
        {
            Debug.Log("GPS detected!");
            //isInElevator = false;
        }

        Input.location.Stop();
    }

    public void GetClosestStairsElevator()
    {
        float minDistance = -1.0f;
        int indexI = -1;
        int indexJ = -1;

        for (int i = 0; i < Building.Instance.floors[Building.Instance.currentFloor].itemCategories.Count; i++)
        {
            if (Building.Instance.floors[Building.Instance.currentFloor].itemCategories[i].name == "Elevator")
            {
                // TODO
                for (int j = 0; j < Building.Instance.floors[Building.Instance.currentFloor].itemCategories[i].items.Count; j++)
                {
                    float distance = Vector2.Distance(new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z),
                        Building.Instance.floors[Building.Instance.currentFloor].itemCategories[i].items[j].position);

                    if (minDistance == -1.0f)
                    {
                        minDistance = distance;
                        indexI = i;
                        indexJ = j;
                    }
                    else
                    {
                        if (distance < minDistance)
                        {
                            minDistance = distance;
                            indexI = i;
                            indexJ = j;
                        }
                    }
                }
            }
            else
            {
                if (Building.Instance.floors[Building.Instance.currentFloor].itemCategories[i].name == "Stairs")
                {
                    for (int j = 0; j < Building.Instance.floors[Building.Instance.currentFloor].itemCategories[i].items.Count; j++)
                    {
                        float distance = Vector2.Distance(new Vector2(UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.x, UserMovement.Instance.OrthoGraphicCamera.transform.localPosition.z),
                            Building.Instance.floors[Building.Instance.currentFloor].itemCategories[i].items[j].position);

                        if (minDistance == -1.0f)
                        {
                            minDistance = distance;
                            indexI = i;
                            indexJ = j;
                        }
                        else
                        {
                            if (distance < minDistance)
                            {
                                minDistance = distance;
                                indexI = i;
                                indexJ = j;
                            }
                        }
                    }
                }
            }
        }

        if (Building.Instance.floors[Building.Instance.currentFloor].itemCategories[indexI].name == "Stairs")
        {
            UserMovement.Instance.displacement += Building.Instance.floors[Building.Instance.currentFloor].itemCategories[indexI].items[indexJ].length / 2 *
                Building.Instance.floors[Building.Instance.currentFloor].itemCategories[indexI].items[indexJ].gameObject.transform.right;
        }
    }

    public void ResetAnchors()
    {
        for (int i = 0; i < CloudAnchorManager.Instance.anchors.Count; i++)
        {
            if (CloudAnchorManager.Instance.anchors[i].resolvePromise.State == PromiseState.Done)
            {
                float distance = Vector3.Distance(CloudAnchorManager.Instance.anchors[i].instance.transform.position, CloudAnchorManager.Instance.arCamera.transform.position);

                if (distance > 8.0f && distance > minDistance && minDistance != -1.0f)
                {
                    Destroy(CloudAnchorManager.Instance.anchors[i].instance);
                    Destroy(CloudAnchorManager.Instance.anchors[i].minimapInstance);
                    CloudAnchorManager.Instance.anchors[i].instance = null;
                    CloudAnchorManager.Instance.anchors[i].minimapInstance = null;
                    CloudAnchorManager.Instance.anchors[i].resolvePromise = CloudAnchorManager.Instance.arAnchorManager.ResolveCloudAnchorAsync(CloudAnchorManager.Instance.anchorIdToResolve[i]);
                    StartCoroutine(CloudAnchorManager.Instance.WaitResolvingResult(CloudAnchorManager.Instance.anchors[i].resolvePromise, i));

                }
            }
        }
    }

    void OnDisable()
    {
        Input.location.Stop();
    }
}
