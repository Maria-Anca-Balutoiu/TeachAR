using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Newtonsoft.Json;
using TMPro;
using System.Linq;

public class http : MonoBehaviour
{
    public GameObject error;
    public Buildings buildings;
    public Buildings building;
    public User currentUser;
    public User classmate;
    public List<CloudAnchor> cloudAnchors;
    public BuildingIds buildingIds;
    public int userType = -1;

    public Classes classes;
    public string currentClass;
    public int currentClassIndex;
    public Quests quests;
    public string currentQuest;
    public List<List<Checkpoint>> checkpoints;
    public List<OngoingQuest> ongoingQuests;
    public Question question;
    public OngoingQuest currentOngoingQuest;

    public Requests requests;
    public List<Classmate> classmates;
    public string ongoingQuest;

    public static http Instance { get; private set; }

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

        DontDestroyOnLoad(this);

        checkpoints = new List<List<Checkpoint>>();
        quests = new Quests();
        quests.documents = new List<Quest>();
        ongoingQuests = new List<OngoingQuest>();
        classmates = new List<Classmate>();
        cloudAnchors = new List<CloudAnchor>();
        currentOngoingQuest = new OngoingQuest();
    }

    public IEnumerator WaitForSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        error.SetActive(false);
    }

    public IEnumerator Login(string url, string username, string password)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"username\": \"" + username + "\",\"password\": \"" + password + "\"}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Users user = JsonUtility.FromJson<Users>(webRequest.downloadHandler.text);
                currentUser = user.documents[0];

                if (user.documents.Count != 0)
                {
                    if (user.documents[0].userCategory == "student")
                    {
                        userType = 2;
                        
                        for (int i = 0; i < currentUser.ongoingQuests.Count; i++)
                        {
                            yield return StartCoroutine(GetOngoingQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", currentUser.ongoingQuests[i], -1));
                        }

                        SceneManager.LoadScene(3);
                    }
                    else
                    {
                        if (user.documents[0].userCategory == "teacher")
                        {
                            userType = 1;
                            SceneManager.LoadScene(0);
                        }
                        else
                        {
                            if (user.documents[0].userCategory == "admin")
                            {
                                userType = 0;
                                SceneManager.LoadScene(1);
                            }
                        }
                    }
                }
                else
                {
                    error.SetActive(true);
                    StartCoroutine(WaitForSeconds(3.0f));
                }
            }
        }
    }

    public IEnumerator GetUserOngoingQuests(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Users user = JsonUtility.FromJson<Users>(webRequest.downloadHandler.text);
                currentUser = user.documents[0];

                if (user.documents.Count != 0)
                {
                    ongoingQuests.Clear();

                    for (int i = 0; i < currentUser.ongoingQuests.Count; i++)
                    {
                        yield return StartCoroutine(GetOngoingQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", currentUser.ongoingQuests[i], -1));
                    }
                }
            }
        }
    }

    public IEnumerator GetUser(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Users user = JsonUtility.FromJson<Users>(webRequest.downloadHandler.text);
                classmate = user.documents[0];
            }
        }
    }
    
    public IEnumerator UpdateUser(string url, string questId, string deadline, string player1, string player2, string player3, string player4,
        string ongoingCheckpoints1, string ongoingCheckpoints2, string ongoingCheckpoints3, string ongoingCheckpoints4, bool startQuest, 
        bool updateScore, float score, bool completeQuest, bool skip, bool fail, string ongoingQuestId)
    {
        if (startQuest == true)
        {
            if (player1 == "")
            {
                yield return StartCoroutine(AddOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne",
                    questId, deadline, currentUser._id, player2, player3, player4, ongoingCheckpoints1, "", "", ""));
                currentUser.ongoingQuests.Add(ongoingQuest);
            }
        }

        string body = "";

        if (player1 == "" && player2 == "" && player3 == "" && player4 == "")
        {
            string ongoingQuestsIds = "[";

            for (int i = 0; i < currentUser.ongoingQuests.Count; i++)
            {
                ongoingQuestsIds += "\"" + currentUser.ongoingQuests[i] + "\"";

                if (i != currentUser.ongoingQuests.Count - 1)
                {
                    ongoingQuestsIds += ", ";
                }
            }

            ongoingQuestsIds += "]";
            body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + currentUser._id +
                "\"}}, \"update\": { \"$set\": { \"score\":" + currentUser.score.ToString() + ",\"ongoingQuests\":" + ongoingQuestsIds + "}}}";
        }

        if (updateScore == false && completeQuest == false)
        {
            if (player1 != "")
            {
                yield return StartCoroutine(GetUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", player1));
                yield return StartCoroutine(AddOngoingQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne",
                        questId, deadline, currentUser._id, player2, player3, player4, ongoingCheckpoints1, ongoingCheckpoints2, ongoingCheckpoints3, ongoingCheckpoints4));
                classmate.ongoingQuests.Add(ongoingQuest);
                currentUser.ongoingQuests.Add(ongoingQuest);

                string ongoingQuestsIds = "[";

                for (int i = 0; i < classmate.ongoingQuests.Count; i++)
                {
                    if (i != 0)
                    {
                        ongoingQuestsIds += ", ";
                    }

                    ongoingQuestsIds += "\"" + classmate.ongoingQuests[i] + "\"";
                }

                ongoingQuestsIds += "]";

                body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + classmate._id +
                    "\"}}, \"update\": { \"$set\": { \"score\":" + classmate.score.ToString() + ",\"ongoingQuests\":" + ongoingQuestsIds + "}}}";
            }
            else
            {
                if (player2 != "")
                {
                    yield return StartCoroutine(GetUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", player2));
                    classmate.ongoingQuests.Add(ongoingQuest);

                    if (player2 == currentUser._id)
                    {
                        currentUser.ongoingQuests.Add(ongoingQuest);
                    }

                    string ongoingQuestsIds = "[";

                    for (int i = 0; i < classmate.ongoingQuests.Count; i++)
                    {
                        if (i != 0)
                        {
                            ongoingQuestsIds += ", ";
                        }

                        ongoingQuestsIds += "\"" + classmate.ongoingQuests[i] + "\"";
                    }

                    ongoingQuestsIds += "]";

                    body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + classmate._id +
                        "\"}}, \"update\": { \"$set\": { \"score\":" + classmate.score.ToString() + ",\"ongoingQuests\":" + ongoingQuestsIds + "}}}";
                }

                if (player3 != "")
                {
                    yield return StartCoroutine(GetUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", player3));
                    classmate.ongoingQuests.Add(ongoingQuest);

                    if (player3 == currentUser._id)
                    {
                        currentUser.ongoingQuests.Add(ongoingQuest);
                    }

                    string ongoingQuestsIds = "[";

                    for (int i = 0; i < classmate.ongoingQuests.Count; i++)
                    {
                        if (i != 0)
                        {
                            ongoingQuestsIds += ", ";
                        }

                        ongoingQuestsIds += "\"" + classmate.ongoingQuests[i] + "\"";
                    }

                    ongoingQuestsIds += "]";

                    body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + classmate._id +
                        "\"}}, \"update\": { \"$set\": { \"score\":" + classmate.score.ToString() + ",\"ongoingQuests\":" + ongoingQuestsIds + "}}}";
                }

                if (player4 != "")
                {
                    yield return StartCoroutine(GetUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", player4));
                    classmate.ongoingQuests.Add(ongoingQuest);

                    if (player4 == currentUser._id)
                    {
                        currentUser.ongoingQuests.Add(ongoingQuest);
                    }

                    string ongoingQuestsIds = "[";

                    for (int i = 0; i < classmate.ongoingQuests.Count; i++)
                    {
                        if (i != 0)
                        {
                            ongoingQuestsIds += ", ";
                        }

                        ongoingQuestsIds += "\"" + classmate.ongoingQuests[i] + "\"";
                    }

                    ongoingQuestsIds += "]";

                    body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + classmate._id +
                        "\"}}, \"update\": { \"$set\": { \"score\":" + classmate.score.ToString() + ",\"ongoingQuests\":" + ongoingQuestsIds + "}}}";
                }
            }
        }
        else
        {
            if (updateScore == true)
            {
                yield return StartCoroutine(GetUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", player1));
                int updatedScore = classmate.score + (int)score;
                body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + classmate._id +
                    "\"}}, \"update\": { \"$set\": { \"score\":" + updatedScore.ToString() + "}}}";
            }
            else
            {
                yield return StartCoroutine(GetUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", player1));
                int updatedScore = classmate.score;
                updatedScore += (int)score;

                classmate.ongoingQuests.Remove(ongoingQuestId);

                if (player1 == currentUser._id)
                {
                    currentUser.ongoingQuests.Remove(ongoingQuestId);
                }

                for (int i = 0; i < ongoingQuests.Count; i++)
                {
                    if (ongoingQuestId == ongoingQuests[i].questId)
                    {
                        ongoingQuests.RemoveAt(i);
                        break;
                    }
                }

                string ongoingQuestsIds = "[";

                for (int i = 0; i < classmate.ongoingQuests.Count; i++)
                {
                    if (i != 0)
                    {
                        ongoingQuestsIds += ", ";
                    }

                    ongoingQuestsIds += "\"" + classmate.ongoingQuests[i] + "\"";
                }

                ongoingQuestsIds += "]";


                string completedQuestsIds = "[";

                if (fail == false)
                {
                    classmate.completedQuests.Add(questId);
                }

                for (int i = 0; i < classmate.completedQuests.Count; i++)
                {
                    if (i != 0)
                    {
                        completedQuestsIds += ", ";
                    }

                    completedQuestsIds += "\"" + classmate.completedQuests[i] + "\"";
                }

                completedQuestsIds += "]";
                string prizes = "[";
                string badges = "[";

                if (fail == false && skip == false)
                {
                    for (int i = 0; i < quests.documents.Count; i++)
                    {
                        if (quests.documents[i]._id == questId)
                        {
                            classmate.prize = classmate.prize.Concat(quests.documents[i].prize).ToList();
                            break;
                        }
                    }
                }

                for (int i = 0; i < classmate.prize.Count; i++)
                {
                    if (i != 0)
                    {
                        prizes += ", ";
                    }

                    prizes += "\"" + classmate.prize[i] + "\"";
                }

                if (fail == false && skip == false)
                {
                    for (int i = 0; i < quests.documents.Count; i++)
                    {
                        if (quests.documents[i]._id == questId)
                        {
                            classmate.badges = classmate.badges.Concat(quests.documents[i].badges).ToList();
                            break;
                        }
                    }
                }

                for (int i = 0; i < classmate.badges.Count; i++)
                {
                    if (i != 0)
                    {
                        badges += ", ";
                    }

                    badges += "\"" + classmate.badges[i] + "\"";
                }
                
                prizes += "]";
                badges += "]";

                body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + classmate._id +
                    "\"}}, \"update\": { \"$set\": { \"score\":" + updatedScore.ToString() + ", \"ongoingQuests\":" + ongoingQuestsIds + ",\"completedQuests\":" 
                    + completedQuestsIds + ", \"prize\":" + prizes + ", \"badges\":" + badges + "}}}";
            }
        }
        Debug.Log(body);
        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Debug.Log(webRequest.downloadHandler.text);
            }
        }
    }

    public IEnumerator GetBuildings(string url, string id, int index, bool menu)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Buildings\",\"filter\": {\"_id\": {\"$oid\":\"" + id + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                var newBuilding = JsonUtility.FromJson<Buildings>(webRequest.downloadHandler.text);
                buildings.documents.Add(newBuilding.documents[0]);

                if (menu == true)
                {
                    GameObject buildingButton = Instantiate(BuildingsInit.Instance.building, new Vector3(0, 0, 0), Quaternion.identity, BuildingsInit.Instance.buildingList.transform);
                    buildingButton.transform.localPosition = new Vector3(0, -60 - index * 30, 0);
                    buildingButton.transform.GetChild(0).GetComponent<Text>().text = newBuilding.documents[0].name;
                    buildingButton.transform.GetChild(1).GetComponent<Text>().text = newBuilding.documents[0]._id;
                    string buildingId = newBuilding.documents[0]._id;
                    buildingButton.GetComponent<Button>().onClick.AddListener(delegate
                    {
                        Debug.Log(buildingId);
                        BuildingsInit.Instance.GetBuilding(buildingId);
                    });
                }
            }
        }
    }

    public IEnumerator GetBuilding(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Buildings\",\"filter\": {\"_id\": {\"$oid\":\"" + id + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                for (int i = 0; i < buildingIds.floorIds.Count; i++)
                {
                    for (int j = 0; j < buildingIds.floorIds[i].doorIds.Count; j++)
                    {
                        for (int k = 0; k < buildingIds.floorIds[i].doorIds[j].textureIds.Count; k++)
                        {
                            buildingIds.floorIds[i].doorIds[j].textureIds[k].Clear();
                        }

                        buildingIds.floorIds[i].doorIds[j].imageIds.Clear();
                        buildingIds.floorIds[i].doorIds[j].objIds.Clear();
                        buildingIds.floorIds[i].doorIds[j].mtlIds.Clear();
                        buildingIds.floorIds[i].doorIds[j].textureInfoIds.Clear();
                        buildingIds.floorIds[i].doorIds[j].textureIds.Clear();
                    }

                    for (int j = 0; j < buildingIds.floorIds[i].itemCategoryIds.Count; j++)
                    {
                        for (int k = 0; k < buildingIds.floorIds[i].itemCategoryIds[j].itemIds.Count; k++)
                        {
                            for (int kk = 0; kk < buildingIds.floorIds[i].itemCategoryIds[j].itemIds[k].textureIds.Count; kk++)
                            {
                                buildingIds.floorIds[i].itemCategoryIds[j].itemIds[k].textureIds[kk].Clear();
                            }

                            buildingIds.floorIds[i].itemCategoryIds[j].itemIds[k].imageIds.Clear();
                            buildingIds.floorIds[i].itemCategoryIds[j].itemIds[k].objIds.Clear();
                            buildingIds.floorIds[i].itemCategoryIds[j].itemIds[k].mtlIds.Clear();
                            buildingIds.floorIds[i].itemCategoryIds[j].itemIds[k].textureInfoIds.Clear();
                            buildingIds.floorIds[i].itemCategoryIds[j].itemIds[k].textureIds.Clear();
                        }
                    }

                    buildingIds.floorIds[i].junctionIds.Clear();
                    buildingIds.floorIds[i].wallIds.Clear();
                    buildingIds.floorIds[i].doorIds.Clear();
                    buildingIds.floorIds[i].windowIds.Clear();
                    buildingIds.floorIds[i].itemCategoryIds.Clear();
                    buildingIds.floorIds[i].edgeIds.Clear();
                }

                Debug.Log(id);
                Debug.Log(webRequest.downloadHandler.text);
                building = JsonUtility.FromJson<Buildings>(webRequest.downloadHandler.text);
                buildingIds.floorIds.Clear();
                buildingIds.buildingId = building.documents[0]._id;
                buildingIds.floorIds = new List<FloorIds>();
                SceneManager.LoadScene(2);
            }
        }
    }

    public IEnumerator DownloadFile(string fileId, string fileName)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"fs.files\",\"filter\":{\"_id\":{\"$oid\":\"" + fileId + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/findOne", body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string url = "https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/findOne";
            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Debug.Log(body);
                Debug.Log(webRequest.downloadHandler.text);
                var file = JsonUtility.FromJson<GridFSResponse>(webRequest.downloadHandler.text);

                for (int i = 0; i < Math.Ceiling(1.0f * file.document.length / file.document.chunkSize); i++)
                {
                    yield return StartCoroutine(DownloadChunk(file.document._id, i, file.document.chunkSize, fileName));
                }
            }
        }
    }

    public IEnumerator DownloadChunk(string id, int index, int chunkSize, string fileName)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"fs.chunks\",\"filter\": {\"files_id\": {\"$oid\":\"" + id + "\"}, \"n\": " + index.ToString() + "}}";
        string url = "https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/findOne";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                string chunkJson = webRequest.downloadHandler.text;
                MongoChunkResponse chunkResponse = JsonConvert.DeserializeObject<MongoChunkResponse>(chunkJson);
                string base64Data = chunkResponse.document.data.Data;

                byte[] chunkBytes = Convert.FromBase64String(base64Data);
                string filePath = Application.persistentDataPath + "/" + fileName;

                using (FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None))
                {
                    fs.Seek(index * chunkSize, SeekOrigin.Begin);
                    fs.Write(chunkBytes, 0, chunkBytes.Length);
                    fs.Close();
                }
            }

            yield return null;
            System.GC.Collect();
        }
    }

    public IEnumerator GetFilename(string fileId, string fileName, List<string> pngNames)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"fs.files\",\"filter\":{\"_id\":{\"$oid\":\"" + fileId + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/findOne", body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string url = "https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/findOne";
            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                var file = JsonUtility.FromJson<GridFSResponse>(webRequest.downloadHandler.text);
                pngNames.Add(file.document.filename);
            }
        }
    }

    public Texture2D LoadTextureFromFile(string path)
    {
        byte[] fileBytes = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(fileBytes);
        return texture;
    }

    public IEnumerator GetFloor(string url, int index, string buildingId, int destination, GameObject ui)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Floors\",\"filter\": {\"index\":" + index.ToString() + ",\"buildingId\":\"" + buildingId + "\"}}"; ;

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Floors floor = JsonUtility.FromJson<Floors>(webRequest.downloadHandler.text);

                if (destination == -1)
                {
                    if (index == 0)
                    {
                        if (floor.documents[0].map != null && floor.documents[0].map != "")
                        {
                            yield return StartCoroutine(DownloadFile(floor.documents[0].map, buildingId + "/ground_" + floor.documents[0].map));
                            Renderer renderer = Building.Instance.map.GetComponent<Renderer>();
                            Texture2D texture = LoadTextureFromFile(Application.persistentDataPath + "/" + buildingId + "/ground_" + floor.documents[0].map);
                            renderer.material.SetTexture("_MainTex", texture);
                        }
                        else
                        {
                            Renderer renderer = Building.Instance.map.GetComponent<Renderer>();
                            renderer.material.SetTexture("_MainTex", new Texture2D(1, 1));
                        }
                    }
                    else
                    {
                        if (floor.documents[0].map != null && floor.documents[0].map != "")
                        {
                            yield return StartCoroutine(DownloadFile(floor.documents[0].map, buildingId + "/ground_" + floor.documents[0].map));
                        }
                    }

                    Building.Instance.floors.Add(new Building.Floor());
                    Building.Instance.floors[index]._id = floor.documents[0]._id;
                    Building.Instance.floors[index].position = new Vector3(floor.documents[0].positionX, 1000, floor.documents[0].positionZ);
                    Building.Instance.floors[index].rotation = new Quaternion(floor.documents[0].rotationX, floor.documents[0].rotationY, floor.documents[0].rotationZ, floor.documents[0].rotationW);
                    Building.Instance.floors[index].anchorPosition = new Vector3(floor.documents[0].positionX, 1005, floor.documents[0].positionZ);
                    Building.Instance.floors[index].anchorRotation = new Quaternion(floor.documents[0].rotationX, floor.documents[0].rotationY, floor.documents[0].rotationZ, floor.documents[0].rotationW);
                    Building.Instance.floors[index].yEulerAngle = Building.Instance.floors[index].rotation.eulerAngles.y;
                    Building.Instance.floors[index].width = floor.documents[0].width;
                    Building.Instance.floors[index].length = floor.documents[0].length;
                    Building.Instance.floors[index].height = floor.documents[0].height;
                    Building.Instance.floors[index].level = floor.documents[0].level;
                    Building.Instance.floors[index].map = floor.documents[0].map;

                    if (index == 0)
                    {
                        Building.Instance.map.transform.localScale = new Vector3(Building.Instance.floors[index].width,
                            Building.Instance.map.transform.localScale.y, Building.Instance.floors[index].length);
                        Building.Instance.map.transform.position = Building.Instance.floors[index].position;
                        Building.Instance.map.transform.rotation = Building.Instance.floors[index].rotation;

                        if (Building.Instance.degrees != null)
                        {
                            Building.Instance.degrees.text = Building.Instance.map.transform.eulerAngles.y.ToString("0") + " degrees";
                            Building.Instance.orientationSelector.value = Building.Instance.map.transform.eulerAngles.y;
                        }
                    }

                    using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/floors.csv"))
                    {
                        string line = $"{floor.documents[0]._id},{floor.documents[0].positionX},{floor.documents[0].positionZ},";
                        line += $"{floor.documents[0].rotationX},{floor.documents[0].rotationY},{floor.documents[0].rotationZ},{floor.documents[0].rotationW},";
                        line += $"{floor.documents[0].width},{floor.documents[0].length},{floor.documents[0].height},{floor.documents[0].level},{floor.documents[0].map}";
                        sw.WriteLine(line);
                        sw.Flush();
                        sw.Close();
                    }

                    Building.Instance.floors[index].junctions = new List<Building.Junction>();
                    Building.Instance.floors[index].walls = new List<Building.Wall>();
                    Building.Instance.floors[index].windows = new List<Building.Window>();
                    Building.Instance.floors[index].doors = new List<Building.Door>();
                    Building.Instance.floors[index].itemCategories = new List<Building.ItemCategory>();
                    Building.Instance.floors[index].edges = new List<Building.Edge>();
                    Building.Instance.floors[index].quests = new List<Building.Quest>();
                    Building.Instance.floors[index].checkpoints = new List<Building.Checkpoint>();

                    List<string> floors = new List<string>();
                    floors.Add(Building.Instance.floors[index].level.ToString());

                    if (Building.Instance.floorSelector != null)
                    {
                        Building.Instance.floorSelector.AddOptions(floors);
                    }

                    buildingIds.floorIds.Add(new FloorIds());
                    buildingIds.floorIds[index].floorId = floor.documents[0]._id;
                    buildingIds.floorIds[index].junctionIds = new List<string>();
                    buildingIds.floorIds[index].wallIds = new List<string>();
                    buildingIds.floorIds[index].doorIds = new List<DoorIds>();
                    buildingIds.floorIds[index].windowIds = new List<string>();
                    buildingIds.floorIds[index].itemCategoryIds = new List<ItemCategoryIds>();
                    buildingIds.floorIds[index].edgeIds = new List<string>();

                    if (!Directory.Exists(Application.persistentDataPath + "/" + buildingId + "/" + floor.documents[0]._id))
                    {
                        Directory.CreateDirectory(Application.persistentDataPath + "/" + buildingId + "/" + floor.documents[0]._id);
                    }

                    for (int i = 0; i < floor.documents[0].junctions; i++)
                    {
                        yield return StartCoroutine(GetJunction(url, i, floor.documents[0]._id, index, buildingId));
                    }

                    for (int i = 0; i < floor.documents[0].walls; i++)
                    {
                        yield return StartCoroutine(GetWall(url, i, floor.documents[0]._id, index, buildingId));
                    }

                    for (int i = 0; i < floor.documents[0].windows; i++)
                    {
                        yield return StartCoroutine(GetWindow(url, i, floor.documents[0]._id, index, buildingId));
                    }

                    for (int i = 0; i < floor.documents[0].doors; i++)
                    {
                        yield return StartCoroutine(GetDoor(url, i, floor.documents[0]._id, index, 0, null, buildingId));
                    }

                    for (int i = 0; i < floor.documents[0].items; i++)
                    {
                        yield return StartCoroutine(GetItemCategory(url, i, floor.documents[0]._id, index, 0, ui, buildingId));
                    }

                    for (int i = 0; i < floor.documents[0].edges; i++)
                    {
                        yield return StartCoroutine(GetEdge(url, i, floor.documents[0]._id, index, buildingId));
                    }

                    for (int i = 0; i < quests.documents.Count; i++)
                    {
                        if (quests.documents[i].floor != -100 && quests.documents[i].floor == Building.Instance.floors[index].level)
                        {
                            Building.Quest quest = new Building.Quest();
                            quest.floor = quests.documents[i].floor;
                            quest.position = new Vector2(quests.documents[i].positionX, quests.documents[i].positionY);
                            quest.index = i;

                            quest.gameObject = Instantiate(Building.Instance.questPrefab);
                            quest.gameObject.transform.position = new Vector3(quests.documents[i].positionX, Building.Instance.map.transform.position.y + 1, quests.documents[i].positionY);
                            quest.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                            quest.gameObject.transform.SetParent(Building.Instance.world.transform);
                            Building.Instance.floors[index].quests.Add(quest);

                            if (quests.documents[i].floor != 0)
                            {
                                quest.gameObject.SetActive(false);
                            }
                        }

                        for (int j = 0; j < checkpoints[i].Count; j++)
                        {
                            if (checkpoints[i][j].floor == Building.Instance.floors[index].level.ToString())
                            {
                                Building.Checkpoint checkpoint = new Building.Checkpoint();
                                checkpoint.floor = int.Parse(checkpoints[i][j].floor);
                                checkpoint.position = new Vector2(checkpoints[i][j].positionX, checkpoints[i][j].positionY);
                                checkpoint.index = j;
                                checkpoint.questIndex = i;

                                checkpoint.gameObject = Instantiate(Building.Instance.questPrefab);
                                checkpoint.gameObject.transform.position = new Vector3(checkpoints[i][j].positionX, Building.Instance.map.transform.position.y + 1, checkpoints[i][j].positionY);
                                checkpoint.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                                checkpoint.gameObject.transform.SetParent(Building.Instance.world.transform);
                                Building.Instance.floors[index].checkpoints.Add(checkpoint);

                                if (checkpoints[i][j].floor != "0")
                                {
                                    checkpoint.gameObject.SetActive(false);
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (destination == 0)
                    {
                        for (int i = 0; i < floor.documents[0].doors; i++)
                        {
                            yield return StartCoroutine(GetDoor(url, i, floor.documents[0]._id, index, 1, ui, buildingId));
                        }
                    }
                    else
                    {
                        if (destination == 1)
                        {
                            for (int i = 0; i < floor.documents[0].items; i++)
                            {
                                yield return StartCoroutine(GetItemCategory(url, i, floor.documents[0]._id, index, 1, ui, buildingId));
                            }
                        }
                    }
                }
            }
        }
    }

    public IEnumerator GetJunction(string url, int index, string floorId, int floor, string buildingId)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Junctions\",\"filter\": {\"index\":" + index.ToString() + ",\"floorId\":\"" + floorId + "\"}}"; ;

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Junctions junctions = JsonUtility.FromJson<Junctions>(webRequest.downloadHandler.text);

                Building.Junction junction = new Building.Junction();
                junction.position = new Vector2(junctions.documents[0].positionX, junctions.documents[0].positionY);
                junction.rotationAngle = junctions.documents[0].rotationAngle;
                
                junction.gameObject = Instantiate(Building.Instance.wallPrefab);
                junction.gameObject.transform.position = new Vector3(junctions.documents[0].positionX, Building.Instance.map.transform.position.y + 1, junctions.documents[0].positionY);
                junction.gameObject.transform.Rotate(Vector3.up, junctions.documents[0].rotationAngle);
                junction.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                junction.gameObject.transform.SetParent(Building.Instance.world.transform);

                if (floor != 0)
                {
                    junction.gameObject.SetActive(false);
                }

                buildingIds.floorIds[floor].junctionIds.Add(junctions.documents[0]._id);
                Building.Instance.floors[floor].junctions.Add(junction);

                using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/junctions.csv"))
                {
                    string line = $"{junctions.documents[0]._id},{junctions.documents[0].positionX},{junctions.documents[0].positionY},{junctions.documents[0].rotationAngle}";
                    sw.WriteLine(line);
                    sw.Flush();
                    sw.Close();
                }
            }
        }
    }

    public IEnumerator GetWall(string url, int index, string floorId, int floor, string buildingId)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Walls\",\"filter\": {\"index\":" + index.ToString() + ",\"floorId\":\"" + floorId + "\"}}"; ;

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Walls walls = JsonUtility.FromJson<Walls>(webRequest.downloadHandler.text);

                Building.Wall wall = new Building.Wall();
                wall.junctionOne = walls.documents[0].junctionOne;
                wall.junctionTwo = walls.documents[0].junctionTwo;

                wall.gameObject = Instantiate(Building.Instance.wallPrefab);
                wall.gameObject.transform.position = new Vector3(Building.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.x
                    + (Building.Instance.floors[floor].junctions[walls.documents[0].junctionTwo].position.x
                    - Building.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.x) / 2,
                    Building.Instance.map.transform.position.y + 1,
                    Building.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.y
                    + (Building.Instance.floors[floor].junctions[walls.documents[0].junctionTwo].position.y
                    - Building.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.y) / 2);
                wall.gameObject.transform.LookAt(new Vector3(Building.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.x,
                    wall.gameObject.transform.position.y, Building.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.y));
                wall.gameObject.transform.localScale = new Vector3(0.5f, 0.5f,
                    Vector2.Distance(Building.Instance.floors[floor].junctions[walls.documents[0].junctionTwo].position,
                    Building.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position));
                wall.gameObject.transform.SetParent(Building.Instance.world.transform);

                if (floor != 0)
                {
                    wall.gameObject.SetActive(false);
                }

                buildingIds.floorIds[floor].wallIds.Add(walls.documents[0]._id);
                Building.Instance.floors[floor].walls.Add(wall);

                using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/walls.csv"))
                {
                    string line = $"{walls.documents[0]._id},{walls.documents[0].junctionOne},{walls.documents[0].junctionTwo}";
                    sw.WriteLine(line);
                    sw.Flush();
                    sw.Close();
                }
            }
        }
    }

    public IEnumerator GetWindow(string url, int index, string floorId, int floor, string buildingId)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Windows\",\"filter\": {\"index\":" + index.ToString() + ",\"floorId\":\"" + floorId + "\"}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Windows windows = JsonUtility.FromJson<Windows>(webRequest.downloadHandler.text);

                Building.Window window = new Building.Window();
                window.position = new Vector2(windows.documents[0].positionX, windows.documents[0].positionY);
                window.rotationAngle = windows.documents[0].rotationAngle;
                window.width = windows.documents[0].width;

                window.gameObject = Instantiate(Building.Instance.wallPrefab);
                window.gameObject.transform.position = new Vector3(windows.documents[0].positionX, Building.Instance.map.transform.position.y + 1, windows.documents[0].positionY);
                window.gameObject.transform.Rotate(Vector3.up, windows.documents[0].rotationAngle);
                window.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, windows.documents[0].width);
                window.gameObject.transform.SetParent(Building.Instance.world.transform);

                if (floor != 0)
                {
                    window.gameObject.SetActive(false);
                }

                buildingIds.floorIds[floor].windowIds.Add(windows.documents[0]._id);
                Building.Instance.floors[floor].windows.Add(window);

                using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/windows.csv"))
                {
                    string line = $"{windows.documents[0]._id},{windows.documents[0].positionX},{windows.documents[0].positionY},{windows.documents[0].rotationAngle},{windows.documents[0].width}";
                    sw.WriteLine(line);
                    sw.Flush();
                    sw.Close();
                }
            }
        }
    }

    public IEnumerator GetDoor(string url, int index, string floorId, int floor, int destination, GameObject ui, string buildingId)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Doors\",\"filter\": {\"index\":" + index.ToString() + ",\"floorId\":\"" + floorId + "\"}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Doors door = JsonUtility.FromJson<Doors>(webRequest.downloadHandler.text);

                if (destination == 0)
                {
                    DoorIds doorId = new DoorIds();
                    doorId.doorId = door.documents[0]._id;
                    doorId.audioId = door.documents[0].audio;
                    doorId.videoId = door.documents[0].video;
                    doorId.imageIds = new List<string>();
                    doorId.objIds = new List<string>();
                    doorId.mtlIds = new List<string>();
                    doorId.textureInfoIds = new List<string>();
                    doorId.textureIds = new List<List<string>>();
                    buildingIds.floorIds[floor].doorIds.Add(doorId);

                    StartCoroutine(DownloadFile(door.documents[0].audio, buildingId + "/" + floorId + "/audio_" + door.documents[0].audio));
                    StartCoroutine(DownloadFile(door.documents[0].video, buildingId + "/" + floorId + "/video_" + door.documents[0].video));

                    for (int i = 0; i < door.documents[0].image; i++)
                    {
                        yield return StartCoroutine(GetImageId(url, i, door.documents[0]._id, 0, floor, index, -1, true, buildingId, floorId));
                    }

                    for (int i = 0; i < door.documents[0].obj; i++)
                    {
                        yield return StartCoroutine(GetImageId(url, i, door.documents[0]._id, 1, floor, index, -1, true, buildingId, floorId));
                    }

                    for (int i = 0; i < door.documents[0].mtl; i++)
                    {
                        yield return StartCoroutine(GetImageId(url, i, door.documents[0]._id, 2, floor, index, -1, true, buildingId, floorId));
                    }

                    for (int i = 0; i < door.documents[0].png; i++)
                    {
                        yield return StartCoroutine(GetTextureInfo(url, i, door.documents[0]._id, floor, index, -1, true, buildingId, floorId));
                    }

                    Building.Door node = new Building.Door();
                    node.position = new Vector2(door.documents[0].positionX, door.documents[0].positionY);
                    node.rotationAngle = door.documents[0].rotationAngle;
                    node.width = door.documents[0].width;
                    node.floor = door.documents[0].floor;
                    node.worldGameObject = null;

                    node.content = new Building.Multimedia();
                    node.content.title = door.documents[0].title;
                    node.content.description = door.documents[0].description;
                    node.content.audio = door.documents[0].audio;
                    node.content.video = door.documents[0].video;
                    node.content.currentImage = 0;
                    node.content.current3DModel = 0;
                    node.content.images = new List<string>();
                    node.content.images = buildingIds.floorIds[floor].doorIds[index].imageIds;
                    node.content.models = new List<string>();
                    node.content.models = buildingIds.floorIds[floor].doorIds[index].objIds;
                    node.content.mtls = new List<string>();
                    node.content.mtls = buildingIds.floorIds[floor].doorIds[index].mtlIds;
                    node.content.pngs = new List<List<string>>();

                    for (int i = 0; i < buildingIds.floorIds[floor].doorIds[index].textureIds.Count; i++)
                    {
                        List<string> newPngs = new List<string>();
                        newPngs = buildingIds.floorIds[floor].doorIds[index].textureIds[i];
                        node.content.pngs.Add(newPngs);
                    }

                    node.gameObject = Instantiate(Building.Instance.nodePrefab);
                    node.gameObject.transform.position = new Vector3(door.documents[0].positionX, Building.Instance.map.transform.position.y + 1, door.documents[0].positionY);
                    node.gameObject.transform.Rotate(Vector3.up, door.documents[0].rotationAngle);
                    node.gameObject.transform.localScale = new Vector3(node.gameObject.transform.localScale.x, node.gameObject.transform.localScale.y, door.documents[0].width);
                    node.gameObject.transform.SetParent(Building.Instance.world.transform);

                    if (floor != 0)
                    {
                        node.gameObject.SetActive(false);
                    }

                    Building.Instance.floors[floor].doors.Add(node);

                    using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/doors.csv"))
                    {
                        string line = $"{door.documents[0]._id},{door.documents[0].positionX},{door.documents[0].positionY},{door.documents[0].rotationAngle},{door.documents[0].width},{door.documents[0].floor},";
                        line += $"{door.documents[0].title},{door.documents[0].description},{door.documents[0].audio},{door.documents[0].video}";
                        sw.WriteLine(line);
                        sw.Flush();
                        sw.Close();
                    }

                    if (!Directory.Exists(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + door.documents[0]._id))
                    {
                        Directory.CreateDirectory(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + door.documents[0]._id);
                    }

                    for (int i = 0; i < buildingIds.floorIds[floor].doorIds[index].imageIds.Count; i++)
                    {
                        using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + door.documents[0]._id + "/images.csv"))
                        {
                            string line = $"{buildingIds.floorIds[floor].doorIds[index].imageIds[i]}";
                            sw.WriteLine(line);
                            sw.Flush();
                            sw.Close();
                        }
                    }

                    for (int i = 0; i < buildingIds.floorIds[floor].doorIds[index].objIds.Count; i++)
                    {
                        using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + door.documents[0]._id + "/models.csv"))
                        {
                            string line = $"{buildingIds.floorIds[floor].doorIds[index].objIds[i]}";
                            sw.WriteLine(line);
                            sw.Flush();
                            sw.Close();
                        }
                    }

                    for (int i = 0; i < buildingIds.floorIds[floor].doorIds[index].mtlIds.Count; i++)
                    {
                        using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + door.documents[0]._id + "/mtls.csv"))
                        {
                            string line = $"{buildingIds.floorIds[floor].doorIds[index].mtlIds[i]}";
                            sw.WriteLine(line);
                            sw.Flush();
                            sw.Close();
                        }
                    }

                    for (int i = 0; i < buildingIds.floorIds[floor].doorIds[index].textureIds.Count; i++)
                    {
                        for (int j = 0; j < buildingIds.floorIds[floor].doorIds[index].textureIds[i].Count; j++)
                        {
                            using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + door.documents[0]._id + "/textures.csv"))
                            {
                                string line = $"{i},{buildingIds.floorIds[floor].doorIds[index].textureIds[i][j]}";
                                sw.WriteLine(line);
                                sw.Flush();
                                sw.Close();
                            }
                        }
                    }
                }
                else
                {
                    if (destination == 1)
                    {
                        if (door.documents[0].title != null && door.documents[0].title != "")
                        {
                            GameObject newDestination = Instantiate(MenuButtons.Instance.destinationPrefab, new Vector3(0, 0, 0), Quaternion.identity, ui.transform.GetChild(1).GetChild(0).GetChild(0));
                            newDestination.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -20 - (ui.transform.GetChild(1).GetChild(0).GetChild(0).childCount - 1) * 35, 0);
                            newDestination.transform.GetChild(0).GetComponent<TMP_Text>().text = door.documents[0].title;
                            string title = door.documents[0].title;
                            string location = "Door " + (door.documents[0].index + 1).ToString();
                            newDestination.GetComponent<Button>().onClick.AddListener(delegate
                            {
                                Navigation.Instance.SetDestination(location, floor, title);
                            });
                        }
                    }
                }
            }
        }
    }

    public IEnumerator GetItemCategory(string url, int index, string floorId, int floor, int destination, GameObject ui, string buildingId)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"ItemCategories\",\"filter\": {\"index\":" + index.ToString() + ",\"floorId\":\"" + floorId + "\"}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                ItemCategories itemCategories = JsonUtility.FromJson<ItemCategories>(webRequest.downloadHandler.text);
                Building.ItemCategory itemCategory = new Building.ItemCategory();
                itemCategory.name = itemCategories.documents[0].itemCategoryName;
                itemCategory.items = new List<Building.Item>();

                if (destination == 0)
                {
                    ItemCategoryIds categoryId = new ItemCategoryIds();
                    categoryId.itemCategoryId = itemCategories.documents[0]._id;
                    categoryId.itemIds = new List<ItemIds>();
                    buildingIds.floorIds[floor].itemCategoryIds.Add(categoryId);

                    if (!Directory.Exists(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + itemCategories.documents[0]._id))
                    {
                        Directory.CreateDirectory(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + itemCategories.documents[0]._id);
                    }

                    for (int i = 0; i < itemCategories.documents[0].items; i++)
                    {
                        yield return StartCoroutine(GetItem(url, i, itemCategories.documents[0]._id, floor, index, itemCategory, destination, ui, buildingId, floorId));
                    }

                    Building.Instance.floors[floor].itemCategories.Add(itemCategory);
                    using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/itemCategories.csv"))
                    {
                        string line = $"{itemCategories.documents[0]._id},{itemCategories.documents[0].itemCategoryName}";
                        sw.WriteLine(line);
                        sw.Flush();
                        sw.Close();
                    }
                }
                else
                {
                    if (destination == 1)
                    {
                        for (int i = 0; i < itemCategories.documents[0].items; i++)
                        {
                            yield return StartCoroutine(GetItem(url, i, itemCategories.documents[0]._id, floor, index, itemCategory, destination, ui, buildingId, floorId));
                        }
                    }
                }
            }
        }
    }

    public IEnumerator GetItem(string url, int index, string itemCategoryId, int floor, int itemCategory, Building.ItemCategory category, int destination, GameObject ui, string buildingId, string floorId)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Items\",\"filter\": {\"index\":" + index.ToString() + ",\"itemCategoryId\":\"" + itemCategoryId + "\"}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Items item = JsonUtility.FromJson<Items>(webRequest.downloadHandler.text);

                if (destination == 0)
                {
                    float length = 1.0f;

                    if (category.name == "Elevator")
                    {
                        length = item.documents[0].width;
                    }
                    else
                    {
                        if (category.name == "Stairs")
                        {
                            length = item.documents[0].length;
                        }
                    }

                    Building.Item node = new Building.Item();
                    node.position = new Vector2(item.documents[0].positionX, item.documents[0].positionY);
                    node.rotation = new Quaternion(item.documents[0].rotationX, item.documents[0].rotationY, item.documents[0].rotationZ, item.documents[0].rotationW);
                    node.width = item.documents[0].width;
                    node.length = length;
                    node.floor = item.documents[0].floor;
                    node.worldGameObject = null;

                    node.content = new Building.Multimedia();
                    node.content.title = item.documents[0].title;
                    node.content.description = item.documents[0].description;
                    node.content.audio = item.documents[0].audio;
                    node.content.video = item.documents[0].video;
                    node.content.currentImage = 0;
                    node.content.current3DModel = 0;

                    node.gameObject = Instantiate(Building.Instance.nodePrefab);
                    node.gameObject.transform.position = new Vector3(item.documents[0].positionX, Building.Instance.map.transform.position.y + 1, item.documents[0].positionY);
                    node.gameObject.transform.rotation = new Quaternion(item.documents[0].rotationX, item.documents[0].rotationY, item.documents[0].rotationZ, item.documents[0].rotationW);
                    node.gameObject.transform.localScale = new Vector3(length, node.gameObject.transform.localScale.y, item.documents[0].width);
                    node.gameObject.transform.SetParent(Building.Instance.world.transform);

                    ItemIds itemId = new ItemIds();
                    itemId.itemId = item.documents[0]._id;
                    itemId.audioId = item.documents[0].audio;
                    itemId.videoId = item.documents[0].video;
                    itemId.imageIds = new List<string>();
                    itemId.objIds = new List<string>();
                    itemId.mtlIds = new List<string>();
                    itemId.textureInfoIds = new List<string>();
                    itemId.textureIds = new List<List<string>>();

                    StartCoroutine(DownloadFile(item.documents[0].audio, buildingId + "/" + floorId + "/audio_" + item.documents[0].audio));
                    StartCoroutine(DownloadFile(item.documents[0].video, buildingId + "/" + floorId + "/video_" + item.documents[0].video));

                    buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds.Add(itemId);

                    for (int i = 0; i < item.documents[0].image; i++)
                    {
                        yield return StartCoroutine(GetImageId(url, i, item.documents[0]._id, 0, floor, index, itemCategory, false, buildingId, floorId));
                    }

                    for (int i = 0; i < item.documents[0].obj; i++)
                    {
                        yield return StartCoroutine(GetImageId(url, i, item.documents[0]._id, 1, floor, index, itemCategory, false, buildingId, floorId));
                    }

                    for (int i = 0; i < item.documents[0].mtl; i++)
                    {
                        yield return StartCoroutine(GetImageId(url, i, item.documents[0]._id, 2, floor, index, itemCategory, false, buildingId, floorId));
                    }

                    for (int i = 0; i < item.documents[0].png; i++)
                    {
                        yield return StartCoroutine(GetTextureInfo(url, i, item.documents[0]._id, floor, index, itemCategory, false, buildingId, floorId));
                    }

                    node.content.images = new List<string>();
                    node.content.images = buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].imageIds;
                    node.content.models = new List<string>();
                    node.content.models = buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].objIds;
                    node.content.mtls = new List<string>();
                    node.content.mtls = buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].mtlIds;
                    node.content.pngs = new List<List<string>>();

                    for (int i = 0; i < buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].textureIds.Count; i++)
                    {
                        List<string> newPngs = new List<string>();
                        newPngs = buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].textureIds[i];
                        node.content.pngs.Add(newPngs);
                    }

                    if (floor != 0)
                    {
                        node.gameObject.SetActive(false);
                    }

                    category.items.Add(node);

                    using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + itemCategoryId + "/items.csv"))
                    {
                        string line = $"{item.documents[0]._id},{item.documents[0].positionX},{item.documents[0].positionY},";
                        line += $"{item.documents[0].rotationX},{item.documents[0].rotationY},{item.documents[0].rotationZ},{item.documents[0].rotationW},";
                        line += $"{item.documents[0].width},{length},{item.documents[0].floor},";
                        line += $"{item.documents[0].title},{item.documents[0].description},{item.documents[0].audio},{item.documents[0].video}";
                        sw.WriteLine(line);
                        sw.Flush();
                        sw.Close();
                    }

                    if (!Directory.Exists(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + itemCategoryId + "/" + item.documents[0]._id))
                    {
                        Directory.CreateDirectory(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + itemCategoryId + "/" + item.documents[0]._id);
                    }

                    for (int i = 0; i < buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].imageIds.Count; i++)
                    {
                        using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + itemCategoryId + "/" + item.documents[0]._id + "/images.csv"))
                        {
                            string line = $"{buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].imageIds[i]}";
                            sw.WriteLine(line);
                            sw.Flush();
                            sw.Close();
                        }
                    }

                    for (int i = 0; i < buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].objIds.Count; i++)
                    {
                        using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + itemCategoryId + "/" + item.documents[0]._id + "/models.csv"))
                        {
                            string line = $"{buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].objIds[i]}";
                            sw.WriteLine(line);
                            sw.Flush();
                            sw.Close();
                        }
                    }

                    for (int i = 0; i < buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].mtlIds.Count; i++)
                    {
                        using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + itemCategoryId + "/" + item.documents[0]._id + "/mtls.csv"))
                        {
                            string line = $"{buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].mtlIds[i]}";
                            sw.WriteLine(line);
                            sw.Flush();
                            sw.Close();
                        }
                    }

                    for (int i = 0; i < buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].textureIds.Count; i++)
                    {
                        for (int j = 0; j < buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].textureIds[i].Count; j++)
                        {
                            using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/" + itemCategoryId + "/" + item.documents[0]._id + "/textures.csv"))
                            {
                                string line = $"{i},{buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].textureIds[i][j]}";
                                sw.WriteLine(line);
                                sw.Flush();
                                sw.Close();
                            }
                        }
                    }
                }
                else
                {
                    if (destination == 1)
                    {
                        if (category.name == "Interest Point")
                        {
                            if (item.documents[0].title != null && item.documents[0].title != "")
                            {
                                GameObject newDestination = Instantiate(MenuButtons.Instance.destinationPrefab, new Vector3(0, 0, 0), Quaternion.identity, ui.transform.GetChild(1).GetChild(0).GetChild(0));
                                newDestination.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -20 - (ui.transform.GetChild(1).GetChild(0).GetChild(0).childCount - 1) * 35, 0);
                                newDestination.transform.GetChild(0).GetComponent<TMP_Text>().text = item.documents[0].title;
                                string title = item.documents[0].title;
                                string location = "Interest Point " + (itemCategory + 1).ToString() + " " + (item.documents[0].index + 1).ToString();
                                newDestination.GetComponent<Button>().onClick.AddListener(delegate
                                {
                                    Navigation.Instance.SetDestination(location, floor, title);
                                });
                            }
                        }
                    }
                }
            }
        }
    }

    public IEnumerator GetImageId(string url, int index, string interestPointId, int type, int floor, int interestPoint, int itemCategory, bool door, string buildingId, string floorId)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Images\",\"filter\": {\"index\":" + index.ToString() + ",\"interestPointId\":\"" + interestPointId + "\",\"fileType\":" + type.ToString() + "}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Files file = JsonUtility.FromJson<Files>(webRequest.downloadHandler.text);

                if (type == 0)
                {
                    if (door == true)
                    {
                        buildingIds.floorIds[floor].doorIds[interestPoint].imageIds.Add(file.documents[0].fileId);
                    }
                    else
                    {
                        buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[interestPoint].imageIds.Add(file.documents[0].fileId);
                    }
                }
                else
                {
                    if (type == 1)
                    {
                        if (door == true)
                        {
                            buildingIds.floorIds[floor].doorIds[interestPoint].objIds.Add(file.documents[0].fileId);
                        }
                        else
                        {
                            buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[interestPoint].objIds.Add(file.documents[0].fileId);
                        }
                    }
                    else
                    {
                        if (type == 2)
                        {
                            if (door == true)
                            {
                                buildingIds.floorIds[floor].doorIds[interestPoint].mtlIds.Add(file.documents[0].fileId);
                            }
                            else
                            {
                                buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[interestPoint].mtlIds.Add(file.documents[0].fileId);
                            }
                        }
                        else
                        {
                            if (door == true)
                            {
                                buildingIds.floorIds[floor].doorIds[interestPoint].textureIds[type - 3].Add(file.documents[0].fileId);
                            }
                            else
                            {
                                buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[interestPoint].textureIds[type - 3].Add(file.documents[0].fileId);
                            }
                        }
                    }
                }

                StartCoroutine(DownloadFile(file.documents[0].fileId, buildingId + "/" + floorId + "/image_" + file.documents[0].fileId));
            }
        }
    }

    public IEnumerator GetTextureInfo(string url, int index, string interestPointId, int floor, int interestPoint, int itemCategory, bool door, string buildingId, string floorId)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Textures\",\"filter\": {\"index\":" + index.ToString() + ",\"interestPointId\":\"" + interestPointId + "\"}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Textures textures = JsonUtility.FromJson<Textures>(webRequest.downloadHandler.text);

                if (door == true)
                {
                    buildingIds.floorIds[floor].doorIds[interestPoint].textureIds.Add(new List<string>());
                }
                else
                {
                    buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[interestPoint].textureIds.Add(new List<string>());
                }

                for (int i = 0; i < textures.documents[0].texture; i++)
                {
                    if (door == true)
                    {
                        buildingIds.floorIds[floor].doorIds[interestPoint].textureInfoIds.Add(textures.documents[0]._id);
                    }
                    else
                    {
                        buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[interestPoint].textureInfoIds.Add(textures.documents[0]._id);
                    }

                    yield return StartCoroutine(GetImageId(url, i, textures.documents[0]._id, i + 3, floor, interestPoint, itemCategory, door, buildingId, floorId));
                }
            }
        }
    }

    public IEnumerator GetEdge(string url, int index, string floorId, int floor, string buildingId)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Edges\",\"filter\": {\"index\":" + index.ToString() + ",\"floorId\":\"" + floorId + "\"}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Edges edges = JsonUtility.FromJson<Edges>(webRequest.downloadHandler.text);
                buildingIds.floorIds[floor].edgeIds.Add(edges.documents[0]._id);
                
                Building.Edge edge = new Building.Edge();
                edge.positionOne = new Vector2(edges.documents[0].positionOneX, edges.documents[0].positionOneY);
                edge.positionTwo = new Vector2(edges.documents[0].positionTwoX, edges.documents[0].positionTwoY);
                edge.nameOne = edges.documents[0].nameOne;
                edge.nameTwo = edges.documents[0].nameTwo;
                edge.floorOne = edges.documents[0].floorOne;
                edge.floorTwo = edges.documents[0].floorTwo;

                edge.gameObject = Instantiate(Building.Instance.edgePrefab);
                edge.gameObject.transform.position = new Vector3(edges.documents[0].positionOneX + (edges.documents[0].positionTwoX - edges.documents[0].positionOneX) / 2,
                    Building.Instance.map.transform.position.y + 1, edges.documents[0].positionOneY + (edges.documents[0].positionTwoY - edges.documents[0].positionOneY) / 2);
                edge.gameObject.transform.LookAt(new Vector3(edges.documents[0].positionOneX, edge.gameObject.transform.position.y, edges.documents[0].positionOneY));
                edge.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, Vector2.Distance(new Vector2(edges.documents[0].positionOneX, edges.documents[0].positionOneY), 
                    new Vector2(edges.documents[0].positionTwoX, edges.documents[0].positionTwoY)));
                edge.gameObject.transform.SetParent(Building.Instance.world.transform);

                if (floor != 0 && edges.documents[0].floorOne == edges.documents[0].floorTwo)
                {
                    edge.gameObject.SetActive(false);
                }

                string name = "";
                float length = 0.0f;
                int edgeFloor = 0;
                GameObject instance = null;

                for (int i = 0; i < Building.Instance.floors.Count; i++)
                {
                    if (Building.Instance.floors[i].level == floor)
                    {
                        for (int j = 0; j < Building.Instance.floors[i].itemCategories.Count; j++)
                        {
                            for (int k = 0; k < Building.Instance.floors[i].itemCategories[j].items.Count; k++)
                            {
                                if (Building.Instance.floors[i].itemCategories[j].items[k].position.x == edge.positionOne.x &&
                                    Building.Instance.floors[i].itemCategories[j].items[k].position.y == edge.positionOne.y)
                                {
                                    if (Building.Instance.floors[i].itemCategories[j].name == "Stairs")
                                    {
                                        length = Building.Instance.floors[i].itemCategories[j].items[k].length;
                                    }
                                    else
                                    {
                                        length = Building.Instance.floors[i].itemCategories[j].items[k].width;
                                    }
                                    
                                    name = Building.Instance.floors[i].itemCategories[j].name + " " + (j + 1).ToString() + " " + (k + 1).ToString();
                                    edgeFloor = Building.Instance.floors[i].itemCategories[j].items[k].floor;
                                    instance = Building.Instance.floors[i].itemCategories[j].items[k].gameObject;

                                    if (userType == 2)
                                    {
                                        Navigation.Instance.graph.AddNode(new Vector2(edge.positionOne.x, edge.positionOne.y), name, edgeFloor, length, instance);
                                    }
                                }

                                if (Building.Instance.floors[i].itemCategories[j].items[k].position.x == edge.positionTwo.x &&
                                    Building.Instance.floors[i].itemCategories[j].items[k].position.y == edge.positionTwo.y)
                                {
                                    if (Building.Instance.floors[i].itemCategories[j].name == "Stairs")
                                    {
                                        length = Building.Instance.floors[i].itemCategories[j].items[k].length;
                                    }
                                    else
                                    {
                                        length = Building.Instance.floors[i].itemCategories[j].items[k].width;
                                    }

                                    name = Building.Instance.floors[i].itemCategories[j].name + " " + (j + 1).ToString() + " " + (k + 1).ToString();
                                    edgeFloor = Building.Instance.floors[i].itemCategories[j].items[k].floor;
                                    instance = Building.Instance.floors[i].itemCategories[j].items[k].gameObject;

                                    if (userType == 2)
                                    {
                                        Navigation.Instance.graph.AddNode(new Vector2(edge.positionTwo.x, edge.positionTwo.y), name, edgeFloor, length, instance);
                                    }
                                }
                            }
                        }

                        for (int j = 0; j < Building.Instance.floors[i].doors.Count; j++)
                        {
                            if (Building.Instance.floors[i].doors[j].position.x == edge.positionOne.x &&
                                Building.Instance.floors[i].doors[j].position.y == edge.positionOne.y)
                            {
                                length = Building.Instance.floors[i].doors[j].width;
                                name = "Door " + (j + 1).ToString();
                                edgeFloor = Building.Instance.floors[i].doors[j].floor;
                                instance = Building.Instance.floors[i].doors[j].gameObject;

                                if (userType == 2)
                                {
                                    Navigation.Instance.graph.AddNode(new Vector2(edge.positionOne.x, edge.positionOne.y), name, edgeFloor, length, instance);
                                }
                            }

                            if (Building.Instance.floors[i].doors[j].position.x == edge.positionTwo.x &&
                                Building.Instance.floors[i].doors[j].position.y == edge.positionTwo.y)
                            {
                                length = Building.Instance.floors[i].doors[j].width;
                                name = "Door " + (j + 1).ToString();
                                edgeFloor = Building.Instance.floors[i].doors[j].floor;
                                instance = Building.Instance.floors[i].doors[j].gameObject;

                                if (userType == 2)
                                {
                                    Navigation.Instance.graph.AddNode(new Vector2(edge.positionTwo.x, edge.positionTwo.y), name, edgeFloor, length, instance);
                                }
                            }
                        }
                    }
                }

                Building.Instance.floors[floor].edges.Add(edge);

                using (StreamWriter sw = File.AppendText(Application.persistentDataPath + "/" + buildingId + "/" + floorId + "/edges.csv"))
                {
                    string line = $"{edges.documents[0]._id},{edges.documents[0].positionOneX},{edges.documents[0].positionOneY},{edges.documents[0].positionTwoX},{edges.documents[0].positionTwoY},";
                    line += $"{edges.documents[0].nameOne},{edges.documents[0].nameTwo},{edges.documents[0].floorOne},{edges.documents[0].floorTwo}";
                    sw.WriteLine(line);
                    sw.Flush();
                    sw.Close();
                }
            }
        }
    }

    public IEnumerator AddAnchor(string url, string buildingId, string floorId, string anchorId, Vector3 position, Quaternion rotation, Vector3 initialPosition, Quaternion initialRotation)
    {
          string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Anchors\",\"document\": {\"buildingId\": \"" + buildingId + "\",\"floorId\": \"" + floorId + 
            "\",\"anchorId\":\"" + anchorId + "\",\"positionX\": " + position.x.ToString() + ",\"positionY\": " + position.y.ToString() + ",\"positionZ\": " + 
            position.z.ToString() + ",\"rotationX\": " + rotation.x.ToString() + ",\"rotationY\": " + rotation.y.ToString() + ",\"rotationZ\": " + rotation.z.ToString() + 
            ",\"rotationW\": " + rotation.w.ToString() + ",\"initialPositionX\": " + initialPosition.x.ToString() + ",\"initialPositionY\": " + initialPosition.y.ToString() + 
            ",\"initialPositionZ\": " + initialPosition.z.ToString() + ",\"initialRotationX\": " + initialRotation.x.ToString() + ",\"initialRotationY\": " + initialRotation.y.ToString() + 
            ",\"initialRotationZ\": " + initialRotation.z.ToString() + ",\"initialRotationW\": " + initialRotation.w.ToString() + "}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                InsertedId id = JsonUtility.FromJson<InsertedId>(webRequest.downloadHandler.text);
            }
        }
    }

    public IEnumerator GetAnchor(string url, string buildingId)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Anchors\",\"filter\": {\"buildingId\":\"" + buildingId + "\"}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                for (int i = 0; i < JsonUtility.FromJson<CloudAnchors>(webRequest.downloadHandler.text).documents.Count; i++)
                {
                    cloudAnchors.Add(JsonUtility.FromJson<CloudAnchors>(webRequest.downloadHandler.text).documents[i]);
                    CloudAnchorManager.Instance.anchorIdToResolve.Add(cloudAnchors[cloudAnchors.Count - 1].anchorId);
                }
            }
        }
    }

    public IEnumerator GetClasses(string url)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Classes\",\"filter\": { }}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                classes = JsonUtility.FromJson<Classes>(webRequest.downloadHandler.text);

                for (int i = 0; i < classes.documents.Count; i++)
                {
                    for (int j = 0; j < classes.documents[i].users.Count; j++)
                    {
                        if (classes.documents[i].users[j] == currentUser._id)
                        {
                            for (int k = 0; k < classes.documents[i].quests.Count; k++)
                            {
                                yield return StartCoroutine(GetQuests(url, classes.documents[i].quests[k]));
                            }

                            for (int k = 0; k < classes.documents[i].users.Count; k++)
                            {
                                yield return StartCoroutine(GetUsers(url, classes.documents[i].users[k]));
                            }
                        }
                    }
                }
            }
        }
    }

    public IEnumerator GetUsers(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": { \"_id\": {\"$oid\":\"" + id + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Users users = JsonUtility.FromJson<Users>(webRequest.downloadHandler.text);

                for (int i = 0; i < users.documents.Count; i++)
                {
                    Classmate classmate = new Classmate();
                    classmate.name = users.documents[i].name;
                    classmate.id = users.documents[i]._id;
                    classmates.Add(classmate);
                }
            }
        }
    }

    public IEnumerator GetQuests(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Quests\",\"filter\": {\"_id\": {\"$oid\":\"" + id + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                Quests classQuests = JsonUtility.FromJson<Quests>(webRequest.downloadHandler.text);

                for (int i = 0; i < classQuests.documents.Count; i++)
                {
                    quests.documents.Add(classQuests.documents[i]);
                    List<Checkpoint> questCheckpoints = new List<Checkpoint>();

                    for (int j = 0; j < classQuests.documents[i].checkpoints.Count; j++)
                    {
                        yield return StartCoroutine(GetCheckpoints(url, classQuests.documents[i].checkpoints[j], questCheckpoints));
                    }

                    checkpoints.Add(questCheckpoints);
                }
            }
        }
    }

    public IEnumerator GetCheckpoints(string url, string id, List<Checkpoint> questCheckpoints)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Checkpoints\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                questCheckpoints.Add(JsonUtility.FromJson<Checkpoints>(webRequest.downloadHandler.text).documents[0]);
            }
        }
    }

    public IEnumerator AddOngoingQuest(string url, string questId, string deadline, string player1, string player2, string player3, string player4, 
        string ongoingCheckpoints1, string ongoingCheckpoints2, string ongoingCheckpoints3, string ongoingCheckpoints4)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"OngoingQuests\",\"document\": {\"questId\": \"" + questId + "\",\"deadline\": \"" + deadline + 
                      "\",\"player1\": \"" + player1 + "\", \"player2\": \"" + player2 + "\", \"player3\": \"" + player3 + "\",\"player4\": \"" + player4 + 
                      "\", \"player1OngoingCheckpoint\": \"" + ongoingCheckpoints1 + "\", \"player2OngoingCheckpoint\": \"" + ongoingCheckpoints2 + 
                      "\", \"player3OngoingCheckpoint\": \"" + ongoingCheckpoints3 + "\", \"player4OngoingCheckpoint\": \"" + ongoingCheckpoints4 +
                      "\", \"player1CompletedCheckpoint\": [], \"player2CompletedCheckpoint\": [], \"player3CompletedCheckpoint\": [], \"player4CompletedCheckpoint\": [], " +
                      "\"player1Score\": -1, \"player2Score\": -1, \"player3Score\": -1, \"player4Score\": -1, " + 
                      "\"player1TotalScore\": 0, \"player2TotalScore\": 0, \"player3TotalScore\": 0, \"player4TotalScore\": 0}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                ongoingQuest = JsonUtility.FromJson<InsertedId>(webRequest.downloadHandler.text).insertedId;
                yield return StartCoroutine(GetOngoingQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", ongoingQuest, -1));
            }    
        }
    }

    public IEnumerator GetOngoingQuests(string url, string id, int update)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"OngoingQuests\",\"filter\": {\"_id\": {\"$oid\":\"" + id + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                if (update == -1)
                {
                    if (JsonUtility.FromJson<OngoingQuests>(webRequest.downloadHandler.text).documents.Count > 0)
                    {
                        ongoingQuests.Add(JsonUtility.FromJson<OngoingQuests>(webRequest.downloadHandler.text).documents[0]);
                    }
                }
                else
                {
                    if (JsonUtility.FromJson<OngoingQuests>(webRequest.downloadHandler.text).documents.Count > 0)
                    {
                        ongoingQuests[update] = JsonUtility.FromJson<OngoingQuests>(webRequest.downloadHandler.text).documents[0];
                    }
                }
            }
        }
    }

    public IEnumerator GetOngoingQuest(string url, string userId, int userIndex, string questId)
    {
        string body = "";

        if (userIndex == 1)
        {
            body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"OngoingQuests\",\"filter\": {\"questId\": \"" + questId + "\", \"player1\": \"" + userId + "\"}}";
        }
        else
        {
            if (userIndex == 2)
            {
                body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"OngoingQuests\",\"filter\": {\"questId\": \"" + questId + "\", \"player2\": \"" + userId + "\"}}";
            }
            else
            {
                if (userIndex == 3)
                {
                    body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"OngoingQuests\",\"filter\": {\"questId\": \"" + questId + "\", \"player3\": \"" + userId + "\"}}";
                }
                else
                {
                    if (userIndex == 4)
                    {
                        body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"OngoingQuests\",\"filter\": {\"questId\": \"" + questId + "\", \"player4\": \"" + userId + "\"}}";
                    }
                }
            }
        }

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                currentOngoingQuest = JsonUtility.FromJson<OngoingQuests>(webRequest.downloadHandler.text).documents[0];
            }
        }
    }

    public IEnumerator UpdateOngoingQuest(string url, string id, string player1OngoingCheckpoint, string player2OngoingCheckpoint, string player3OngoingCheckpoint, string player4OngoingCheckpoint, 
        string player1CompletedCheckpoint, string player2CompletedCheckpoint, string player3CompletedCheckpoint, string player4CompletedCheckpoint, string player1Score, string player2Score, 
        string player3Score, string player4Score, string player1TotalScore, string player2TotalScore, string player3TotalScore, string player4TotalScore)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"OngoingQuests\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}},\"update\": { \"$set\": {\"player1OngoingCheckpoint\": \"" + 
            player1OngoingCheckpoint + "\",\"player2OngoingCheckpoint\": \"" + player2OngoingCheckpoint + "\", \"player3OngoingCheckpoint\": \"" + player3OngoingCheckpoint + "\", \"player4OngoingCheckpoint\": \"" + 
            player4OngoingCheckpoint + "\",\"player1CompletedCheckpoint\": " + player1CompletedCheckpoint + ", \"player2CompletedCheckpoint\":" + player2CompletedCheckpoint + ", \"player3CompletedCheckpoint\":" +
            player3CompletedCheckpoint + ", \"player4CompletedCheckpoint\":" + player4CompletedCheckpoint + ", \"player1Score\": " + player1Score + ", \"player2Score\": " + 
            player2Score + ", \"player3Score\": " + player3Score + ", \"player4Score\": " + player4Score + ", \"player1TotalScore\": " + player1TotalScore + ", \"player2TotalScore\":" + 
            player2TotalScore + ", \"player3TotalScore\":" + player3TotalScore + ", \"player4TotalScore\":" + player4TotalScore + "}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
        }
    }

    public IEnumerator DeleteOngoingQuest(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"OngoingQuests\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
        }
    }

    public IEnumerator AddRequest(string url, string questId, string player1, string player2, string player3, string player4, string status2, string status3, string status4)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Requests\",\"document\": {\"questId\": \"" + questId + 
            "\",\"player1\": \"" + player1 + "\", \"player2\": \"" + player2 + "\", \"player3\": \"" + player3 + "\",\"player4\": \"" + player4 +
            "\", \"status2\":" + status2 + ", \"status3\":" + status3 + ", \"status4\":" + status4 + "}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
        }
    }

    public IEnumerator GetRequests(string url)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Requests\",\"filter\": { }}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                requests = JsonUtility.FromJson<Requests>(webRequest.downloadHandler.text);
            }
        }
    }

    public IEnumerator UpdateRequest(string url, string id, string questId, string player1, string player2, string player3, string player4, string status2, string status3, string status4)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Requests\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}},\"update\": { \"$set\": {\"questId\": \"" + questId +
            "\",\"player1\": \"" + player1 + "\", \"player2\": \"" + player2 + "\", \"player3\": \"" + player3 + "\",\"player4\": \"" + player4 +
            "\", \"status2\":" + status2 + ", \"status3\":" + status3 + ", \"status4\":" + status4 + "}}}";
        
        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
        }
    }

    public IEnumerator DeleteRequest(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Requests\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
        }
    }

    public IEnumerator GetQuestion(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Questions\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                question = JsonUtility.FromJson<Questions>(webRequest.downloadHandler.text).documents[0];
            }
        }
    }
}
