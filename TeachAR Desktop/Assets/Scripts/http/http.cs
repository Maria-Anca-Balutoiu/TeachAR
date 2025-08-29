using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Threading.Tasks;
using System.Linq;
using static QuestEdit;
using static UnityEditor.Experimental.GraphView.GraphView;
using UnityEditor.PackageManager.UI;

public class http : MonoBehaviour
{
    public GameObject error;
    public List<User> userList;
    public Buildings buildings;
    
    public string currentBuildingId;
    public string currentBuildingName;
    public bool reopenedMenu;
    private string connectionUri = "mongodb+srv://anca:ancaPanda@db.fds5o7t.mongodb.net/?retryWrites=true&w=majority&appName=DB";
    private IMongoDatabase database;
    private IMongoCollection<BsonDocument> fileCollection;
    public FileUploader fileUploader;

    public BuildingIds buildingIds;

    public UserBuildings localBuildings;
    public User currentUser;
    public User classmate;
    public List<string> userBuildings;
    public List<string> currentUserBuildings;

    public GameObject fileButtonLoadPrefab;
    public GameObject saveLoadContainer;

    public Quests quests;
    public string currentQuest;
    public List<string> checkpointsIds;
    public Checkpoints checkpoints;
    public List<string> questionsIds;
    public Questions question;

    public Classes classes;
    public string currentClass;
    public int currentClassIndex;

    public OngoingQuest ongoingQuest;
    public Quest quest;

    public static http Instance { get; private set; }

    private void Awake()
    {
        currentBuildingId = "";
        currentBuildingName = "";
        reopenedMenu = false;
        currentQuest = "";
        currentClassIndex = -1;

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        DontDestroyOnLoad(this);
        userList = new List<User>();
        checkpointsIds = new List<string>();
        checkpoints = new Checkpoints();
        questionsIds = new List<string>();
        checkpoints.documents = new List<Checkpoint>();
    }

    public void Start()
    {
        ConnectToMongoDB();
    }

    void ConnectToMongoDB()
    {
        var client = new MongoClient(connectionUri);
        database = client.GetDatabase("TeachAR");
        fileCollection = database.GetCollection<BsonDocument>("Files");
        fileUploader = new FileUploader(database);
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
                userBuildings = currentUser.buildings;
                //for (int i = 0; i < currentUser.buildingId.Count; i++)
                //{
                //    yield return StartCoroutine(GetUserBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", currentUser.buildingId[i]));
                //}

                if (user.documents.Count != 0)
                {
                    if (user.documents[0].userCategory == "student")
                    {
                        // TODO scene
                        SceneManager.LoadScene(0);
                    }
                    else
                    {
                        if (user.documents[0].userCategory == "teacher")
                        {
                            SceneManager.LoadScene(4);
                        }
                        else
                        {
                            if (user.documents[0].userCategory == "admin")
                            {
                                SceneManager.LoadScene(2);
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

    public IEnumerator GetUsers(string url, bool init)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": { }}";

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
                    userList.Add(users.documents[i]);

                    if (init == true)
                    {
                        yield return StartCoroutine(UsersInit.Instance.DisplayUser(users.documents[i], i));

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

    public IEnumerator AddUser(string url, string username, string password, string userCategory, string name, string email, List<string> buildings)
    {
        string buildingIds = "[";

        for (int i = 0; i < buildings.Count; i++)
        {
            if (i != 0)
            {
                buildingIds += ", ";
            }

            buildingIds += "\"" + buildings[i] + "\"";
        }

        buildingIds += "]";

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"document\": {\"username\": \"" + username + "\",\"password\": \"" + password + "\",\"userCategory\": \"" + userCategory + "\", \"name\": \"" + name + "\", \"email\": \"" + email + "\",\"buildings\":" + buildingIds + "}}";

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

    public IEnumerator UpdateUser(string url, string id, string username, string password, string userCategory, string name, string email, List<string> buildings)
    {
        string buildingIds = "[";

        for (int i = 0; i < buildings.Count; i++)
        {
            if (i != 0)
            {
                buildingIds += ", ";
            }

            buildingIds += "\"" + buildings[i] + "\"";
        }

        buildingIds += "]";

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}, \"update\": { \"$set\": { \"username\": \"" + username + "\", \"password\": \"" + password + "\", \"userCategory\": \"" + userCategory + "\",\"name\": \"" + name + "\", \"email\": \"" + email + "\",\"buildings\":" + buildingIds + "}}}";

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
                for (int i = 0; i < userList.Count; i++)
                {
                    if (userList[i]._id == id)
                    {
                        userList[i].username = username;
                        userList[i].password = password;
                        userList[i].userCategory = userCategory;
                        userList[i].name = name;
                        userList[i].email = email;
                        break;
                    }
                }
            }
        }
    }

    public IEnumerator UpdateUserScore(string url, string id, string score)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}, \"update\": { \"$set\": { \"score\":" + score + "}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            Debug.Log(body);
            yield return new WaitForSeconds(1);
            //yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                
            }
        }
    }

