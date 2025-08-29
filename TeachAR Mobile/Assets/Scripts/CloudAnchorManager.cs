using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.ARFoundation;
using Google.XR.ARCoreExtensions;
using TMPro;

public class AnchorCreatedEvent : UnityEvent<ARCloudAnchor, int> { }

public class CloudAnchorManager : MonoBehaviour
{
    public class SolvedAnchor
    {
        public ResolveCloudAnchorPromise resolvePromise;
        public ARCloudAnchor anchor;
        public GameObject instance;
        public GameObject minimapInstance;
    }

    [SerializeField]
    public Camera arCamera = null;

    [SerializeField]
    public TMP_Text statusUpdate;

    public ARAnchorManager arAnchorManager = null;
    private ARAnchor pendingHostAnchor = null;
    public List<string> anchorIdToResolve;
    private AnchorCreatedEvent anchorCreatedEvent = null;
    public ARCloudAnchor currentAnchor = null;

    
    public List<SolvedAnchor> anchors;

    public static CloudAnchorManager Instance { get; private set; }

    bool initARSession;
    bool reset;
    bool resetOnce;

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

        anchorIdToResolve = new List<string>();
        anchors = new List<SolvedAnchor>();
        anchorCreatedEvent = new AnchorCreatedEvent();
        anchorCreatedEvent.AddListener((t, i) => CloudAnchorObjectPlacement.Instance.RecreatePlacement(t, i));
        //statusUpdate.text = "Loading building";
        MenuButtons.Instance.info.transform.GetChild(0).GetComponent<TMP_Text>().text = "Loading Building...";
        MenuButtons.Instance.info.SetActive(true);
        initARSession = false;
        reset = false;
        resetOnce = false;
    }

    public void Start()
    {
        ARSession.stateChanged += onChange;
    }

    void onChange(ARSessionStateChangedEventArgs eventArgs)
    {
        if (eventArgs.state == ARSessionState.SessionTracking)
        {
            if (initARSession == false && http.Instance.userType == 2)
            {
                initARSession = true;
                MenuButtons.Instance.info.transform.GetChild(0).GetComponent<TMP_Text>().text = "Loading Building...";
                MenuButtons.Instance.info.SetActive(true);
            }
            else
            {
                if (initARSession == true)
                {
                    StartCoroutine(ResetMap());
                }
            }
        }
        else
        {
            if (Navigation.Instance.reachFloor == false && Navigation.Instance.climbing == 0.0f)
            {
                MenuButtons.Instance.info.transform.GetChild(0).GetComponent<TMP_Text>().text = "Tracking Lost";
                MenuButtons.Instance.info.SetActive(true);
            }

            Building.Instance.initialPose.transform.position = new Vector3(0, 0, 0);
            Building.Instance.initialPose.transform.rotation = new Quaternion(0, 0, 0, 1);

            Building.Instance.map.transform.position = new Vector3(0, 1000, 0);
            Building.Instance.map.transform.rotation = new Quaternion(0, 0, 0, 1);

            Building.Instance.world.transform.position = new Vector3(0, 1001, 0);
            Building.Instance.world.transform.rotation = new Quaternion(0, 0, 0, 1);

            UserMovement.Instance.displacement = new Vector3(0, 0, 0);
        }
    }

    public IEnumerator ResetMap()
    {
        yield return new WaitForSeconds(5.0f);

        //for (int i = 0; i < anchors.Count; i++)
        //{
        //    if (anchors[i].resolvePromise.State == PromiseState.Done)
        //    {
        //        Debug.Log(anchors[i].anchor.trackingState);
        //    }
        //}

        //Building.Instance.setupBuildings = true;
        Building.Instance.setup = true;
        Building.Instance.createMinimap = false;

        //anchorIdToResolve.Clear();
        //anchors.Clear();
        //http.Instance.cloudAnchors.Clear();

        ExploreBuilding.Instance.currentAnchor = -1;
        ExploreBuilding.Instance.oldAnchor = -1;
        //StartCoroutine(Building.Instance.GetAnchors());
    }

    private Pose GetCameraPose()
    {
        return new Pose(arCamera.transform.position, arCamera.transform.rotation);
    }
    public void QueueAnchor(ARAnchor arAnchor)
    {
        pendingHostAnchor = arAnchor;
    }

    public IEnumerator DisplayStatus(string text)
    {
        statusUpdate.text = text;
        yield return new WaitForSeconds(3);
        statusUpdate.text = "";
    }

    public void HostAnchor()
    {
        /* Get FeatureMapQuality */
        FeatureMapQuality quality = arAnchorManager.EstimateFeatureMapQualityForHosting(GetCameraPose());
        StartCoroutine(DisplayStatus("HostAnchor call in progress. Feature Map Quality: " + quality));

        if (quality != FeatureMapQuality.Insufficient)
        {
            /* Start the hosting process */
            HostCloudAnchorPromise cloudAnchor = arAnchorManager.HostCloudAnchorAsync(pendingHostAnchor, 365);

            /* Wait for the promise to solve */
            StartCoroutine(WaitHostingResult(cloudAnchor, pendingHostAnchor.transform));
        }
    }

    public void Resolve()
    {
        StartCoroutine(DisplayStatus("Resolve call in progress"));

        /* Start the resolve process and wait for the promise */
        for (int i = 0; i < anchorIdToResolve.Count; i++)
        {
            Debug.Log($"resetez ancora {i}");
            ResolveCloudAnchorPromise result = arAnchorManager.ResolveCloudAnchorAsync(anchorIdToResolve[i]);

            SolvedAnchor newAnchor = new SolvedAnchor();
            newAnchor.resolvePromise = result;
            newAnchor.instance = null;
            newAnchor.minimapInstance = null;
            newAnchor.anchor = null;
            anchors.Add(newAnchor);

            StartCoroutine(WaitResolvingResult(result, i));
        }
    }

    public IEnumerator WaitHostingResult(HostCloudAnchorPromise hostingPromise, Transform anchor)
    {
        /* Wait for the promise. Save the id if the hosting succeeded */
        yield return hostingPromise;

        if (hostingPromise.State == PromiseState.Cancelled)
        {
            yield break;
        }

        var result = hostingPromise.Result;

        if (result.CloudAnchorState == CloudAnchorState.Success)
        {
            anchorIdToResolve.Add(result.CloudAnchorId);
            StartCoroutine(DisplayStatus("Anchor hosted successfully!"));
            Pose localPose = Building.Instance.GetMapPose(anchor);
            Pose initialPose = Building.Instance.GetInitialPose(anchor);
            StartCoroutine(http.Instance.AddAnchor("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne",
                http.Instance.building.documents[0]._id, Building.Instance.floors[Building.Instance.currentFloor]._id, result.CloudAnchorId,
                localPose.position, localPose.rotation, initialPose.position, initialPose.rotation));
        }
        else
        {
            StartCoroutine(DisplayStatus("Error in hosting the anchor: " + result.CloudAnchorState));
        }
    }

    public IEnumerator WaitResolvingResult(ResolveCloudAnchorPromise resolvePromise, int index)
    {
        yield return resolvePromise;

        if (resolvePromise.State == PromiseState.Cancelled) yield break;
        var result = resolvePromise.Result;

        if (result.CloudAnchorState == CloudAnchorState.Success)
        {
            currentAnchor = result.Anchor;
            //Debug.Log(currentAnchor.trackingState);
            anchorCreatedEvent?.Invoke(result.Anchor, index);
            StartCoroutine(DisplayStatus($"Anchor {index} resolved successfully!"));
            //reset = false;
        }
        else
        {
            StartCoroutine(DisplayStatus("Error while resolving cloud anchor"));
            Debug.Log("Error while resolving cloud anchor");

            if (resetOnce == false && CloudAnchorObjectPlacement.Instance.reset == false)
            {
                reset = true;
            }
            //if (reset == false)
            //{
                //reset = true;
                //StartCoroutine(ExploreBuilding.Instance.ResetSession());
            //}
        }
    }

    private void Update()
    {
        if (reset == true && CloudAnchorObjectPlacement.Instance.reset == false && resetOnce == false)
        {
            resetOnce = true;
            StartCoroutine(ResetAnchors());
        }
    }

    public IEnumerator ResetAnchors()
    {
        //yield return new WaitForSeconds(1.0f);
        yield return StartCoroutine(ExploreBuilding.Instance.ResetSession());
        reset = false;
        resetOnce = false;

    }
}
