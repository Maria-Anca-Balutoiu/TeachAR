using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlaceItemsState : State,
    IListener<GroundHoverEvent>,
    IListener<GroundLeftClickEvent>,
    IListener<ItemLeftClickEvent>,
    IListener<RightClickEvent>
{
    private static PlaceItemsState instance = null;

    public static PlaceItemsState Instance { get { if (instance == null) { instance = new PlaceItemsState(); } return instance; } }

    /* === OK === */
    private PlaceItemsState()
    {
        stateName = "Place Items";
        AddPublisher(Publisher<GroundHoverEvent>.Instance);
        AddPublisher(Publisher<GroundLeftClickEvent>.Instance);
        AddPublisher(Publisher<ItemLeftClickEvent>.Instance);
        AddPublisher(Publisher<RightClickEvent>.Instance);
    }

    /* === OK === */
    protected override void OnEntry()
    {
        if (ApplicationManager.Instance.reselect == true)
        {
            ApplicationManager.Instance.itemCurr.isReal = false;
            ApplicationManager.Instance.reselect = false;
            ApplicationManager.Instance.reselectPlacement = true;
        }
        else
        {
            ApplicationManager.Instance.itemCurr = new Item(ApplicationManager.Instance.itemCategoryCurr, ApplicationManager.Instance.mousePositionWorld, false);
        }
    }

    /* === OK === */
    protected override void OnExit()
    {
        BuildingEntity.DeleteBuildingIfGhost(ApplicationManager.Instance.itemCurr);

        ApplicationManager.Instance.itemCurr = null;
    }

    public void OnEvent(GroundHoverEvent iEvent)
    {
        BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.itemCurr, iEvent.position);

        if (EventSystem.current.currentSelectedGameObject == null ||
                (EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>() == null &&
                EventSystem.current.currentSelectedGameObject.GetComponent<InputField>() == null))
        {
            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                ApplicationManager.Instance.itemCurr.gameObject.transform.rotation = Quaternion.Euler(ApplicationManager.Instance.itemCurr.gameObject.transform.eulerAngles.x,
                                                                                                      ApplicationManager.Instance.itemCurr.gameObject.transform.eulerAngles.y + 90,
                                                                                                      ApplicationManager.Instance.itemCurr.gameObject.transform.eulerAngles.z);
            }
        }
    }

    /* === OK === */
    public void OnEvent(GroundLeftClickEvent iEvent)
    {
        BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.itemCurr, iEvent.position);

        BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.itemCurr);

        if (ApplicationManager.Instance.reselectPlacement == true)
        {
            ApplicationManager.Instance.reselectPlacement = false;
            
            for (int i = 0; i < FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items.Count; i++)
            {
                if (FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items[i].itemCategoryName == "Stairs" ||
                    FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items[i].itemCategoryName == "Elevator")
                {
                    for (int j = 0; j < FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items[i].items.Count; j++)
                    {
                        if (FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items[i].items[j].position ==
                            new Vector2(ApplicationManager.Instance.oldPosition.x, ApplicationManager.Instance.oldPosition.z))
                        {
                            FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items[i].items[j].position = ApplicationManager.Instance.itemCurr.position;
                            FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items[i].items[j].rotation = ApplicationManager.Instance.itemCurr.rotation;
                            ApplicationManager.Instance.oldPosition = Vector3.zero;
                            ApplicationManager.Instance.oldRotation = Quaternion.identity;
                        }
                    }
                }
            }

            BuildingModeState.Instance.ChangeChildState(SelectBuildingState.Instance);
        }
        else
        {
            RestartState();
        }
    }

    public void OnEvent(ItemLeftClickEvent iEvent)
    {

    }

    /* === OK === */
    public void OnEvent(RightClickEvent iEvent)
    {
        if (ApplicationManager.Instance.itemCategoryCurr.itemCategoryName == "Elevator")
        {
            ApplicationManager.Instance.elevatorCount -= 1;
        }
        else
        {
            if (ApplicationManager.Instance.itemCategoryCurr.itemCategoryName == "Stairs")
            {
                ApplicationManager.Instance.stairsCount -= 1;
            }
            else
            {
                if (ApplicationManager.Instance.itemCategoryCurr.itemCategoryName == "Control Point")
                {
                    ApplicationManager.Instance.controlPointCount -= 1;
                }
                else
                {
                    if (ApplicationManager.Instance.itemCategoryCurr.itemCategoryName == "Interest Point")
                    {
                        ApplicationManager.Instance.interestPointCount -= 1;
                    }
                }
            }
        }

        for (int i = 0; i < FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items.Count; i++)
        {
            if (FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items[i].itemCategoryName == "Stairs")
            {
                for (int j = 0; j < FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items[i].items.Count; j++)
                {
                    if (FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items[i].items[j].position ==
                        new Vector2(ApplicationManager.Instance.oldPosition.x, ApplicationManager.Instance.oldPosition.z))
                    {
                        FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items[i].items[j].connectionFloor =
                            int.Parse(FloorList.Instance.floors[ApplicationManager.Instance.itemCurr.connectionFloor].items[i].items[j].floor);
                        ApplicationManager.Instance.oldPosition = Vector3.zero;
                        ApplicationManager.Instance.oldRotation = Quaternion.identity;
                    }
                }
            }
        }

        BuildingModeState.Instance.ChangeChildState(SelectBuildingState.Instance);
    }
}