    public IEnumerator UpdateUserQuests(string url, string userId, string questId, string ongoingQuestId, int score)
    {
        yield return StartCoroutine(GetUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", userId));
        int updatedScore = classmate.score + score;

        classmate.ongoingQuests.Remove(questId);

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
        classmate.completedQuests.Add(questId);

        for (int i = 0; i < classmate.completedQuests.Count; i++)
        {
            if (i != 0)
            {
                completedQuestsIds += ", ";
            }

            completedQuestsIds += "\"" + classmate.completedQuests[i] + "\"";
        }

        completedQuestsIds += "]";

        for (int i = 0; i < quests.documents.Count; i++)
        {
            if (quests.documents[i]._id == questId)
            {
                classmate.prize = classmate.prize.Concat(quests.documents[i].prize).ToList();
                break;
            }
        }

        for (int i = 0; i < quests.documents.Count; i++)
        {
            if (quests.documents[i]._id == questId)
            {
                classmate.badges = classmate.badges.Concat(quests.documents[i].badges).ToList();
                break;
            }
        }

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Users\",\"filter\": {\"_id\": { \"$oid\": \"" + classmate._id +
            "\"}}, \"update\": { \"$set\": { \"score\":" + updatedScore.ToString() + ", \"ongoingQuests\":" + ongoingQuestsIds + ",\"completedQuests\":"
            + completedQuestsIds + ", \"prize\":" + classmate.prize + ", \"badges\":" + classmate.badges + "}}}";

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

            }
        }
    }

    public IEnumerator DeleteUser(string url, string id)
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
                for (int i = 0; i < userList.Count; i++)
                {
                    if (userList[i]._id == id)
                    {
                        userList.RemoveAt(i);
                        break;
                    }
                }
            }
        }
    }

    public IEnumerator AddBuilding(string url, string name, int floorCount)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Buildings\",\"document\": {\"name\": \"" + name + "\",\"floors\": " + floorCount.ToString() + "}}";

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
                currentUser.buildings.Add(id.insertedId);

                StartCoroutine(UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", 
                    currentUser._id, currentUser.username, currentUser.password, currentUser.userCategory, currentUser.name, currentUser.email, currentUser.buildings));

                GameObject buildingButton = GameObject.Instantiate(ApplicationManager.Instance.fileButtonLoadPrefab, new Vector3(0, 0, 0), Quaternion.identity, ApplicationManager.Instance.saveLoadContainer.transform);
                buildingButton.transform.localPosition = new Vector3(0, -60 - buildings.documents.Count * 30, 0);
                buildingButton.transform.GetChild(0).GetComponent<Text>().text = name;
                buildingButton.transform.GetChild(1).GetComponent<Text>().text = id.insertedId;
                buildingButton.transform.GetChild(2).GetComponent<TMP_InputField>().text = name;
                buildingButton.transform.GetChild(2).GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate {
                    ApplicationManager.Instance.UpdateBuildingName(
                    buildingButton.transform.GetChild(0).GetComponent<Text>(), buildingButton.transform.GetChild(2).GetComponent<TMP_InputField>().text);
                });
                buildingButton.transform.GetChild(3).GetComponent<Button>().onClick.AddListener(delegate {
                    ApplicationManager.Instance.DeleteBuilding(
                    buildingButton.transform.GetChild(1).GetComponent<Text>().text, buildingButton);
                });
                buildingButton.transform.GetChild(4).GetComponent<Button>().onClick.AddListener(delegate {
                    ApplicationManager.Instance.UpdateBuilding(
                    buildingButton.transform.GetChild(1).GetComponent<Text>().text, buildingButton.transform.GetChild(0).GetComponent<Text>().text);
                });

                currentBuildingId = id.insertedId;
                currentBuildingName = name;
                reopenedMenu = true;
                buildingButton.transform.GetChild(1).gameObject.SetActive(false);
                buildingButton.transform.GetChild(2).gameObject.SetActive(true);
                buildingButton.GetComponent<Button>().Select();

                Building newBuilding = new Building();
                newBuilding._id = id.insertedId;
                newBuilding.name = name;
                newBuilding.floors = floorCount;
                buildings.documents.Add(newBuilding);

                for (int i = 0; i < floorCount; i++)
                {
                    StartCoroutine(AddFloor(url, id.insertedId, i, FloorList.Instance.floors[i]));
                }
            }
        }

        if (currentBuildingId != "")
        {
            //StartCoroutine(GetBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", currentBuildingId));
        }
    }

    public IEnumerator GetBuildings(string url, string id, Transform parent, Transform newParent, GameObject prefab, int index, int userIndex, bool user, List<string> buildingNames, bool statistics)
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

            if (webRequest.isNetworkError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                if (user == false)
                {
                    buildings = JsonUtility.FromJson<Buildings>(webRequest.downloadHandler.text);

                    GameObject buildingButton = GameObject.Instantiate(prefab, new Vector3(0, 0, 0), Quaternion.identity, parent);
                    buildingButton.transform.localPosition = new Vector3(0, -60 - index * 30, 0);
                    buildingButton.transform.GetChild(0).GetComponent<Text>().text = buildings.documents[0].name;
                    buildingButton.transform.GetChild(1).GetComponent<Text>().text = buildings.documents[0]._id;
                    buildingButton.transform.GetChild(2).GetComponent<TMP_InputField>().text = buildings.documents[0].name;
                    buildingButton.transform.GetChild(2).GetComponent<TMP_InputField>().onEndEdit.AddListener(delegate
                    {
                        ApplicationManager.Instance.UpdateBuildingName(
                        buildingButton.transform.GetChild(0).GetComponent<Text>(), buildingButton.transform.GetChild(2).GetComponent<TMP_InputField>().text);
                    });
                    buildingButton.transform.GetChild(3).GetComponent<Button>().onClick.AddListener(delegate
                    {
                        ApplicationManager.Instance.DeleteBuilding(
                        buildingButton.transform.GetChild(1).GetComponent<Text>().text, buildingButton);
                    });
                    buildingButton.transform.GetChild(4).GetComponent<Button>().onClick.AddListener(delegate
                    {
                        ApplicationManager.Instance.UpdateBuilding(
                        buildingButton.transform.GetChild(1).GetComponent<Text>().text, buildingButton.transform.GetChild(0).GetComponent<Text>().text);
                    });

                    if (currentBuildingId == buildings.documents[0]._id)
                    {
                        buildingButton.transform.GetChild(1).gameObject.SetActive(false);
                        buildingButton.transform.GetChild(2).gameObject.SetActive(true);
                        reopenedMenu = true;
                        buildingButton.GetComponent<Button>().Select();
                    }
                }
                else
                {
                    if (buildingNames == null)
                    {
                        Buildings userBuildings = JsonUtility.FromJson<Buildings>(webRequest.downloadHandler.text);

                        GameObject buildingButton = GameObject.Instantiate(prefab, new Vector3(0, 0, 0), Quaternion.identity, parent);
                        buildingButton.transform.GetChild(0).GetComponent<Text>().text = userBuildings.documents[0].name;
                        buildingButton.transform.GetChild(1).GetComponent<Text>().text = userBuildings.documents[0]._id;
                        string buildingId = userBuildings.documents[0]._id;

                        if (statistics == true)
                        {
                            buildingButton.transform.localPosition = new Vector3(190, -20 - index * 30, 0);

                            buildingButton.transform.GetComponent<Button>().onClick.AddListener(delegate
                            {
                                Statistics.Instance.ShowUserStats(buildingId);
                            });
                        }
                        else
                        {
                            buildingButton.transform.localPosition = new Vector3(70, -15 - index * 20, 0);
                            buildingButton.GetComponent<RectTransform>().sizeDelta = new Vector2(130, 20);

                            buildingButton.transform.GetComponent<Button>().onClick.AddListener(delegate
                            {
                                UsersInit.Instance.UpdateUserBuildings(parent, newParent, prefab, buildingButton, index, userIndex);
                            });
                        }

                        buildingButton.transform.GetChild(2).gameObject.SetActive(false);
                        buildingButton.transform.GetChild(3).gameObject.SetActive(false);
                        buildingButton.transform.GetChild(4).gameObject.SetActive(false);
                    }
                    else
                    {
                        Buildings userBuildings = JsonUtility.FromJson<Buildings>(webRequest.downloadHandler.text);
                        Debug.Log(webRequest.downloadHandler.text);
                        if (userBuildings.documents.Count > 0)
                        {
                            buildingNames.Add(userBuildings.documents[0].name);
                        }
                    }
                }
            }
        }
    }

    public IEnumerator GetBuilding(string url, string id, bool teacher, bool statistics)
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

            if (webRequest.isNetworkError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                if (teacher == false)
                {
                    if (statistics == false)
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

                        buildingIds.floorIds.Clear();

                        Buildings building = JsonUtility.FromJson<Buildings>(webRequest.downloadHandler.text);
                        currentBuildingId = building.documents[0]._id;
                        currentBuildingName = building.documents[0].name;
                        buildingIds.buildingId = building.documents[0]._id;
                        buildingIds.floorIds = new List<FloorIds>();

                        FloorList.Instance.ClearFloors();
                        ApplicationManager.Instance.graph.DestroyGraph();
                        ApplicationManager.Instance.graph.graphList.Clear();
                        ApplicationManager.Instance.graph.nodeNumber = 0;
                        ApplicationManager.Instance.load = true;

                        for (int i = 0; i < building.documents[0].floors; i++)
                        {
                            FloorList.Instance.AddLevel();
                            yield return StartCoroutine(GetFloor(url, i, building.documents[0]._id, teacher, false));
                        }

                        ApplicationManager.Instance.graph.DestroyGraph();
                        int previous = building.documents[0].floors - 1;

                        for (int i = 0; i < building.documents[0].floors; i++)
                        {
                            FloorList.Instance.ResetMap(previous, i);
                            ApplicationManager.Instance.graph.CreateGraph();
                            previous = i;
                        }

                        FloorList.Instance.EditLevel(0);
                        ApplicationManager.Instance.load = false;
                    }
                    else
                    {
                        Buildings building = JsonUtility.FromJson<Buildings>(webRequest.downloadHandler.text);

                        for (int i = 0; i < building.documents[0].floors; i++)
                        {
                            yield return StartCoroutine(GetFloor(url, i, building.documents[0]._id, teacher, statistics));
                        }
                    }
                }
                else
                {
                    Buildings building = JsonUtility.FromJson<Buildings>(webRequest.downloadHandler.text);

                    for (int i = 0; i < building.documents[0].floors; i++)
                    {
                        yield return StartCoroutine(GetFloor(url, i, building.documents[0]._id, teacher, statistics));
                    }
                }
            }
        }
    }

    public IEnumerator DeleteBuilding(string url, string id, GameObject buildingButton)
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
                Destroy(buildingButton);
                
                foreach(Building building in buildings.documents)
                {
                    if (building._id == id)
                    {
                        buildings.documents.Remove(building);
                        break;
                    }
                }

                for (int i = 0; i < FloorList.Instance.floors.Count; i++)
                {
                    StartCoroutine(DeleteFloor(url, FloorList.Instance.floors[i], true));
                }
            }
        }
    }

    public IEnumerator UpdateBuilding(string url, string id, string buildingName, bool update)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Buildings\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}, \"update\": { \"$set\": { \"name\": \"" + buildingName + "\", \"floors\": " + FloorList.Instance.floors.Count + "}}}";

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
                for (int i = 0; i < buildings.documents.Count; i++)
                {
                    if (buildings.documents[i]._id == id)
                    {
                        buildings.documents[i].name = buildingName;
                        buildings.documents[i].floors = FloorList.Instance.floors.Count;
                        break;
                    }
                }

                for (int i = 0; i < FloorList.Instance.floors.Count; i++)
                {
                    if (FloorList.Instance.floors[i].mapPath == null)
                    {
                        StartCoroutine(AddFloor("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", currentBuildingId, i, FloorList.Instance.floors[i]));
                    }
                    else
                    {
                        if (update == true)
                        {
                            StartCoroutine(UpdateFloor(url, FloorList.Instance.floors[i].id, i, FloorList.Instance.floors[i]));
                            //StartCoroutine(UpdateTexture("http://anca.wised.io/api/fileManager.php", int.Parse(FloorList.Instance.floors[i].mapPath), texture));
                        }
                    }
                }
            }
        }

        if (currentBuildingId != "")
        {
            //StartCoroutine(GetBuilding("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", currentBuildingId));
        }
    }

    public IEnumerator AddFloor(string url, string buildingId, int currentFloor, Floor floor)
    {
        if (floor.map.height != 1 && floor.map.width != 1)
        {
            byte[] fileData = floor.map.EncodeToPNG();
            Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(fileData, floor.map.name);
            yield return new WaitUntil(() => uploadTask.IsCompleted);
            floor.mapPath = uploadTask.Result;

        }

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Floors\",\"document\": {\"index\": " + currentFloor.ToString() + ",\"buildingId\": \"" + buildingId +
            "\",\"positionX\": " + floor.mapPosition.x.ToString() + ",\"positionY\": " + floor.mapPosition.y.ToString() + ",\"positionZ\": " + floor.mapPosition.z.ToString() +
            ",\"rotationX\": " + floor.mapRotation.x.ToString() + ",\"rotationY\": " + floor.mapRotation.y.ToString() + ",\"rotationZ\": " + floor.mapRotation.z.ToString() +
            ",\"rotationW\": " + floor.mapRotation.w.ToString() + ",\"width\": " + floor.dimensionWidth.ToString() + ",\"length\": " + floor.dimensionHeight.ToString() +
            ",\"level\": " + floor.level.ToString() + ",\"height\": " + floor.height.ToString() + ",\"junctions\": " + floor.junctions.Count.ToString() +
            ",\"walls\": " + floor.walls.Count.ToString() + ",\"doors\": " + floor.doors.Count.ToString() + ",\"windows\": " + floor.windows.Count.ToString() + 
            ",\"items\": " + floor.items.Count.ToString() + ",\"edges\": " + floor.edges.Count.ToString() + ",\"map\": \"" + floor.mapPath + "\"}}";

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

                for (int i = 0; i < floor.junctions.Count; i++)
                {
                    StartCoroutine(AddJunction(url, id.insertedId, FloorList.Instance.floors[currentFloor].junctions[i], i));
                }

                for (int i = 0; i < floor.walls.Count; i++)
                {
                    StartCoroutine(AddWall(url, id.insertedId, FloorList.Instance.floors[currentFloor].walls[i], i));
                }

                for (int i = 0; i < floor.doors.Count; i++)
                {
                    StartCoroutine(AddDoor(url, id.insertedId, FloorList.Instance.floors[currentFloor].doors[i], i));
                }

                for (int i = 0; i < floor.windows.Count; i++)
                {
                    StartCoroutine(AddWindow(url, id.insertedId, FloorList.Instance.floors[currentFloor].windows[i], i));
                }

                for (int i = 0; i < floor.items.Count; i++)
                {
                    StartCoroutine(AddItemCategory(url, id.insertedId, FloorList.Instance.floors[currentFloor].items[i], i));
                }

                for (int i = 0; i < floor.edges.Count; i++)
                {
                    StartCoroutine(AddEdge(url, id.insertedId, FloorList.Instance.floors[currentFloor].edges[i], i));
                }
            }
        }
    }

    public IEnumerator GetFloor(string url, int index, string buildingId, bool teacher, bool statistics)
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

            if (webRequest.isNetworkError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                if (teacher == false)
                {
                    Floors floor = JsonUtility.FromJson<Floors>(webRequest.downloadHandler.text);

                    if (statistics == false)
                    {
                        if (floor.documents[0].map != null && floor.documents[0].map != "")
                        {
                            // Start the download process
                            Task<byte[]> downloadTask = fileUploader.DownloadFileInChunksAsync(floor.documents[0].map);

                            // Wait until the download is complete
                            yield return new WaitUntil(() => downloadTask.IsCompleted);
                            byte[] fileData = downloadTask.Result;
                            Texture2D texture = new Texture2D(2, 2);
                            texture.LoadImage(fileData);
                            FloorList.Instance.floors[index].map = texture;
                            Renderer renderer = FloorList.Instance.ground.GetComponent<Renderer>();
                            renderer.material.SetTexture("_MainTex", FloorList.Instance.floors[index].map);
                        }
                        else
                        {
                            FloorList.Instance.floors[index].map = new Texture2D(1, 1);
                            Renderer renderer = FloorList.Instance.ground.GetComponent<Renderer>();
                            renderer.material.SetTexture("_MainTex", FloorList.Instance.floors[index].map);
                        }

                        FloorList.Instance.floors[index].id = floor.documents[0]._id;
                        FloorList.Instance.floors[index].mapPosition = new Vector3(floor.documents[0].positionX, floor.documents[0].positionY, floor.documents[0].positionZ);
                        FloorList.Instance.floors[index].mapRotation = new Quaternion(floor.documents[0].rotationX, floor.documents[0].rotationY, floor.documents[0].rotationZ, floor.documents[0].rotationW);
                        FloorList.Instance.floors[index].dimensionWidth = floor.documents[0].width;
                        FloorList.Instance.floors[index].dimensionHeight = floor.documents[0].length;
                        FloorList.Instance.floors[index].level = floor.documents[0].level;
                        FloorList.Instance.floors[index].height = floor.documents[0].height;
                        FloorList.Instance.floors[index].mapPath = floor.documents[0].map;

                        FloorList.Instance.ground.transform.localScale = new Vector3(FloorList.Instance.floors[index].dimensionWidth,
                            FloorList.Instance.ground.transform.localScale.y, FloorList.Instance.floors[index].dimensionHeight);
                        FloorList.Instance.ground.transform.position = FloorList.Instance.floors[index].mapPosition;
                        FloorList.Instance.ground.transform.rotation = FloorList.Instance.floors[index].mapRotation;

                        FloorList.Instance.floors[index].editPanel.transform.Find("Rotation").gameObject.GetComponent<TMP_Text>().text = FloorList.Instance.floors[index].mapRotation.ToString();
                        FloorList.Instance.floors[index].viewPanel.transform.Find("Rotation").gameObject.GetComponent<TMP_Text>().text = FloorList.Instance.floors[index].mapRotation.ToString();
                        FloorList.Instance.floors[index].editPanel.transform.Find("Position").gameObject.GetComponent<TMP_Text>().text = "Position x: " + FloorList.Instance.floors[index].mapPosition.x.ToString() +
                            " Position y: " + FloorList.Instance.floors[index].mapPosition.z.ToString();
                        FloorList.Instance.floors[index].viewPanel.transform.Find("Position").gameObject.GetComponent<TMP_Text>().text = "Position x: " + FloorList.Instance.floors[index].mapPosition.x.ToString() +
                            " Position y: " + FloorList.Instance.floors[index].mapPosition.z.ToString();
                        FloorList.Instance.floors[index].editPanel.transform.Find("ScaleX").gameObject.GetComponent<TMP_InputField>().text = FloorList.Instance.floors[index].dimensionWidth.ToString();
                        FloorList.Instance.floors[index].editPanel.transform.Find("ScaleY").gameObject.GetComponent<TMP_InputField>().text = FloorList.Instance.floors[index].dimensionHeight.ToString();
                        FloorList.Instance.floors[index].viewPanel.transform.Find("Scale").gameObject.GetComponent<TMP_Text>().text = "Scale x: " + FloorList.Instance.floors[index].dimensionWidth.ToString() +
                            " Scale y: " + FloorList.Instance.floors[index].dimensionHeight.ToString();
                        FloorList.Instance.floors[index].editPanel.transform.Find("FloorNumberField").gameObject.GetComponent<TMP_InputField>().text = FloorList.Instance.floors[index].level.ToString();
                        FloorList.Instance.floors[index].editPanel.transform.Find("FloorHeightField").gameObject.GetComponent<TMP_InputField>().text = FloorList.Instance.floors[index].height.ToString();
                        FloorList.Instance.floors[index].viewPanel.transform.Find("FloorNumberLabel").gameObject.GetComponent<TMP_Text>().text = "Floor number: " + FloorList.Instance.floors[index].level.ToString();
                        FloorList.Instance.floors[index].viewPanel.transform.Find("FloorHeightLabel").gameObject.GetComponent<TMP_Text>().text = "Floor height: " + FloorList.Instance.floors[index].height.ToString();

                        buildingIds.floorIds.Add(new FloorIds());
                        buildingIds.floorIds[index].floorId = floor.documents[0]._id;
                        buildingIds.floorIds[index].junctionIds = new List<string>();
                        buildingIds.floorIds[index].wallIds = new List<string>();
                        buildingIds.floorIds[index].doorIds = new List<DoorIds>();
                        buildingIds.floorIds[index].windowIds = new List<string>();
                        buildingIds.floorIds[index].itemCategoryIds = new List<ItemCategoryIds>();
                        buildingIds.floorIds[index].edgeIds = new List<string>();
                    }
                    else
                    {
                        if (index == 0)
                        {
                            if (floor.documents[0].map != null && floor.documents[0].map != "")
                            {
                                Task<byte[]> downloadTask = fileUploader.DownloadFileInChunksAsync(floor.documents[0].map);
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
                        }

                        QuestBuilding.Instance.floors.Add(new QuestBuilding.QuestFloor());
                        QuestBuilding.Instance.floors[index]._id = floor.documents[0]._id;
                        QuestBuilding.Instance.floors[index].position = new Vector3(floor.documents[0].positionX, 0, floor.documents[0].positionZ);
                        QuestBuilding.Instance.floors[index].rotation = new Quaternion(floor.documents[0].rotationX, floor.documents[0].rotationY, floor.documents[0].rotationZ, floor.documents[0].rotationW);
                        QuestBuilding.Instance.floors[index].anchorPosition = new Vector3(floor.documents[0].positionX, 1005, floor.documents[0].positionZ);
                        QuestBuilding.Instance.floors[index].anchorRotation = new Quaternion(floor.documents[0].rotationX, floor.documents[0].rotationY, floor.documents[0].rotationZ, floor.documents[0].rotationW);
                        QuestBuilding.Instance.floors[index].yEulerAngle = QuestBuilding.Instance.floors[index].rotation.eulerAngles.y;
                        QuestBuilding.Instance.floors[index].width = floor.documents[0].width;
                        QuestBuilding.Instance.floors[index].length = floor.documents[0].length;
                        QuestBuilding.Instance.floors[index].height = floor.documents[0].height;
                        QuestBuilding.Instance.floors[index].level = floor.documents[0].level;
                        QuestBuilding.Instance.floors[index].map = floor.documents[0].map;

                        if (index == 0)
                        {
                            MenuButtons.Instance.ground.transform.localScale = new Vector3(QuestBuilding.Instance.floors[index].width,
                                MenuButtons.Instance.ground.transform.localScale.y, QuestBuilding.Instance.floors[index].length);
                            MenuButtons.Instance.ground.transform.position = QuestBuilding.Instance.floors[index].position;
                            MenuButtons.Instance.ground.transform.rotation = QuestBuilding.Instance.floors[index].rotation;
                        }

                        QuestBuilding.Instance.floors[index].junctions = new List<QuestBuilding.QuestJunction>();
                        QuestBuilding.Instance.floors[index].walls = new List<QuestBuilding.QuestWall>();
                        QuestBuilding.Instance.floors[index].windows = new List<QuestBuilding.QuestWindow>();
                        QuestBuilding.Instance.floors[index].doors = new List<QuestBuilding.QuestDoor>();
                        QuestBuilding.Instance.floors[index].edges = new List<QuestBuilding.QuestEdge>();
                        QuestBuilding.Instance.floors[index].itemCategories = new List<QuestBuilding.QuestItemCategory>();
                        QuestBuilding.Instance.floors[index].journey = new List<GameObject>();

                        List<string> floors = new List<string>();
                        floors.Add(QuestBuilding.Instance.floors[index].level.ToString());
                        QuestBuilding.Instance.floorSelector.AddOptions(floors);
                    }

                    for (int i = 0; i < floor.documents[0].junctions; i++)
                    {
                        yield return StartCoroutine(GetJunction(url, i, floor.documents[0]._id, index, teacher, statistics));
                    }

                    for (int i = 0; i < floor.documents[0].walls; i++)
                    {
                        yield return StartCoroutine(GetWall(url, i, floor.documents[0]._id, index, teacher, statistics));
                    }

                    for (int i = 0; i < floor.documents[0].doors; i++)
                    {
                        yield return StartCoroutine(GetDoor(url, i, floor.documents[0]._id, index, teacher, statistics));
                    }

                    for (int i = 0; i < floor.documents[0].windows; i++)
                    {
                        yield return StartCoroutine(GetWindow(url, i, floor.documents[0]._id, index, teacher, statistics));
                    }

                    for (int i = 0; i < floor.documents[0].items; i++)
                    {
                        yield return StartCoroutine(GetItemCategory(url, i, floor.documents[0]._id, index, teacher, statistics));
                    }

                    for (int i = 0; i < floor.documents[0].edges; i++)
                    {
                        yield return StartCoroutine(GetEdge(url, i, floor.documents[0]._id, index, teacher, statistics));
                    }
                }
                else
                {
                    Floors floor = JsonUtility.FromJson<Floors>(webRequest.downloadHandler.text);

                    if (index == 0)
                    {
                        if (floor.documents[0].map != null && floor.documents[0].map != "")
                        {
                            Task<byte[]> downloadTask = fileUploader.DownloadFileInChunksAsync(floor.documents[0].map);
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
                    }

                    QuestBuilding.Instance.floors.Add(new QuestBuilding.QuestFloor());
                    QuestBuilding.Instance.floors[index]._id = floor.documents[0]._id;
                    QuestBuilding.Instance.floors[index].position = new Vector3(floor.documents[0].positionX, 0, floor.documents[0].positionZ);
                    QuestBuilding.Instance.floors[index].rotation = new Quaternion(floor.documents[0].rotationX, floor.documents[0].rotationY, floor.documents[0].rotationZ, floor.documents[0].rotationW);
                    QuestBuilding.Instance.floors[index].anchorPosition = new Vector3(floor.documents[0].positionX, 1005, floor.documents[0].positionZ);
                    QuestBuilding.Instance.floors[index].anchorRotation = new Quaternion(floor.documents[0].rotationX, floor.documents[0].rotationY, floor.documents[0].rotationZ, floor.documents[0].rotationW);
                    QuestBuilding.Instance.floors[index].yEulerAngle = QuestBuilding.Instance.floors[index].rotation.eulerAngles.y;
                    QuestBuilding.Instance.floors[index].width = floor.documents[0].width;
                    QuestBuilding.Instance.floors[index].length = floor.documents[0].length;
                    QuestBuilding.Instance.floors[index].height = floor.documents[0].height;
                    QuestBuilding.Instance.floors[index].level = floor.documents[0].level;
                    QuestBuilding.Instance.floors[index].map = floor.documents[0].map;

                    if (index == 0)
                    {
                        MenuButtons.Instance.ground.transform.localScale = new Vector3(QuestBuilding.Instance.floors[index].width,
                            MenuButtons.Instance.ground.transform.localScale.y, QuestBuilding.Instance.floors[index].length);
                        MenuButtons.Instance.ground.transform.position = QuestBuilding.Instance.floors[index].position;
                        MenuButtons.Instance.ground.transform.rotation = QuestBuilding.Instance.floors[index].rotation;
                    }

                    QuestBuilding.Instance.floors[index].junctions = new List<QuestBuilding.QuestJunction>();
                    QuestBuilding.Instance.floors[index].walls = new List<QuestBuilding.QuestWall>();
                    QuestBuilding.Instance.floors[index].windows = new List<QuestBuilding.QuestWindow>();
                    QuestBuilding.Instance.floors[index].doors = new List<QuestBuilding.QuestDoor>();
                    QuestBuilding.Instance.floors[index].edges = new List<QuestBuilding.QuestEdge>();
                    QuestBuilding.Instance.floors[index].itemCategories = new List<QuestBuilding.QuestItemCategory>();
                    QuestBuilding.Instance.floors[index].journey = new List<GameObject>();

                    List<string> floors = new List<string>();
                    floors.Add(QuestBuilding.Instance.floors[index].level.ToString());
                    QuestBuilding.Instance.floorSelector.AddOptions(floors);

                    for (int i = 0; i < floor.documents[0].junctions; i++)
                    {
                        yield return StartCoroutine(GetJunction(url, i, floor.documents[0]._id, index, teacher, true));
                    }

                    for (int i = 0; i < floor.documents[0].walls; i++)
                    {
                        yield return StartCoroutine(GetWall(url, i, floor.documents[0]._id, index, teacher, true));
                    }

                    for (int i = 0; i < floor.documents[0].windows; i++)
                    {
                        yield return StartCoroutine(GetWindow(url, i, floor.documents[0]._id, index, teacher, true));
                    }

                    for (int i = 0; i < floor.documents[0].doors; i++)
                    {
                        yield return StartCoroutine(GetDoor(url, i, floor.documents[0]._id, index, teacher, true));
                    }

                    for (int i = 0; i < floor.documents[0].items; i++)
                    {
                        yield return StartCoroutine(GetItemCategory(url, i, floor.documents[0]._id, index, teacher, true));
                    }

                    for (int i = 0; i < floor.documents[0].edges; i++)
                    {
                        yield return StartCoroutine(GetEdge(url, i, floor.documents[0]._id, index, teacher, true));
                    }
                }
            }
        }
    }

    public IEnumerator UpdateFloor(string url, string id, int currentFloor, Floor floor)
    {
        int value = 0;

        if (floor.mapPath != null && floor.mapPath != "")
        {
            UpdateFile(floor.mapPath, floor.map);
        }
        else
        {
            if (floor.map.height != 1 && floor.map.width != 1)
            {
                byte[] fileData = floor.map.EncodeToPNG();
                Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(fileData, floor.map.name);
                yield return new WaitUntil(() => uploadTask.IsCompleted);
                floor.mapPath = uploadTask.Result;
            }
        }

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Floors\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}, " +
            "\"update\": { \"$set\": {\"index\":" + currentFloor.ToString() + ",\"buildingId\":\"" + currentBuildingId + "\",\"positionX\":" + floor.mapPosition.x.ToString() + 
            ",\"positionY\": " + floor.mapPosition.y.ToString() + ",\"positionZ\": " + floor.mapPosition.z.ToString() + ",\"rotationX\": " + floor.mapRotation.x.ToString() + 
            ",\"rotationY\": " + floor.mapRotation.y.ToString() + ",\"rotationZ\": " + floor.mapRotation.z.ToString() + ",\"rotationW\": " + floor.mapRotation.w.ToString() + 
            ",\"width\": " + floor.dimensionWidth.ToString() + ",\"length\": " + floor.dimensionHeight.ToString() + ",\"level\": " + floor.level.ToString() + 
            ",\"height\": " + floor.height.ToString() + ",\"junctions\": " + floor.junctions.Count.ToString() + ",\"walls\": " + floor.walls.Count.ToString() + 
            ",\"doors\": " + floor.doors.Count.ToString() + ",\"windows\": " + floor.windows.Count.ToString() + ",\"items\": " + floor.items.Count.ToString() + 
            ",\"edges\": " + floor.edges.Count.ToString() + ",\"map\": \"" + floor.mapPath + "\"}}}";      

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
                List<string> updatedJunctions = new List<string>();
                List<string> updatedWalls = new List<string>();
                List<string> updatedDoors = new List<string>();
                List<string> updatedWindows = new List<string>();
                List<string> updatedItemCategories = new List<string>();
                List<string> updatedEdges = new List<string>();

                for (int i = 0; i < floor.junctions.Count; i++)
                {
                    if (floor.junctions[i]._id == "")
                    {
                        yield return StartCoroutine(AddJunction("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", id, floor.junctions[i], i));
                    }
                    else
                    {
                        yield return StartCoroutine(UpdateJunction(url, id, floor.junctions[i], i, floor.junctions[i]._id));
                        updatedJunctions.Add(floor.junctions[i]._id);
                    }
                }

                for (int j = 0; j < buildingIds.floorIds[currentFloor].junctionIds.Count; j++)
                {
                    bool found = false;

                    for (int k = 0; k < updatedJunctions.Count; k++)
                    {
                        if (updatedJunctions[k] == buildingIds.floorIds[currentFloor].junctionIds[j])
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found == false)
                    {
                        yield return StartCoroutine(DeleteJunction("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", buildingIds.floorIds[currentFloor].junctionIds[j]));
                    }
                }

                for (int i = 0; i < floor.walls.Count; i++)
                {
                    if (floor.walls[i]._id == "")
                    {
                        yield return StartCoroutine(AddWall("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", id, floor.walls[i], i));
                    }
                    else
                    {
                        yield return StartCoroutine(UpdateWall(url, id, floor.walls[i], i, floor.walls[i]._id));
                        updatedWalls.Add(floor.walls[i]._id);
                    }
                }

                for (int j = 0; j < buildingIds.floorIds[currentFloor].wallIds.Count; j++)
                {
                    bool found = false;

                    for (int k = 0; k < updatedWalls.Count; k++)
                    {
                        if (updatedWalls[k] == buildingIds.floorIds[currentFloor].wallIds[j])
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found == false)
                    {
                        yield return StartCoroutine(DeleteWall("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", buildingIds.floorIds[currentFloor].wallIds[j]));
                    }
                }

                for (int i = 0; i < floor.doors.Count; i++)
                {
                    if (floor.doors[i]._id == "")
                    {
                        yield return StartCoroutine(AddDoor("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", id, floor.doors[i], i));
                    }
                    else
                    {
                        yield return StartCoroutine(UpdateDoor(url, id, floor.doors[i], i, buildingIds.floorIds[currentFloor].doorIds[i].audioId, buildingIds.floorIds[currentFloor].doorIds[i].videoId,
                                    buildingIds.floorIds[currentFloor].doorIds[i].imageIds, buildingIds.floorIds[currentFloor].doorIds[i].objIds, buildingIds.floorIds[currentFloor].doorIds[i].mtlIds,
                                    buildingIds.floorIds[currentFloor].doorIds[i].textureIds, buildingIds.floorIds[currentFloor].doorIds[i].textureInfoIds));
                        updatedDoors.Add(floor.doors[i]._id);
                    }
                }

                for (int j = 0; j < buildingIds.floorIds[currentFloor].doorIds.Count; j++)
                {
                    bool found = false;

                    for (int k = 0; k < updatedDoors.Count; k++)
                    {
                        if (updatedDoors[k] == buildingIds.floorIds[currentFloor].doorIds[j].doorId)
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found == false)
                    {
                        // TODO delete door content
                        yield return StartCoroutine(DeleteDoor("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", buildingIds.floorIds[currentFloor].doorIds[j]));
                    }
                }

                for (int i = 0; i < floor.windows.Count; i++)
                {
                    if (floor.windows[i]._id == "")
                    {
                        yield return StartCoroutine(AddWindow("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", id, floor.windows[i], i));
                    }
                    else
                    {
                        yield return StartCoroutine(UpdateWindow(url, id, floor.windows[i], i, floor.windows[i]._id));
                        updatedWindows.Add(floor.windows[i]._id);
                    }
                }

                for (int j = 0; j < buildingIds.floorIds[currentFloor].windowIds.Count; j++)
                {
                    bool found = false;

                    for (int k = 0; k < updatedWindows.Count; k++)
                    {
                        if (updatedWindows[k] == buildingIds.floorIds[currentFloor].windowIds[j])
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found == false)
                    {
                        yield return StartCoroutine(DeleteWindow("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", buildingIds.floorIds[currentFloor].windowIds[j]));
                    }
                }

                for (int i = 0; i < floor.items.Count; i++)
                {
                    if (floor.items[i]._id == "")
                    {
                        yield return StartCoroutine(AddItemCategory("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", id, floor.items[i], i));
                    }
                    else
                    {
                        yield return StartCoroutine(UpdateItemCategory(url, id, floor.items[i], i, floor.items[i]._id, currentFloor));
                        updatedItemCategories.Add(floor.items[i]._id);
                    }
                }

                for (int j = 0; j < buildingIds.floorIds[currentFloor].itemCategoryIds.Count; j++)
                {
                    bool found = false;

                    for (int k = 0; k < updatedItemCategories.Count; k++)
                    {
                        if (updatedItemCategories[k] == buildingIds.floorIds[currentFloor].itemCategoryIds[j].itemCategoryId)
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found == false)
                    {
                        yield return StartCoroutine(DeleteItemCategory("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", buildingIds.floorIds[currentFloor].itemCategoryIds[j]));
                    }
                }

                for (int i = 0; i < floor.edges.Count; i++)
                {
                    if (floor.edges[i]._id == "")
                    {
                        yield return StartCoroutine(AddEdge("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", id, floor.edges[i], i));
                    }
                    else
                    {
                        yield return StartCoroutine(UpdateEdge(url, id, floor.edges[i], i, floor.edges[i]._id));
                        updatedEdges.Add(floor.edges[i]._id);
                    }
                }

                for (int j = 0; j < buildingIds.floorIds[currentFloor].edgeIds.Count; j++)
                {
                    bool found = false;

                    for (int k = 0; k < updatedEdges.Count; k++)
                    {
                        if (updatedEdges[k] == buildingIds.floorIds[currentFloor].edgeIds[j])
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found == false)
                    {
                        yield return StartCoroutine(DeleteEdge("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", buildingIds.floorIds[currentFloor].edgeIds[j]));
                    }
                }
                //for (int i = 0; i < floor.edges.Count; i++)
                //{
                //    StartCoroutine(AddEdge(url, id.insertedId, FloorList.Instance.floors[currentFloor].edges[i], i));
                //}
            }
        }
    }

    public IEnumerator DeleteFloor(string url, Floor floor, bool update)
    {
        DeleteFile(floor.mapPath);
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Floors\",\"filter\": {\"_id\": {\"$oid\":\"" + floor.id + "\"}}}";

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
                for (int i = 0; i < floor.junctions.Count; i++)
                {
                    yield return StartCoroutine(DeleteJunction("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", floor.junctions[i]._id));
                }

                for (int i = 0; i < floor.walls.Count; i++)
                {
                    yield return StartCoroutine(DeleteWall("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", floor.walls[i]._id));
                }

                for (int i = 0; i < floor.doors.Count; i++)
                {
                    DoorIds doorId = new DoorIds();
                    doorId.doorId = floor.doors[i]._id;
                    doorId.audioId = floor.doors[i].info.audio;
                    doorId.videoId = floor.doors[i].info.video;
                    doorId.imageIds = floor.doors[i].info.imageIds;
                    doorId.objIds = floor.doors[i].info.objIds;
                    doorId.mtlIds = floor.doors[i].info.mtlIds;
                    doorId.textureInfoIds = floor.doors[i].info.pngInfoIds;
                    doorId.textureIds = floor.doors[i].info.pngIds;

                    yield return StartCoroutine(DeleteDoor("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", doorId));
                }

                for (int i = 0; i < floor.windows.Count; i++)
                {
                    yield return StartCoroutine(DeleteWindow("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", floor.windows[i]._id));
                }

                for (int i = 0; i < floor.items.Count; i++)
                {
                    List<ItemIds> itemIds = new List<ItemIds>();

                    for (int j = 0; j < floor.items[i].items.Count; j++)
                    {
                        ItemIds itemId = new ItemIds();
                        itemId.itemId = floor.items[i].items[j]._id;
                        itemId.audioId = floor.items[i].items[j].info.audio;
                        itemId.videoId = floor.items[i].items[j].info.video;
                        itemId.imageIds = floor.items[i].items[j].info.imageIds;
                        itemId.objIds = floor.items[i].items[j].info.objIds;
                        itemId.mtlIds = floor.items[i].items[j].info.mtlIds;
                        itemId.textureInfoIds = floor.items[i].items[j].info.pngInfoIds;
                        itemId.textureIds = floor.items[i].items[j].info.pngIds;
                        itemIds.Add(itemId);
                    }

                    ItemCategoryIds itemCategoryId = new ItemCategoryIds();
                    itemCategoryId.itemCategoryId = floor.items[i]._id;
                    itemCategoryId.itemIds = itemIds;
                    
                    yield return StartCoroutine(DeleteItemCategory("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", itemCategoryId));
                }

                if (update == true)
                {
                    FloorList.Instance.ClearFloors();
                    ApplicationManager.Instance.graph.DestroyGraph();
                    ApplicationManager.Instance.graph.graphList.Clear();
                    ApplicationManager.Instance.graph.nodeNumber = 0;

                    FloorList.Instance.ResetGroundFloor();
                }

                for (int i = 0; i < floor.edges.Count; i++)
                {
                    yield return StartCoroutine(DeleteEdge("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", floor.edges[i]._id));
                }
            }
        }
    }

    public IEnumerator AddJunction(string url, string floorId, Junction junction, int index)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Junctions\",\"document\": {\"index\": " + index.ToString() + ",\"floorId\": \"" + floorId +
            "\",\"positionX\": " + junction.position.x.ToString() + ",\"positionY\": " + junction.position.y.ToString() + ",\"rotationAngle\": " + junction.rotationAngle.ToString() +
            ",\"isLink\": \"" + junction.isLink.ToString() + "\"}}";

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

    public IEnumerator GetJunction(string url, int index, string floorId, int floor, bool teacher, bool statistics)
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

            if (webRequest.isNetworkError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                if (teacher == false)
                {
                    if (statistics == false)
                    {
                        Junctions junctions = JsonUtility.FromJson<Junctions>(webRequest.downloadHandler.text);

                        if (junctions.documents.Count > 0)
                        {
                            buildingIds.floorIds[floor].junctionIds.Add(junctions.documents[0]._id);
                            new Junction(new Vector2(junctions.documents[0].positionX, junctions.documents[0].positionY), junctions.documents[0].rotationAngle, junctions.documents[0]._id, true, bool.Parse(junctions.documents[0].isLink));
                        }
                    }
                    else
                    {
                        Junctions junctions = JsonUtility.FromJson<Junctions>(webRequest.downloadHandler.text);

                        QuestBuilding.QuestJunction junction = new QuestBuilding.QuestJunction();
                        junction.position = new Vector2(junctions.documents[0].positionX, junctions.documents[0].positionY);
                        junction.rotationAngle = junctions.documents[0].rotationAngle;

                        junction.gameObject = Instantiate(QuestBuilding.Instance.junctionPrefab);
                        junction.gameObject.GetComponent<CapsuleCollider>().enabled = true;
                        junction.gameObject.GetComponent<MeshRenderer>().material = QuestBuilding.Instance.buildingNormalMaterial;
                        junction.gameObject.transform.position = new Vector3(junctions.documents[0].positionX, MenuButtons.Instance.ground.transform.position.y + 1, junctions.documents[0].positionY);
                        junction.gameObject.transform.Rotate(Vector3.up, junctions.documents[0].rotationAngle);
                        junction.gameObject.transform.localScale = new Vector3(0.5f, 1.5f, 0.5f);
                        junction.gameObject.transform.SetParent(MenuButtons.Instance.building.transform);

                        if (floor != 0)
                        {
                            junction.gameObject.SetActive(false);
                        }

                        QuestBuilding.Instance.floors[floor].junctions.Add(junction);
                    }
                }
                else
                {
                    Junctions junctions = JsonUtility.FromJson<Junctions>(webRequest.downloadHandler.text);

                    QuestBuilding.QuestJunction junction = new QuestBuilding.QuestJunction();
                    junction.position = new Vector2(junctions.documents[0].positionX, junctions.documents[0].positionY);
                    junction.rotationAngle = junctions.documents[0].rotationAngle;

                    junction.gameObject = Instantiate(QuestBuilding.Instance.junctionPrefab);
                    junction.gameObject.GetComponent<CapsuleCollider>().enabled = true;
                    junction.gameObject.GetComponent<MeshRenderer>().material = QuestBuilding.Instance.buildingNormalMaterial;
                    junction.gameObject.transform.position = new Vector3(junctions.documents[0].positionX, MenuButtons.Instance.ground.transform.position.y + 1, junctions.documents[0].positionY);
                    junction.gameObject.transform.Rotate(Vector3.up, junctions.documents[0].rotationAngle);
                    junction.gameObject.transform.localScale = new Vector3(0.5f, 1.5f, 0.5f);
                    junction.gameObject.transform.SetParent(MenuButtons.Instance.building.transform);

                    if (floor != 0)
                    {
                        junction.gameObject.SetActive(false);
                    }

                    QuestBuilding.Instance.floors[floor].junctions.Add(junction);
                }
            }
        }
    }

    public IEnumerator UpdateJunction(string url, string floorId, Junction junction, int index, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Junctions\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}, \"update\": {\"$set\": {\"index\": " + 
            index.ToString() + ",\"floorId\": \"" + floorId + "\",\"positionX\": " + junction.position.x.ToString() + ",\"positionY\": " + junction.position.y.ToString() + 
            ",\"rotationAngle\": " + junction.rotationAngle.ToString() + ",\"isLink\": \"" + junction.isLink.ToString() + "\"}}}";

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

    public IEnumerator DeleteJunction(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Junctions\",\"filter\": {\"_id\": {\"$oid\":\"" + id + "\"}}}";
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
        }
    }

    public IEnumerator AddWall(string url, string floorId, Wall wall, int index)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Walls\",\"document\": {\"index\": " + index.ToString() + ",\"floorId\": \"" + floorId +
            "\",\"junctionOne\": " + wall.junctionOne.id.ToString() + ",\"junctionTwo\": " + wall.junctionTwo.id.ToString() + "}}";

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

    public IEnumerator GetWall(string url, int index, string floorId, int floor, bool teacher, bool statistics)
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

            if (webRequest.isNetworkError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                if (teacher == false)
                {
                    if (statistics == false)
                    {
                        Walls walls = JsonUtility.FromJson<Walls>(webRequest.downloadHandler.text);

                        buildingIds.floorIds[floor].wallIds.Add(walls.documents[0]._id);
                        new Wall(ApplicationManager.Instance.junctions[walls.documents[0].junctionOne], ApplicationManager.Instance.junctions[walls.documents[0].junctionTwo], walls.documents[0]._id, true);
                    }
                    else
                    {
                        Walls walls = JsonUtility.FromJson<Walls>(webRequest.downloadHandler.text);

                        QuestBuilding.QuestWall wall = new QuestBuilding.QuestWall();
                        wall.junctionOne = walls.documents[0].junctionOne;
                        wall.junctionTwo = walls.documents[0].junctionTwo;

                        wall.gameObject = Instantiate(QuestBuilding.Instance.wallPrefab);
                        wall.gameObject.GetComponent<BoxCollider>().enabled = true;
                        wall.gameObject.GetComponent<MeshRenderer>().material = QuestBuilding.Instance.buildingNormalMaterial;
                        wall.gameObject.transform.position = new Vector3(QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.x
                            + (QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionTwo].position.x
                            - QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.x) / 2,
                            MenuButtons.Instance.ground.transform.position.y + 1,
                            QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.y
                            + (QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionTwo].position.y
                            - QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.y) / 2);
                        wall.gameObject.transform.LookAt(new Vector3(QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.x,
                            wall.gameObject.transform.position.y, QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.y));
                        wall.gameObject.transform.localScale = new Vector3(0.5f, 3,
                            Vector2.Distance(QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionTwo].position,
                            QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position));
                        wall.gameObject.transform.SetParent(MenuButtons.Instance.building.transform);

                        if (floor != 0)
                        {
                            wall.gameObject.SetActive(false);
                        }

                        QuestBuilding.Instance.floors[floor].walls.Add(wall);
                    }
                }
                else
                {
                    Walls walls = JsonUtility.FromJson<Walls>(webRequest.downloadHandler.text);

                    QuestBuilding.QuestWall wall = new QuestBuilding.QuestWall();
                    wall.junctionOne = walls.documents[0].junctionOne;
                    wall.junctionTwo = walls.documents[0].junctionTwo;

                    wall.gameObject = Instantiate(QuestBuilding.Instance.wallPrefab);
                    wall.gameObject.GetComponent<BoxCollider>().enabled = true;
                    wall.gameObject.GetComponent<MeshRenderer>().material = QuestBuilding.Instance.buildingNormalMaterial;
                    wall.gameObject.transform.position = new Vector3(QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.x
                        + (QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionTwo].position.x
                        - QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.x) / 2,
                        MenuButtons.Instance.ground.transform.position.y + 1,
                        QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.y
                        + (QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionTwo].position.y
                        - QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.y) / 2);
                    wall.gameObject.transform.LookAt(new Vector3(QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.x,
                        wall.gameObject.transform.position.y, QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position.y));
                    wall.gameObject.transform.localScale = new Vector3(0.5f, 3,
                        Vector2.Distance(QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionTwo].position,
                        QuestBuilding.Instance.floors[floor].junctions[walls.documents[0].junctionOne].position));
                    wall.gameObject.transform.SetParent(MenuButtons.Instance.building.transform);

                    if (floor != 0)
                    {
                        wall.gameObject.SetActive(false);
                    }

                    QuestBuilding.Instance.floors[floor].walls.Add(wall);
                }
            }
        }
    }

    public IEnumerator UpdateWall(string url, string floorId, Wall wall, int index, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Walls\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}, \"update\": {\"$set\": {\"index\": " +
            index.ToString() + ",\"floorId\": \"" + floorId + "\",\"junctionOne\": " + wall.junctionOne.id.ToString() + ",\"junctionTwo\": " + wall.junctionTwo.id.ToString() + "}}}";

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

    public IEnumerator DeleteWall(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Walls\",\"filter\": {\"_id\": {\"$oid\":\"" + id + "\"}}}";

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

    public IEnumerator AddDoor(string url, string floorId, Door door, int index)
    {
        if (door.info.audio != "")
        {
            byte[] audio = File.ReadAllBytes(door.info.audio);
            Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(audio, door.info.audio.Split("\\")[door.info.audio.Split("\\").Length - 1]);
            yield return new WaitUntil(() => uploadTask.IsCompleted);
            door.info.audio = uploadTask.Result;
        }

        if (door.info.video != "")
        {
            byte[] video = File.ReadAllBytes(door.info.video);
            Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(video, door.info.video.Split("\\")[door.info.video.Split("\\").Length - 1]);
            yield return new WaitUntil(() => uploadTask.IsCompleted);
            door.info.video = uploadTask.Result;
        }

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Doors\",\"document\": {\"index\": " + index.ToString() + ",\"floorId\": \"" + floorId +
            "\",\"positionX\": " + door.position.x.ToString() + ",\"positionY\": " + door.position.y.ToString() + ",\"rotationAngle\": " + door.rotationAngle.ToString() +
            ",\"width\": " + door.width.ToString() + ",\"floor\": " + door.floor + ",\"title\": \"" + door.info.title + "\",\"description\": \"" + door.info.description +
            "\",\"audio\": \"" + door.info.audio + "\",\"image\": " + door.info.images.Count.ToString() + ",\"video\": \"" + door.info.video + "\",\"obj\": " + door.info.obj.Count.ToString() +
            ",\"mtl\": " + door.info.mtl.Count.ToString() + ",\"png\": " + door.info.png.Count.ToString() + "}}";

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

                for (int i = 0; i < door.info.images.Count; i++)
                {
                    if (door.info.images[i] != "")
                    {
                        byte[] image = File.ReadAllBytes(door.info.images[i]);
                        Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(image, door.info.images[i].Split("\\")[door.info.images[i].Split("\\").Length - 1]);
                        yield return new WaitUntil(() => uploadTask.IsCompleted);
                        door.info.images[i] = uploadTask.Result;
                        yield return StartCoroutine(AddFileId(url, door.info.images[i], id.insertedId, i, 0));
                    }
                }

                for (int i = 0; i < door.info.obj.Count; i++)
                {
                    if (door.info.obj[i] != "")
                    {
                        byte[] obj = File.ReadAllBytes(door.info.obj[i]);
                        Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(obj, door.info.obj[i].Split("\\")[door.info.obj[i].Split("\\").Length - 1]);
                        yield return new WaitUntil(() => uploadTask.IsCompleted);
                        door.info.obj[i] = uploadTask.Result;
                        yield return StartCoroutine(AddFileId(url, door.info.obj[i], id.insertedId, i, 1));
                    }
                }

                for (int i = 0; i < door.info.mtl.Count; i++)
                {
                    if (door.info.mtl[i] != "")
                    {
                        byte[] mtl = File.ReadAllBytes(door.info.mtl[i]);
                        Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(mtl, door.info.mtl[i].Split("\\")[door.info.mtl[i].Split("\\").Length - 1]);
                        yield return new WaitUntil(() => uploadTask.IsCompleted);
                        door.info.mtl[i] = uploadTask.Result;
                        yield return StartCoroutine(AddFileId(url, door.info.mtl[i], id.insertedId, i, 2));
                    }
                }

                for (int i = 0; i < door.info.png.Count; i++)
                {
                    yield return StartCoroutine(SaveTextureInfo(url, id.insertedId, door.info, i));
                }
            }
        }
    }

    public IEnumerator GetDoor(string url, int index, string floorId, int floor, bool teacher, bool statistics)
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

            if (webRequest.isNetworkError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                if (teacher == false)
                {
                    if (statistics == false)
                    {
                        Doors door = JsonUtility.FromJson<Doors>(webRequest.downloadHandler.text);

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

                        for (int i = 0; i < door.documents[0].image; i++)
                        {
                            yield return StartCoroutine(GetImageId(url, i, door.documents[0]._id, 0, floor, index, -1, true));
                        }

                        for (int i = 0; i < door.documents[0].obj; i++)
                        {
                            yield return StartCoroutine(GetImageId(url, i, door.documents[0]._id, 1, floor, index, -1, true));
                        }

                        for (int i = 0; i < door.documents[0].mtl; i++)
                        {
                            yield return StartCoroutine(GetImageId(url, i, door.documents[0]._id, 2, floor, index, -1, true));
                        }

                        for (int i = 0; i < door.documents[0].png; i++)
                        {
                            yield return StartCoroutine(GetTextureInfo(url, i, door.documents[0]._id, floor, index, -1, true));
                        }

                        new Door(new Vector2(door.documents[0].positionX, door.documents[0].positionY), door.documents[0].rotationAngle, door.documents[0].width,
                            door.documents[0].floor, true, door.documents[0].title, door.documents[0].description, door.documents[0].audio, buildingIds.floorIds[floor].doorIds[index].imageIds,
                            door.documents[0].video, buildingIds.floorIds[floor].doorIds[index].objIds, buildingIds.floorIds[floor].doorIds[index].mtlIds,
                            buildingIds.floorIds[floor].doorIds[index].textureInfoIds, buildingIds.floorIds[floor].doorIds[index].textureIds, door.documents[0]._id);
                    }
                    else
                    {
                        Doors door = JsonUtility.FromJson<Doors>(webRequest.downloadHandler.text);

                        QuestBuilding.QuestDoor node = new QuestBuilding.QuestDoor();
                        node.position = new Vector2(door.documents[0].positionX, door.documents[0].positionY);
                        node.rotationAngle = door.documents[0].rotationAngle;
                        node.width = door.documents[0].width;
                        node.floor = int.Parse(door.documents[0].floor);

                        node.gameObject = Instantiate(QuestBuilding.Instance.doorPrefab);
                        node.gameObject.GetComponent<BoxCollider>().enabled = true;
                        node.gameObject.transform.GetChild(0).GetComponent<MeshRenderer>().material = QuestBuilding.Instance.doorNormalMaterial;
                        node.gameObject.transform.GetChild(1).GetComponent<MeshRenderer>().material = QuestBuilding.Instance.buildingNormalMaterial;
                        node.gameObject.transform.position = new Vector3(door.documents[0].positionX, MenuButtons.Instance.ground.transform.position.y + 1, door.documents[0].positionY);
                        node.gameObject.transform.Rotate(Vector3.up, door.documents[0].rotationAngle);
                        node.gameObject.transform.localScale = new Vector3(node.gameObject.transform.localScale.x, 3, door.documents[0].width);
                        node.gameObject.transform.SetParent(MenuButtons.Instance.building.transform);

                        if (floor != 0)
                        {
                            node.gameObject.SetActive(false);
                        }

                        QuestBuilding.Instance.floors[floor].doors.Add(node);
                    }
                }
                else
                {
                    Doors door = JsonUtility.FromJson<Doors>(webRequest.downloadHandler.text);

                    QuestBuilding.QuestDoor node = new QuestBuilding.QuestDoor();
                    node.position = new Vector2(door.documents[0].positionX, door.documents[0].positionY);
                    node.rotationAngle = door.documents[0].rotationAngle;
                    node.width = door.documents[0].width;
                    node.floor = int.Parse(door.documents[0].floor);

                    node.gameObject = Instantiate(QuestBuilding.Instance.doorPrefab);
                    node.gameObject.GetComponent<BoxCollider>().enabled = true;
                    node.gameObject.transform.GetChild(0).GetComponent<MeshRenderer>().material = QuestBuilding.Instance.doorNormalMaterial;
                    node.gameObject.transform.GetChild(1).GetComponent<MeshRenderer>().material = QuestBuilding.Instance.buildingNormalMaterial;
                    node.gameObject.transform.position = new Vector3(door.documents[0].positionX, MenuButtons.Instance.ground.transform.position.y + 1, door.documents[0].positionY);
                    node.gameObject.transform.Rotate(Vector3.up, door.documents[0].rotationAngle);
                    node.gameObject.transform.localScale = new Vector3(node.gameObject.transform.localScale.x, 3, door.documents[0].width);
                    node.gameObject.transform.SetParent(MenuButtons.Instance.building.transform);

                    if (floor != 0)
                    {
                        node.gameObject.SetActive(false);
                    }

                    QuestBuilding.Instance.floors[floor].doors.Add(node);
                }
            }
        }
    }

    public IEnumerator UpdateData(List<string> data, List<string> initialIds, List<string> ids, string id, int type)
    {
        List<string> originalIds = new List<string>(initialIds.Count);

        initialIds.ForEach((item) =>
        {
            originalIds.Add(new string(item));
        });

        for (int i = 0; i < data.Count; i++)
        {
            bool toAdd = true;

            for (int j = 0; j < initialIds.Count; j++)
            {
                if (ids[i] == initialIds[j])
                {
                    if (data[i] != "")
                    {
                        ObjectId value;

                        if (!ObjectId.TryParse(data[i], out value))
                        {
                            byte[] file = File.ReadAllBytes(data[i]);
                            Task<string> updateTask = fileUploader.UpdateFileAsync(initialIds[j], file, data[i].Split("\\")[data[i].Split("\\").Length - 1]);
                            yield return new WaitUntil(() => updateTask.IsCompleted);
                            data[i] = updateTask.Result;
                        }
                    }

                    originalIds.Remove(initialIds[j]);
                    toAdd = false;
                    break;
                }
            }

            if (toAdd == true)
            {
                ObjectId value;

                if (!ObjectId.TryParse(data[i], out value))
                {
                    byte[] file = File.ReadAllBytes(data[i]);
                    Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(file, data[i].Split("\\")[data[i].Split("\\").Length - 1]);
                    yield return new WaitUntil(() => uploadTask.IsCompleted);
                    data[i] = uploadTask.Result;
                    yield return StartCoroutine(AddFileId("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", data[i], id, i, type));

                    for (int j = i + 1; j < initialIds.Count; j++)
                    {
                        yield return StartCoroutine(UpdateFileId("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updatetOne", initialIds[j], j + 1));
                    }
                }
            }
        }

        for (int i = 0; i < originalIds.Count; i++)
        {
            Task<bool> deleteTask = fileUploader.DeleteFileAsync(originalIds[i]);
            yield return new WaitUntil(() => deleteTask.IsCompleted);
            yield return StartCoroutine(DeleteFileId("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", originalIds[i]));

            for (int j = i + 1; j < initialIds.Count; j++)
            {
                yield return StartCoroutine(UpdateFileId("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", initialIds[j], j - 1));
            }
        }
    }

    public IEnumerator UpdateDoor(string url, string floorId, Door door, int index,  string audioId, string videoId, List<string> imagesId, List<string> objId, List<string> mtlId, 
        List<List<string>> textureInfo, List<string> textures)
    {
        if (door.info.audio != "")
        {
            if (audioId != "")
            {
                ObjectId value;

                if (!ObjectId.TryParse(door.info.audio, out value))
                {
                    byte[] audio = File.ReadAllBytes(door.info.audio);
                    Task<string> updateTask = fileUploader.UpdateFileAsync(audioId, audio, door.info.audio.Split("\\")[door.info.audio.Split("\\").Length - 1]);
                    yield return new WaitUntil(() => updateTask.IsCompleted);
                    door.info.audio = updateTask.Result;
                }
            }
            else
            {
                byte[] audio = File.ReadAllBytes(door.info.audio);
                Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(audio, door.info.audio.Split("\\")[door.info.audio.Split("\\").Length - 1]);
                yield return new WaitUntil(() => uploadTask.IsCompleted);
                door.info.audio = uploadTask.Result;
            }
        }
        else
        {
            if (audioId != "")
            {
                Task<bool> deleteTask = fileUploader.DeleteFileAsync(audioId);
                yield return new WaitUntil(() => deleteTask.IsCompleted);
            }
        }

        if (door.info.video != "")
        {
            if (videoId != "")
            {
                ObjectId value;

                if (!ObjectId.TryParse(door.info.video, out value))
                { 
                    byte[] video = File.ReadAllBytes(door.info.video);
                    Task<string> updateTask = fileUploader.UpdateFileAsync(videoId, video, door.info.video.Split("\\")[door.info.video.Split("\\").Length - 1]);
                    yield return new WaitUntil(() => updateTask.IsCompleted);
                    door.info.video = updateTask.Result;
                }
            }
            else
            {
                byte[] video = File.ReadAllBytes(door.info.video);
                Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(video, door.info.video.Split("\\")[door.info.video.Split("\\").Length - 1]);
                yield return new WaitUntil(() => uploadTask.IsCompleted);
                door.info.video = uploadTask.Result;
            }
        }
        else
        {
            if (videoId != "")
            {
                Task<bool> deleteTask = fileUploader.DeleteFileAsync(videoId);
                yield return new WaitUntil(() => deleteTask.IsCompleted);
            }
        }

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Doors\",\"filter\": {\"_id\": { \"$oid\": \"" + door._id + 
            "\"}}, \"update\": {\"$set\": {\"index\": " + index.ToString() + ",\"floorId\": \"" + floorId + "\",\"positionX\": " + door.position.x.ToString() + 
            ",\"positionY\": " + door.position.y.ToString() + ",\"rotationAngle\": " + door.rotationAngle.ToString() + ",\"width\": " + door.width.ToString() + 
            ",\"floor\": " + door.floor + ",\"title\": \"" + door.info.title + "\",\"description\": \"" + door.info.description + 
            "\",\"audio\": \"" + door.info.audio + "\",\"image\": " + door.info.images.Count.ToString() + ",\"video\": \"" + door.info.video + 
            "\",\"obj\": " + door.info.obj.Count.ToString() + ",\"mtl\": " + door.info.mtl.Count.ToString() + ",\"png\": " + door.info.png.Count.ToString() + "}}}";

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
                yield return StartCoroutine(UpdateData(door.info.images, imagesId, door.info.imageIds, door._id, 0));
                yield return StartCoroutine(UpdateData(door.info.obj, objId, door.info.objIds, door._id, 1));
                yield return StartCoroutine(UpdateData(door.info.mtl, mtlId, door.info.mtlIds, door._id, 2));

               
                List<string> originalIds = new List<string>(textures.Count);

                textures.ForEach((item) =>
                {
                    originalIds.Add(new string(item));
                });

                for (int i = 0; i < door.info.pngInfo.Count; i++)
                {
                    bool toAdd = true;

                    for (int j = 0; j < textures.Count; j++)
                    {
                        if (door.info.pngInfoIds[i] == textures[j])
                        {
                            if (door.info.pngInfo[i] != "")
                            {
                                ObjectId value;

                                if (!ObjectId.TryParse(door.info.pngInfo[i], out value))
                                {
                                    yield return StartCoroutine(UpdateTextureInfo(url, door.info.pngInfo[i], door._id, door.info, i));
                                }
                            }

                            originalIds.Remove(textures[j]);
                            toAdd = false;
                            break;
                        }
                    }

                    if (toAdd == true)
                    {
                        yield return StartCoroutine(SaveTextureInfo("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", door._id, door.info, i));

                        for (int j = i + 1; j < textures.Count; j++)
                        {
                            yield return StartCoroutine(UpdateTextureInfo(url, door.info.pngInfo[j], door._id, door.info, j + 1));
                        }
                    }
                }

                for (int i = 0; i < originalIds.Count; i++)
                {
                    yield return StartCoroutine(DeleteTextureInfo("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", originalIds[i]));
                        
                    for (int j = i + 1; j < textures.Count; j++)
                    {
                        yield return StartCoroutine(UpdateTextureInfo("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", textures[j], door._id, door.info, j - 1));
                    }
                }
            }

            for (int i = 0; i < door.info.png.Count; i++)
            {
                bool found = false;

                for (int j = 0; j < textureInfo.Count; j++)
                {
                    for (int ii = 0; ii < door.info.png[i].Count; ii++)
                    {
                        for (int jj = 0; jj < textureInfo.Count; jj++)
                        {
                            if (door.info.png[i][ii] == textureInfo[j][jj])
                            {
                                found = true;
                                break;
                            }
                        }

                        if (found == true)
                        {
                            break;
                        }
                    }

                    if (found == true)
                    {
                        yield return StartCoroutine(UpdateData(door.info.png[i], textureInfo[j], door.info.pngIds[i], door._id, 3 + i));
                        break;
                    }
                }
            }
        }
    }

    public IEnumerator DeleteDoor(string url, DoorIds door)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Doors\",\"filter\": {\"_id\": {\"$oid\":\"" + door.doorId + "\"}}}";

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
                if (door.audioId != "")
                {
                    Task<bool> deleteTask = fileUploader.DeleteFileAsync(door.audioId);
                    yield return new WaitUntil(() => deleteTask.IsCompleted);
                }

                if (door.videoId != "")
                {
                    Task<bool> deleteTask = fileUploader.DeleteFileAsync(door.videoId);
                    yield return new WaitUntil(() => deleteTask.IsCompleted);
                }

                for (int i = 0; i <door.imageIds.Count; i++)
                {
                    if (door.imageIds[i] != "")
                    {
                        Task<bool> deleteTask = fileUploader.DeleteFileAsync(door.imageIds[i]);
                        yield return new WaitUntil(() => deleteTask.IsCompleted);
                    }
                }

                for (int i = 0; i < door.objIds.Count; i++)
                {
                    if (door.objIds[i] != "")
                    {
                        Task<bool> deleteTask = fileUploader.DeleteFileAsync(door.objIds[i]);
                        yield return new WaitUntil(() => deleteTask.IsCompleted);
                    }
                }

                for (int i = 0; i < door.mtlIds.Count; i++)
                {
                    if (door.mtlIds[i] != "")
                    {
                        Task<bool> deleteTask = fileUploader.DeleteFileAsync(door.mtlIds[i]);
                        yield return new WaitUntil(() => deleteTask.IsCompleted);
                    }
                }

                for (int i = 0; i < door.textureInfoIds.Count; i++)
                {
                    yield return StartCoroutine(DeleteTextureInfo("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", door.textureInfoIds[i]));
                }

                for (int i = 0; i < door.textureIds.Count; i++)
                {
                    for (int j = 0; j < door.textureIds[i].Count; j++)
                    {
                        Task<bool> deleteTask = fileUploader.DeleteFileAsync(door.textureIds[i][j]);
                        yield return new WaitUntil(() => deleteTask.IsCompleted);
                    }
                }
            }
        }
    }

    public IEnumerator AddWindow(string url, string floorId, Window window, int index)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Windows\",\"document\": {\"index\": " + index.ToString() + ",\"floorId\": \"" + floorId +
            "\",\"positionX\": " + window.position.x.ToString() + ",\"positionY\": " + window.position.y.ToString() + ",\"rotationAngle\": " + window.rotationAngle.ToString() +
            ",\"width\": " + window.width.ToString() + "}}";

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

    public IEnumerator GetWindow(string url, int index, string floorId, int floor, bool teacher, bool statistics)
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

            if (webRequest.isNetworkError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                if (teacher == false)
                {
                    if (statistics == false)
                    {
                        Windows windows = JsonUtility.FromJson<Windows>(webRequest.downloadHandler.text);
                        buildingIds.floorIds[floor].windowIds.Add(windows.documents[0]._id);
                        new Window(new Vector2(windows.documents[0].positionX, windows.documents[0].positionY), windows.documents[0].rotationAngle, windows.documents[0].width, windows.documents[0]._id, true);
                    }
                    else
                    {
                        Windows windows = JsonUtility.FromJson<Windows>(webRequest.downloadHandler.text);

                        QuestBuilding.QuestWindow window = new QuestBuilding.QuestWindow();
                        window.position = new Vector2(windows.documents[0].positionX, windows.documents[0].positionY);
                        window.rotationAngle = windows.documents[0].rotationAngle;
                        window.width = windows.documents[0].width;

                        window.gameObject = Instantiate(QuestBuilding.Instance.windowPrefab);
                        window.gameObject.GetComponent<BoxCollider>().enabled = true;
                        window.gameObject.transform.GetChild(0).GetComponent<MeshRenderer>().material = QuestBuilding.Instance.windowNormalMaterial;
                        window.gameObject.transform.GetChild(1).GetComponent<MeshRenderer>().material = QuestBuilding.Instance.buildingNormalMaterial;
                        window.gameObject.transform.GetChild(2).GetComponent<MeshRenderer>().material = QuestBuilding.Instance.buildingNormalMaterial;
                        window.gameObject.transform.position = new Vector3(windows.documents[0].positionX, MenuButtons.Instance.ground.transform.position.y + 1, windows.documents[0].positionY);
                        window.gameObject.transform.Rotate(Vector3.up, windows.documents[0].rotationAngle);
                        window.gameObject.transform.localScale = new Vector3(0.5f, 3, windows.documents[0].width);
                        window.gameObject.transform.SetParent(MenuButtons.Instance.building.transform);

                        if (floor != 0)
                        {
                            window.gameObject.SetActive(false);
                        }

                        QuestBuilding.Instance.floors[floor].windows.Add(window);
                    }
                }
                else
                {
                    Windows windows = JsonUtility.FromJson<Windows>(webRequest.downloadHandler.text);

                    QuestBuilding.QuestWindow window = new QuestBuilding.QuestWindow();
                    window.position = new Vector2(windows.documents[0].positionX, windows.documents[0].positionY);
                    window.rotationAngle = windows.documents[0].rotationAngle;
                    window.width = windows.documents[0].width;

                    window.gameObject = Instantiate(QuestBuilding.Instance.windowPrefab);
                    window.gameObject.GetComponent<BoxCollider>().enabled = true;
                    window.gameObject.transform.GetChild(0).GetComponent<MeshRenderer>().material = QuestBuilding.Instance.windowNormalMaterial;
                    window.gameObject.transform.GetChild(1).GetComponent<MeshRenderer>().material = QuestBuilding.Instance.buildingNormalMaterial;
                    window.gameObject.transform.GetChild(2).GetComponent<MeshRenderer>().material = QuestBuilding.Instance.buildingNormalMaterial;
                    window.gameObject.transform.position = new Vector3(windows.documents[0].positionX, MenuButtons.Instance.ground.transform.position.y + 1, windows.documents[0].positionY);
                    window.gameObject.transform.Rotate(Vector3.up, windows.documents[0].rotationAngle);
                    window.gameObject.transform.localScale = new Vector3(0.5f, 3, windows.documents[0].width);
                    window.gameObject.transform.SetParent(MenuButtons.Instance.building.transform);

                    if (floor != 0)
                    {
                        window.gameObject.SetActive(false);
                    }

                    QuestBuilding.Instance.floors[floor].windows.Add(window);
                }
            }
        }
    }

    public IEnumerator UpdateWindow(string url, string floorId, Window window, int index, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Windows\",\"filter\": {\"_id\": { \"$oid\": \"" + id + 
            "\"}}, \"update\": {\"$set\": {\"index\": " + index.ToString() + ",\"floorId\": \"" + floorId + "\",\"positionX\": " + window.position.x.ToString() + 
            ",\"positionY\": " + window.position.y.ToString() + ",\"rotationAngle\": " + window.rotationAngle.ToString() + ",\"width\": " + window.width.ToString() + "}}}";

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

    public IEnumerator DeleteWindow(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Windows\",\"filter\": {\"_id\": {\"$oid\":\"" + id + "\"}}}";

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

    public IEnumerator AddItemCategory(string url, string floorId, ItemCategory itemCategory, int index)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"ItemCategories\",\"document\": {\"index\": " + index.ToString() + ",\"floorId\": \"" + floorId +
            "\",\"itemCategoryName\":\"" + itemCategory.itemCategoryName + "\",\"spriteId\": " + itemCategory.spriteId + ",\"items\": " + itemCategory.items.Count + "}}";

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

                for (int i = 0; i < itemCategory.items.Count; i++)
                {
                    yield return StartCoroutine(AddItem(url, id.insertedId, itemCategory.items[i], i));
                }
            }
        }
    }

    public IEnumerator GetItemCategory(string url, int index, string floorId, int floor, bool teacher, bool statistics)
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

            if (webRequest.isNetworkError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                if (teacher == false)
                {
                    if (statistics == false)
                    {
                        ItemCategories itemCategory = JsonUtility.FromJson<ItemCategories>(webRequest.downloadHandler.text);
                        ItemCategory newItemCategory = new ItemCategory(itemCategory.documents[0].itemCategoryName, null, itemCategory.documents[0].spriteId, itemCategory.documents[0]._id);

                        ItemCategoryIds categoryId = new ItemCategoryIds();
                        categoryId.itemCategoryId = itemCategory.documents[0]._id;
                        categoryId.itemIds = new List<ItemIds>();

                        buildingIds.floorIds[floor].itemCategoryIds.Add(categoryId);

                        for (int i = 0; i < itemCategory.documents[0].items; i++)
                        {
                            yield return StartCoroutine(GetItem(url, i, categoryId.itemCategoryId, floor, index, newItemCategory, null, teacher, statistics));
                        }
                    }
                    else
                    {
                        ItemCategories itemCategories = JsonUtility.FromJson<ItemCategories>(webRequest.downloadHandler.text);
                        QuestBuilding.QuestItemCategory itemCategory = new QuestBuilding.QuestItemCategory();
                        itemCategory.name = itemCategories.documents[0].itemCategoryName;
                        itemCategory.items = new List<QuestBuilding.QuestItem>();

                        for (int i = 0; i < itemCategories.documents[0].items; i++)
                        {
                            yield return StartCoroutine(GetItem(url, i, itemCategories.documents[0]._id, floor, index, null, itemCategory, teacher, statistics));
                        }

                        QuestBuilding.Instance.floors[floor].itemCategories.Add(itemCategory);
                    }
                }
                else
                {
                    ItemCategories itemCategories = JsonUtility.FromJson<ItemCategories>(webRequest.downloadHandler.text);
                    QuestBuilding.QuestItemCategory itemCategory = new QuestBuilding.QuestItemCategory();
                    itemCategory.name = itemCategories.documents[0].itemCategoryName;
                    itemCategory.items = new List<QuestBuilding.QuestItem>();

                    for (int i = 0; i < itemCategories.documents[0].items; i++)
                    {
                        yield return StartCoroutine(GetItem(url, i, itemCategories.documents[0]._id, floor, index, null, itemCategory, teacher, statistics));
                    }

                    QuestBuilding.Instance.floors[floor].itemCategories.Add(itemCategory);
                }
            }
        }
    }

    public IEnumerator UpdateItemCategory(string url, string floorId, ItemCategory itemCategory, int index, string id, int currentFloor)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"ItemCategories\",\"filter\": {\"_id\": { \"$oid\": \"" + id +
            "\"}}, \"update\": {\"$set\": {\"index\": " + index.ToString() + ",\"floorId\": \"" + floorId + "\",\"itemCategoryName\":\"" + itemCategory.itemCategoryName + 
            "\",\"spriteId\": " + itemCategory.spriteId + ",\"items\": " + itemCategory.items.Count + "}}}";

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
                List<string> updatedItems = new List<string>();

                for (int i = 0; i < itemCategory.items.Count; i++)
                {
                    if (itemCategory.items[i]._id == "")
                    {
                        yield return StartCoroutine(AddItem("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", id, itemCategory.items[i], i));
                    }
                    else
                    {
                        yield return StartCoroutine(UpdateItem(url, itemCategory.items[i], i, buildingIds.floorIds[currentFloor].itemCategoryIds[index].itemIds[i].audioId, 
                            buildingIds.floorIds[currentFloor].itemCategoryIds[index].itemIds[i].videoId, buildingIds.floorIds[currentFloor].itemCategoryIds[index].itemIds[i].imageIds, 
                            buildingIds.floorIds[currentFloor].itemCategoryIds[index].itemIds[i].objIds, buildingIds.floorIds[currentFloor].itemCategoryIds[index].itemIds[i].mtlIds,
                            buildingIds.floorIds[currentFloor].itemCategoryIds[index].itemIds[i].textureIds, buildingIds.floorIds[currentFloor].itemCategoryIds[index].itemIds[i].textureInfoIds, id));
                        updatedItems.Add(itemCategory.items[i]._id);
                    }
                }

                for (int j = 0; j < buildingIds.floorIds[currentFloor].itemCategoryIds[index].itemIds.Count; j++)
                {
                    bool found = false;

                    for (int k = 0; k < updatedItems.Count; k++)
                    {
                        if (updatedItems[k] == buildingIds.floorIds[currentFloor].itemCategoryIds[index].itemIds[j].itemId)
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found == false)
                    {
                        yield return StartCoroutine(DeleteItem("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", buildingIds.floorIds[currentFloor].itemCategoryIds[index].itemIds[j]));
                    }
                }
            }
        }
    }

    public IEnumerator DeleteItemCategory(string url, ItemCategoryIds itemCategory)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"ItemCategories\",\"filter\": {\"_id\": {\"$oid\":\"" + itemCategory.itemCategoryId + "\"}}}";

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
                for (int i = 0; i < itemCategory.itemIds.Count; i++)
                {
                    yield return StartCoroutine(DeleteItem("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", itemCategory.itemIds[i]));
                }
            }
        }
    }

    public IEnumerator AddItem(string url, string itemCategoryId, Item item, int index)
    {
        if (item.info.audio != "")
        {
            byte[] audio = File.ReadAllBytes(item.info.audio);
            Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(audio, item.info.audio.Split("\\")[item.info.audio.Split("\\").Length - 1]);
            yield return new WaitUntil(() => uploadTask.IsCompleted);
            item.info.audio = uploadTask.Result;
        }

        if (item.info.video != "")
        {
            byte[] video = File.ReadAllBytes(item.info.video);
            Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(video, item.info.video.Split("\\")[item.info.video.Split("\\").Length - 1]);
            yield return new WaitUntil(() => uploadTask.IsCompleted);
            item.info.video = uploadTask.Result;
        }

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Items\",\"document\": {\"index\": " + index.ToString() + ",\"itemCategoryId\": \"" + itemCategoryId +
            "\",\"positionX\":" + item.position.x.ToString() + ",\"positionY\": " + item.position.y.ToString() + ",\"rotationX\": " + item.rotation.x.ToString() + 
            ",\"rotationY\":" + item.rotation.y.ToString() + ",\"rotationZ\":" + item.rotation.z.ToString() + ",\"rotationW\":" + item.rotation.w.ToString() + ",\"width\":" + item.width.ToString() + 
            ",\"length\":" + item.length.ToString() + ",\"connectionFloor\":" + item.connectionFloor.ToString() + ",\"label\":\"" + item.label + "\",\"floor\":" + item.floor.ToString() + 
            ",\"connectionName\":\"" + item.connectionName + "\",\"title\": \"" + item.info.title + "\",\"description\": \"" + item.info.description +
            "\",\"audio\": \"" + item.info.audio + "\",\"image\": " + item.info.images.Count.ToString() + ",\"video\": \"" + item.info.video + "\",\"obj\": " + item.info.obj.Count.ToString() +
            ",\"mtl\": " + item.info.mtl.Count.ToString() + ",\"png\": " + item.info.png.Count.ToString() + "}}";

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

                for (int i = 0; i < item.info.images.Count; i++)
                {
                    if (item.info.images[i] != "")
                    {
                        byte[] image = File.ReadAllBytes(item.info.images[i]);
                        Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(image, item.info.images[i].Split("\\")[item.info.images[i].Split("\\").Length - 1]);
                        yield return new WaitUntil(() => uploadTask.IsCompleted);
                        item.info.images[i] = uploadTask.Result;
                        yield return StartCoroutine(AddFileId(url, item.info.images[i], id.insertedId, i, 0));
                    }
                }

                for (int i = 0; i < item.info.obj.Count; i++)
                {
                    if (item.info.obj[i] != "")
                    {
                        byte[] obj = File.ReadAllBytes(item.info.obj[i]);
                        Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(obj, item.info.obj[i].Split("\\")[item.info.obj[i].Split("\\").Length - 1]);
                        yield return new WaitUntil(() => uploadTask.IsCompleted);
                        item.info.obj[i] = uploadTask.Result;
                        yield return StartCoroutine(AddFileId(url, item.info.obj[i], id.insertedId, i, 1));
                    }
                }

                for (int i = 0; i < item.info.mtl.Count; i++)
                {
                    if (item.info.mtl[i] != "")
                    {
                        byte[] mtl = File.ReadAllBytes(item.info.mtl[i]);
                        Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(mtl, item.info.mtl[i].Split("\\")[item.info.mtl[i].Split("\\").Length - 1]);
                        yield return new WaitUntil(() => uploadTask.IsCompleted);
                        item.info.mtl[i] = uploadTask.Result;
                        yield return StartCoroutine(AddFileId(url, item.info.mtl[i], id.insertedId, i, 2));
                    }
                }

                for (int i = 0; i < item.info.png.Count; i++)
                {
                    yield return StartCoroutine(SaveTextureInfo(url, id.insertedId, item.info, i));

                }
            }
        }
    }

    public IEnumerator GetItem(string url, int index, string itemCategoryId, int floor, int itemCategory, ItemCategory category, QuestBuilding.QuestItemCategory questCategory, bool teacher, bool statistics)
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

            if (webRequest.isNetworkError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                if (teacher == false)
                {
                    if (statistics == false)
                    {
                        Items item = JsonUtility.FromJson<Items>(webRequest.downloadHandler.text);

                        ItemIds itemId = new ItemIds();
                        itemId.itemId = item.documents[0]._id;
                        itemId.audioId = item.documents[0].audio;
                        itemId.videoId = item.documents[0].video;
                        itemId.imageIds = new List<string>();
                        itemId.objIds = new List<string>();
                        itemId.mtlIds = new List<string>();
                        itemId.textureInfoIds = new List<string>();
                        itemId.textureIds = new List<List<string>>();

                        buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds.Add(itemId);

                        for (int i = 0; i < item.documents[0].image; i++)
                        {
                            yield return StartCoroutine(GetImageId(url, i, item.documents[0]._id, 0, floor, index, itemCategory, false));
                        }

                        for (int i = 0; i < item.documents[0].obj; i++)
                        {
                            yield return StartCoroutine(GetImageId(url, i, item.documents[0]._id, 1, floor, index, itemCategory, false));
                        }

                        for (int i = 0; i < item.documents[0].mtl; i++)
                        {
                            yield return StartCoroutine(GetImageId(url, i, item.documents[0]._id, 2, floor, index, itemCategory, false));
                        }

                        for (int i = 0; i < item.documents[0].png; i++)
                        {
                            yield return StartCoroutine(GetTextureInfo(url, i, item.documents[0]._id, floor, index, itemCategory, false));
                        }

                        new Item(category, new Vector2(item.documents[0].positionX, item.documents[0].positionY),
                            new Quaternion(item.documents[0].rotationX, item.documents[0].rotationY, item.documents[0].rotationZ, item.documents[0].rotationW),
                            item.documents[0].width, item.documents[0].length, item.documents[0].connectionFloor, item.documents[0].label, item.documents[0].floor.ToString(), item.documents[0].connectionName, true,
                            item.documents[0].title, item.documents[0].description, item.documents[0].audio, buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].imageIds, item.documents[0].video,
                            buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].objIds, buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].mtlIds,
                            buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].textureInfoIds, buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[index].textureIds,
                            item.documents[0]._id, true);
                    }
                    else
                    {
                        if (questCategory.name != "Control Point")
                        {
                            Items item = JsonUtility.FromJson<Items>(webRequest.downloadHandler.text);
                            float length = 1.0f;

                            if (questCategory.name == "Elevator")
                            {
                                length = item.documents[0].width;
                            }
                            else
                            {
                                if (questCategory.name == "Stairs")
                                {
                                    length = item.documents[0].length;
                                }
                            }

                            QuestBuilding.QuestItem node = new QuestBuilding.QuestItem();
                            node.position = new Vector2(item.documents[0].positionX, item.documents[0].positionY);
                            node.rotation = new Quaternion(item.documents[0].rotationX, item.documents[0].rotationY, item.documents[0].rotationZ, item.documents[0].rotationW);
                            node.width = item.documents[0].width;
                            node.length = length;
                            node.floor = item.documents[0].floor;

                            if (questCategory.name == "Elevator")
                            {
                                node.gameObject = Instantiate(QuestBuilding.Instance.elevatorPrefab);
                                node.gameObject.GetComponent<MeshRenderer>().material = QuestBuilding.Instance.elevatorPointNormalMaterial;
                            }
                            else
                            {
                                if (questCategory.name == "Stairs")
                                {
                                    node.gameObject = Instantiate(QuestBuilding.Instance.stairsPrefab);
                                    node.gameObject.GetComponent<MeshRenderer>().material = QuestBuilding.Instance.stairsPointNormalMaterial;
                                }
                                else
                                {
                                    if (questCategory.name == "Interest Point")
                                    {
                                        node.gameObject = Instantiate(QuestBuilding.Instance.interestPointPrefab);
                                        node.gameObject.GetComponent<MeshRenderer>().material = QuestBuilding.Instance.interestPointNormalMaterial;
                                    }
                                }
                            }

                            if (node.gameObject.GetComponent<BoxCollider>() != null)
                            {
                                node.gameObject.GetComponent<BoxCollider>().enabled = true;
                            }
                            else
                            {
                                node.gameObject.GetComponent<SphereCollider>().enabled = true;
                            }

                            node.gameObject.transform.GetChild(0).gameObject.SetActive(false);
                            node.gameObject.transform.position = new Vector3(item.documents[0].positionX, MenuButtons.Instance.ground.transform.position.y + 1, item.documents[0].positionY);
                            node.gameObject.transform.rotation = new Quaternion(item.documents[0].rotationX, item.documents[0].rotationY, item.documents[0].rotationZ, item.documents[0].rotationW);

                            if (questCategory.name == "Elevator")
                            {
                                node.gameObject.transform.localScale = new Vector3(length, 2, item.documents[0].width);
                            }
                            else
                            {
                                node.gameObject.transform.localScale = new Vector3(length, 1, item.documents[0].width);
                            }

                            node.gameObject.transform.SetParent(MenuButtons.Instance.building.transform);



                            if (floor != 0)
                            {
                                node.gameObject.SetActive(false);
                            }

                            questCategory.items.Add(node);
                        }
                    }
                }
                else
                {
                    if (questCategory.name != "Control Point")
                    {
                        Items item = JsonUtility.FromJson<Items>(webRequest.downloadHandler.text);
                        float length = 1.0f;

                        if (questCategory.name == "Elevator")
                        {
                            length = item.documents[0].width;
                        }
                        else
                        {
                            if (questCategory.name == "Stairs")
                            {
                                length = item.documents[0].length;
                            }
                        }

                        QuestBuilding.QuestItem node = new QuestBuilding.QuestItem();
                        node.position = new Vector2(item.documents[0].positionX, item.documents[0].positionY);
                        node.rotation = new Quaternion(item.documents[0].rotationX, item.documents[0].rotationY, item.documents[0].rotationZ, item.documents[0].rotationW);
                        node.width = item.documents[0].width;
                        node.length = length;
                        node.floor = item.documents[0].floor;

                        if (questCategory.name == "Elevator")
                        {
                            node.gameObject = Instantiate(QuestBuilding.Instance.elevatorPrefab);
                            node.gameObject.GetComponent<MeshRenderer>().material = QuestBuilding.Instance.elevatorPointNormalMaterial;
                        }
                        else
                        {
                            if (questCategory.name == "Stairs")
                            {
                                node.gameObject = Instantiate(QuestBuilding.Instance.stairsPrefab);
                                node.gameObject.GetComponent<MeshRenderer>().material = QuestBuilding.Instance.stairsPointNormalMaterial;
                            }
                            else
                            {
                                if (questCategory.name == "Interest Point")
                                {
                                    node.gameObject = Instantiate(QuestBuilding.Instance.interestPointPrefab);
                                    node.gameObject.GetComponent<MeshRenderer>().material = QuestBuilding.Instance.interestPointNormalMaterial;
                                }
                            }
                        }

                        if (node.gameObject.GetComponent<BoxCollider>() != null)
                        {
                            node.gameObject.GetComponent<BoxCollider>().enabled = true;
                        }
                        else
                        {
                            node.gameObject.GetComponent<SphereCollider>().enabled = true;
                        }

                        node.gameObject.transform.GetChild(0).gameObject.SetActive(false);
                        node.gameObject.transform.position = new Vector3(item.documents[0].positionX, MenuButtons.Instance.ground.transform.position.y + 1, item.documents[0].positionY);
                        node.gameObject.transform.rotation = new Quaternion(item.documents[0].rotationX, item.documents[0].rotationY, item.documents[0].rotationZ, item.documents[0].rotationW);

                        if (questCategory.name == "Elevator")
                        {
                            node.gameObject.transform.localScale = new Vector3(length, 2, item.documents[0].width);
                        }
                        else
                        {
                            node.gameObject.transform.localScale = new Vector3(length, 1, item.documents[0].width);
                        }

                        node.gameObject.transform.SetParent(MenuButtons.Instance.building.transform);



                        if (floor != 0)
                        {
                            node.gameObject.SetActive(false);
                        }

                        questCategory.items.Add(node);
                    }
                }
            }
        }
    }

    public IEnumerator UpdateItem(string url, Item item, int index, string audioId, string videoId, List<string> imagesId, List<string> objId, List<string> mtlId,
        List<List<string>> textureInfo, List<string> textures, string itemCategoryId)
    {
        if (item.info.audio != "")
        {
            if (audioId != "")
            {
                ObjectId value;

                if (!ObjectId.TryParse(item.info.audio, out value))
                {
                    byte[] audio = File.ReadAllBytes(item.info.audio);
                    Task<string> updateTask = fileUploader.UpdateFileAsync(audioId, audio, item.info.audio.Split("\\")[item.info.audio.Split("\\").Length - 1]);
                    yield return new WaitUntil(() => updateTask.IsCompleted);
                    item.info.audio = updateTask.Result;
                }
            }
            else
            {
                byte[] audio = File.ReadAllBytes(item.info.audio);
                Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(audio, item.info.audio.Split("\\")[item.info.audio.Split("\\").Length - 1]);
                yield return new WaitUntil(() => uploadTask.IsCompleted);
                item.info.audio = uploadTask.Result;
            }
        }
        else
        {
            if (audioId != "")
            {
                Task<bool> deleteTask = fileUploader.DeleteFileAsync(audioId);
                yield return new WaitUntil(() => deleteTask.IsCompleted);
            }
        }

        if (item.info.video != "")
        {
            if (videoId != "")
            {
                ObjectId value;

                if (!ObjectId.TryParse(item.info.video, out value))
                {
                    byte[] video = File.ReadAllBytes(item.info.video);
                    Task<string> updateTask = fileUploader.UpdateFileAsync(videoId, video, item.info.video.Split("\\")[item.info.video.Split("\\").Length - 1]);
                    yield return new WaitUntil(() => updateTask.IsCompleted);
                    item.info.video = updateTask.Result;
                }
            }
            else
            {
                byte[] video = File.ReadAllBytes(item.info.video);
                Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(video, item.info.video.Split("\\")[item.info.video.Split("\\").Length - 1]);
                yield return new WaitUntil(() => uploadTask.IsCompleted);
                item.info.video = uploadTask.Result;
            }
        }
        else
        {
            if (videoId != "")
            {
                Task<bool> deleteTask = fileUploader.DeleteFileAsync(videoId);
                yield return new WaitUntil(() => deleteTask.IsCompleted);
            }
        }

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Items\",\"filter\": {\"_id\": { \"$oid\": \"" + item._id +
            "\"}}, \"update\": {\"$set\": {\"index\": " + index.ToString() + ",\"itemCategoryId\": \"" + itemCategoryId +
            "\",\"positionX\":" + item.position.x.ToString() + ",\"positionY\": " + item.position.y.ToString() + ",\"rotationX\": " + item.rotation.x.ToString() +
            ",\"rotationY\":" + item.rotation.y.ToString() + ",\"rotationZ\":" + item.rotation.z.ToString() + ",\"rotationW\":" + item.rotation.w.ToString() + ",\"width\":" + item.width.ToString() +
            ",\"length\":" + item.length.ToString() + ",\"connectionFloor\":" + item.connectionFloor.ToString() + ",\"label\":\"" + item.label + "\",\"floor\":" + item.floor.ToString() +
            ",\"connectionName\":\"" + item.connectionName + "\",\"title\": \"" + item.info.title + "\",\"description\": \"" + item.info.description +
            "\",\"audio\": \"" + item.info.audio + "\",\"image\": " + item.info.images.Count.ToString() + ",\"video\": \"" + item.info.video + "\",\"obj\": " + item.info.obj.Count.ToString() +
            ",\"mtl\": " + item.info.mtl.Count.ToString() + ",\"png\": " + item.info.png.Count.ToString() + "}}}";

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
                yield return StartCoroutine(UpdateData(item.info.images, imagesId, item.info.imageIds, item._id, 0));
                yield return StartCoroutine(UpdateData(item.info.obj, objId, item.info.objIds, item._id, 1));
                yield return StartCoroutine(UpdateData(item.info.mtl, mtlId, item.info.mtlIds, item._id, 2));


                List<string> originalIds = new List<string>(textures.Count);

                textures.ForEach((item) =>
                {
                    originalIds.Add(new string(item));
                });

                for (int i = 0; i < item.info.pngInfo.Count; i++)
                {
                    bool toAdd = true;

                    for (int j = 0; j < textures.Count; j++)
                    {
                        if (item.info.pngInfoIds[i] == textures[j])
                        {
                            if (item.info.pngInfo[i] != "")
                            {
                                ObjectId value;

                                if (!ObjectId.TryParse(item.info.pngInfo[i], out value))
                                {
                                    yield return StartCoroutine(UpdateTextureInfo(url, item.info.pngInfo[i], item._id, item.info, i));
                                }
                            }

                            originalIds.Remove(textures[j]);
                            toAdd = false;
                            break;
                        }
                    }

                    if (toAdd == true)
                    {
                        yield return StartCoroutine(SaveTextureInfo("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", item._id, item.info, i));

                        for (int j = i + 1; j < textures.Count; j++)
                        {
                            yield return StartCoroutine(UpdateTextureInfo(url, item.info.pngInfo[j], item._id, item.info, j + 1));
                        }
                    }
                }

                for (int i = 0; i < originalIds.Count; i++)
                {
                    yield return StartCoroutine(DeleteTextureInfo("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", originalIds[i]));

                    for (int j = i + 1; j < textures.Count; j++)
                    {
                        yield return StartCoroutine(UpdateTextureInfo("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", textures[j], item._id, item.info, j - 1));
                    }
                }
            }

            for (int i = 0; i < item.info.png.Count; i++)
            {
                bool found = false;

                for (int j = 0; j < textureInfo.Count; j++)
                {
                    for (int ii = 0; ii < item.info.png[i].Count; ii++)
                    {
                        for (int jj = 0; jj < textureInfo.Count; jj++)
                        {
                            if (item.info.png[i][ii] == textureInfo[j][jj])
                            {
                                found = true;
                                break;
                            }
                        }

                        if (found == true)
                        {
                            break;
                        }
                    }

                    if (found == true)
                    {
                        yield return StartCoroutine(UpdateData(item.info.png[i], textureInfo[j], item.info.pngIds[i], item._id, 3 + i));
                        break;
                    }
                }
            }
        }
    }

    public IEnumerator DeleteItem(string url, ItemIds itemId)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Items\",\"filter\": {\"_id\": {\"$oid\":\"" + itemId.itemId + "\"}}}";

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
                if (itemId.audioId != "")
                {
                    Task<bool> deleteTask = fileUploader.DeleteFileAsync(itemId.audioId);
                    yield return new WaitUntil(() => deleteTask.IsCompleted);
                }

                if (itemId.videoId != "")
                {
                    Task<bool> deleteTask = fileUploader.DeleteFileAsync(itemId.videoId);
                    yield return new WaitUntil(() => deleteTask.IsCompleted);
                }

                for (int i = 0; i < itemId.imageIds.Count; i++)
                {
                    if (itemId.imageIds[i] != "")
                    {
                        Task<bool> deleteTask = fileUploader.DeleteFileAsync(itemId.imageIds[i]);
                        yield return new WaitUntil(() => deleteTask.IsCompleted);
                    }
                }

                for (int i = 0; i < itemId.objIds.Count; i++)
                {
                    if (itemId.objIds[i] != "")
                    {
                        Task<bool> deleteTask = fileUploader.DeleteFileAsync(itemId.objIds[i]);
                        yield return new WaitUntil(() => deleteTask.IsCompleted);
                    }
                }

                for (int i = 0; i < itemId.mtlIds.Count; i++)
                {
                    if (itemId.mtlIds[i] != "")
                    {
                        Task<bool> deleteTask = fileUploader.DeleteFileAsync(itemId.mtlIds[i]);
                        yield return new WaitUntil(() => deleteTask.IsCompleted);
                    }
                }

                for (int i = 0; i < itemId.textureInfoIds.Count; i++)
                {
                    yield return StartCoroutine(DeleteTextureInfo("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", itemId.textureInfoIds[i]));
                }

                for (int i = 0; i < itemId.textureIds.Count; i++)
                {
                    for (int j = 0; j < itemId.textureIds[i].Count; j++)
                    {
                        Task<bool> deleteTask = fileUploader.DeleteFileAsync(itemId.textureIds[i][j]);
                        yield return new WaitUntil(() => deleteTask.IsCompleted);
                    }
                }
            }
        }
    }

    public IEnumerator AddEdge(string url, string floorId, Edge edge, int index)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Edges\",\"document\": {\"index\": " + index.ToString() + ",\"floorId\": \"" + floorId +
            "\",\"positionOneX\": " + edge.positionOne.x.ToString() + ",\"positionOneY\": " + edge.positionOne.y.ToString() + ",\"positionTwoX\": " + edge.positionTwo.x.ToString() + 
            ",\"positionTwoY\": " + edge.positionTwo.y.ToString() + ",\"nameOne\":\"" + edge.nameOne + "\",\"nameTwo\":\"" + edge.nameTwo + "\",\"floorOne\":" + edge.floorOne.ToString() +
            ",\"floorTwo\":" + edge.floorTwo.ToString() + "}}";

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

    public IEnumerator GetEdge(string url, int index, string floorId, int floor, bool teacher, bool statistics)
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

            if (webRequest.isNetworkError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                if (teacher == false)
                {
                    if (statistics == false)
                    {
                        Edges edges = JsonUtility.FromJson<Edges>(webRequest.downloadHandler.text);
                        buildingIds.floorIds[floor].edgeIds.Add(edges.documents[0]._id);
                        new Edge(new Vector2(edges.documents[0].positionOneX, edges.documents[0].positionOneY), new Vector2(edges.documents[0].positionTwoX, edges.documents[0].positionTwoY),
                            edges.documents[0].nameOne, edges.documents[0].nameTwo, edges.documents[0].floorOne, edges.documents[0].floorTwo, edges.documents[0]._id, true);
                    }
                    else
                    {
                        Edges edges = JsonUtility.FromJson<Edges>(webRequest.downloadHandler.text);
                        QuestBuilding.QuestEdge edge = new QuestBuilding.QuestEdge();
                        edge.positionOne = new Vector2(edges.documents[0].positionOneX, edges.documents[0].positionOneY);
                        edge.positionTwo = new Vector2(edges.documents[0].positionTwoX, edges.documents[0].positionTwoY);
                        edge.nameOne = edges.documents[0].nameOne;
                        edge.nameTwo = edges.documents[0].nameTwo;
                        edge.floorOne = edges.documents[0].floorOne;
                        edge.floorTwo = edges.documents[0].floorTwo;

                        edge.gameObject = Instantiate(Statistics.Instance.linePrefab);
                        edge.gameObject.transform.position = new Vector3(edge.positionOne.x + (edge.positionTwo.x - edge.positionOne.x) / 2,
                            1.0f, edge.positionOne.y + (edge.positionTwo.y - edge.positionOne.y) / 2);
                        GameObject aux = new GameObject();
                        aux.transform.position = new Vector3(edge.positionOne.x, 1.0f, edge.positionOne.y);
                        GameObject aux2 = new GameObject();
                        aux2.transform.position = new Vector3(edge.positionTwo.x, 1.0f, edge.positionTwo.y);
                        edge.gameObject.transform.LookAt(aux.transform.transform);
                        edge.gameObject.transform.localScale = new Vector3(0.5f, 0.5f, Vector3.Distance(aux.transform.position, aux2.transform.position));
                        Destroy(aux);
                        Destroy(aux2);

                        QuestBuilding.Instance.floors[floor].edges.Add(edge);
                    }
                }
            }
        }
    }

    public IEnumerator UpdateEdge(string url, string floorId, Edge edge, int index, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Edges\",\"filter\": {\"_id\": { \"$oid\": \"" + id +
            "\"}}, \"update\": {\"$set\": {\"index\": " + index.ToString() + ",\"floorId\": \"" + floorId + "\",\"positionOneX\": " + edge.positionOne.x.ToString() + 
            ",\"positionOneY\": " + edge.positionOne.y.ToString() + ",\"positionTwoX\": " + edge.positionTwo.x.ToString() + ",\"positionTwoY\": " + edge.positionTwo.y.ToString() + 
            ",\"nameOne\":\"" + edge.nameOne + "\",\"nameTwo\":\"" + edge.nameTwo + "\",\"floorOne\":" + edge.floorOne.ToString() + ",\"floorTwo\":" + edge.floorTwo.ToString() + "}}}";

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

    public IEnumerator DeleteEdge(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Edges\",\"filter\": {\"_id\": {\"$oid\":\"" + id + "\"}}}";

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

    public IEnumerator SaveTextureInfo(string url, string interestPointId, Info info, int count)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Textures\",\"document\": {\"index\":" + count.ToString() + ",\"interestPointId\":\"" + interestPointId + "\",\"texture\":" + info.png[count].Count.ToString() + "}}";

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

                for (int i = 0; i < info.png[count].Count; i++)
                {
                    if (info.png[count][i] != "")
                    {
                        byte[] png = File.ReadAllBytes(info.png[count][i]);
                        Task<string> uploadTask = fileUploader.UploadFileInChunksAsync(png, info.png[count][i].Split("\\")[info.png[count][i].Split("\\").Length - 1]);
                        yield return new WaitUntil(() => uploadTask.IsCompleted);
                        info.png[count][i] = uploadTask.Result;
                        yield return StartCoroutine(AddFileId(url, info.png[count][i], id.insertedId, i, i + 3));
                    }
                }
            }
        }
    }

    public IEnumerator GetTextureInfo(string url, int index, string interestPointId, int floor, int interestPoint, int itemCategory, bool door)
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

                    yield return StartCoroutine(GetImageId(url, i, textures.documents[0]._id, i + 3, floor, interestPoint, itemCategory, door));
                }
            }
        }
    }

    public IEnumerator UpdateTextureInfo(string url, string id, string interestPointId, Info info, int count)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Textures\",\"filter\": {\"_id\": { \"$oid\": \"" + id +
            "\"}}, \"update\": {\"$set\": {\"index\":" + count.ToString() + ",\"interestPointId\":\"" + interestPointId + "\",\"texture\":" + info.png[count].Count.ToString() + "}}}";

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

    public IEnumerator DeleteTextureInfo(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Textures\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}}";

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

    public IEnumerator AddFileId(string url, string id, string interestPointId, int position, int type)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Images\",\"document\": {\"fileId\":\"" + id + "\",\"interestPointId\":\"" + interestPointId + "\",\"index\":" + position + ",\"fileType\":" + type.ToString() + "}}";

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

    public IEnumerator GetImageId(string url, int index, string interestPointId, int type, int floor, int interestPoint, int itemCategory, bool door)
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

            if (webRequest.isNetworkError)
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
                        buildingIds.floorIds[floor].doorIds[interestPoint].imageIds.Add(file.documents[0].fileId.ToString());
                    }
                    else
                    {
                        buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[interestPoint].imageIds.Add(file.documents[0].fileId.ToString());
                    }
                }
                else
                {
                    if (type == 1)
                    {
                        if (door == true)
                        {
                            buildingIds.floorIds[floor].doorIds[interestPoint].objIds.Add(file.documents[0].fileId.ToString());
                        }
                        else
                        {
                            buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[interestPoint].objIds.Add(file.documents[0].fileId.ToString());
                        }
                    }
                    else
                    {
                        if (type == 2)
                        {
                            if (door == true)
                            {
                                buildingIds.floorIds[floor].doorIds[interestPoint].mtlIds.Add(file.documents[0].fileId.ToString());
                            }
                            else
                            {
                                buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[interestPoint].mtlIds.Add(file.documents[0].fileId.ToString());
                            }
                        }
                        else
                        {
                            if (door == true)
                            {
                                buildingIds.floorIds[floor].doorIds[interestPoint].textureIds[type - 3].Add(file.documents[0].fileId.ToString());
                            }
                            else
                            {
                                buildingIds.floorIds[floor].itemCategoryIds[itemCategory].itemIds[interestPoint].textureIds[type - 3].Add(file.documents[0].fileId.ToString());
                            }
                        }
                    }
                }
            }
        }
    }

    public IEnumerator UpdateFileId(string url, string id, int index)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Images\",\"filter\": {\"fileId\": \"" + id +
            "\"}, \"update\": {\"$set\": {\"index\":" + index.ToString() + "}}}";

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

    public IEnumerator DeleteFileId(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Images\",\"filter\": {\"fileId\": \"" + id + "\"}}";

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

    public void UpdateFile(string fileIdString, Texture2D texture)
    {
        ObjectId fileId = ObjectId.Parse(fileIdString);
        byte[] newFileData = texture.EncodeToPNG();

        // Filter by ObjectId (_id)
        var filter = Builders<BsonDocument>.Filter.Eq("_id", fileId);

        // Update the fileData field with new data
        var update = Builders<BsonDocument>.Update.Set("fileData", newFileData);

        // Perform the update operation
        var result = fileCollection.UpdateOne(filter, update);

        if (result.ModifiedCount > 0)
        {
            Debug.Log("File updated successfully!");
        }
        else
        {
            Debug.LogError("File update failed, file not found with ID: " + fileId);
        }
    }

    public void DeleteFile(string fileIdString)
    {
        ObjectId value;

        if (ObjectId.TryParse(fileIdString, out value))
        {
            ObjectId fileId = value;
            var filter = Builders<BsonDocument>.Filter.Eq("_id", fileId);
            var result = fileCollection.DeleteOne(filter);

            if (result.DeletedCount > 0)
            {
                Debug.Log("File deleted successfully!");
            }
            else
            {
                Debug.LogError("File deletion failed, file not found.");
            }
        }
    }

    public IEnumerator AddQuest(string url, string title, string preview, string description, string numberOfStudents, string time, string startFloor, Vector2 startPosition, string skippable, string score, string badges, string prize)
    {
        List<string> allCheckpoints = new List<string>();
        checkpointsIds.Clear();

        for (int i = 0; i < QuestEdit.Instance.checkpoints.Count; i++)
        {
            if (QuestEdit.Instance.checkpoints[i].floor != "-1000")
            {
                yield return StartCoroutine(AddCheckpoint(url, QuestEdit.Instance.checkpoints[i]));
                allCheckpoints.Add(checkpointsIds[checkpointsIds.Count - 1]);
            }
            else
            {
                allCheckpoints.Add("-1");
            }
        }

        for (int i = 0; i < allCheckpoints.Count; i++)
        {
            yield return StartCoroutine(UpdateCheckpoint("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", QuestEdit.Instance.checkpoints[i], allCheckpoints, allCheckpoints[i]));
        }

        string qCheckpoints = "[";
        bool first = true;

        for (int i = 0; i < checkpointsIds.Count; i++)
        {
            if (first == true)
            {
                first = false;
            }
            else
            {
                qCheckpoints += ", ";
            }

            qCheckpoints += "\"" + checkpointsIds[i] + "\"";
        }

        qCheckpoints += "]";


        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Quests\",\"document\": {\"title\": \"" + title + "\",\"preview\": \"" + preview + "\",\"description\": \"" + description + 
                      "\", \"students\": " + numberOfStudents + ", \"deadline\": " + time + ",\"floor\": " + startFloor + ", \"positionX\": " + startPosition.x + ",\"positionY\": " + startPosition.y + 
                      ", \"skippable\": " + skippable + ", \"score\": " + score + ", \"badges\": " + badges + ", \"prize\": " + prize + ", \"checkpoints\":" + qCheckpoints + ", \"user\": \"" + currentUser._id + "\"}}";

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

    public IEnumerator GetQuests(string url, bool init)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Quests\",\"filter\": {\"user\": \"" + currentUser._id + "\"}}";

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
                quests = JsonUtility.FromJson<Quests>(webRequest.downloadHandler.text);

                if (currentQuest == "" && init == true)
                {
                    for (int i = 0; i < quests.documents.Count; i++)
                    {
                        GameObject newQuest = Instantiate(MenuButtons.Instance.questButton, MenuButtons.Instance.questsPanel.transform);

                        newQuest.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = quests.documents[i].title;
                        newQuest.GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, -25 - 35 * (MenuButtons.Instance.questsPanel.transform.childCount - 1), 0);
                        string questId = quests.documents[i]._id;
                        int index = i;
                        newQuest.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                        {
                            currentQuest = questId;
                            MenuButtons.Instance.AddQuest();
                        });
                        newQuest.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(delegate
                        {
                            MenuButtons.Instance.DeleteQuest(index);
                        });
                    }
                }
            }
        }
    }

    public IEnumerator GetQuest(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Quests\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}}";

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
                quest = JsonUtility.FromJson<Quests>(webRequest.downloadHandler.text).documents[0];
            }
        }
    }

    public IEnumerator UpdateQuest(string url, string title, string preview, string description, string numberOfStudents, string time, string startFloor, Vector2 startPosition, string skippable, string score, string badges, string prize)
    {
        List<string> allCheckpoints = new List<string>();
        checkpointsIds.Clear();

        for (int i = 0; i < QuestEdit.Instance.checkpoints.Count; i++)
        {
            if (QuestEdit.Instance.checkpoints[i].id == "")
            {
                yield return StartCoroutine(AddCheckpoint("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", QuestEdit.Instance.checkpoints[i]));
                allCheckpoints.Add(checkpointsIds[checkpointsIds.Count - 1]);
            }
            else
            {
                if (QuestEdit.Instance.checkpoints[i].id != "" && QuestEdit.Instance.checkpoints[i].floor == "-1000")
                {
                    StartCoroutine(DeleteCheckpoint("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", QuestEdit.Instance.checkpoints[i]));
                    allCheckpoints.Add("-1");
                }
                else
                {
                    if (QuestEdit.Instance.checkpoints[i].id != "" && QuestEdit.Instance.checkpoints[i].floor != "-1000")
                    {
                        allCheckpoints.Add(QuestEdit.Instance.checkpoints[i].id);
                    }
                }
            }
        }

        for (int i = 0; i < allCheckpoints.Count; i++)
        {
            if (allCheckpoints[i] != "-1")
            {
                yield return StartCoroutine(UpdateCheckpoint("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", QuestEdit.Instance.checkpoints[i], allCheckpoints, allCheckpoints[i]));
            }
        }

        string qCheckpoints = "[";
        bool first = true;

        for (int i = 0; i < allCheckpoints.Count; i++)
        {
            if (allCheckpoints[i] != "-1")
            {
                if (first == true)
                {
                    first = false;
                }
                else
                {
                    qCheckpoints += ", ";
                }

                qCheckpoints += "\"" + allCheckpoints[i] + "\"";
            }
        }

        qCheckpoints += "]";

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Quests\",\"filter\": {\"_id\": { \"$oid\": \"" + currentQuest +
                      "\"}}, \"update\": {\"$set\": {\"title\": \"" + title + "\",\"preview\": \"" + preview + "\",\"description\": \"" + description +
                      "\", \"students\": " + numberOfStudents + ", \"deadline\": " + time + ",\"floor\": " + startFloor + ", \"positionX\": " + startPosition.x + ",\"positionY\": " + startPosition.y +
                      ", \"skippable\": " + skippable + ", \"score\": " + score + ", \"badges\": " + badges + ", \"prize\": " + prize + ", \"user\": \"" + currentUser._id + "\", \"checkpoints\":" + qCheckpoints + "}}}";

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
                StartCoroutine(GetQuests("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", true));
            }
        }
    }

    public IEnumerator DeleteQuest(string url, string id)
    {
        for (int i = 0; i < QuestEdit.Instance.checkpoints.Count; i++)
        {
            StartCoroutine(DeleteCheckpoint("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", QuestEdit.Instance.checkpoints[i]));
        }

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
        }
    }

    public IEnumerator AddClass(string url, string title, string users, string quests)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Classes\",\"document\": {\"title\": \"" + title + "\", \"users\": " + users + ", \"quests\": " + quests + ", \"user\": \"" + currentUser._id + "\"}}";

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

    public IEnumerator GetClasses(string url, bool display)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Classes\",\"filter\": {\"user\": \"" + currentUser._id + "\"}}";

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

                if (currentClass == "" && display == true)
                {
                    for (int i = 0; i < classes.documents.Count; i++)
                    {
                        GameObject newClass = Instantiate(MenuButtons.Instance.questButton, MenuButtons.Instance.classesPanel.transform);

                        newClass.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = classes.documents[i].title;
                        newClass.GetComponent<RectTransform>().anchoredPosition = new Vector3(1.5f, -25 - 35 * (MenuButtons.Instance.classesPanel.transform.childCount - 1), 0);
                        string classId = classes.documents[i]._id;
                        int index = i;
                        newClass.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(delegate
                        {
                            currentClass = classId;
                            currentClassIndex = index;
                            MenuButtons.Instance.AddClass();
                        });
                        newClass.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(delegate
                        {
                            MenuButtons.Instance.DeleteClass(index);
                        });
                    }
                }
            }
        }
    }

    public IEnumerator UpdateClass(string url, string title, string users, string quests)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Classes\",\"filter\": {\"_id\": { \"$oid\": \"" + currentClass +
                      "\"}}, \"update\": {\"$set\": {\"title\": \"" + title + "\", \"users\": " + users + ", \"quests\": " + quests + ", \"user\": \"" + currentUser._id + "\"}}}";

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
                StartCoroutine(GetClasses("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", true));
            }
        }
    }

    public IEnumerator DeleteClass(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Classes\",\"filter\": {\"_id\": {\"$oid\":\"" + id + "\"}}}";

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

    public IEnumerator AddCheckpoint(string url, QuestEdit.Checkpoint checkpoint)
    {
        questionsIds.Clear();

        for (int i = 0; i < checkpoint.questions.Count; i++)
        {
            yield return StartCoroutine(AddQuestion(url, checkpoint.questions[i]));
        }

        string questions = "[";
        bool first = true;

        for (int i = 0; i < questionsIds.Count; i++)
        {
            if (first == true)
            {
                first = false;
            }
            else
            {
                questions += ", ";
            }

            questions += "\"" + questionsIds[i] + "\"";
        }

        questions += "]";

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Checkpoints\",\"document\": {\"title\": \"" + checkpoint.title + "\",\"task\": \"" + checkpoint.task + 
            "\",\"floor\": \"" + checkpoint.floor + "\", \"positionX\": " + checkpoint.position.x + ",\"positionY\": " + checkpoint.position.y + ", \"score\": " + checkpoint.score +
            ", \"hint\": \"" + checkpoint.hint + "\", \"scoreToSkip\": " + checkpoint.scoreToSkip + ", \"experiment\":" + checkpoint.experiment.ToString() + 
            ", \"questions\":" + questions + ",\"qr\":\"" + checkpoint.qr + "\", \"image\": \"" + checkpoint.image + "\", \"player1\":" + checkpoint.player1.ToString() + ", \"player2\":" + checkpoint.player2.ToString() + 
            ", \"player3\":" + checkpoint.player3.ToString() + ",\"player4\":" + checkpoint.player4.ToString() + "}}";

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
                checkpointsIds.Add(id.insertedId);
            }
        }
    }

    public IEnumerator UpdateCheckpoint(string url, QuestEdit.Checkpoint checkpoint, List<string> allCheckpoints, string id)
    {
        string nextCheckpoints = "[";
        bool first = true;

        for (int i = 0; i < checkpoint.nextCheckpoint.Count; i++)
        {
            if (first == true)
            {
                first = false;
            }
            else
            {
                nextCheckpoints += ", ";
            }

            nextCheckpoints += "\"" + allCheckpoints[checkpoint.nextCheckpoint[i]] + "\"";
        }

        nextCheckpoints += "]";

        questionsIds.Clear();

        for (int i = 0; i < checkpoint.questions.Count; i++)
        {
            if (checkpoint.questions[i].id == "" || checkpoint.questions[i].id == null)
            {
                yield return StartCoroutine(AddQuestion("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", checkpoint.questions[i]));
            }
            else
            {
                if (checkpoint.questions[i].id != "" && checkpoint.questions[i].toDelete == true)
                {
                    StartCoroutine(DeleteQuestion("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", checkpoint.questions[i].id));
                }
                else
                {
                    if (checkpoint.questions[i].id != "" && checkpoint.questions[i].toDelete == false)
                    {
                        yield return StartCoroutine(UpdateQuestion("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", checkpoint.questions[i]));
                        questionsIds.Add(checkpoint.questions[i].id);
                    }
                }
            }
        }

        string questions = "[";
        first = true;

        for (int i = 0; i < questionsIds.Count; i++)
        {
            if (first == true)
            {
                first = false;
            }
            else
            {
                questions += ", ";
            }

            questions += "\"" + questionsIds[i] + "\"";
        }

        questions += "]";

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Checkpoints\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}}, \"update\": {\"$set\": {\"title\": \"" + 
            checkpoint.title + "\",\"task\": \"" + checkpoint.task + "\",\"floor\": \"" + checkpoint.floor + "\", \"positionX\": " + checkpoint.position.x + ",\"positionY\": " + 
            checkpoint.position.y + ", \"score\": " + checkpoint.score + ", \"hint\": \"" + checkpoint.hint + "\", \"scoreToSkip\": " + checkpoint.scoreToSkip + 
            ", \"nextCheckpoints\":" + nextCheckpoints + ", \"experiment\":" + checkpoint.experiment.ToString() + ", \"questions\":" + questions + ", \"qr\": \"" + checkpoint.qr + "\", \"image\": \"" + checkpoint.image + 
            "\", \"player1\":" + checkpoint.player1.ToString() + ", \"player2\":" + checkpoint.player2.ToString() + ", \"player3\":" + checkpoint.player3.ToString() + 
            ",\"player4\":" + checkpoint.player4.ToString() + "}}}";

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

    public IEnumerator GetCheckpoints(string url, string id)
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
                Debug.Log(webRequest.downloadHandler.text);
                checkpoints.documents.Add(JsonUtility.FromJson<Checkpoints>(webRequest.downloadHandler.text).documents[0]);
            }
        }
    }

    public IEnumerator DeleteCheckpoint(string url, QuestEdit.Checkpoint checkpoint)
    {
        for (int i = 0; i < checkpoint.questions.Count; i++)
        {
            StartCoroutine(DeleteQuest("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", checkpoint.questions[i].id));
        }

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Checkpoints\",\"filter\": {\"_id\": {\"$oid\":\"" + checkpoint.id + "\"}}}";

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

    public IEnumerator AddQuestion(string url, QuestEdit.Question question)
    {
        string options = "[";
        bool first = true;

        for (int i = 0; i < question.options.Count; i++)
        {
            if (first == true)
            {
                first = false;
            }
            else
            {
                options += ", ";
            }

            options += "\"" + question.options[i] + "\"";
        }

        options += "]";

        string answers = "[";
        first = true;

        for (int i = 0; i < question.answers.Count; i++)
        {
            if (first == true)
            {
                first = false;
            }
            else
            {
                answers += ", ";
            }

            answers += question.answers[i].ToString();
        }

        answers += "]";

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Questions\",\"document\": {\"question\": \"" + question.question + "\",\"options\": " + options +
            ",\"answers\": " + answers + "}}";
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
                InsertedId id = JsonUtility.FromJson<InsertedId>(webRequest.downloadHandler.text);
                questionsIds.Add(id.insertedId);
            }
        }
    }

    public IEnumerator UpdateQuestion(string url, QuestEdit.Question question)
    {
        string options = "[";
        bool first = true;

        for (int i = 0; i < question.options.Count; i++)
        {
            if (first == true)
            {
                first = false;
            }
            else
            {
                options += ", ";
            }

            options += "\"" + question.options[i] + "\"";
        }

        options += "]";

        string answers = "[";
        first = true;

        for (int i = 0; i < question.answers.Count; i++)
        {
            if (first == true)
            {
                first = false;
            }
            else
            {
                answers += ", ";
            }

            answers += question.answers[i].ToString();
        }

        answers += "]";

        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Questions\",\"filter\": {\"_id\": { \"$oid\": \"" + question.id + 
            "\"}}, \"update\": {\"$set\": {\"question\": \"" + question.question + "\",\"options\": " + options + ",\"answers\": " + answers + "}}}";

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

    public IEnumerator DeleteQuestion(string url, string id)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"Questions\",\"filter\": {\"_id\": {\"$oid\":\"" + id + "\"}}}";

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
                question.documents.Clear();
                question.documents.Add(JsonUtility.FromJson<Questions>(webRequest.downloadHandler.text).documents[0]);
            }
        }
    }

    public IEnumerator GetOngoingQuest(string url, string id)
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
            else
            {
                Debug.Log(webRequest.downloadHandler.text);
                ongoingQuest = JsonUtility.FromJson<OngoingQuests>(webRequest.downloadHandler.text).documents[0];
            }
        }
    }

    public IEnumerator UpdateOngoingQuest(string url, string id, float player1Score, float player2Score, float player3Score, float player4Score)
    {
        string body = "{\"dataSource\":\"DB\",\"database\":\"TeachAR\",\"collection\":\"OngoingQuests\",\"filter\": {\"_id\": { \"$oid\": \"" + id + "\"}},\"update\": { \"$set\": {\"player1Score\": " +
            player1Score + ",\"player2Score\": " + player2Score + ", \"player3Score\": " + player3Score + ", \"player4Score\": " + player4Score + "}}}";

        using (UnityWebRequest webRequest = UnityWebRequest.Put(url, body))
        {
            webRequest.method = "POST";
            webRequest.SetRequestHeader("Content-Type", "application/json");
            webRequest.SetRequestHeader("api-key", "gkZU4AmmdAsdOEpNTScPdhRCpsykijSu7ehv00q4cBPZFo6VxreBDB6KjowzzSKE");
            webRequest.SetRequestHeader("Access-Control-Request-Headers", "*");

            Debug.Log(body);
            //yield return new WaitForSeconds(1);
            yield return webRequest.SendWebRequest();

            string[] pages = url.Split('/');
            int page = pages.Length - 1;

            if (webRequest.result == UnityWebRequest.Result.ConnectionError)
            {
                Debug.Log(pages[page] + ": Error: " + webRequest.error);
            }
            else
            {
                //currentUser.ongoingQuests.Add(JsonUtility.FromJson<InsertedId>(webRequest.downloadHandler.text).insertedId);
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
            else
            {

            }
        }
    }
}
