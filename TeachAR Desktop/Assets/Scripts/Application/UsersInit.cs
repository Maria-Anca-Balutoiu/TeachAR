using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UsersInit : MonoBehaviour
{
    public static UsersInit Instance { get; private set; }

    public GameObject viewUserPanel;
    public GameObject editUserPanel;
    public GameObject buildingPrefab;

    public List<GameObject> viewUserPanels;
    public List<GameObject> editUserPanels;

    // Start is called before the first frame update
    void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        viewUserPanels = new List<GameObject>();
        editUserPanels = new List<GameObject>();
        StartCoroutine(http.Instance.GetUsers("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find", true));
    }

    public IEnumerator DisplayUser(User user, int index)
    {
        List<string> loggedInUserBuildingNames = new List<string>();
        List<string> loggedInUserBuildingIds = new List<string>();
        List<string> buildingNames = new List<string>();

        for (int i = 0; i < http.Instance.currentUser.buildings.Count; i++)
        {
            loggedInUserBuildingIds.Add(http.Instance.currentUser.buildings[i]);
            yield return StartCoroutine(http.Instance.GetBuildings("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                http.Instance.currentUser.buildings[i], null, null, null, 0, 0, true, loggedInUserBuildingNames, false));
        }

        for (int i = 0; i < user.buildings.Count; i++)
        {
            yield return StartCoroutine(http.Instance.GetBuildings("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/find",
                user.buildings[i], null, null, null, 0, 0, true, buildingNames, false));
        }

        for (int i = 0; i < loggedInUserBuildingNames.Count; i++)
        {
            for (int j = 0; j < buildingNames.Count; j++)
            {
                if (loggedInUserBuildingNames[i] == buildingNames[j])
                {
                    loggedInUserBuildingNames.RemoveAt(i);
                    loggedInUserBuildingIds.RemoveAt(i);
                    i -= 1;
                    break;
                }
            }
        }

        GameObject newViewUserPanel = Instantiate(viewUserPanel);
        newViewUserPanel.transform.SetParent(viewUserPanel.transform.parent);
        newViewUserPanel.SetActive(true);
        viewUserPanels.Add(newViewUserPanel);

        GameObject newEditUserPanel = Instantiate(editUserPanel);
        newEditUserPanel.transform.SetParent(editUserPanel.transform.parent);
        newEditUserPanel.SetActive(false);
        editUserPanels.Add(newEditUserPanel);

        foreach (Transform component in newViewUserPanel.GetComponentsInChildren<Transform>())
        {
            if (component.gameObject.name == "Name")
            {
                component.gameObject.GetComponent<TMP_Text>().text = user.name;
            }

            if (component.gameObject.name == "Email")
            {
                component.gameObject.GetComponent<TMP_Text>().text = user.email;
            }

            if (component.gameObject.name == "Username")
            {
                component.gameObject.GetComponent<TMP_Text>().text = user.username;
            }

            if (component.gameObject.name == "UserCategory")
            {
                component.gameObject.GetComponent<TMP_Text>().text = user.userCategory;
            }

            if (component.gameObject.name == "AddBuildings")
            {
                component.gameObject.GetComponent<TMP_Text>().text = "";


                for (int i = 0; i < buildingNames.Count; i++)
                {
                    if (i != 0)
                    {
                        component.gameObject.GetComponent<TMP_Text>().text += ", ";
                    }

                    component.gameObject.GetComponent<TMP_Text>().text += buildingNames[i];
                }

                if (component.gameObject.GetComponent<TMP_Text>().text == "")
                {
                    component.gameObject.GetComponent<TMP_Text>().text = "No buildings assigned yet!";
                }
            }

            if (component.gameObject.name == "AddBuildingsIds")
            {
                component.gameObject.GetComponent<TMP_Text>().text = "";
            }

            if (component.gameObject.name == "EditButton")
            {
                component.gameObject.GetComponent<Button>().onClick.AddListener(delegate { EditUser(newViewUserPanel, newEditUserPanel); });
            }

            if (component.gameObject.name == "DeleteButton")
            {
                component.gameObject.GetComponent<Button>().onClick.AddListener(delegate { DeleteUser(newViewUserPanel, newEditUserPanel, user); });
            }
        }

        foreach (Transform component in newEditUserPanel.GetComponentsInChildren<Transform>())
        {
            if (component.gameObject.name == "Name")
            {
                component.gameObject.GetComponent<TMP_InputField>().text = user.name;
            }

            if (component.gameObject.name == "Email")
            {
                component.gameObject.GetComponent<TMP_InputField>().text = user.email;
            }

            if (component.gameObject.name == "Username")
            {
                component.gameObject.GetComponent<TMP_InputField>().text = user.username;
            }

            if (component.gameObject.name == "UserCategory")
            {
                if (user.userCategory == "admin")
                {
                    component.gameObject.GetComponent<TMP_Dropdown>().value = 0;
                }
                else
                {
                    if (user.userCategory == "teacher")
                    {
                        component.gameObject.GetComponent<TMP_Dropdown>().value = 1;
                    }
                    else
                    {
                        if (user.userCategory == "student")
                        {
                            component.gameObject.GetComponent<TMP_Dropdown>().value = 2;
                        }
                    }
                }
            }

            if (component.gameObject.name == "AddBuildings")
            {
                for (int i = 0; i < user.buildings.Count; i++)
                {
                    Debug.Log(user.name);
                    Debug.Log(user.buildings.Count);
                    Debug.Log(buildingNames.Count);

                    for (int j = 0; j < user.buildings.Count; j++)
                    {
                        Debug.Log(user.buildings[j]);
                    }

                    for (int j = 0; j < buildingNames.Count; j++)
                    {
                        Debug.Log(user.buildings[j]);
                    }

                    GameObject buildingButton = GameObject.Instantiate(buildingPrefab, new Vector3(0, 0, 0), Quaternion.identity, component.GetChild(0).GetChild(0).GetChild(0).transform);
                    buildingButton.GetComponent<RectTransform>().sizeDelta = new Vector2(130, 20);
                    buildingButton.transform.localPosition = new Vector3(70, -15 - i * 20, 0);
                    buildingButton.transform.GetChild(0).GetComponent<Text>().text = buildingNames[i];
                    buildingButton.transform.GetChild(1).GetComponent<Text>().text = user.buildings[i];
                    buildingButton.transform.GetComponent<Button>().onClick.AddListener(delegate
                    {
                        Transform newParent = newEditUserPanel.transform.Find("RemoveBuildings");
                        UpdateUserBuildings(component.transform.GetChild(0).GetChild(0).GetChild(0).transform, newParent.GetChild(0).GetChild(0).GetChild(0).transform, buildingPrefab, buildingButton, i, index);
                    });
                    buildingButton.transform.GetChild(2).gameObject.SetActive(false);
                    buildingButton.transform.GetChild(3).gameObject.SetActive(false);
                    buildingButton.transform.GetChild(4).gameObject.SetActive(false);
                }
            }

            if (component.gameObject.name == "RemoveBuildings")
            {
                for (int i = 0; i < loggedInUserBuildingNames.Count; i++)
                {
                    GameObject buildingButton = GameObject.Instantiate(buildingPrefab, new Vector3(0, 0, 0), Quaternion.identity, component.GetChild(0).GetChild(0).GetChild(0).transform);
                    buildingButton.GetComponent<RectTransform>().sizeDelta = new Vector2(130, 20);
                    buildingButton.transform.localPosition = new Vector3(70, -15 - i * 20, 0);
                    buildingButton.transform.GetChild(0).GetComponent<Text>().text = loggedInUserBuildingNames[i];
                    buildingButton.transform.GetChild(1).GetComponent<Text>().text = loggedInUserBuildingIds[i];
                    buildingButton.transform.GetComponent<Button>().onClick.AddListener(delegate
                    {
                        Transform newParent = newEditUserPanel.transform.Find("AddBuildings");
                        UpdateUserBuildings(component.transform.GetChild(0).GetChild(0).GetChild(0).transform, newParent.GetChild(0).GetChild(0).GetChild(0).transform, buildingPrefab, buildingButton, i, index);
                    });
                    buildingButton.transform.GetChild(2).gameObject.SetActive(false);
                    buildingButton.transform.GetChild(3).gameObject.SetActive(false);
                    buildingButton.transform.GetChild(4).gameObject.SetActive(false);
                }
            }

            if (component.gameObject.name == "SaveButton")
            {
                component.gameObject.GetComponent<Button>().onClick.AddListener(delegate { SaveUser(newViewUserPanel, newEditUserPanel, user); });
            }
        }

        yield return null;
    }

    public void EditUser(GameObject viewUser, GameObject editUser)
    {
        for (int i = 0; i < viewUserPanels.Count; i++)
        {
            if (viewUser == viewUserPanels[i])
            {
                viewUser.SetActive(false);
                editUser.SetActive(true);
            }
            else
            {
                viewUserPanels[i].SetActive(true);
                editUserPanels[i].SetActive(false);
            }
        }
    }

    public void SaveUser(GameObject viewUser, GameObject editUser, User user)
    {
        user.buildings.Clear();

        foreach (Transform viewComponent in viewUser.GetComponentsInChildren<Transform>())
        {
            foreach (Transform editComponent in editUser.GetComponentsInChildren<Transform>())
            {
                if (viewComponent.name == editComponent.name)
                {
                    if (viewComponent.gameObject.name == "Name")
                    {
                        viewComponent.gameObject.GetComponent<TMP_Text>().text = editComponent.gameObject.GetComponent<TMP_InputField>().text;
                        user.name = viewComponent.gameObject.GetComponent<TMP_Text>().text;
                    }

                    if (viewComponent.gameObject.name == "Email")
                    {
                        viewComponent.gameObject.GetComponent<TMP_Text>().text = editComponent.gameObject.GetComponent<TMP_InputField>().text;
                        user.email = viewComponent.gameObject.GetComponent<TMP_Text>().text;
                    }

                    if (viewComponent.gameObject.name == "Username")
                    {
                        viewComponent.gameObject.GetComponent<TMP_Text>().text = editComponent.gameObject.GetComponent<TMP_InputField>().text;
                        user.username = viewComponent.gameObject.GetComponent<TMP_Text>().text;
                    }

                    if (viewComponent.gameObject.name == "UserCategory")
                    {
                        viewComponent.gameObject.GetComponent<TMP_Text>().text = editComponent.gameObject.GetComponent<TMP_Dropdown>().options[editComponent.gameObject.GetComponent<TMP_Dropdown>().value].text;
                        user.userCategory = viewComponent.gameObject.GetComponent<TMP_Text>().text.ToLower();
                    }

                    if (viewComponent.gameObject.name == "AddBuildings")
                    {
                        viewComponent.gameObject.GetComponent<TMP_Text>().text = "";
                        Transform buildings = editComponent.transform.GetChild(0).GetChild(0).GetChild(0);

                        for (int i = 0; i < buildings.childCount; i++)
                        {
                            if (i != 0)
                            {
                                viewComponent.gameObject.GetComponent<TMP_Text>().text += ", ";
                            }

                            viewComponent.gameObject.GetComponent<TMP_Text>().text += buildings.GetChild(i).transform.GetChild(0).GetComponent<Text>().text;
                            user.buildings.Add(buildings.GetChild(i).transform.GetChild(1).GetComponent<Text>().text);
                        }

                        if (viewComponent.gameObject.GetComponent<TMP_Text>().text == "")
                        {
                            viewComponent.gameObject.GetComponent<TMP_Text>().text = "No buildings assigned yet!";
                        }
                    }

                    break;
                }
                else
                {
                    if (viewComponent.gameObject.name == "AddBuildingsIds" && editComponent.gameObject.name == "AddBuildings")
                    {
                        viewComponent.gameObject.GetComponent<TMP_Text>().text = "";
                        Transform buildings = editComponent.transform.GetChild(0).GetChild(0).GetChild(0);

                        for (int i = 0; i < buildings.childCount; i++)
                        {
                            if (i != 0)
                            {
                                viewComponent.gameObject.GetComponent<TMP_Text>().text += ", ";
                            }

                            viewComponent.gameObject.GetComponent<TMP_Text>().text += buildings.GetChild(i).transform.GetChild(1).GetComponent<Text>().text;
                        }

                        break;
                    }
                }
            }
        }

        viewUser.SetActive(true);
        editUser.SetActive(false);
        StartCoroutine(http.Instance.UpdateUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/updateOne", user._id, user.username, user.password, user.userCategory, user.name, user.email, user.buildings));
    }

    public void CreateUser(GameObject viewUser, GameObject editUser, GameObject addUser, GameObject delete, GameObject save, GameObject buildingPrefab, int userIndex)
    {
        User user = new User();
        user.buildings = new List<string>();

        foreach (Transform component in addUser.GetComponentsInChildren<Transform>())
        {
            foreach (Transform editComponent in editUser.GetComponentsInChildren<Transform>())
            {
                if (component.gameObject.name == "Name" && editComponent.gameObject.name == "Name")
                {
                    editComponent.gameObject.GetComponent<TMP_InputField>().text = component.gameObject.GetComponent<TMP_InputField>().text;
                    user.name = component.gameObject.GetComponent<TMP_InputField>().text;
                    break;
                }

                if (component.gameObject.name == "Email" && editComponent.gameObject.name == "Email")
                {
                    editComponent.gameObject.GetComponent<TMP_InputField>().text = component.gameObject.GetComponent<TMP_InputField>().text;
                    user.email = component.gameObject.GetComponent<TMP_InputField>().text;
                    break;
                }

                if (component.gameObject.name == "Username" && editComponent.gameObject.name == "Username")
                {
                    editComponent.gameObject.GetComponent<TMP_InputField>().text = component.gameObject.GetComponent<TMP_Text>().text;
                    user.username = component.gameObject.GetComponent<TMP_Text>().text;
                    break;
                }

                if (component.gameObject.name == "UserCategory" && editComponent.gameObject.name == "UserCategory")
                {
                    editComponent.gameObject.GetComponent<TMP_Dropdown>().value = component.gameObject.GetComponent<TMP_Dropdown>().value;
                    user.userCategory = component.gameObject.GetComponent<TMP_Dropdown>().options[component.gameObject.GetComponent<TMP_Dropdown>().value].text.ToLower();
                    break;
                }

                if (component.gameObject.name == "AddBuildings" && editComponent.gameObject.name == "AddBuildings")
                {
                    for (int i = 0; i < component.GetChild(0).GetChild(0).GetChild(0).childCount; i++)
                    {
                        GameObject buildingButton = GameObject.Instantiate(buildingPrefab, new Vector3(0, 0, 0), Quaternion.identity, editComponent.GetChild(0).GetChild(0).GetChild(0).transform);
                        buildingButton.GetComponent<RectTransform>().sizeDelta = new Vector2(130, 20);
                        buildingButton.transform.localPosition = new Vector3(70, -15 - i * 20, 0);
                        buildingButton.transform.GetChild(0).GetComponent<Text>().text = component.GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetChild(0).GetComponent<Text>().text;
                        buildingButton.transform.GetChild(1).GetComponent<Text>().text = component.GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetChild(1).GetComponent<Text>().text;
                        buildingButton.transform.GetComponent<Button>().onClick.AddListener(delegate
                        {
                            Transform newParent = editUser.transform.Find("RemoveBuildings");
                            UpdateUserBuildings(editComponent.GetChild(0).GetChild(0).GetChild(0).transform, newParent.GetChild(0).GetChild(0).GetChild(0).transform, buildingPrefab, buildingButton, i, userIndex);
                        });
                        buildingButton.transform.GetChild(2).gameObject.SetActive(false);
                        buildingButton.transform.GetChild(3).gameObject.SetActive(false);
                        buildingButton.transform.GetChild(4).gameObject.SetActive(false);
                        user.buildings.Add(component.GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetChild(1).GetComponent<Text>().text);
                    }
                }

                if (component.gameObject.name == "RemoveBuildings" && editComponent.gameObject.name == "RemoveBuildings")
                {
                    for (int i = 0; i < component.GetChild(0).GetChild(0).GetChild(0).childCount; i++)
                    {
                        GameObject buildingButton = GameObject.Instantiate(buildingPrefab, new Vector3(0, 0, 0), Quaternion.identity, editComponent.GetChild(0).GetChild(0).GetChild(0).transform);
                        buildingButton.GetComponent<RectTransform>().sizeDelta = new Vector2(130, 20);
                        buildingButton.transform.localPosition = new Vector3(70, -15 - i * 20, 0);
                        buildingButton.transform.GetChild(0).GetComponent<Text>().text = component.GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetChild(0).GetComponent<Text>().text;
                        buildingButton.transform.GetChild(1).GetComponent<Text>().text = component.GetChild(0).GetChild(0).GetChild(0).GetChild(i).GetChild(1).GetComponent<Text>().text;
                        buildingButton.transform.GetComponent<Button>().onClick.AddListener(delegate
                        {
                            Transform newParent = editUser.transform.Find("AddBuildings");
                            UpdateUserBuildings(editComponent.GetChild(0).GetChild(0).GetChild(0).transform, newParent.GetChild(0).GetChild(0).GetChild(0).transform, buildingPrefab, buildingButton, i, userIndex);
                        });
                        buildingButton.transform.GetChild(2).gameObject.SetActive(false);
                        buildingButton.transform.GetChild(3).gameObject.SetActive(false);
                        buildingButton.transform.GetChild(4).gameObject.SetActive(false);
                    }
                }
            }
        }

        foreach (Transform viewComponent in viewUser.GetComponentsInChildren<Transform>())
        {
            if (viewComponent.gameObject.name == "Name")
            {
                viewComponent.gameObject.GetComponent<TMP_Text>().text = user.name;
            }

            if (viewComponent.gameObject.name == "Email")
            {
                viewComponent.gameObject.GetComponent<TMP_Text>().text = user.email;
            }

            if (viewComponent.gameObject.name == "Username")
            {
                viewComponent.gameObject.GetComponent<TMP_Text>().text = user.username;
            }

            if (viewComponent.gameObject.name == "UserCategory")
            {
                viewComponent.gameObject.GetComponent<TMP_Text>().text = user.userCategory;
            }

            if (viewComponent.gameObject.name == "AddBuildings")
            {
                viewComponent.gameObject.GetComponent<TMP_Text>().text = "";
                Transform buildings = editUser.transform.Find("AddBuildings").GetChild(0).GetChild(0).GetChild(0);

                for (int i = 0; i < buildings.childCount; i++)
                {
                    if (i != 0)
                    {
                        viewComponent.gameObject.GetComponent<TMP_Text>().text += ", ";
                    }

                    viewComponent.gameObject.GetComponent<TMP_Text>().text += buildings.GetChild(i).transform.GetChild(0).GetComponent<Text>().text;
                }

                if (viewComponent.gameObject.GetComponent<TMP_Text>().text == "")
                {
                    viewComponent.gameObject.GetComponent<TMP_Text>().text = "No buildings assigned yet!";
                }
            }

            if (viewComponent.gameObject.name == "AddBuildingsIds")
            {
                viewComponent.gameObject.GetComponent<TMP_Text>().text = "";
                Transform buildings = editUser.transform.Find("AddBuildings").GetChild(0).GetChild(0).GetChild(0);

                for (int i = 0; i < buildings.childCount; i++)
                {
                    if (i != 0)
                    {
                        viewComponent.gameObject.GetComponent<TMP_Text>().text += ", ";
                    }

                    viewComponent.gameObject.GetComponent<TMP_Text>().text += buildings.GetChild(i).transform.GetChild(1).GetComponent<Text>().text;
                }
            }
        }

        viewUser.SetActive(true);
        editUser.SetActive(false);
        Destroy(addUser);

        foreach (Transform viewComponent in viewUser.GetComponentsInChildren<Transform>())
        {
            if (viewComponent.gameObject.name == "DeleteButton")
            {
                viewComponent.gameObject.GetComponent<Button>().onClick.AddListener(delegate { DeleteUser(viewUser, editUser, user); });
            }
        }

        foreach (Transform editComponent in editUser.GetComponentsInChildren<Transform>())
        {
            if (editComponent.gameObject.name == "SaveButton")
            {
                editComponent.gameObject.GetComponent<Button>().onClick.AddListener(delegate { SaveUser(viewUser, editUser, user); });
            }
        }

        http.Instance.userList.Add(user);
        StartCoroutine(http.Instance.AddUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/insertOne", user.username, user.password, user.userCategory, user.name, user.email, user.buildings));
    }

    public void DeleteUser(GameObject viewUser, GameObject editUser, User user)
    {
        for (int i = 0; i < viewUserPanels.Count; i++)
        {
            if (viewUser == viewUserPanels[i])
            {
                viewUserPanels.RemoveAt(i);
                editUserPanels.RemoveAt(i);
                Destroy(viewUser);
                Destroy(editUser);
                StartCoroutine(http.Instance.DeleteUser("https://eu-central-1.aws.data.mongodb-api.com/app/data-efttphg/endpoint/data/v1/action/deleteOne", user._id));
                break;
            }
        }
    }

    public void UpdateUserBuildings(Transform parent, Transform newParent, GameObject prefab, GameObject self, int index, int user)
    {

        for (int i = index; i < parent.childCount; i++)
        {
            parent.GetChild(i).localPosition = new Vector3(70, -15 - (i - 1) * 20, 0);
        }

        //http.Instance.userList[user].buildingId.Add(self.transform.transform.GetChild(0).GetComponent<Text>().text);

        GameObject buildingButton = GameObject.Instantiate(prefab, new Vector3(0, 0, 0), Quaternion.identity, newParent);
        buildingButton.GetComponent<RectTransform>().sizeDelta = new Vector2(130, 20);
        buildingButton.transform.localPosition = new Vector3(70, -15 - (newParent.childCount - 1) * 20, 0);
        buildingButton.transform.GetChild(0).GetComponent<Text>().text = self.transform.GetChild(0).GetComponent<Text>().text;
        buildingButton.transform.GetChild(1).GetComponent<Text>().text = self.transform.GetChild(1).GetComponent<Text>().text;
        buildingButton.transform.GetComponent<Button>().onClick.AddListener(delegate
        {
            UpdateUserBuildings(newParent, parent, prefab, buildingButton, index, user);
        });
        buildingButton.transform.GetChild(2).gameObject.SetActive(false);
        buildingButton.transform.GetChild(3).gameObject.SetActive(false);
        buildingButton.transform.GetChild(4).gameObject.SetActive(false);

        Destroy(self);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
