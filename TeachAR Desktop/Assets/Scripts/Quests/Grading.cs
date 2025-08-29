using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Amazon.Runtime.Internal.Endpoints.StandardLibrary;
using UnityEngine.SocialPlatforms.Impl;
using static QuestEdit;
using UnityEngine.SceneManagement;

public class Grading : MonoBehaviour
{
    public GameObject userGradingPrefab;
    public GameObject gradingPrefab;
    public GameObject gradingMenu;

    string player1CompletedCheckpoint;
    string player2CompletedCheckpoint;
    string player3CompletedCheckpoint;
    string player4CompletedCheckpoint;

    // Start is called before the first frame update
    void Start()
    {
        player1CompletedCheckpoint = "";
        player2CompletedCheckpoint = "";
        player3CompletedCheckpoint = "";
        player4CompletedCheckpoint = "";

        StartCoroutine(SetupData());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator SelectNextCheckpoint(Checkpoint checkpoint, OngoingQuest ongoingQuest, List<string> playerCompletedCheckpoint, string playerOngoingCheckpoint, int player)
    {
        List<string> unsolvedCheckpoints = new List<string>();
        List<string> unsolvedCheckpointsForUser = new List<string>();

        for (int i = 0; i < checkpoint.nextCheckpoints.Count; i++)
        {
            for (int j = 0; j < playerCompletedCheckpoint.Count; j++)
            {
                if (checkpoint.nextCheckpoints[i] != playerCompletedCheckpoint[j])
                {
                    unsolvedCheckpoints.Add(checkpoint.nextCheckpoints[i]);
                }
            }
        }

        for (int i = 0; i < unsolvedCheckpoints.Count; i++)
        {
            http.Instance.checkpoints.documents.Clear();
            yield return StartCoroutine(http.Instance.GetCheckpoints("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                unsolvedCheckpoints[i]));

            if (player == 1)
            {
                if (http.Instance.checkpoints.documents[0].player1 == 1)
                {
                    unsolvedCheckpointsForUser.Add(unsolvedCheckpoints[i]);
                }
            }

            if (player == 2)
            {
                if (http.Instance.checkpoints.documents[0].player2 == 1)
                {
                    unsolvedCheckpointsForUser.Add(unsolvedCheckpoints[i]);
                }
            }

            if (player == 3)
            {
                if (http.Instance.checkpoints.documents[0].player3 == 1)
                {
                    unsolvedCheckpointsForUser.Add(unsolvedCheckpoints[i]);
                }
            }

            if (player == 4)
            {
                if (http.Instance.checkpoints.documents[0].player4 == 1)
                {
                    unsolvedCheckpointsForUser.Add(unsolvedCheckpoints[i]);
                }
            }

            break;
        }

        int newCheckpoint = UnityEngine.Random.Range(0, unsolvedCheckpointsForUser.Count);

        if (player == 1)
        {
            ongoingQuest.player1OngoingCheckpoint = unsolvedCheckpointsForUser[newCheckpoint];
        }
        else
        {
            if (player == 2)
            {
                ongoingQuest.player2OngoingCheckpoint = unsolvedCheckpointsForUser[newCheckpoint];
            }
            else
            {
                if (player == 3)
                {
                    ongoingQuest.player3OngoingCheckpoint = unsolvedCheckpointsForUser[newCheckpoint];
                }
                else
                {
                    if (player == 4)
                    {
                        ongoingQuest.player4OngoingCheckpoint = unsolvedCheckpointsForUser[newCheckpoint];
                    }
                }
            }
        }

        unsolvedCheckpoints.Clear();
        unsolvedCheckpointsForUser.Clear();

        string newPlayerCompletedCheckpoint = "[";

        for (int i = 0; i < playerCompletedCheckpoint.Count; i++)
        {
            if (i != 0)
            {
                newPlayerCompletedCheckpoint += ", ";
            }

            newPlayerCompletedCheckpoint += "\"" + playerCompletedCheckpoint[i] + "\"";
        }

        newPlayerCompletedCheckpoint += "]";

        if (player == 1)
        {
            player1CompletedCheckpoint = newPlayerCompletedCheckpoint;
        }

        if (player == 2)
        {
            player2CompletedCheckpoint = newPlayerCompletedCheckpoint;
        }

        if (player == 3)
        {
            player3CompletedCheckpoint = newPlayerCompletedCheckpoint;
        }

        if (player == 4)
        {
            player4CompletedCheckpoint = newPlayerCompletedCheckpoint;
        }
    }

    public void Grade(string currentUser, int userScore, OngoingQuest ongoingQuest, TMP_InputField score)
    {
        string player1 = ongoingQuest.player1;
        string player2 = ongoingQuest.player2;
        string player3 = ongoingQuest.player3;
        string player4 = ongoingQuest.player4;

        if (player1 == currentUser)
        {
            ongoingQuest.player1Score = float.Parse(score.text);
        }
        else
        {
            if (player2 == currentUser)
            {
                ongoingQuest.player2Score = float.Parse(score.text);
            }
            else
            {
                if (player3 == currentUser)
                {
                    ongoingQuest.player3Score = float.Parse(score.text);
                }
                else
                {
                    if (player4 == currentUser)
                    {
                        ongoingQuest.player4Score = float.Parse(score.text);
                    }
                }
            }
        }

        //StartCoroutine(http.Instance.UpdateUserScore("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", currentUser, finalScore.ToString()));
        StartCoroutine(http.Instance.UpdateOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", ongoingQuest._id,
                ongoingQuest.player1Score, ongoingQuest.player2Score, ongoingQuest.player3Score, ongoingQuest.player4Score));
    }

    public IEnumerator SetupData()
    {
        yield return StartCoroutine(http.Instance.GetClasses("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", false));

        for (int i = 0; i < http.Instance.classes.documents.Count; i++)
        {
            for (int j = 0; j < http.Instance.classes.documents[i].users.Count; j++)
            {
                yield return StartCoroutine(http.Instance.GetUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                    http.Instance.classes.documents[i].users[j]));

                GameObject newUserGrade = Instantiate(userGradingPrefab, gradingMenu.transform);
                newUserGrade.GetComponent<RectTransform>().anchoredPosition = new Vector3(1, -4 - (gradingMenu.transform.childCount - 1) * 180, 0);
                newUserGrade.transform.GetChild(1).GetComponent<Text>().text = http.Instance.classmate.name;
                string userId = http.Instance.classmate._id;
                int userScore = http.Instance.classmate.score;

                for (int k = 0; k < http.Instance.classmate.ongoingQuests.Count; k++)
                {
                    yield return StartCoroutine(http.Instance.GetOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                        http.Instance.classmate.ongoingQuests[k]));
                    yield return StartCoroutine(http.Instance.GetQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                        http.Instance.ongoingQuest.questId));

                    OngoingQuest ongoingQuest = http.Instance.ongoingQuest;

                    if (http.Instance.ongoingQuest.player1 == http.Instance.classes.documents[i].users[j] && http.Instance.ongoingQuest.player1OngoingCheckpoint != "")
                    {
                        http.Instance.checkpoints.documents.Clear();
                        yield return StartCoroutine(http.Instance.GetCheckpoints("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                            http.Instance.ongoingQuest.player1OngoingCheckpoint));

                        if (http.Instance.checkpoints.documents[0].experiment == 1)
                        {
                            GameObject newGrade = Instantiate(gradingPrefab, newUserGrade.transform.GetChild(2).GetChild(0).GetChild(0));
                            newGrade.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -41 - (newUserGrade.transform.GetChild(2).GetChild(0).GetChild(0).childCount - 1) * 80, 0);
                            newGrade.transform.GetChild(0).GetComponent<TMP_Text>().text = http.Instance.quest.title;
                            newGrade.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.checkpoints.documents[0].title;
                            newGrade.transform.GetChild(2).GetComponent<TMP_Text>().text = " / " + http.Instance.checkpoints.documents[0].score.ToString();
                            Checkpoint checkpoint = http.Instance.checkpoints.documents[0];
                            TMP_InputField score = newGrade.transform.GetChild(3).GetComponent<TMP_InputField>();
                            newGrade.transform.GetChild(3).GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                            {
                                Grade(userId, userScore, ongoingQuest, score);
                            });
                        }
                    }
                    else
                    {
                        if (http.Instance.ongoingQuest.player2 == http.Instance.classes.documents[i].users[j] && http.Instance.ongoingQuest.player2OngoingCheckpoint != "")
                        {
                            http.Instance.checkpoints.documents.Clear();
                            yield return StartCoroutine(http.Instance.GetCheckpoints("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                                http.Instance.ongoingQuest.player2OngoingCheckpoint));

                            if (http.Instance.checkpoints.documents[0].experiment == 1)
                            {
                                GameObject newGrade = Instantiate(gradingPrefab, newUserGrade.transform.GetChild(2).GetChild(0).GetChild(0));
                                newGrade.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -41 - (newUserGrade.transform.GetChild(2).GetChild(0).GetChild(0).childCount - 1) * 80, 0);
                                newGrade.transform.GetChild(0).GetComponent<TMP_Text>().text = http.Instance.quest.title;
                                newGrade.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.checkpoints.documents[0].title;
                                newGrade.transform.GetChild(2).GetComponent<TMP_Text>().text = " / " + http.Instance.checkpoints.documents[0].score.ToString();
                                Checkpoint checkpoint = http.Instance.checkpoints.documents[0];
                                TMP_InputField score = newGrade.transform.GetChild(3).GetComponent<TMP_InputField>();
                                newGrade.transform.GetChild(3).GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                                {
                                    Grade(userId, userScore, ongoingQuest, score);
                                });
                            }
                        }
                        else
                        {
                            if (http.Instance.ongoingQuest.player3 == http.Instance.classes.documents[i].users[j] && http.Instance.ongoingQuest.player3OngoingCheckpoint != "")
                            {
                                http.Instance.checkpoints.documents.Clear();
                                yield return StartCoroutine(http.Instance.GetCheckpoints("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                                    http.Instance.ongoingQuest.player3OngoingCheckpoint));

                                if (http.Instance.checkpoints.documents[0].experiment == 1)
                                {
                                    GameObject newGrade = Instantiate(gradingPrefab, newUserGrade.transform.GetChild(2).GetChild(0).GetChild(0));
                                    newGrade.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -41 - (newUserGrade.transform.GetChild(2).GetChild(0).GetChild(0).childCount - 1) * 80, 0);
                                    newGrade.transform.GetChild(0).GetComponent<TMP_Text>().text = http.Instance.quest.title;
                                    newGrade.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.checkpoints.documents[0].title;
                                    newGrade.transform.GetChild(2).GetComponent<TMP_Text>().text = " / " + http.Instance.checkpoints.documents[0].score.ToString();
                                    Checkpoint checkpoint = http.Instance.checkpoints.documents[0];
                                    TMP_InputField score = newGrade.transform.GetChild(3).GetComponent<TMP_InputField>();
                                    newGrade.transform.GetChild(3).GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                                    {
                                        Grade(userId, userScore, ongoingQuest, score);
                                    });
                                }
                            }
                            else
                            {
                                if (http.Instance.ongoingQuest.player4 == http.Instance.classes.documents[i].users[j] && http.Instance.ongoingQuest.player4OngoingCheckpoint != "")
                                {
                                    http.Instance.checkpoints.documents.Clear();
                                    yield return StartCoroutine(http.Instance.GetCheckpoints("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                                        http.Instance.ongoingQuest.player4OngoingCheckpoint));

                                    if (http.Instance.checkpoints.documents[0].experiment == 1)
                                    {
                                        GameObject newGrade = Instantiate(gradingPrefab, newUserGrade.transform.GetChild(2).GetChild(0).GetChild(0));
                                        newGrade.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -41 - (newUserGrade.transform.GetChild(2).GetChild(0).GetChild(0).childCount - 1) * 80, 0);
                                        newGrade.transform.GetChild(0).GetComponent<TMP_Text>().text = http.Instance.quest.title;
                                        newGrade.transform.GetChild(1).GetComponent<TMP_Text>().text = http.Instance.checkpoints.documents[0].title;
                                        newGrade.transform.GetChild(2).GetComponent<TMP_Text>().text = " / " + http.Instance.checkpoints.documents[0].score.ToString();
                                        TMP_InputField score = newGrade.transform.GetChild(3).GetComponent<TMP_InputField>();
                                        Checkpoint checkpoint = http.Instance.checkpoints.documents[0];
                                        newGrade.transform.GetChild(3).GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                                        {
                                            Grade(userId, userScore, ongoingQuest, score);
                                        });
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    public void TeacherMainMenu()
    {
        SceneManager.LoadScene(4);
    }
}
