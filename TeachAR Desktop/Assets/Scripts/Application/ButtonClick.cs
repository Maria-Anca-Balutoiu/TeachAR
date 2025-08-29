using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class ButtonClick : MonoBehaviour
{
    public void OnBuildingModeButtonClick()
    {
        Publisher<BuildingModeButtonClickEvent>.Instance.NotifyListener(new BuildingModeButtonClickEvent());
    }

    public void OnBehaviorsModeButtonClick()
    {
        Publisher<BehaviorsModeButtonClickEvent>.Instance.NotifyListener(new BehaviorsModeButtonClickEvent());
    }

    public void OnGenerationModeButtonClick()
    {
        Publisher<GenerationModeButtonClickEvent>.Instance.NotifyListener(new GenerationModeButtonClickEvent());
    }

    public void OnSimulationModeButtonClick()
    {
        Publisher<SimulationModeButtonClickEvent>.Instance.NotifyListener(new SimulationModeButtonClickEvent());
    }

    public void OnSelectBuildingButtonClick()
    {
        Publisher<SelectBuildingButtonClickEvent>.Instance.NotifyListener(new SelectBuildingButtonClickEvent());
    }

    public void OnPlaceWallsButtonClick()
    {
        Publisher<PlaceWallsButtonClickEvent>.Instance.NotifyListener(new PlaceWallsButtonClickEvent());
    }

    public void OnPlaceEdgesButtonClick()
    {
        Publisher<PlaceEdgesButtonClickEvent>.Instance.NotifyListener(new PlaceEdgesButtonClickEvent());
    }

    public void OnPlaceDoorsButtonClick()
    {
        FloorList.Instance.doorMenu.SetActive(true);
        FloorList.Instance.windowMenu.SetActive(false);
        FloorList.Instance.interestsMenu.SetActive(false);
        FloorList.Instance.elevatorMenu.SetActive(false);
        Publisher<PlaceDoorsButtonClickEvent>.Instance.NotifyListener(new PlaceDoorsButtonClickEvent());
    }

    public void OnPlaceWindowsButtonClick()
    {
        FloorList.Instance.windowMenu.SetActive(true);
        FloorList.Instance.doorMenu.SetActive(false);
        FloorList.Instance.interestsMenu.SetActive(false);
        FloorList.Instance.elevatorMenu.SetActive(false);
        Publisher<PlaceWindowsButtonClickEvent>.Instance.NotifyListener(new PlaceWindowsButtonClickEvent());
    }

    public void OnPlaceItemsButtonClick()
    {
        //ItemCategory itemCategory = transform.parent.GetComponent<ItemCategoryButtonsReference>().itemCategory;

        //Publisher<PlaceItemsButtonClickEvent>.Instance.NotifyListener(new PlaceItemsButtonClickEvent(itemCategory));
    }

    public void OnSelectRoleButtonClick()
    {
        BehaviorRole behaviorRole = transform.parent.GetComponent<BehaviorRoleButtonsReference>().behaviorRole;

        Publisher<SelectRoleButtonClickEvent>.Instance.NotifyListener(new SelectRoleButtonClickEvent(behaviorRole));
    }

    public void OnSelectBehaviorButtonClick()
    {
        Publisher<SelectBehaviorButtonClickEvent>.Instance.NotifyListener(new SelectBehaviorButtonClickEvent());
    }

    public void OnPlaceActivityButtonClick()
    {
        Publisher<PlaceActivityButtonClickEvent>.Instance.NotifyListener(new PlaceActivityButtonClickEvent());
    }

    public void OnDrawTransitionButtonClick()
    {
        Publisher<DrawTransitionButtonClickEvent>.Instance.NotifyListener(new DrawTransitionButtonClickEvent());
    }

    public void OnPlaceDecisionButtonClick()
    {
        Publisher<PlaceDecisionButtonClickEvent>.Instance.NotifyListener(new PlaceDecisionButtonClickEvent());
    }

    public void OnDrawTransitionTrueButtonClick()
    {
        Publisher<DrawTransitionTrueButtonClickEvent>.Instance.NotifyListener(new DrawTransitionTrueButtonClickEvent());
    }

    public void OnDrawTransitionFalseButtonClick()
    {
        Publisher<DrawTransitionFalseButtonClickEvent>.Instance.NotifyListener(new DrawTransitionFalseButtonClickEvent());
    }

    public void OnStartGenerationButtonClick()
    {
        Publisher<StartGenerationButtonClickEvent>.Instance.NotifyListener(new StartGenerationButtonClickEvent());
    }

    public void OnStopGenerationButtonClick()
    {
        Publisher<StopGenerationButtonClickEvent>.Instance.NotifyListener(new StopGenerationButtonClickEvent());
    }

    public void OnNewConfigurationButtonClick()
    {
        Publisher<NewConfigurationButtonClickEvent>.Instance.NotifyListener(new NewConfigurationButtonClickEvent());
    }

    public void OnBuildingMenuButtonClick()
    {
        if (ApplicationManager.Instance.graph.ConnectedComponents() == 0 || ApplicationManager.Instance.graph.ConnectedComponents() == 1)
        {
            Publisher<BuildingMenuButtonClickEvent>.Instance.NotifyListener(new BuildingMenuButtonClickEvent());
        }
        else
        {
            /* Display error message to connect all the nodes from the graph */
            ApplicationManager.Instance.StartCoroutine(ApplicationManager.Instance.Error("Please connect all items!"));
        }
    }

    public void OnAddBuildingButtonClick()
    {
        string buildingName = ApplicationManager.Instance.saveLoadInputField.text;
        Publisher<AddNewBuildingClickEvent>.Instance.NotifyListener(new AddNewBuildingClickEvent(buildingName));
    }

    public void OnSaveConfigurationButtonClick()
    {
        if (ApplicationManager.Instance.graph.ConnectedComponents() == 0 || ApplicationManager.Instance.graph.ConnectedComponents() == 1)
        {    
            Publisher<SaveConfigurationButtonClickEvent>.Instance.NotifyListener(new SaveConfigurationButtonClickEvent());
        }
        else
        {
            /* Display error message to connect all the nodes from the graph */
            ApplicationManager.Instance.StartCoroutine(ApplicationManager.Instance.Error("Please connect all items!"));
        }
    }

    public void OnLoadConfigurationButtonClick()
    {
        Publisher<LoadConfigurationButtonClickEvent>.Instance.NotifyListener(new LoadConfigurationButtonClickEvent());
    }

    public void OnQuitApplicationButtonClick()
    {
        Publisher<QuitApplicationButtonClickEvent>.Instance.NotifyListener(new QuitApplicationButtonClickEvent());
    }

    public void OnApplySaveButtonClick()
    {
        string fileName = ApplicationManager.Instance.saveLoadInputField.text;

        Publisher<ApplySaveButtonClickEvent>.Instance.NotifyListener(new ApplySaveButtonClickEvent(fileName));
    }

    public void OnApplyLoadButtonClick()
    {
        string buildingName = transform.GetChild(0).GetComponent<Text>().text;
        string id = transform.GetChild(1).GetComponent<Text>().text;

        Publisher<ApplyLoadButtonClickEvent>.Instance.NotifyListener(new ApplyLoadButtonClickEvent(buildingName, id, 
            transform.GetChild(2).gameObject, transform.GetChild(0).gameObject));
    }

    public void OnApplyCancelButtonClick()
    {
        Publisher<ApplyCancelButtonClickEvent>.Instance.NotifyListener(new ApplyCancelButtonClickEvent());
    }

    public void OnItemCategoryCreateButtonClick(Text text)
    {
        if (text.text != "New Item")
        {
            string itemName = text.text;
            Sprite sprite = ApplicationManager.Instance.itemCategorySprites[ApplicationManager.Instance.itemCategoryDropdown.value - 1];

            LogMessage.LogDebug("User clicked on the 'Create New Item Category' button for the item named '" + itemName + "'.");

            //new ItemCategory(itemName, sprite);

            //ApplicationManager.Instance.UpdateItemListButtons();
            if (itemName == "Interest Point")
            {
                FloorList.Instance.interestsMenu.SetActive(true);
            }
            else
            {
                FloorList.Instance.interestsMenu.SetActive(false);
            }


            if (itemName == "Stairs")
            {
                FloorList.Instance.stairsMenu.SetActive(true);
            }
            else
            {
                FloorList.Instance.stairsMenu.SetActive(false);
            }

            if (itemName == "Elevator")
            {
                FloorList.Instance.elevatorMenu.SetActive(true);
            }
            else
            {
                FloorList.Instance.elevatorMenu.SetActive(false);
            }

            ItemCategory itemCategory = new ItemCategory(itemName, sprite, ApplicationManager.Instance.itemCategorySprites.IndexOf(sprite), "");

            Publisher<PlaceItemsButtonClickEvent>.Instance.NotifyListener(new PlaceItemsButtonClickEvent(itemCategory));
        }
    }
    public void OnItemCategoryDeleteButtonClick()
    {
        ItemCategory itemCategory = transform.parent.GetComponent<ItemCategoryButtonsReference>().itemCategory;

        LogMessage.LogDebug("User clicked on the 'Delete Item Category' button for the item category '" + itemCategory.itemCategoryName + "'.");

        itemCategory.DeleteItemCategory();

        ApplicationManager.Instance.UpdateItemListButtons();

        /*UserInput.type = UserInputType.BUTTON_BUILDING_MODE;

        ApplicationState.GetInstance().HandleInput();*/
    }

    public void OnBehaviorRoleCreateButtonClick(InputField inputField)
    {
        string roleName = inputField.text;

        LogMessage.LogDebug("User clicked on the 'Create New Behavior Role' button for the role named '" + roleName + "'.");

        new BehaviorRole(roleName);

        ApplicationManager.Instance.UpdateRoleListButtons();
    }

    public void OnBehaviorRoleDeleteButtonClick()
    {
        BehaviorRole behaviorRole = transform.parent.GetComponent<BehaviorRoleButtonsReference>().behaviorRole;

        LogMessage.LogDebug("User clicked on the 'Delete Behavior Role' button for the role '" + behaviorRole.behaviorRoleName + "'.");

        behaviorRole.DeleteBehaviorRole();

        ApplicationManager.Instance.UpdateRoleListButtons();

        /*UserInput.type = UserInputType.BUTTON_BEHAVIORS_MODE;

        ApplicationState.GetInstance().HandleInput();*/
    }

    public void OnBehaviorAgentCreateButtonClick(InputField inputField)
    {
        string agentName = inputField.text;

        LogMessage.LogDebug("User clicked on the 'Create New Agent' button for the agent named '" + agentName + "'.");

        new Agent(ApplicationManager.Instance.behaviorRoleCurr, agentName);

        ApplicationManager.Instance.UpdateAgentListButtons(ApplicationManager.Instance.behaviorRoleCurr);
    }

    public void OnBehaviorAgentDeleteButtonClick()
    {
        Agent agent = transform.parent.GetComponent<AgentButtonsReference>().agent;

        LogMessage.LogDebug("User clicked on the 'Delete Agent' button for the agent '" + agent.agentName + "'.");

        agent.DeleteAgent();

        ApplicationManager.Instance.UpdateAgentListButtons(ApplicationManager.Instance.behaviorRoleCurr);
    }

    public void OnSelectedNodeApplyButtonClick()
    {
        BehaviorNode node = ApplicationManager.Instance.behaviorNodeCurr;

        node.itemTarget = ApplicationManager.Instance.itemCategories[ApplicationManager.Instance.targetItemDropdown.value - 1];
        node.activityDuration = int.Parse(ApplicationManager.Instance.activityDurationField.text);

        node.UpdateValidity();
        node.UpdateSprite(node.itemTarget.sprite);

        LogMessage.LogDebug("User clicked on the 'Selected Node Apply' button using item target '" + node.itemTarget.itemCategoryName + "' and " + node.activityDuration + " seconds activity duration.");
    }

    /*public void OnLoadApplyButtonClick()
    {
        UserInput.type = userInputType;
        UserInput.fileName = this.transform.GetChild(0).GetComponent<Text>().text;

        LogMessage.LogDebug("User clicked on the 'Apply Load' button.");

        ApplicationState.GetInstance().HandleInput();
    }*/

    public void OnFileButtonClick()
    {
        ApplicationManager.Instance.saveLoadInputField.text = transform.GetChild(0).GetComponent<Text>().text;
    }

    public void OnTestDijkstra()
    {
        System.Random random = new System.Random();
        int source = random.Next(0, ApplicationManager.Instance.graph.graphList.Count);
        int destination = random.Next(0, ApplicationManager.Instance.graph.graphList.Count);
        ApplicationManager.Instance.graph.PrintGraph();
        Debug.Log(string.Format("Source: {0}", source));
        Debug.Log(string.Format("Destination: {0}", destination));
        ApplicationManager.Instance.graph.Dijkstra(source, destination, true);
    }
}
