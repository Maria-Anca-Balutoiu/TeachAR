using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;
using QRCodeShareMain;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.IO;
using Unity.VisualScripting;
using System.Reflection;

public class MenuButtons : MonoBehaviour
{
    public InputField username;
    public InputField password;
    public GameObject userViewPanel;
    public GameObject userEditPanel;
    public GameObject userAddPanel;
    public GameObject searchMenu;
    public GameObject searchButton;
    public GameObject buildingSearchPrefab;
    public GameObject destinationPrefab;
    public GameObject info;

    public GameObject questPrefab;
    public GameObject questPanel;
    public GameObject requestPrefab;
    public GameObject answerPrefab;

    public GameObject questMenu;
    public GameObject questButton;
    public GameObject requestsMenu;
    public GameObject requestsButton;
    public GameObject selectedQuestMenu;

    public GameObject questTitle;
    public GameObject questDescription;
    public GameObject questStudentNumber;
    public GameObject questDeadline;
    public GameObject questSkip;
    public GameObject questScore;
    public GameObject questBadges;
    public GameObject questPrizes;
    public GameObject questStartButton;
    public GameObject questStatus;
    public GameObject questCheckpoints;

    public GameObject questMultiplayerTitle;
    public GameObject questMultiplayerPlayer1;
    public GameObject questMultiplayer;
    public GameObject player2;
    public GameObject player3;
    public GameObject player4;
    public GameObject startMultiplayer;

    public GameObject selectedCheckpointMenu;
    public GameObject checkpointTitle;
    public GameObject checkpointXP;
    public GameObject checkpointTask;
    public GameObject checkpointHintButton;
    public GameObject checkpointHint;
    public GameObject solveCheckpoint;
    public GameObject scanQR;
    public GameObject cancelScan;
    public GameObject takePhoto;
    public GameObject experimentMessage;
    public GameObject refresh;
    public GameObject XROrigin;

    public GameObject selectedQuizMenu;
    public GameObject quizTitle;
    public GameObject quizSubmitButton;
    public GameObject answersPanel;

    public GameObject ongoingCheckpointButtonPrefab;
    public GameObject completedCheckpointButtonPrefab;
    public GameObject failedCheckpointButtonPrefab;

    string id2 = "";
    string id3 = "";
    string id4 = "";
    bool imageDetected;
    int imageQuestIndex;
    int imageCheckpointIndex;

    public static MenuButtons Instance { get; private set; }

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
        imageDetected = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Building.Instance != null)
        {
            if (http.Instance.userType == 2)
            {
                if (imageDetected == true)
                {
                    takePhoto.SetActive(false);
                    cancelScan.SetActive(false);
                    info.SetActive(false);
                    CompleteCheckpoint(imageQuestIndex, imageCheckpointIndex, http.Instance.checkpoints[imageQuestIndex][imageCheckpointIndex].score);
                    imageDetected = false;
                }

                if (Building.Instance.downloadBuilding == true)
                {
                    for (int i = 0; i < http.Instance.ongoingQuests.Count; i++)
                    {
                        DateTime deadline;
                        bool deadlineExists = DateTime.TryParse(http.Instance.ongoingQuests[i].deadline, out deadline);

                        if (deadlineExists)
                        {
                            if (deadline < DateTime.Now)
                            {
                                int questIndex = -1;
                                string player1 = "";
                                string player2 = "";
                                string player3 = "";
                                string player4 = "";

                                for (int j = 0; j < http.Instance.quests.documents.Count; j++)
                                {
                                    if (http.Instance.quests.documents[j]._id == http.Instance.ongoingQuests[i].questId)
                                    {
                                        questIndex = j;
                                        player1 = http.Instance.ongoingQuests[i].player1;
                                        player2 = http.Instance.ongoingQuests[i].player2;
                                        player3 = http.Instance.ongoingQuests[i].player3;
                                        player4 = http.Instance.ongoingQuests[i].player4;
                                        break;
                                    }
                                }


                                StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                                    http.Instance.ongoingQuests[i].questId, http.Instance.quests.documents[questIndex].deadline.ToString(), http.Instance.ongoingQuests[i].player1,
                                    "", "", "", "", "", "", "", false, false, -1.0f * http.Instance.ongoingQuests[i].player1TotalScore, true, false, true, http.Instance.ongoingQuests[i]._id));

                                if (player2 != "")
                                {
                                    StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                                        http.Instance.ongoingQuests[i].questId, http.Instance.quests.documents[questIndex].deadline.ToString(), http.Instance.ongoingQuests[i].player2,
                                        "", "", "", "", "", "", "", false, false, -1.0f * http.Instance.ongoingQuests[i].player2TotalScore, true, false, true, http.Instance.ongoingQuests[i]._id));
                                }

                                if (player3 != "")
                                {
                                    StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                                        http.Instance.ongoingQuests[i].questId, http.Instance.quests.documents[questIndex].deadline.ToString(), http.Instance.ongoingQuests[i].player3,
                                        "", "", "", "", "", "", "", false, false, -1.0f * http.Instance.ongoingQuests[i].player3TotalScore, true, false, true, http.Instance.ongoingQuests[i]._id));
                                }

                                if (player4 != "")
                                {
                                    StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                                        http.Instance.ongoingQuests[i].questId, http.Instance.quests.documents[questIndex].deadline.ToString(), http.Instance.ongoingQuests[i].player4,
                                        "", "", "", "", "", "", "", false, false, -1.0f * http.Instance.ongoingQuests[i].player4TotalScore, true, false, true, http.Instance.ongoingQuests[i]._id));
                                }

                                StartCoroutine(http.Instance.DeleteOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne",
                                    http.Instance.ongoingQuests[i]._id));

                                for (int j = 0; j < Building.Instance.floors[Building.Instance.currentFloor].checkpoints.Count; j++)
                                {
                                    if ((http.Instance.ongoingQuests[i].player1OngoingCheckpoint != "" && player1 == http.Instance.currentUser._id) ||
                                        (http.Instance.ongoingQuests[i].player2OngoingCheckpoint != "" && player2 == http.Instance.currentUser._id) ||
                                        (http.Instance.ongoingQuests[i].player3OngoingCheckpoint != "" && player3 == http.Instance.currentUser._id) ||
                                        (http.Instance.ongoingQuests[i].player4OngoingCheckpoint != "" && player4 == http.Instance.currentUser._id))
                                    {
                                        if (http.Instance.ongoingQuests[i].player1OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].index]._id ||
                                            http.Instance.ongoingQuests[i].player2OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].index]._id ||
                                            http.Instance.ongoingQuests[i].player3OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].index]._id ||
                                            http.Instance.ongoingQuests[i].player4OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].index]._id)
                                        {
                                            Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].worldGameObject.SetActive(false);
                                        }
                                    }
                                }


                                http.Instance.ongoingQuests.RemoveAt(i);
                                StartCoroutine(DisplayMessage(http.Instance.quests.documents[questIndex].title + " failed!", false));

                                break;
                            }
                        }
                    }
                }
            }
        }
    }

    public void Login()
    {
        StartCoroutine(http.Instance.Login("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
            username.text, password.text));
    }

    public void SaveMap()
    {
        Building.Instance.mapSaved = true;
        UserMovement.Instance.displacement = UserMovement.Instance.OrthoGraphicCamera.transform.position;
        Building.Instance.cameraCopy.transform.position = CloudAnchorManager.Instance.arCamera.transform.position;
        Building.Instance.cameraCopy.transform.rotation = CloudAnchorManager.Instance.arCamera.transform.rotation;

        Building.Instance.saveButton.SetActive(false);
        Building.Instance.hostButton.SetActive(true);
        Building.Instance.resolveButton.SetActive(true);
        Building.Instance.deleteButton.SetActive(true);

        Building.Instance.floorSelectorObject.SetActive(false);
        Building.Instance.positionSelectorObject.SetActive(false);
        Building.Instance.orientationSelectorObject.SetActive(false);
    }

    public void ZoomIn()
    {
        Building.Instance.minimapCamera.GetComponent<Camera>().orthographicSize *= 20;
    }

    public void ZoomOut()
    {
        Building.Instance.minimapCamera.GetComponent<Camera>().orthographicSize /= 20;
    }

    public void Search()
    {
        searchMenu.SetActive(true);
        searchButton.SetActive(false);

        for (int i = 0; i < http.Instance.buildings.documents.Count; i++)
        {
            StartCoroutine(CreateBuildingEntry(i));
        }
    }

    public void CancelSearch()
    {
        searchMenu.SetActive(false);
        searchButton.SetActive(true);
    }

    public IEnumerator CreateBuildingEntry(int index)
    {
        GameObject newBuilding = Instantiate(buildingSearchPrefab, new Vector3(0, 0, 0), Quaternion.identity, searchMenu.transform.GetChild(2).GetChild(0).GetChild(0));
        newBuilding.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -6 - index * 200, 0);
        newBuilding.transform.GetChild(0).GetChild(0).GetComponent<Text>().text = http.Instance.buildings.documents[index].name;

        for (int i = 0; i < http.Instance.buildings.documents[index].floors; i++)
        {
            yield return StartCoroutine(http.Instance.GetFloor("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                i, http.Instance.buildings.documents[index]._id, 0, newBuilding));
        }

        for (int i = 0; i < http.Instance.buildings.documents[index].floors; i++)
        {
            yield return StartCoroutine(http.Instance.GetFloor("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                i, http.Instance.buildings.documents[index]._id, 1, newBuilding));
        }

        yield return null;
    }

    public void Quests()
    {
        StartCoroutine(GetQuests());
    }

    public IEnumerator GetQuests()
    {
        yield return StartCoroutine(http.Instance.GetUserOngoingQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", http.Instance.currentUser._id));
        questMenu.SetActive(true);
        questButton.SetActive(false);
        requestsButton.SetActive(false);

        int childCount = questPanel.transform.GetChild(1).GetChild(0).GetChild(0).childCount;

        for (int i = childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(questPanel.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(i).gameObject);
        }

        for (int i = 0; i < http.Instance.quests.documents.Count; i++)
        {
            bool completed = false;
            bool ongoing = false;
            bool request = false;

            for (int j = 0; j < http.Instance.currentUser.ongoingQuests.Count; j++)
            {
                bool found = false;

                for (int k = 0; k < http.Instance.ongoingQuests.Count; k++)
                {
                    if (http.Instance.currentUser.ongoingQuests[j] == http.Instance.ongoingQuests[k]._id)
                    {
                        if (http.Instance.quests.documents[i]._id == http.Instance.ongoingQuests[k].questId)
                        {
                            GameObject newQuest = Instantiate(questPrefab, questPanel.transform.GetChild(1).GetChild(0).GetChild(0));
                            newQuest.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i]._id;
                            newQuest.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i].title;
                            newQuest.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i].preview;
                            newQuest.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().text = "Ongoing";
                            newQuest.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().color = new Color(236.0f / 255.0f, 89.0f / 255.0f, 76.0f / 255.0f);
                            newQuest.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 915 - 100 * (questPanel.transform.GetChild(1).GetChild(0).GetChild(0).childCount - 1));
                            int questIndex = i;
                            newQuest.transform.GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
                            newQuest.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                            {
                                StartCoroutine(ViewQuest(questIndex, true, -1, false));
                            });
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

            for (int j = 0; j < http.Instance.currentUser.completedQuests.Count; j++)
            {
                if (http.Instance.currentUser.completedQuests[j] == http.Instance.quests.documents[i]._id)
                {
                    completed = true;
                    break;
                }
            }

            yield return StartCoroutine(http.Instance.GetRequests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find"));

            for (int j = 0; j < http.Instance.requests.documents.Count; j++)
            {
                if (http.Instance.quests.documents[i]._id == http.Instance.requests.documents[j].questId)
                {
                    if (http.Instance.requests.documents[j].player1 == http.Instance.currentUser._id ||
                        http.Instance.requests.documents[j].player2 == http.Instance.currentUser._id ||
                        http.Instance.requests.documents[j].player3 == http.Instance.currentUser._id ||
                        http.Instance.requests.documents[j].player4 == http.Instance.currentUser._id)
                    {
                        GameObject newQuest = Instantiate(questPrefab, questPanel.transform.GetChild(1).GetChild(0).GetChild(0));
                        newQuest.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i]._id;
                        newQuest.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i].title;
                        newQuest.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i].preview;
                        newQuest.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 915 - 100 * (questPanel.transform.GetChild(1).GetChild(0).GetChild(0).childCount - 1));
                        int questIndex = i;
                        int requestIndex = j;
                        bool initiator = false;
                        bool hasStarted = false;

                        if (http.Instance.requests.documents[j].player1 == http.Instance.currentUser._id ||
                           (http.Instance.requests.documents[j].player2 == http.Instance.currentUser._id && http.Instance.requests.documents[j].status2 == 1) ||
                           (http.Instance.requests.documents[j].player3 == http.Instance.currentUser._id && http.Instance.requests.documents[j].status3 == 1) ||
                           (http.Instance.requests.documents[j].player4 == http.Instance.currentUser._id && http.Instance.requests.documents[j].status4 == 1))
                        {
                            newQuest.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().text = "Ongoing";
                            newQuest.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().color = new Color(236.0f / 255.0f, 89.0f / 255.0f, 76.0f / 255.0f);
                            hasStarted = true;
                        }
                        else
                        {
                            newQuest.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().text = "Available";
                            newQuest.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().color = new Color(126.0f / 255.0f, 211.0f / 255.0f, 43.0f / 255.0f);
                            initiator = true;
                            hasStarted = false;
                        }

                        if (http.Instance.requests.documents[j].player1 == http.Instance.currentUser._id)
                        {
                            initiator = true;
                        }

                        newQuest.transform.GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
                        newQuest.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                        {
                            StartCoroutine(ViewQuest(questIndex, hasStarted, requestIndex, initiator));
                        });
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
                if (http.Instance.quests.documents[i].floor == -100)
                {
                    GameObject newQuest = Instantiate(questPrefab, questPanel.transform.GetChild(1).GetChild(0).GetChild(0));
                    newQuest.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i]._id;
                    newQuest.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i].title;
                    newQuest.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = http.Instance.quests.documents[i].preview;
                    newQuest.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().text = "Available";
                    newQuest.transform.GetChild(0).GetChild(3).GetComponent<TMP_Text>().color = new Color(126.0f / 255.0f, 211.0f / 255.0f, 43.0f / 255.0f);
                    newQuest.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 915 - 100 * (questPanel.transform.GetChild(1).GetChild(0).GetChild(0).childCount - 1));
                    int questIndex = i;
                    newQuest.transform.GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
                    newQuest.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                    {
                        StartCoroutine(ViewQuest(questIndex, false, -1, true));
                    });
                }
            }
        }
    }

    public void DisplayCheckpoint(string playerId, List<string> playerCompletedCheckpointId, string playerOngoingCheckpoint, int index)
    {
        if (playerId == http.Instance.currentUser._id)
        {
            for (int i = 0; i < playerCompletedCheckpointId.Count; i++)
            {
                GameObject checkpoint = Instantiate(completedCheckpointButtonPrefab, questCheckpoints.transform.GetChild(1).GetChild(0));
                checkpoint.transform.GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, 315 - 35 * (questCheckpoints.transform.GetChild(1).GetChild(0).childCount - 1), 0);

                for (int j = 0; j < http.Instance.checkpoints[index].Count; j++)
                {
                    if (http.Instance.checkpoints[index][j]._id == playerCompletedCheckpointId[i])
                    {
                        checkpoint.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = http.Instance.checkpoints[index][j].title;
                        int questIndex = index;
                        int checkpointIndex = j;
                        checkpoint.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                        {
                            ViewCheckpoint(questIndex, checkpointIndex, false);
                        });
                    }
                }
            }

            for (int i = 0; i < http.Instance.checkpoints[index].Count; i++)
            {
                if (http.Instance.checkpoints[index][i]._id == playerOngoingCheckpoint)
                {
                    GameObject checkpoint = Instantiate(ongoingCheckpointButtonPrefab, questCheckpoints.transform.GetChild(1).GetChild(0));
                    checkpoint.transform.GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, 315 - 35 * (questCheckpoints.transform.GetChild(1).GetChild(0).childCount - 1), 0);
                    checkpoint.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = http.Instance.checkpoints[index][i].title;
                    int questIndex = index;
                    int checkpointIndex = i;
                    checkpoint.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                    {
                        ViewCheckpoint(questIndex, checkpointIndex, false);
                    });
                }
            }
        }
    }

    public IEnumerator ViewQuest(int index, bool ongoing, int multiplayer, bool initiator)
    {
        questMenu.SetActive(false);

        if (multiplayer != -1 && initiator == true)
        {
            StartMultiplayer(index, multiplayer);
        }
        else
        {
            requestsButton.SetActive(false);
            questButton.SetActive(false);
            questMenu.SetActive(false);
            selectedQuestMenu.SetActive(true);

            questTitle.transform.GetComponent<Text>().text = http.Instance.quests.documents[index].title;

            if (ongoing == true)
            {
                questStatus.transform.GetComponent<Text>().text = "Ongoing";
                questStatus.transform.GetComponent<Text>().color = new Color(236.0f / 255.0f, 89.0f / 255.0f, 76.0f / 255.0f);
            }
            else
            {
                questStatus.transform.GetComponent<Text>().text = "Available";
                questStatus.transform.GetComponent<Text>().color = new Color(126.0f / 255.0f, 211.0f / 255.0f, 43.0f / 255.0f);
            }

            questDescription.transform.GetComponent<TMP_Text>().text = http.Instance.quests.documents[index].description;

            if (http.Instance.quests.documents[index].students == 1)
            {
                questStudentNumber.transform.GetComponent<TMP_Text>().text = "Solo";
            }
            else
            {
                questStudentNumber.transform.GetComponent<TMP_Text>().text = http.Instance.quests.documents[index].students.ToString();
            }

            if (http.Instance.quests.documents[index].deadline == 0)
            {
                questDeadline.transform.GetComponent<TMP_Text>().text = "-";
            }
            else
            {
                questDeadline.transform.GetComponent<TMP_Text>().text = http.Instance.quests.documents[index].deadline.ToString() + " minutes";
            }

            if (http.Instance.quests.documents[index].skippable == -1)
            {
                questSkip.SetActive(false);
            }
            else
            {
                if (http.Instance.currentUser.score >= http.Instance.quests.documents[index].skippable)
                {
                    questSkip.SetActive(true);
                    questSkip.transform.GetComponent<Button>().onClick.RemoveAllListeners();
                    questSkip.transform.GetComponent<Button>().onClick.AddListener(delegate
                    {
                        SkipQuest(index);
                    });
                }
                else
                {
                    questSkip.SetActive(false);
                }
            }

            if (http.Instance.quests.documents[index].score == 0)
            {
                questScore.transform.GetComponent<TMP_Text>().text = "-";
            }
            else
            {
                questScore.transform.GetComponent<TMP_Text>().text = http.Instance.quests.documents[index].score.ToString();
            }

            questBadges.transform.GetComponent<TMP_Text>().text = "";

            for (int i = 0; i < http.Instance.quests.documents[index].badges.Count; i++)
            {
                if (i != 0)
                {
                    questBadges.transform.GetComponent<TMP_Text>().text += ", ";
                }

                questBadges.transform.GetComponent<TMP_Text>().text += http.Instance.quests.documents[index].badges[i];
            }

            questBadges.transform.GetComponent<TMP_Text>().text = "";

            for (int i = 0; i < http.Instance.quests.documents[index].badges.Count; i++)
            {
                if (i != 0)
                {
                    questBadges.transform.GetComponent<TMP_Text>().text += ", ";
                }

                questBadges.transform.GetComponent<TMP_Text>().text += http.Instance.quests.documents[index].badges[i];
            }

            questPrizes.transform.GetComponent<TMP_Text>().text = "";

            for (int i = 0; i < http.Instance.quests.documents[index].prize.Count; i++)
            {
                if (i != 0)
                {
                    questPrizes.transform.GetComponent<TMP_Text>().text += ", ";
                }

                questPrizes.transform.GetComponent<TMP_Text>().text += http.Instance.quests.documents[index].prize[i];
            }

            if (ongoing == false && initiator == true)
            {
                questStartButton.SetActive(true);
                questStartButton.transform.GetComponent<Button>().onClick.RemoveAllListeners();
                questStartButton.transform.GetComponent<Button>().onClick.AddListener(delegate
                {
                    if (http.Instance.quests.documents[index].students == 1)
                    {
                        StartCoroutine(StartQuest(index, -1, -1));
                    }
                    else
                    {
                        StartMultiplayer(index, -1);
                    }
                });

                questCheckpoints.SetActive(false);
                int childCount = questCheckpoints.transform.GetChild(1).GetChild(0).childCount;

                for (int i = childCount - 1; i >= 0; i--)
                {
                    DestroyImmediate(questCheckpoints.transform.GetChild(1).GetChild(0).GetChild(i).gameObject);
                }
            }
            else
            {
                questStartButton.SetActive(false);
                questStartButton.transform.GetComponent<Button>().onClick.RemoveAllListeners();
                questCheckpoints.SetActive(true);
                int childCount = questCheckpoints.transform.GetChild(1).GetChild(0).childCount;

                for (int i = childCount - 1; i >= 0; i--)
                {
                    DestroyImmediate(questCheckpoints.transform.GetChild(1).GetChild(0).GetChild(i).gameObject);
                }

                for (int i = 0; i < http.Instance.ongoingQuests.Count; i++)
                {
                    if (http.Instance.ongoingQuests[i].questId == http.Instance.quests.documents[index]._id)
                    {
                        if (http.Instance.quests.documents[index].students != 1)
                        {
                            yield return StartCoroutine(http.Instance.GetOngoingQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", http.Instance.ongoingQuests[i]._id, i));

                            for (int j = 0; j < Building.Instance.floors[Building.Instance.currentFloor].checkpoints.Count; j++)
                            {
                                if ((http.Instance.ongoingQuests[i].player1OngoingCheckpoint != "" && http.Instance.ongoingQuests[i].player1 == http.Instance.currentUser._id) ||
                                    (http.Instance.ongoingQuests[i].player2OngoingCheckpoint != "" && http.Instance.ongoingQuests[i].player2 == http.Instance.currentUser._id) ||
                                    (http.Instance.ongoingQuests[i].player3OngoingCheckpoint != "" && http.Instance.ongoingQuests[i].player3 == http.Instance.currentUser._id) ||
                                    (http.Instance.ongoingQuests[i].player4OngoingCheckpoint != "" && http.Instance.ongoingQuests[i].player4 == http.Instance.currentUser._id))
                                {
                                    if ((http.Instance.ongoingQuests[i].player1OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].index]._id && http.Instance.ongoingQuests[i].player1 == http.Instance.currentUser._id) ||
                                        (http.Instance.ongoingQuests[i].player2OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].index]._id && http.Instance.ongoingQuests[i].player2 == http.Instance.currentUser._id) ||
                                        (http.Instance.ongoingQuests[i].player3OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].index]._id && http.Instance.ongoingQuests[i].player3 == http.Instance.currentUser._id) ||
                                        (http.Instance.ongoingQuests[i].player4OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].index]._id && http.Instance.ongoingQuests[i].player4 == http.Instance.currentUser._id))
                                    {
                                        Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].worldGameObject.SetActive(true);
                                    }
                                }
                            }
                        }

                        DisplayCheckpoint(http.Instance.ongoingQuests[i].player1, http.Instance.ongoingQuests[i].player1CompletedCheckpoint, http.Instance.ongoingQuests[i].player1OngoingCheckpoint, index);
                        DisplayCheckpoint(http.Instance.ongoingQuests[i].player2, http.Instance.ongoingQuests[i].player2CompletedCheckpoint, http.Instance.ongoingQuests[i].player2OngoingCheckpoint, index);
                        DisplayCheckpoint(http.Instance.ongoingQuests[i].player3, http.Instance.ongoingQuests[i].player3CompletedCheckpoint, http.Instance.ongoingQuests[i].player3OngoingCheckpoint, index);
                        DisplayCheckpoint(http.Instance.ongoingQuests[i].player4, http.Instance.ongoingQuests[i].player4CompletedCheckpoint, http.Instance.ongoingQuests[i].player4OngoingCheckpoint, index);
                        break;
                    }
                }
            }
        }
    }

    public void SkipQuest(int index)
    {
        for (int i = 0; i < Building.Instance.floors[Building.Instance.currentFloor].quests.Count; i++)
        {
            if (Building.Instance.floors[Building.Instance.currentFloor].quests[i].index == index)
            {
                if (Building.Instance.floors[Building.Instance.currentFloor].quests[i].worldGameObject != null)
                {
                    Destroy(Building.Instance.floors[Building.Instance.currentFloor].quests[i].worldGameObject);
                }

                break;
            }
        }

        StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                    http.Instance.quests.documents[index]._id, http.Instance.quests.documents[index].deadline.ToString(),
                    http.Instance.currentUser._id, "", "", "", "", "", "", "", false, false, 0, true, true, false, ""));
    }

    public IEnumerator StartQuest(int index, int multiplayer, int accept)
    {
        for (int i = 0; i < Building.Instance.floors[Building.Instance.currentFloor].quests.Count; i++)
        {
            if (Building.Instance.floors[Building.Instance.currentFloor].quests[i].index == index)
            {
                if (Building.Instance.floors[Building.Instance.currentFloor].quests[i].worldGameObject != null)
                {
                    Destroy(Building.Instance.floors[Building.Instance.currentFloor].quests[i].worldGameObject);
                }

                break;
            }
        }

        if (http.Instance.quests.documents[index].students != 1)
        {
            if (multiplayer == -1)
            {
                StartCoroutine(DisplayMessage("Request sent!", false));
                StartCoroutine(http.Instance.AddRequest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne",
                    http.Instance.quests.documents[index]._id, http.Instance.currentUser._id, id2, id3, id4, "0", "0", "0"));
            }
            else
            {
                if (accept != http.Instance.quests.documents[index].students)
                {
                    string status2 = "0";
                    string status3 = "0";
                    string status4 = "0";

                    if (id2 == http.Instance.requests.documents[multiplayer].player2)
                    {
                        status2 = http.Instance.requests.documents[multiplayer].status2.ToString();
                    }

                    if (id3 == http.Instance.requests.documents[multiplayer].player3)
                    {
                        status3 = http.Instance.requests.documents[multiplayer].status3.ToString();
                    }

                    if (id4 == http.Instance.requests.documents[multiplayer].player2)
                    {
                        status4 = http.Instance.requests.documents[multiplayer].status4.ToString();
                    }

                    StartCoroutine(http.Instance.UpdateRequest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                        http.Instance.requests.documents[multiplayer]._id, http.Instance.quests.documents[index]._id, http.Instance.currentUser._id, id2, id3, id4, status2, status3, status4));
                }
            }
        }

        if (accept == http.Instance.quests.documents[index].students || http.Instance.quests.documents[index].students == 1)
        {
            int firstCheckpoint = -1;
            int childCount;

            for (int i = 0; i < http.Instance.checkpoints[index].Count; i++)
            {
                bool found = false;

                for (int j = 0; j < http.Instance.checkpoints[index][i].nextCheckpoints.Count; j++)
                {
                    if (http.Instance.checkpoints[index][i]._id == http.Instance.checkpoints[index][i].nextCheckpoints[j])
                    {
                        found = true;
                        break;
                    }
                }

                if (found == false)
                {
                    firstCheckpoint = i;
                    break;
                }
            }

            string deadline = "-";

            if (http.Instance.quests.documents[index].deadline != 0)
            {
                DateTime localDate = DateTime.Now;
                DateTime endDate = localDate.AddMinutes(http.Instance.quests.documents[index].deadline);
                deadline = endDate.ToString();
            }

            if (http.Instance.quests.documents[index].students == 1)
            {
                questStatus.transform.GetComponent<Text>().text = "Ongoing";
                questStatus.transform.GetComponent<Text>().color = new Color(236.0f / 255.0f, 89.0f / 255.0f, 76.0f / 255.0f);
                questStartButton.SetActive(false);
                questStartButton.transform.GetComponent<Button>().onClick.RemoveAllListeners();

                yield return StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                    http.Instance.quests.documents[index]._id, deadline, "", "", "", "", http.Instance.checkpoints[index][firstCheckpoint]._id, "", "", "", true, false, 0, false, false, false,
                    http.Instance.quests.documents[index]._id));
            }
            else
            {
                selectedQuestMenu.SetActive(true);
                questMultiplayer.SetActive(false);

                questTitle.transform.GetComponent<Text>().text = http.Instance.quests.documents[index].title;
                questStatus.transform.GetComponent<Text>().text = "Ongoing";
                questStatus.transform.GetComponent<Text>().color = new Color(236.0f / 255.0f, 89.0f / 255.0f, 76.0f / 255.0f);
                questDescription.transform.GetComponent<TMP_Text>().text = http.Instance.quests.documents[index].description;
                questStudentNumber.transform.GetComponent<TMP_Text>().text = http.Instance.quests.documents[index].students.ToString();

                if (http.Instance.quests.documents[index].deadline == 0)
                {
                    questDeadline.transform.GetComponent<TMP_Text>().text = "-";
                }
                else
                {
                    questDeadline.transform.GetComponent<TMP_Text>().text = http.Instance.quests.documents[index].deadline.ToString() + " minutes";
                }

                if (http.Instance.quests.documents[index].score == 0)
                {
                    questScore.transform.GetComponent<TMP_Text>().text = "-";
                }
                else
                {
                    questScore.transform.GetComponent<TMP_Text>().text = http.Instance.quests.documents[index].score.ToString();
                }

                questBadges.transform.GetComponent<TMP_Text>().text = "";

                for (int i = 0; i < http.Instance.quests.documents[index].badges.Count; i++)
                {
                    if (i != 0)
                    {
                        questBadges.transform.GetComponent<TMP_Text>().text += ", ";
                    }

                    questBadges.transform.GetComponent<TMP_Text>().text += http.Instance.quests.documents[index].badges[i];
                }

                questBadges.transform.GetComponent<TMP_Text>().text = "";

                for (int i = 0; i < http.Instance.quests.documents[index].badges.Count; i++)
                {
                    if (i != 0)
                    {
                        questBadges.transform.GetComponent<TMP_Text>().text += ", ";
                    }

                    questBadges.transform.GetComponent<TMP_Text>().text += http.Instance.quests.documents[index].badges[i];
                }

                questPrizes.transform.GetComponent<TMP_Text>().text = "";

                for (int i = 0; i < http.Instance.quests.documents[index].prize.Count; i++)
                {
                    if (i != 0)
                    {
                        questPrizes.transform.GetComponent<TMP_Text>().text += ", ";
                    }

                    questPrizes.transform.GetComponent<TMP_Text>().text += http.Instance.quests.documents[index].prize[i];
                }

                questSkip.SetActive(false);
                questStartButton.SetActive(false);
                questStartButton.transform.GetComponent<Button>().onClick.RemoveAllListeners();
                questCheckpoints.SetActive(true);

                string checkpoints1 = "";
                string checkpoints2 = "";
                string checkpoints3 = "";
                string checkpoints4 = "";

                if (http.Instance.checkpoints[index][firstCheckpoint].player1 == 1)
                {
                    checkpoints1 = http.Instance.checkpoints[index][firstCheckpoint]._id;
                }

                if (http.Instance.checkpoints[index][firstCheckpoint].player2 == 1)
                {
                    checkpoints2 = http.Instance.checkpoints[index][firstCheckpoint]._id;
                }

                if (http.Instance.checkpoints[index][firstCheckpoint].player3 == 1)
                {
                    checkpoints3 = http.Instance.checkpoints[index][firstCheckpoint]._id;
                }

                if (http.Instance.checkpoints[index][firstCheckpoint].player4 == 1)
                {
                    checkpoints4 = http.Instance.checkpoints[index][firstCheckpoint]._id;
                }

                yield return StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                    http.Instance.quests.documents[index]._id, deadline, http.Instance.requests.documents[multiplayer].player1,
                    http.Instance.requests.documents[multiplayer].player2, http.Instance.requests.documents[multiplayer].player3, http.Instance.requests.documents[multiplayer].player4,
                    checkpoints1, checkpoints2, checkpoints3, checkpoints4, true, false, 0, false, false, false, ""));

                if (http.Instance.quests.documents[index].students > 1)
                {
                    StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                    http.Instance.quests.documents[index]._id, deadline, "", http.Instance.requests.documents[multiplayer].player2, "", "",
                    checkpoints1, checkpoints2, checkpoints3, checkpoints4, false, false, 0, false, false, false, ""));
                }

                if (http.Instance.quests.documents[index].students > 2)
                {
                    StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                    http.Instance.quests.documents[index]._id, deadline, "", "", http.Instance.requests.documents[multiplayer].player3, "",
                    checkpoints1, checkpoints2, checkpoints3, checkpoints4, false, false, 0, false, false, false, ""));
                }

                if (http.Instance.quests.documents[index].students > 3)
                {
                    StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                    http.Instance.quests.documents[index]._id, deadline, "", "", "", http.Instance.requests.documents[multiplayer].player4,
                    checkpoints1, checkpoints2, checkpoints3, checkpoints4, false, false, 0, false, false, false, ""));
                }

                StartCoroutine(http.Instance.DeleteRequest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne",
                    http.Instance.requests.documents[multiplayer]._id));
            }

            questCheckpoints.SetActive(true);
            childCount = questCheckpoints.transform.GetChild(1).GetChild(0).childCount;

            for (int i = childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(questCheckpoints.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(i).gameObject);
            }

            for (int i = 0; i < http.Instance.ongoingQuests.Count; i++)
            {
                if (http.Instance.ongoingQuests[i].questId == http.Instance.quests.documents[index]._id)
                {
                    GameObject checkpoint = Instantiate(ongoingCheckpointButtonPrefab, questCheckpoints.transform.GetChild(1).GetChild(0));
                    checkpoint.transform.GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, 315 - 35 * (questCheckpoints.transform.GetChild(1).GetChild(0).childCount - 1), 0);
                    checkpoint.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = http.Instance.checkpoints[index][firstCheckpoint].title;

                    if ((http.Instance.ongoingQuests[i].player1 == http.Instance.currentUser._id &&
                        http.Instance.ongoingQuests[i].player1OngoingCheckpoint == http.Instance.checkpoints[index][firstCheckpoint]._id) ||
                        (http.Instance.ongoingQuests[i].player2 == http.Instance.currentUser._id &&
                        http.Instance.ongoingQuests[i].player2OngoingCheckpoint == http.Instance.checkpoints[index][firstCheckpoint]._id) ||
                        (http.Instance.ongoingQuests[i].player3 == http.Instance.currentUser._id &&
                        http.Instance.ongoingQuests[i].player3OngoingCheckpoint == http.Instance.checkpoints[index][firstCheckpoint]._id) ||
                        (http.Instance.ongoingQuests[i].player4 == http.Instance.currentUser._id &&
                        http.Instance.ongoingQuests[i].player4OngoingCheckpoint == http.Instance.checkpoints[index][firstCheckpoint]._id))
                    {
                        int questIndex = index;
                        int checkpointIndex = firstCheckpoint;
                        checkpoint.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                        {
                            ViewCheckpoint(questIndex, checkpointIndex, false);
                        });

                        for (int j = 0; j < Building.Instance.floors[Building.Instance.currentFloor].checkpoints.Count; j++)
                        {
                            if (Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].index == checkpointIndex &&
                                Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].questIndex == questIndex)
                            {
                                Building.Instance.floors[Building.Instance.currentFloor].checkpoints[j].worldGameObject.SetActive(true);
                                break;
                            }
                        }
                    }
                }
            }
        }
    }

    public int DisplayPlayer(int multiplayer, GameObject player, string playerId, int status, int playerIndex)
    {
        if (multiplayer == -1 || status <= 0)
        {
            player.transform.GetChild(1).gameObject.SetActive(false);
            player.transform.GetChild(2).gameObject.SetActive(true);

            for (int i = 0; i < player.transform.GetChild(2).GetComponent<TMP_Dropdown>().options.Count; i++)
            {
                player.transform.GetChild(2).GetComponent<TMP_Dropdown>().options.RemoveAt(i);
                player.transform.GetChild(3).GetComponent<TMP_Dropdown>().options.RemoveAt(i);
            }

            for (int i = 0; i < http.Instance.classmates.Count; i++)
            {
                player.transform.GetChild(2).GetComponent<TMP_Dropdown>().options.Add(new TMP_Dropdown.OptionData(http.Instance.classmates[i].name));
                player.transform.GetChild(3).GetComponent<TMP_Dropdown>().options.Add(new TMP_Dropdown.OptionData(http.Instance.classmates[i].id));
            }

            if (status == 0)
            {
                for (int i = 0; i < http.Instance.classmates.Count; i++)
                {
                    if (http.Instance.classmates[i].id == playerId)
                    {
                        player.transform.GetChild(2).GetComponent<TMP_Dropdown>().value = i;
                        player.transform.GetChild(3).GetComponent<TMP_Dropdown>().value = i;
                        break;
                    }
                }

            }
        }
        else
        {
            player.transform.GetChild(1).gameObject.SetActive(true);
            player.transform.GetChild(2).gameObject.SetActive(false);

            for (int i = 0; i < http.Instance.classmates.Count; i++)
            {
                if (http.Instance.classmates[i].id == playerId)
                {
                    player.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.classmates[i].name;

                    if (playerIndex == 2)
                    {
                        id2 = playerId;
                    }

                    if (playerIndex == 3)
                    {
                        id3 = playerId;
                    }

                    if (playerIndex == 4)
                    {
                        id4 = playerId;
                    }

                    break;
                }
            }

            return 1;
        }

        return 0;
    }

    public void StartMultiplayer(int index, int multiplayer)
    {
        selectedQuestMenu.SetActive(false);
        questMultiplayer.SetActive(true);
        questMultiplayerTitle.transform.GetComponent<Text>().text = http.Instance.quests.documents[index].title;
        questMultiplayerPlayer1.transform.GetComponent<TMP_Text>().text = http.Instance.currentUser.username;

        int accept = 1;

        if (http.Instance.quests.documents[index].students == 2)
        {
            player2.SetActive(true);

            if (multiplayer != -1)
            {
                accept += DisplayPlayer(multiplayer, player2, http.Instance.requests.documents[multiplayer].player2, http.Instance.requests.documents[multiplayer].status2, 2);
            }
            else
            {
                accept += DisplayPlayer(multiplayer, player2, "", -1, 2);
            }

            player3.SetActive(false);
            player4.SetActive(false);
        }

        if (http.Instance.quests.documents[index].students == 3)
        {
            player2.SetActive(true);

            if (multiplayer != -1)
            {
                accept += DisplayPlayer(multiplayer, player2, http.Instance.requests.documents[multiplayer].player2, http.Instance.requests.documents[multiplayer].status2, 2);
            }
            else
            {
                accept += DisplayPlayer(multiplayer, player2, "", -1, 2);
            }

            player3.SetActive(true);

            if (multiplayer != -1)
            {
                accept += DisplayPlayer(multiplayer, player3, http.Instance.requests.documents[multiplayer].player3, http.Instance.requests.documents[multiplayer].status3, 3);
            }
            else
            {
                accept += DisplayPlayer(multiplayer, player3, "", -1, 3);
            }

            player4.SetActive(false);
        }

        if (http.Instance.quests.documents[index].students == 4)
        {
            player2.SetActive(true);
            player4.SetActive(true);
            player3.SetActive(true);

            if (multiplayer != -1)
            {
                accept += DisplayPlayer(multiplayer, player2, http.Instance.requests.documents[multiplayer].player2, http.Instance.requests.documents[multiplayer].status2, 2);
            }
            else
            {
                accept += DisplayPlayer(multiplayer, player2, "", -1, 2);
            }

            if (multiplayer != -1)
            {
                accept += DisplayPlayer(multiplayer, player3, http.Instance.requests.documents[multiplayer].player3, http.Instance.requests.documents[multiplayer].status3, 3);
            }
            else
            {
                accept += DisplayPlayer(multiplayer, player3, "", -1, 3);
            }

            if (multiplayer != -1)
            {
                accept += DisplayPlayer(multiplayer, player4, http.Instance.requests.documents[multiplayer].player4, http.Instance.requests.documents[multiplayer].status4, 4);
            }
            else
            {
                accept += DisplayPlayer(multiplayer, player4, "", -1, 4);
            }
        }

        startMultiplayer.transform.GetComponent<Button>().onClick.RemoveAllListeners();
        startMultiplayer.transform.GetComponent<Button>().onClick.AddListener(delegate {
            StartCoroutine(StartQuest(index, multiplayer, accept));
        });
    }

    public void SelectPlayer2()
    {
        id2 = player2.transform.GetChild(3).GetComponent<TMP_Dropdown>().options[player2.transform.GetChild(2).GetComponent<TMP_Dropdown>().value].text;
    }

    public void SelectPlayer3()
    {
        id3 = player3.transform.GetChild(3).GetComponent<TMP_Dropdown>().options[player3.transform.GetChild(2).GetComponent<TMP_Dropdown>().value].text;
    }

    public void SelectPlayer4()
    {
        id4 = player4.transform.GetChild(3).GetComponent<TMP_Dropdown>().options[player4.transform.GetChild(2).GetComponent<TMP_Dropdown>().value].text;
    }

    public void ViewCheckpoint(int questIndex, int checkpointIndex, bool solve)
    {
        selectedQuestMenu.SetActive(false);
        selectedCheckpointMenu.SetActive(true);

        checkpointTitle.transform.GetComponent<Text>().text = http.Instance.checkpoints[questIndex][checkpointIndex].title;
        checkpointXP.transform.GetComponent<TMP_Text>().text = http.Instance.checkpoints[questIndex][checkpointIndex].score.ToString();
        checkpointTask.transform.GetComponent<TMP_Text>().text = http.Instance.checkpoints[questIndex][checkpointIndex].task;
        checkpointHint.SetActive(false);

        if (http.Instance.currentUser.score < http.Instance.checkpoints[questIndex][checkpointIndex].scoreToSkip)
        {
            checkpointHintButton.transform.GetComponent<Button>().interactable = true;
        }
        else
        {
            checkpointHintButton.transform.GetComponent<Button>().interactable = false;
        }

        checkpointHintButton.transform.GetComponent<Button>().onClick.RemoveAllListeners();
        checkpointHintButton.transform.GetComponent<Button>().onClick.AddListener(delegate {
            ViewHint(questIndex, checkpointIndex);
        });

        solveCheckpoint.SetActive(solve);
        solveCheckpoint.transform.GetComponent<Button>().onClick.RemoveAllListeners();
        solveCheckpoint.transform.GetComponent<Button>().onClick.AddListener(delegate {
            SolveCheckpoint(questIndex, checkpointIndex, solve);
        });
    }

    public void SolveCheckpoint(int questIndex, int checkpointIndex, bool solve)
    {
        if (http.Instance.checkpoints[questIndex][checkpointIndex].experiment == 1)
        {
            // TODO
            SolveExperiment(questIndex, checkpointIndex);
        }
        else
        {
            if (http.Instance.checkpoints[questIndex][checkpointIndex].qr != "")
            {
                ScanQR(questIndex, checkpointIndex, solve);
            }
            else
            {
                if (http.Instance.checkpoints[questIndex][checkpointIndex].image != "")
                {
                    // TODO
                    CheckImage(questIndex, checkpointIndex, solve);
                }
                else
                {
                    if (http.Instance.checkpoints[questIndex][checkpointIndex].questions.Count != 0)
                    {
                        // TODO
                        StartCoroutine(SolveQuiz(questIndex, checkpointIndex, 0, 0));
                    }
                }
            }
        }
    }

    public void SolveExperiment(int questIndex, int checkpointIndex)
    {
        selectedCheckpointMenu.SetActive(false);
        experimentMessage.SetActive(true);
        cancelScan.SetActive(true);
        refresh.SetActive(true);
        refresh.transform.GetComponent<Button>().onClick.RemoveAllListeners();
        refresh.transform.GetComponent<Button>().onClick.AddListener(delegate
        {
            StartCoroutine(RefreshOngoingQuest(questIndex, checkpointIndex));
        });
    }

    public IEnumerator RefreshOngoingQuest(int questIndex, int checkpointIndex)
    {
        int userId = -1;

        for (int i = 0; i < http.Instance.ongoingQuests.Count; i++)
        {
            if (http.Instance.quests.documents[questIndex]._id == http.Instance.ongoingQuests[i].questId)
            {
                if (http.Instance.ongoingQuests[i].player1 == http.Instance.currentUser._id)
                {
                    userId = 1;
                }
                else
                {
                    if (http.Instance.ongoingQuests[i].player2 == http.Instance.currentUser._id)
                    {
                        userId = 2;
                    }
                    else
                    {
                        if (http.Instance.ongoingQuests[i].player3 == http.Instance.currentUser._id)
                        {
                            userId = 3;
                        }
                        else
                        {
                            if (http.Instance.ongoingQuests[i].player4 == http.Instance.currentUser._id)
                            {
                                userId = 4;
                            }
                        }
                    }

                    break;
                }
            }
        }

        yield return StartCoroutine(http.Instance.GetOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                                    http.Instance.currentUser._id, userId, http.Instance.quests.documents[questIndex]._id));

        string player1CompletedCheckpoint = "[";

        for (int i = 0; i < http.Instance.currentOngoingQuest.player1CompletedCheckpoint.Count; i++)
        {
            if (i != 0)
            {
                player1CompletedCheckpoint += ", ";
            }

            player1CompletedCheckpoint += "\"" + http.Instance.currentOngoingQuest.player1CompletedCheckpoint[i] + "\"";
        }

        player1CompletedCheckpoint += "]";

        string player2CompletedCheckpoint = "[";

        for (int i = 0; i < http.Instance.currentOngoingQuest.player2CompletedCheckpoint.Count; i++)
        {
            if (i != 0)
            {
                player2CompletedCheckpoint += ", ";
            }

            player2CompletedCheckpoint += "\"" + http.Instance.currentOngoingQuest.player2CompletedCheckpoint[i] + "\"";
        }

        player2CompletedCheckpoint += "]";

        string player3CompletedCheckpoint = "[";

        for (int i = 0; i < http.Instance.currentOngoingQuest.player3CompletedCheckpoint.Count; i++)
        {
            if (i != 0)
            {
                player3CompletedCheckpoint += ", ";
            }

            player3CompletedCheckpoint += "\"" + http.Instance.currentOngoingQuest.player3CompletedCheckpoint[i] + "\"";
        }

        player3CompletedCheckpoint += "]";

        string player4CompletedCheckpoint = "[";

        for (int i = 0; i < http.Instance.currentOngoingQuest.player4CompletedCheckpoint.Count; i++)
        {
            if (i != 0)
            {
                player4CompletedCheckpoint += ", ";
            }

            player4CompletedCheckpoint += "\"" + http.Instance.currentOngoingQuest.player4CompletedCheckpoint[i] + "\"";
        }

        player4CompletedCheckpoint += "]";

        if (userId == 1)
        {
            if (http.Instance.currentOngoingQuest.player1Score == -1)
            {
                StartCoroutine(DisplayMessage("Not graded yet!", true));
            }
            else
            {
                float score = http.Instance.currentOngoingQuest.player1Score;
                http.Instance.currentOngoingQuest.player1Score = -1;
                http.Instance.currentOngoingQuest.player1TotalScore += score;

                yield return StartCoroutine(http.Instance.UpdateOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", http.Instance.currentOngoingQuest._id,
                    http.Instance.currentOngoingQuest.player1OngoingCheckpoint, http.Instance.currentOngoingQuest.player2OngoingCheckpoint,
                    http.Instance.currentOngoingQuest.player3OngoingCheckpoint, http.Instance.currentOngoingQuest.player4OngoingCheckpoint, player1CompletedCheckpoint,
                    player2CompletedCheckpoint, player3CompletedCheckpoint, player4CompletedCheckpoint, http.Instance.currentOngoingQuest.player1Score.ToString(),
                    http.Instance.currentOngoingQuest.player2Score.ToString(), http.Instance.currentOngoingQuest.player3Score.ToString(), http.Instance.currentOngoingQuest.player4Score.ToString(), 
                    http.Instance.currentOngoingQuest.player1TotalScore.ToString(), http.Instance.currentOngoingQuest.player2TotalScore.ToString(), 
                    http.Instance.currentOngoingQuest.player3TotalScore.ToString(), http.Instance.currentOngoingQuest.player4TotalScore.ToString()));

                for (int i = 0; i < http.Instance.ongoingQuests.Count; i++)
                {
                    if (http.Instance.ongoingQuests[i]._id == http.Instance.currentOngoingQuest._id)
                    {
                        yield return StartCoroutine(http.Instance.GetOngoingQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", http.Instance.currentOngoingQuest._id, i));
                        break;
                    }
                }

                CompleteCheckpoint(questIndex, checkpointIndex, score);
                experimentMessage.SetActive(false);
                cancelScan.SetActive(false);
                refresh.SetActive(false);
            }
        }
        else
        {
            if (userId == 2)
            {
                if (http.Instance.currentOngoingQuest.player2Score == -1)
                {
                    StartCoroutine(DisplayMessage("Not graded yet!", true));
                }
                else
                {
                    float score = http.Instance.currentOngoingQuest.player2Score;
                    http.Instance.currentOngoingQuest.player2Score = -1;
                    http.Instance.currentOngoingQuest.player2TotalScore += score;

                    yield return StartCoroutine(http.Instance.UpdateOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", http.Instance.currentOngoingQuest._id,
                        http.Instance.currentOngoingQuest.player1OngoingCheckpoint, http.Instance.currentOngoingQuest.player2OngoingCheckpoint,
                        http.Instance.currentOngoingQuest.player3OngoingCheckpoint, http.Instance.currentOngoingQuest.player4OngoingCheckpoint, player1CompletedCheckpoint,
                        player2CompletedCheckpoint, player3CompletedCheckpoint, player4CompletedCheckpoint, http.Instance.currentOngoingQuest.player1Score.ToString(),
                        http.Instance.currentOngoingQuest.player2Score.ToString(), http.Instance.currentOngoingQuest.player3Score.ToString(), http.Instance.currentOngoingQuest.player4Score.ToString(),
                        http.Instance.currentOngoingQuest.player1TotalScore.ToString(), http.Instance.currentOngoingQuest.player2TotalScore.ToString(),
                        http.Instance.currentOngoingQuest.player3TotalScore.ToString(), http.Instance.currentOngoingQuest.player4TotalScore.ToString()));

                    for (int i = 0; i < http.Instance.ongoingQuests.Count; i++)
                    {
                        if (http.Instance.ongoingQuests[i]._id == http.Instance.currentOngoingQuest._id)
                        {
                            yield return StartCoroutine(http.Instance.GetOngoingQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", http.Instance.currentOngoingQuest._id, i));
                            break;
                        }
                    }

                    CompleteCheckpoint(questIndex, checkpointIndex, score);
                    experimentMessage.SetActive(false);
                    cancelScan.SetActive(false);
                    refresh.SetActive(false);
                }
            }
            else
            {
                if (userId == 3)
                {
                    if (http.Instance.currentOngoingQuest.player3Score == -1)
                    {
                        StartCoroutine(DisplayMessage("Not graded yet!", true));
                    }
                    else
                    {
                        float score = http.Instance.currentOngoingQuest.player3Score;
                        http.Instance.currentOngoingQuest.player3Score = -1;
                        http.Instance.currentOngoingQuest.player3TotalScore += score;

                        yield return StartCoroutine(http.Instance.UpdateOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", http.Instance.currentOngoingQuest._id,
                            http.Instance.currentOngoingQuest.player1OngoingCheckpoint, http.Instance.currentOngoingQuest.player2OngoingCheckpoint,
                            http.Instance.currentOngoingQuest.player3OngoingCheckpoint, http.Instance.currentOngoingQuest.player4OngoingCheckpoint, player1CompletedCheckpoint,
                            player2CompletedCheckpoint, player3CompletedCheckpoint, player4CompletedCheckpoint, http.Instance.currentOngoingQuest.player1Score.ToString(),
                            http.Instance.currentOngoingQuest.player2Score.ToString(), http.Instance.currentOngoingQuest.player3Score.ToString(), http.Instance.currentOngoingQuest.player4Score.ToString(),
                            http.Instance.currentOngoingQuest.player1TotalScore.ToString(), http.Instance.currentOngoingQuest.player2TotalScore.ToString(),
                            http.Instance.currentOngoingQuest.player3TotalScore.ToString(), http.Instance.currentOngoingQuest.player4TotalScore.ToString()));

                        for (int i = 0; i < http.Instance.ongoingQuests.Count; i++)
                        {
                            if (http.Instance.ongoingQuests[i]._id == http.Instance.currentOngoingQuest._id)
                            {
                                yield return StartCoroutine(http.Instance.GetOngoingQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", http.Instance.currentOngoingQuest._id, i));
                                break;
                            }
                        }

                        CompleteCheckpoint(questIndex, checkpointIndex, score);
                        experimentMessage.SetActive(false);
                        cancelScan.SetActive(false);
                        refresh.SetActive(false);
                    }
                }
                else
                {
                    if (userId == 4)
                    {
                        if (http.Instance.currentOngoingQuest.player4Score == -1)
                        {
                            StartCoroutine(DisplayMessage("Not graded yet!", true));
                        }
                        else
                        {
                            float score = http.Instance.currentOngoingQuest.player4Score;
                            http.Instance.currentOngoingQuest.player4Score = -1;
                            http.Instance.currentOngoingQuest.player4TotalScore += score;

                            yield return StartCoroutine(http.Instance.UpdateOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", http.Instance.currentOngoingQuest._id,
                                http.Instance.currentOngoingQuest.player1OngoingCheckpoint, http.Instance.currentOngoingQuest.player2OngoingCheckpoint,
                                http.Instance.currentOngoingQuest.player3OngoingCheckpoint, http.Instance.currentOngoingQuest.player4OngoingCheckpoint, player1CompletedCheckpoint,
                                player2CompletedCheckpoint, player3CompletedCheckpoint, player4CompletedCheckpoint, http.Instance.currentOngoingQuest.player1Score.ToString(),
                                http.Instance.currentOngoingQuest.player2Score.ToString(), http.Instance.currentOngoingQuest.player3Score.ToString(), http.Instance.currentOngoingQuest.player4Score.ToString(),
                                http.Instance.currentOngoingQuest.player1TotalScore.ToString(), http.Instance.currentOngoingQuest.player2TotalScore.ToString(),
                                http.Instance.currentOngoingQuest.player3TotalScore.ToString(), http.Instance.currentOngoingQuest.player4TotalScore.ToString()));

                            for (int i = 0; i < http.Instance.ongoingQuests.Count; i++)
                            {
                                if (http.Instance.ongoingQuests[i]._id == http.Instance.currentOngoingQuest._id)
                                {
                                    yield return StartCoroutine(http.Instance.GetOngoingQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", http.Instance.currentOngoingQuest._id, i));
                                    break;
                                }
                            }

                            CompleteCheckpoint(questIndex, checkpointIndex, score);
                            experimentMessage.SetActive(false);
                            cancelScan.SetActive(false);
                            refresh.SetActive(false);
                        }
                    }
                }
            }
        }
    }

    void AsynchronousConversion(string expectedText, int questIndex, int checkpointIndex, bool solve)
    {
        // Acquire an XRCpuImage
        if (CloudAnchorManager.Instance.arCamera.GetComponent<ARCameraManager>().TryAcquireLatestCpuImage(out XRCpuImage image))
        {
            // If successful, launch an asynchronous conversion coroutine
            StartCoroutine(ConvertImageAsync(image, expectedText, questIndex, checkpointIndex, solve));

            // It is safe to dispose the image before the async operation completes
            image.Dispose();
        }
    }

    IEnumerator ConvertImageAsync(XRCpuImage image, string expectedText, int questIndex, int checkpointIndex, bool solve)
    {
        // Create the async conversion request
        var request = image.ConvertAsync(new XRCpuImage.ConversionParams
        {
            // Use the full image
            inputRect = new RectInt(0, 0, image.width, image.height),

            // Optionally downsample by 2
            outputDimensions = new Vector2Int(image.width / 2, image.height / 2),

            // Output an RGB color image format
            outputFormat = TextureFormat.RGB24,

            // Flip across the Y axis
            transformation = XRCpuImage.Transformation.MirrorY
        });

        // Wait for the conversion to complete
        while (!request.status.IsDone())
            yield return null;

        // Check status to see if the conversion completed successfully
        if (request.status != XRCpuImage.AsyncConversionStatus.Ready)
        {
            // Something went wrong
            Debug.LogErrorFormat("Request failed with status {0}", request.status);

            // Dispose even if there is an error
            request.Dispose();
            yield break;
        }

        // Image data is ready. Let's apply it to a Texture2D
        var rawData = request.GetData<byte>();

        // Create a texture
        var texture = new Texture2D(
            request.conversionParams.outputDimensions.x,
            request.conversionParams.outputDimensions.y,
            request.conversionParams.outputFormat,
            false);

        // Copy the image data into the texture
        texture.LoadRawTextureData(rawData);
        texture.Apply();
        string receivedText = QRCodeShare.ReadQRCodeImage(texture);

        if (receivedText == null)
        {
            yield return StartCoroutine(DisplayMessage("No QR detected!", false));
            info.transform.GetChild(0).GetComponent<TMP_Text>().text = "Scan QR";
            info.SetActive(true);

            // TODO to delete
            //CompleteCheckpoint(questIndex, checkpointIndex, http.Instance.checkpoints[questIndex][checkpointIndex].score);
        }
        else
        {
            scanQR.SetActive(false);
            cancelScan.SetActive(false);
            info.SetActive(false);

            if (expectedText == receivedText)
            {
                CompleteCheckpoint(questIndex, checkpointIndex, http.Instance.checkpoints[questIndex][checkpointIndex].score);
            }
            else
            {
                ViewCheckpoint(questIndex, checkpointIndex, solve);
            }
        }

        // Dispose the request including raw data
        request.Dispose();
    }

    public IEnumerator Scan(int questIndex, int checkpointIndex, bool solve)
    {
        yield return StartCoroutine(http.Instance.DownloadFile(http.Instance.checkpoints[questIndex][checkpointIndex].qr, "qr"));
        Texture2D texture = http.Instance.LoadTextureFromFile(Application.persistentDataPath + "/" + "qr");
        string expectedText = QRCodeShare.ReadQRCodeImage(texture);
        AsynchronousConversion(expectedText, questIndex, checkpointIndex, solve);
    }

    public IEnumerator TakePhoto(int questIndex, int checkpointIndex, bool solve)
    {
        //imageDetected = true; // TODO to delete
        imageQuestIndex = questIndex;
        imageCheckpointIndex = checkpointIndex;

        yield return StartCoroutine(http.Instance.DownloadFile(http.Instance.checkpoints[questIndex][checkpointIndex].image, "image"));
        Texture2D texture = http.Instance.LoadTextureFromFile(Application.persistentDataPath + "/" + "image");

        /* Destroy the previous ARTrackedImageManager component */
        DestroyImmediate(XROrigin.GetComponent<ARTrackedImageManager>());

        /* Add a new ARTrackedImageManager component */
        ARTrackedImageManager trackImageManager = XROrigin.AddComponent<ARTrackedImageManager>();

        /* Create a new database */
        var library = trackImageManager.CreateRuntimeLibrary();

        /* Add images to the database */
        if (library is MutableRuntimeReferenceImageLibrary mutableLibrary)
        {
            mutableLibrary.ScheduleAddImageWithValidationJob(texture, "Image Name", 0.5f /* 50 cm */);
        }

        /* Set max number of moving images */
        trackImageManager.requestedMaxNumberOfMovingImages = 3;

        /* Set the reference library */
        trackImageManager.referenceLibrary = library;

        /* Enable current ARTrackedImageManager */
        trackImageManager.enabled = true;

        /* Attach the function for handling the tracking state of the images */
        trackImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (ARTrackedImage trackedImage in eventArgs.added)
        {
            imageDetected = true;
        }

        foreach (ARTrackedImage trackedImage in eventArgs.updated)
        {

        }

        foreach (ARTrackedImage trackedImage in eventArgs.removed)
        {

        }
    }

    public void CheckImage(int questIndex, int checkpointIndex, bool solve)
    {
        info.transform.GetChild(0).GetComponent<TMP_Text>().text = "Take Photo!";
        info.SetActive(true);
        selectedCheckpointMenu.SetActive(false);
        takePhoto.SetActive(true);
        cancelScan.SetActive(true);
        takePhoto.transform.GetComponent<Button>().onClick.RemoveAllListeners();
        takePhoto.transform.GetComponent<Button>().onClick.AddListener(delegate
        {
            StartCoroutine(TakePhoto(questIndex, checkpointIndex, solve));
        });
    }

    public void CancelScan()
    {
        scanQR.SetActive(false);
        cancelScan.SetActive(false);
        info.SetActive(false);
        experimentMessage.SetActive(false);
        refresh.SetActive(false);
    }

    public void ScanQR(int questIndex, int checkpointIndex, bool solve)
    {
        info.transform.GetChild(0).GetComponent<TMP_Text>().text = "Scan QR!";
        info.SetActive(true);
        selectedCheckpointMenu.SetActive(false);
        scanQR.SetActive(true);
        cancelScan.SetActive(true);
        scanQR.transform.GetComponent<Button>().onClick.RemoveAllListeners();
        scanQR.transform.GetComponent<Button>().onClick.AddListener(delegate
        {
            StartCoroutine(Scan(questIndex, checkpointIndex, solve));
        });
    }

    public IEnumerator SolveQuiz(int questIndex, int checkpointIndex, int index, float score)
    {
        selectedCheckpointMenu.SetActive(false);
        selectedQuizMenu.SetActive(true);

        yield return StartCoroutine(http.Instance.GetQuestion("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
            http.Instance.checkpoints[questIndex][checkpointIndex].questions[index]));

        quizTitle.transform.GetComponent<Text>().text = "Question " + (index + 1).ToString();
        selectedQuizMenu.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(0).gameObject.GetComponent<TMP_Text>().text = http.Instance.question.question;

        int childCount = answersPanel.transform.childCount;
        for (int i = childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(answersPanel.transform.GetChild(i).gameObject);
        }

        for (int i = 0; i < http.Instance.question.options.Count; i++)
        {
            GameObject newAnswer = Instantiate(answerPrefab, answersPanel.transform);
            newAnswer.transform.GetChild(1).GetComponent<Text>().text = http.Instance.question.options[i];
            newAnswer.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -37 - 60 * i);
        }

        quizSubmitButton.transform.GetComponent<Button>().onClick.RemoveAllListeners();
        quizSubmitButton.transform.GetComponent<Button>().onClick.AddListener(delegate
        {
            Grade(questIndex, checkpointIndex, index, score);
        });
    }

    public void Grade(int questIndex, int checkpointIndex, int index, float score)
    {
        int trueAnswers = 0;
        int falseAnswers = 0;
        float finalScore = 0;

        for (int i = 0; i < http.Instance.question.answers.Count; i++)
        {
            if (http.Instance.question.answers[i] == 1)
            {
                trueAnswers += 1;
            }
            else
            {
                falseAnswers += 1;
            }
        }

        for (int i = 0; i < http.Instance.question.answers.Count; i++)
        {
            bool answer = false;

            if (http.Instance.question.answers[i] == 1)
            {
                answer = true;
            }

            if (answer == answersPanel.transform.GetChild(i).GetComponent<Toggle>().isOn)
            {
                if (answersPanel.transform.GetChild(i).GetComponent<Toggle>().isOn == true)
                {
                    finalScore += 1.0f / trueAnswers;
                }
            }
            else
            {
                if (answersPanel.transform.GetChild(i).GetComponent<Toggle>().isOn == true)
                {
                    finalScore -= 1.0f / falseAnswers;
                }
            }
        }

        if (finalScore < 0.0f)
        {
            finalScore = 0.0f;
        }

        finalScore = score + finalScore * (http.Instance.checkpoints[questIndex][checkpointIndex].score * 1.0f / http.Instance.checkpoints[questIndex][checkpointIndex].questions.Count);

        if (index < http.Instance.checkpoints[questIndex][checkpointIndex].questions.Count - 1)
        {
            StartCoroutine(SolveQuiz(questIndex, checkpointIndex, index + 1, finalScore));
        }
        else
        {
            CompleteCheckpoint(questIndex, checkpointIndex, finalScore);
        }
    }

    public void SelectNextCheckpoint(int questIndex, int checkpointIndex, int ongoingQuestIndex)
    {
        List<string> completedCheckpoints = new List<string>();
        List<string> unsolvedCheckpointsForUser = new List<string>();

        // parcurg lista de completed checkpoints ale userului curent. pentru fiecare cp, parcurg next checkpoints. daca next checkpoint se afla in completed checkpoints, ok, altfel, adaug ca candidat

        // pentru cp curent vad daca e completed de toti userii. daca da, pentru fiecare user caut in lista de completed cp. pentru fiecare cp, parcurg next cp. daca next cp e completed de toti userii
        // care il au, ok, altfel adaug ca candidat. daca e pentru userul curent, il incep si pentru restul userilor care il au, daca e pentru alti useri, userul curent va sta pe spate
        bool found1 = false;
        bool found2 = false;
        bool found3 = false;
        bool found4 = false;

        if (http.Instance.checkpoints[questIndex][checkpointIndex].player1 == 1)
        {
            for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint.Count; i++)
            {
                if (http.Instance.checkpoints[questIndex][checkpointIndex]._id == http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint[i])
                {
                    found1 = true;
                    break;
                }
            }
        }

        if (http.Instance.checkpoints[questIndex][checkpointIndex].player2 == 1)
        {
            for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint.Count; i++)
            {
                if (http.Instance.checkpoints[questIndex][checkpointIndex]._id == http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint[i])
                {
                    found2 = true;
                    break;
                }
            }
        }

        if (http.Instance.checkpoints[questIndex][checkpointIndex].player3 == 1)
        {
            for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint.Count; i++)
            {
                if (http.Instance.checkpoints[questIndex][checkpointIndex]._id == http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint[i])
                {
                    found3 = true;
                    break;
                }
            }
        }

        if (http.Instance.checkpoints[questIndex][checkpointIndex].player4 == 1)
        {
            for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint.Count; i++)
            {
                if (http.Instance.checkpoints[questIndex][checkpointIndex]._id == http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint[i])
                {
                    found4 = true;
                    break;
                }
            }
        }

        if (((http.Instance.checkpoints[questIndex][checkpointIndex].player1 == 1 && found1 == true) || (http.Instance.checkpoints[questIndex][checkpointIndex].player1 == 0 && found1 == false)) &&
            ((http.Instance.checkpoints[questIndex][checkpointIndex].player2 == 1 && found2 == true) || (http.Instance.checkpoints[questIndex][checkpointIndex].player2 == 0 && found2 == false)) &&
            ((http.Instance.checkpoints[questIndex][checkpointIndex].player3 == 1 && found3 == true) || (http.Instance.checkpoints[questIndex][checkpointIndex].player3 == 0 && found3 == false)) &&
            ((http.Instance.checkpoints[questIndex][checkpointIndex].player4 == 1 && found4 == true) || (http.Instance.checkpoints[questIndex][checkpointIndex].player4 == 0 && found4 == false)))
        {
            if (http.Instance.ongoingQuests[ongoingQuestIndex].player1 == http.Instance.currentUser._id)
            {
                for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint.Count; i++)
                {
                    completedCheckpoints.Add(http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint[i]);
                }
            }
            else
            {
                if (http.Instance.ongoingQuests[ongoingQuestIndex].player2 == http.Instance.currentUser._id)
                {
                    for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint.Count; i++)
                    {
                        completedCheckpoints.Add(http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint[i]);
                    }
                }
                else
                {
                    if (http.Instance.ongoingQuests[ongoingQuestIndex].player3 == http.Instance.currentUser._id)
                    {
                        for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint.Count; i++)
                        {
                            completedCheckpoints.Add(http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint[i]);
                        }
                    }
                    else
                    {
                        if (http.Instance.ongoingQuests[ongoingQuestIndex].player4 == http.Instance.currentUser._id)
                        {
                            for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint.Count; i++)
                            {
                                completedCheckpoints.Add(http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint[i]);
                            }
                        }
                    }
                }
            }

            // parcurg cp complete ale userului
            for (int i = 0; i < completedCheckpoints.Count; i++)
            {
                // caut info despre cp
                for (int j = 0; j < http.Instance.checkpoints[questIndex].Count; j++)
                {
                    // cand am gasit info despre cp
                    if (completedCheckpoints[i] == http.Instance.checkpoints[questIndex][j]._id)
                    {
                        // ii parcurg vecinii
                        for (int k = 0; k < http.Instance.checkpoints[questIndex][j].nextCheckpoints.Count; k++)
                        {
                            // vad daca e completed de toti userii care il au (numar cati user il au si cati useri l-au completat
                            int hasCheckpoint = 0;
                            int completed = 0;

                            for (int ii = 0; ii < http.Instance.checkpoints[questIndex].Count; ii++)
                            {
                                if (http.Instance.checkpoints[questIndex][j].nextCheckpoints[k] == http.Instance.checkpoints[questIndex][ii]._id)
                                {
                                    if (http.Instance.checkpoints[questIndex][ii].player1 == 1)
                                    {
                                        hasCheckpoint += 1;
                                    }

                                    if (http.Instance.checkpoints[questIndex][ii].player2 == 1)
                                    {
                                        hasCheckpoint += 1;
                                    }

                                    if (http.Instance.checkpoints[questIndex][ii].player3 == 1)
                                    {
                                        hasCheckpoint += 1;
                                    }

                                    if (http.Instance.checkpoints[questIndex][ii].player4 == 1)
                                    {
                                        hasCheckpoint += 1;
                                    }
                                }
                            }

                            // completecheckpoints e ce a completat userul curent
                            //
                            for (int ii = 0; ii < http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint.Count; ii++)
                            {
                                if (http.Instance.checkpoints[questIndex][j].nextCheckpoints[k] == http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint[ii])
                                {
                                    completed += 1;
                                    break;
                                }
                            }

                            for (int ii = 0; ii < http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint.Count; ii++)
                            {
                                if (http.Instance.checkpoints[questIndex][j].nextCheckpoints[k] == http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint[ii])
                                {
                                    completed += 1;
                                    break;
                                }
                            }

                            for (int ii = 0; ii < http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint.Count; ii++)
                            {
                                if (http.Instance.checkpoints[questIndex][j].nextCheckpoints[k] == http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint[ii])
                                {
                                    completed += 1;
                                    break;
                                }
                            }

                            for (int ii = 0; ii < http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint.Count; ii++)
                            {
                                if (http.Instance.checkpoints[questIndex][j].nextCheckpoints[k] == http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint[ii])
                                {
                                    completed += 1;
                                    break;
                                }
                            }

                            //for (int ii = 0; ii < completedCheckpoints.Count; ii++)
                            //{
                            //    for (int jj = 0; jj < http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint.Count; jj++)
                            //    {
                            //        if (http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint[jj] == completedCheckpoints[ii])
                            //        {
                            //            if (http.Instance.checkpoints[questIndex][j].nextCheckpoints[k] == http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint[jj])
                            //            {
                            //                completed += 1;
                            //            }
                            //        }
                            //    }


                            //    for (int jj = 0; jj < http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint.Count; jj++)
                            //    {
                            //        if (http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint[jj] == completedCheckpoints[ii])
                            //        {
                            //            if (http.Instance.checkpoints[questIndex][j].nextCheckpoints[k] == http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint[jj])
                            //            {
                            //                completed += 1;
                            //            }
                            //        }
                            //    }

                            //    for (int jj = 0; jj < http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint.Count; jj++)
                            //    {
                            //        if (http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint[jj] == completedCheckpoints[ii])
                            //        {
                            //            if (http.Instance.checkpoints[questIndex][j].nextCheckpoints[k] == http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint[jj])
                            //            {
                            //                completed += 1;
                            //            }
                            //        }
                            //    }

                            //    for (int jj = 0; jj < http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint.Count; jj++)
                            //    {
                            //        if (http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint[jj] == completedCheckpoints[ii])
                            //        {
                            //            if (http.Instance.checkpoints[questIndex][j].nextCheckpoints[k] == http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint[jj])
                            //            {
                            //                completed += 1;
                            //            }
                            //        }
                            //    }
                            //}

                            // daca nu e completed de toti userii, il adaug drept candidat
                            if (hasCheckpoint != completed)
                            {
                                unsolvedCheckpointsForUser.Add(http.Instance.checkpoints[questIndex][j].nextCheckpoints[k]);
                            }
                        }

                        break;
                    }

                    if (unsolvedCheckpointsForUser.Count > 0)
                    {
                        break;
                    }
                }
            }
        }

        //for (int i = 0; i < playerCompletedCheckpoint.Count; i++)
        //{
        //    for (int j = 0; j < http.Instance.checkpoints[questIndex].Count; j++)
        //    {
        //        if (playerCompletedCheckpoint[i] == http.Instance.checkpoints[questIndex][j]._id)
        //        {
        //            for (int k = 0; k < http.Instance.checkpoints[questIndex][j].nextCheckpoints.Count; k++)
        //            {
        //                bool found = false;

        //                for (int ii = 0; ii < playerCompletedCheckpoint.Count; ii++)
        //                {
        //                    if (http.Instance.checkpoints[questIndex][j].nextCheckpoints[k] == playerCompletedCheckpoint[ii])
        //                    {
        //                        found = true;
        //                        break;
        //                    }
        //                }

        //                if (found == false)
        //                {
        //                    unsolvedCheckpointsForUser.Add(http.Instance.checkpoints[questIndex][j].nextCheckpoints[k]);
        //                }
        //            }

        //            break;
        //        }

        //        if (unsolvedCheckpointsForUser.Count > 0)
        //        {
        //            break;
        //        }
        //    }
        //}

        if (unsolvedCheckpointsForUser.Count > 0)
        {
            int checkpoint = UnityEngine.Random.Range(0, unsolvedCheckpointsForUser.Count);
            int player1 = -1;
            int player2 = -1;
            int player3 = -1;
            int player4 = -1;

            // todo caut checkpointul si vad in cati playeri e
            for (int i = 0; i < http.Instance.checkpoints[questIndex].Count; i++)
            {
                if (http.Instance.checkpoints[questIndex][i]._id == unsolvedCheckpointsForUser[checkpoint])
                {
                    player1 = http.Instance.checkpoints[questIndex][i].player1;
                    player2 = http.Instance.checkpoints[questIndex][i].player2;
                    player3 = http.Instance.checkpoints[questIndex][i].player3;
                    player4 = http.Instance.checkpoints[questIndex][i].player4;
                    break;
                }
            }

            if (player1 == 1)
            {
                http.Instance.ongoingQuests[ongoingQuestIndex].player1OngoingCheckpoint = unsolvedCheckpointsForUser[checkpoint];
            }
            else
            {
                http.Instance.ongoingQuests[ongoingQuestIndex].player1OngoingCheckpoint = "";
            }

            if (player2 == 1)
            {
                http.Instance.ongoingQuests[ongoingQuestIndex].player2OngoingCheckpoint = unsolvedCheckpointsForUser[checkpoint];
            }
            else
            {
                http.Instance.ongoingQuests[ongoingQuestIndex].player2OngoingCheckpoint = "";
            }

            if (player3 == 1)
            {
                http.Instance.ongoingQuests[ongoingQuestIndex].player3OngoingCheckpoint = unsolvedCheckpointsForUser[checkpoint];
            }
            else
            {
                http.Instance.ongoingQuests[ongoingQuestIndex].player3OngoingCheckpoint = "";
            }

            if (player4 == 1)
            {
                http.Instance.ongoingQuests[ongoingQuestIndex].player4OngoingCheckpoint = unsolvedCheckpointsForUser[checkpoint];
            }
            else
            {
                http.Instance.ongoingQuests[ongoingQuestIndex].player4OngoingCheckpoint = "";
            }
        }
        else
        {
            if (http.Instance.ongoingQuests[ongoingQuestIndex].player1 == http.Instance.currentUser._id)
            {
                http.Instance.ongoingQuests[ongoingQuestIndex].player1OngoingCheckpoint = "";
            }
            else
            {
                if (http.Instance.ongoingQuests[ongoingQuestIndex].player2 == http.Instance.currentUser._id)
                {
                    http.Instance.ongoingQuests[ongoingQuestIndex].player2OngoingCheckpoint = "";
                }
                else
                {
                    if (http.Instance.ongoingQuests[ongoingQuestIndex].player3 == http.Instance.currentUser._id)
                    {
                        http.Instance.ongoingQuests[ongoingQuestIndex].player3OngoingCheckpoint = "";
                    }
                    else
                    {
                        if (http.Instance.ongoingQuests[ongoingQuestIndex].player4 == http.Instance.currentUser._id)
                        {
                            http.Instance.ongoingQuests[ongoingQuestIndex].player4OngoingCheckpoint = "";
                        }
                    }
                }
            }
        }

        unsolvedCheckpointsForUser.Clear();
    }

    public void UpdateUserStats(int questIndex, int checkpointIndex, int ongoingQuestIndex, float score, string questDeadline)
    {
        if (http.Instance.checkpoints[questIndex][checkpointIndex].player1 == 1 && http.Instance.ongoingQuests[ongoingQuestIndex].player1 == http.Instance.currentUser._id)
        {
            http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint.Add(http.Instance.ongoingQuests[ongoingQuestIndex].player1OngoingCheckpoint);
        }

        if (http.Instance.checkpoints[questIndex][checkpointIndex].player2 == 1 && http.Instance.ongoingQuests[ongoingQuestIndex].player2 == http.Instance.currentUser._id)
        {
            http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint.Add(http.Instance.ongoingQuests[ongoingQuestIndex].player2OngoingCheckpoint);
        }

        if (http.Instance.checkpoints[questIndex][checkpointIndex].player3 == 1 && http.Instance.ongoingQuests[ongoingQuestIndex].player3 == http.Instance.currentUser._id)
        {
            http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint.Add(http.Instance.ongoingQuests[ongoingQuestIndex].player3OngoingCheckpoint);
        }

        if (http.Instance.checkpoints[questIndex][checkpointIndex].player4 == 1 && http.Instance.ongoingQuests[ongoingQuestIndex].player4 == http.Instance.currentUser._id)
        {
            http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint.Add(http.Instance.ongoingQuests[ongoingQuestIndex].player4OngoingCheckpoint);
        }

        SelectNextCheckpoint(questIndex, checkpointIndex, ongoingQuestIndex);
        StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                    http.Instance.ongoingQuests[ongoingQuestIndex].questId, questDeadline, http.Instance.currentUser._id, "", "", "",
                    "", "", "", "", false, true, score, false, false, false, http.Instance.ongoingQuests[ongoingQuestIndex]._id));
    }

    public void CompleteCheckpoint(int questIndex, int checkpointIndex, float score)
    {
        string questDeadline = "-";
        string player1 = "";
        string player2 = "";
        string player3 = "";
        string player4 = "";
        int ongoingQuestIndex = -1;

        for (int i = 0; i < http.Instance.ongoingQuests.Count; i++)
        {
            if (http.Instance.quests.documents[questIndex]._id == http.Instance.ongoingQuests[i].questId)
            {
                questDeadline = http.Instance.ongoingQuests[i].deadline;
                player1 = http.Instance.ongoingQuests[i].player1;
                player2 = http.Instance.ongoingQuests[i].player2;
                player3 = http.Instance.ongoingQuests[i].player3;
                player4 = http.Instance.ongoingQuests[i].player4;
                ongoingQuestIndex = i;
            }
        }

        string player1CompletedCheckpoint = "[";
        string player2CompletedCheckpoint = "[";
        string player3CompletedCheckpoint = "[";
        string player4CompletedCheckpoint = "[";

        UpdateUserStats(questIndex, checkpointIndex, ongoingQuestIndex, score, questDeadline);


        for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint.Count; i++)
        {
            if (i != 0)
            {
                player1CompletedCheckpoint += ", ";
            }

            player1CompletedCheckpoint += "\"" + http.Instance.ongoingQuests[ongoingQuestIndex].player1CompletedCheckpoint[i] + "\"";
        }

        for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint.Count; i++)
        {
            if (i != 0)
            {
                player2CompletedCheckpoint += ", ";
            }

            player2CompletedCheckpoint += "\"" + http.Instance.ongoingQuests[ongoingQuestIndex].player2CompletedCheckpoint[i] + "\"";
        }

        for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint.Count; i++)
        {
            if (i != 0)
            {
                player3CompletedCheckpoint += ", ";
            }

            player3CompletedCheckpoint += "\"" + http.Instance.ongoingQuests[ongoingQuestIndex].player3CompletedCheckpoint[i] + "\"";
        }

        for (int i = 0; i < http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint.Count; i++)
        {
            if (i != 0)
            {
                player4CompletedCheckpoint += ", ";
            }

            player4CompletedCheckpoint += "\"" + http.Instance.ongoingQuests[ongoingQuestIndex].player4CompletedCheckpoint[i] + "\"";
        }

        player1CompletedCheckpoint += "]"; 
        player2CompletedCheckpoint += "]"; 
        player3CompletedCheckpoint += "]"; 
        player4CompletedCheckpoint += "]";

        if (http.Instance.ongoingQuests[ongoingQuestIndex].player1 == http.Instance.currentUser._id)
        {
            http.Instance.ongoingQuests[ongoingQuestIndex].player1TotalScore += score;
        }

        if (http.Instance.ongoingQuests[ongoingQuestIndex].player2 == http.Instance.currentUser._id)
        {
            http.Instance.ongoingQuests[ongoingQuestIndex].player2TotalScore += score;
        }

        if (http.Instance.ongoingQuests[ongoingQuestIndex].player3 == http.Instance.currentUser._id)
        {
            http.Instance.ongoingQuests[ongoingQuestIndex].player3TotalScore += score;
        }

        if (http.Instance.ongoingQuests[ongoingQuestIndex].player4 == http.Instance.currentUser._id)
        {
            http.Instance.ongoingQuests[ongoingQuestIndex].player4TotalScore += score;
        }

        StartCoroutine(http.Instance.UpdateOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", http.Instance.ongoingQuests[ongoingQuestIndex]._id,
                http.Instance.ongoingQuests[ongoingQuestIndex].player1OngoingCheckpoint, http.Instance.ongoingQuests[ongoingQuestIndex].player2OngoingCheckpoint,
                http.Instance.ongoingQuests[ongoingQuestIndex].player3OngoingCheckpoint, http.Instance.ongoingQuests[ongoingQuestIndex].player4OngoingCheckpoint, player1CompletedCheckpoint,
                player2CompletedCheckpoint, player3CompletedCheckpoint, player4CompletedCheckpoint, http.Instance.ongoingQuests[ongoingQuestIndex].player1Score.ToString(),
                http.Instance.ongoingQuests[ongoingQuestIndex].player2Score.ToString(), http.Instance.ongoingQuests[ongoingQuestIndex].player3Score.ToString(),
                http.Instance.ongoingQuests[ongoingQuestIndex].player4Score.ToString(), http.Instance.ongoingQuests[ongoingQuestIndex].player1TotalScore.ToString(),
                http.Instance.ongoingQuests[ongoingQuestIndex].player2TotalScore.ToString(), http.Instance.ongoingQuests[ongoingQuestIndex].player3TotalScore.ToString(),
                http.Instance.ongoingQuests[ongoingQuestIndex].player4TotalScore.ToString()));

        if (http.Instance.ongoingQuests[ongoingQuestIndex].player1OngoingCheckpoint == "" && http.Instance.ongoingQuests[ongoingQuestIndex].player3OngoingCheckpoint == "" &&
                http.Instance.ongoingQuests[ongoingQuestIndex].player2OngoingCheckpoint == "" && http.Instance.ongoingQuests[ongoingQuestIndex].player4OngoingCheckpoint == "")
        {
            StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                    http.Instance.ongoingQuests[ongoingQuestIndex].questId, questDeadline, player1, "", "", "", "", "", "", "", false, false, http.Instance.quests.documents[questIndex].score,
                    true, false, false, http.Instance.ongoingQuests[ongoingQuestIndex]._id));

            if (player2 != "")
            {
                StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                        http.Instance.ongoingQuests[ongoingQuestIndex].questId, questDeadline, player2, "", "", "", "", "", "", "", false, false, http.Instance.quests.documents[questIndex].score,
                        true, false, false, http.Instance.ongoingQuests[ongoingQuestIndex]._id));
            }

            if (player3 != "")
            {
                StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                    http.Instance.ongoingQuests[ongoingQuestIndex].questId, questDeadline, player3, "", "", "", "", "", "", "", false, false, http.Instance.quests.documents[questIndex].score,
                    true, false, false, http.Instance.ongoingQuests[ongoingQuestIndex]._id));
            }

            if (player4 != "")
            {
                StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                    http.Instance.ongoingQuests[ongoingQuestIndex].questId, questDeadline, player4, "", "", "", "", "", "", "", false, false, http.Instance.quests.documents[questIndex].score,
                    true, false, false, http.Instance.ongoingQuests[ongoingQuestIndex]._id));
            }

            CancelQuestView();
            StartCoroutine(DisplayMessage("Quest Completed!", false));
            http.Instance.currentUser.completedQuests.Add(http.Instance.quests.documents[questIndex]._id);

            StartCoroutine(http.Instance.DeleteOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne",
                http.Instance.ongoingQuests[ongoingQuestIndex]._id));
        }
        else
        {
            CancelQuestView();
            StartCoroutine(DisplayMessage("Checkpoint Completed!", false));
        }

        for (int i = 0; i < Building.Instance.floors[Building.Instance.currentFloor].checkpoints.Count; i++)
        {
            if (Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].index == checkpointIndex &&
                Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].questIndex == questIndex)
            {
                if (Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].worldGameObject != null)
                {
                    Destroy(Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].worldGameObject);
                }

                break;
            }
        }

        for (int i = 0; i < Building.Instance.floors[Building.Instance.currentFloor].checkpoints.Count; i++)
        {
            if ((http.Instance.ongoingQuests[ongoingQuestIndex].player1OngoingCheckpoint != "" && player1 == http.Instance.currentUser._id) ||
                (http.Instance.ongoingQuests[ongoingQuestIndex].player2OngoingCheckpoint != "" && player2 == http.Instance.currentUser._id) ||
                (http.Instance.ongoingQuests[ongoingQuestIndex].player3OngoingCheckpoint != "" && player3 == http.Instance.currentUser._id) ||
                (http.Instance.ongoingQuests[ongoingQuestIndex].player4OngoingCheckpoint != "" && player4 == http.Instance.currentUser._id))
            {
                if (http.Instance.ongoingQuests[ongoingQuestIndex].player1OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].index]._id ||
                    http.Instance.ongoingQuests[ongoingQuestIndex].player1OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].index]._id ||
                    http.Instance.ongoingQuests[ongoingQuestIndex].player1OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].index]._id ||
                    http.Instance.ongoingQuests[ongoingQuestIndex].player1OngoingCheckpoint == http.Instance.checkpoints[Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].questIndex][Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].index]._id)
                {
                    Building.Instance.floors[Building.Instance.currentFloor].checkpoints[i].worldGameObject.SetActive(true);
                }
            }
        }
    }

    public IEnumerator DisplayMessage(string message, bool experiment)
    {
        if (experiment == true)
        {
            experimentMessage.SetActive(false);
        }

        info.transform.GetChild(0).GetComponent<TMP_Text>().text = message;
        info.SetActive(true);
        yield return new WaitForSeconds(3.0f);
        info.SetActive(false);

        if (experiment == true)
        {
            experimentMessage.SetActive(true);
        }
    }

    public void ViewHint(int questIndex, int checkpointIndex)
    {
        if (checkpointHint.activeSelf == true)
        {
            checkpointHint.SetActive(false);
        }
        else
        {
            checkpointHint.SetActive(true);
        }

        checkpointHint.transform.GetComponent<TMP_Text>().text = http.Instance.checkpoints[questIndex][checkpointIndex].hint;
    }

    public void CancelQuestView()
    {
        questMenu.SetActive(false);
        selectedQuestMenu.SetActive(false);
        selectedCheckpointMenu.SetActive(false);
        selectedQuizMenu.SetActive(false);
        requestsMenu.SetActive(false);
        questMultiplayer.SetActive(false);
        questButton.SetActive(true);
        requestsButton.SetActive(true);
    }

    public void RequestsMenu()
    {
        StartCoroutine(ShowRequests());
    }

    public IEnumerator ShowRequests()
    {
        requestsMenu.SetActive(true);
        questButton.SetActive(false);
        requestsButton.SetActive(false);

        int childCount = requestsMenu.transform.GetChild(1).GetChild(0).GetChild(0).childCount;

        for (int i = childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(requestsMenu.transform.GetChild(1).GetChild(0).GetChild(0).GetChild(i).gameObject);
        }

        yield return StartCoroutine(http.Instance.GetRequests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find"));

        for (int i = 0; i < http.Instance.requests.documents.Count; i++)
        {
            if (http.Instance.requests.documents[i].player2 == http.Instance.currentUser._id ||
                http.Instance.requests.documents[i].player3 == http.Instance.currentUser._id ||
                http.Instance.requests.documents[i].player4 == http.Instance.currentUser._id)
            {
                GameObject newRequest = Instantiate(requestPrefab, requestsMenu.transform.GetChild(1).GetChild(0).GetChild(0));
                newRequest.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -32 - i * 65, 0);

                for (int j = 0; j < http.Instance.quests.documents.Count; j++)
                {
                    if (http.Instance.requests.documents[i].questId == http.Instance.quests.documents[j]._id)
                    {
                        newRequest.transform.GetChild(0).GetComponent<TMP_Text>().text = http.Instance.quests.documents[j].title;
                        break;
                    }
                }

                for (int j = 0; j < http.Instance.classmates.Count; j++)
                {
                    if (http.Instance.requests.documents[i].player1 == http.Instance.classmates[j].id &&
                        http.Instance.requests.documents[i].player1 != http.Instance.currentUser._id)
                    {
                        newRequest.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.classmates[j].name;
                        break;
                    }
                }

                int index = i;
                GameObject accept = newRequest.transform.GetChild(2).gameObject;
                GameObject reject = newRequest.transform.GetChild(3).gameObject;
                newRequest.transform.GetChild(2).GetComponent<Button>().onClick.AddListener(delegate
                {
                    AcceptQuest(index, accept, reject);
                });
                newRequest.transform.GetChild(3).GetComponent<Button>().onClick.AddListener(delegate
                {
                    RejectQuest(index, accept, reject);
                });

                if (http.Instance.requests.documents[i].player2 == http.Instance.currentUser._id)
                {
                    if (http.Instance.requests.documents[i].status2 == -1)
                    {
                        accept.SetActive(true);
                        reject.SetActive(false);
                    }
                    else
                    {
                        if (http.Instance.requests.documents[i].status2 == 0)
                        {
                            accept.SetActive(true);
                            reject.SetActive(true);
                        }
                        else
                        {
                            if (http.Instance.requests.documents[i].status2 == 1)
                            {
                                accept.SetActive(false);
                                reject.SetActive(true);
                            }
                        }
                    }
                }

                if (http.Instance.requests.documents[i].player3 == http.Instance.currentUser._id)
                {
                    if (http.Instance.requests.documents[i].status3 == -1)
                    {
                        accept.SetActive(true);
                        reject.SetActive(false);
                    }
                    else
                    {
                        if (http.Instance.requests.documents[i].status3 == 0)
                        {
                            accept.SetActive(true);
                            reject.SetActive(true);
                        }
                        else
                        {
                            if (http.Instance.requests.documents[i].status3 == 1)
                            {
                                accept.SetActive(false);
                                reject.SetActive(true);
                            }
                        }
                    }
                }

                if (http.Instance.requests.documents[i].player4 == http.Instance.currentUser._id)
                {
                    if (http.Instance.requests.documents[i].status4 == -1)
                    {
                        accept.SetActive(true);
                        reject.SetActive(false);
                    }
                    else
                    {
                        if (http.Instance.requests.documents[i].status4 == 0)
                        {
                            accept.SetActive(true);
                            reject.SetActive(true);
                        }
                        else
                        {
                            if (http.Instance.requests.documents[i].status4 == 1)
                            {
                                accept.SetActive(false);
                                reject.SetActive(true);
                            }
                        }
                    }
                }
            }
        }
    }

    public void AcceptQuest(int index, GameObject accept, GameObject reject)
    {
        accept.SetActive(false);
        reject.SetActive(true);
        StartCoroutine(DisplayMessage("Quest accepted!", false));

        int status2 = http.Instance.requests.documents[index].status2;
        int status3 = http.Instance.requests.documents[index].status3;
        int status4 = http.Instance.requests.documents[index].status4;

        if (http.Instance.currentUser._id == http.Instance.requests.documents[index].player2)
        {
            status2 = 1;
        }

        if (http.Instance.currentUser._id == http.Instance.requests.documents[index].player3)
        {
            status3 = 1;
        }

        if (http.Instance.currentUser._id == http.Instance.requests.documents[index].player4)
        {
            status4 = 1;
        }

        StartCoroutine(http.Instance.UpdateRequest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                       http.Instance.requests.documents[index]._id, http.Instance.requests.documents[index].questId, http.Instance.requests.documents[index].player1,
                       http.Instance.requests.documents[index].player2, http.Instance.requests.documents[index].player3, http.Instance.requests.documents[index].player4, 
                       status2.ToString(), status3.ToString(), status4.ToString()));
    }

    public void RejectQuest(int index, GameObject accept, GameObject reject)
    {
        accept.SetActive(true);
        reject.SetActive(false);
        StartCoroutine(DisplayMessage("Quest rejected!", false));

        int status2 = http.Instance.requests.documents[index].status2;
        int status3 = http.Instance.requests.documents[index].status3;
        int status4 = http.Instance.requests.documents[index].status4;

        if (http.Instance.currentUser._id == http.Instance.requests.documents[index].player2)
        {
            status2 = -1;
        }

        if (http.Instance.currentUser._id == http.Instance.requests.documents[index].player3)
        {
            status3 = -1;
        }

        if (http.Instance.currentUser._id == http.Instance.requests.documents[index].player4)
        {
            status4 = -1;
        }

        StartCoroutine(http.Instance.UpdateRequest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne",
                       http.Instance.requests.documents[index]._id, http.Instance.requests.documents[index].questId, http.Instance.requests.documents[index].player1,
                       http.Instance.requests.documents[index].player2, http.Instance.requests.documents[index].player3, http.Instance.requests.documents[index].player4,
                       status2.ToString(), status3.ToString(), status4.ToString()));
    }

    public void FeelingConfused()
    {
        string fileName = Application.persistentDataPath + "/" + http.Instance.currentUser._id + "_" + InfoLogger.Instance.fileStamp + "_confused.csv";

        if (!File.Exists(fileName))
        {
            using (StreamWriter sw = File.CreateText(fileName))
            {
                string line = $"{DateTime.Now}";
                sw.WriteLine(line);
                sw.Flush();
                sw.Close();
            }
        }
        else
        {
            using (StreamWriter sw = File.AppendText(fileName))
            {
                string line = $"{DateTime.Now}";
                sw.WriteLine(line);
                sw.Flush();
                sw.Close();
            }
        }
    }
}
