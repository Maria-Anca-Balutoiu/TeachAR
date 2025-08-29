using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public interface IEvent { }

public class RightClickEvent : IEvent
{
    public RightClickEvent()
    {
        FloorList.Instance.doorMenu.SetActive(false);
        FloorList.Instance.windowMenu.SetActive(false);
        LogMessage.LogDebug("User right clicked.");
    }
}

public class GenerationModeButtonClickEvent : IEvent
{
    public GenerationModeButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Generation Mode' button.");
    }
}

public class StartGenerationButtonClickEvent : IEvent
{
    public StartGenerationButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Start Generation' button.");
    }
}

public class StopGenerationButtonClickEvent : IEvent
{
    public StopGenerationButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Stop Generation' button.");
    }
}

public class ApplySaveButtonClickEvent : IEvent
{
    public string fileName { get; }

    public ApplySaveButtonClickEvent(string fileName)
    {
        this.fileName = fileName;

        LogMessage.LogDebug("User clicked on the 'Apply Save' button.");
    }
}

public class ApplyLoadButtonClickEvent : IEvent
{
    public string buildingName { get; }
    public string id { get; }
    public GameObject editName { get; }
    public GameObject viewName { get; }

    public ApplyLoadButtonClickEvent(string buildingName, string id, GameObject editName, GameObject viewName)
    {
        this.buildingName = buildingName;
        this.id = id;
        this.editName = editName;
        this.viewName = viewName;

        LogMessage.LogDebug("User clicked on the 'Apply Load' button.");
    }
}

public class AddNewBuildingClickEvent : IEvent
{
    public string name { get; }

    public AddNewBuildingClickEvent(string name)
    {
        this.name = name;
    }
}

public class ApplyCancelButtonClickEvent : IEvent
{
    public ApplyCancelButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Apply Cancel' button.");
    }
}

public class BuildingModeButtonClickEvent : IEvent
{
    public BuildingModeButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Building Mode' button.");
    }
}

public class SelectBuildingButtonClickEvent : IEvent
{
    public SelectBuildingButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Select Building' button.");
    }
}

public class PlaceWallsButtonClickEvent : IEvent
{
    public PlaceWallsButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Place Walls' button.");
    }
}

public class PlaceEdgesButtonClickEvent : IEvent
{
    public PlaceEdgesButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Place Edges' button.");
    }
}

public class PlaceDoorsButtonClickEvent : IEvent
{
    public PlaceDoorsButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Place Doors' button.");
    }
}

public class PlaceWindowsButtonClickEvent : IEvent
{
    public PlaceWindowsButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Place Windows' button.");
    }
}

public class PlaceItemsButtonClickEvent : IEvent
{
    public ItemCategory itemCategory { get; }

    public PlaceItemsButtonClickEvent(ItemCategory itemCategory)
    {
        this.itemCategory = itemCategory;

        LogMessage.LogDebug("User clicked on the item category button for '" + itemCategory.itemCategoryName + "'.");
    }
}

public class BehaviorsModeButtonClickEvent : IEvent
{
    public BehaviorsModeButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Behaviors Mode' button.");
    }
}

public class SelectBehaviorButtonClickEvent : IEvent
{
    public SelectBehaviorButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Select Behavior' button.");
    }
}

public class PlaceActivityButtonClickEvent : IEvent
{
    public PlaceActivityButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Place Activity' button.");
    }
}

public class DrawTransitionButtonClickEvent : IEvent
{
    public DrawTransitionButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Draw Transition' button.");
    }
}

public class PlaceDecisionButtonClickEvent : IEvent
{
    public PlaceDecisionButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Place Decision' button.");
    }
}

public class DrawTransitionTrueButtonClickEvent : IEvent
{
    public DrawTransitionTrueButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Draw Transition True' button.");
    }
}

public class DrawTransitionFalseButtonClickEvent : IEvent
{
    public DrawTransitionFalseButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Draw Transition False' button.");
    }
}

public class SelectRoleButtonClickEvent : IEvent
{
    public BehaviorRole behaviorRole { get; }

    public SelectRoleButtonClickEvent(BehaviorRole behaviorRole)
    {
        this.behaviorRole = behaviorRole;

        LogMessage.LogDebug("User clicked on the behavior role button for '" + behaviorRole.behaviorRoleName + "'.");
    }
}

public class BehaviorNodeLeftClickDownEvent : IEvent
{
    public BehaviorNode behaviorNode { get; }

    public BehaviorNodeLeftClickDownEvent(BehaviorNode behaviorNode)
    {
        this.behaviorNode = behaviorNode;

        LogMessage.LogDebug("User clicked on a behavior node button for '" + behaviorNode.behaviorRole.behaviorRoleName + "'.");
    }
}

public class BehaviorPanelLeftClickEvent : IEvent
{
    public Vector2 position { get; }

    public BehaviorPanelLeftClickEvent(Vector2 position)
    {
        this.position = position;

        LogMessage.LogDebug("User left clicked on the behavior panel.");
    }
}

public class LeftClickHoldEvent : IEvent
{
    public Vector2 position { get; }

    public LeftClickHoldEvent(Vector2 position)
    {
        this.position = position;
    }
}

public class LeftClickUpEvent : IEvent { }

public class SimulationModeButtonClickEvent : IEvent
{
    public SimulationModeButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Simulation Mode' button.");
    }
}

public class BuildingMenuButtonClickEvent : IEvent
{
    public BuildingMenuButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Buildings Menu Button' button.");
    }
}

public class NewConfigurationButtonClickEvent : IEvent
{
    public NewConfigurationButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'New Configuration' button.");
    }
}

public class SaveConfigurationButtonClickEvent : IEvent
{
    public SaveConfigurationButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Save Configuration' button.");
    }
}

public class LoadConfigurationButtonClickEvent : IEvent
{
    public LoadConfigurationButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Load Configuration' button.");
    }
}

public class QuitApplicationButtonClickEvent : IEvent
{
    public QuitApplicationButtonClickEvent()
    {
        LogMessage.LogDebug("User clicked on the 'Quit Application' button.");
    }
}

public class GroundHoverEvent : IEvent
{
    public Vector2 position { get; }

    public GroundHoverEvent(Vector2 position)
    {
        this.position = position;
    }
}

public class GroundLeftClickEvent : IEvent
{
    public Vector2 position { get; }

    public GroundLeftClickEvent(Vector2 position)
    {
        this.position = position;

        if (ApplicationManager.Instance.itemCurr != null)
        {
            if (ApplicationManager.Instance.itemCurr.itemCategory.itemCategoryName == "Elevator")
            {
                ApplicationManager.Instance.itemCurr.gameObject.tag = "Elevator";
            }
            else
            {
                if (ApplicationManager.Instance.itemCurr.itemCategory.itemCategoryName == "Stairs")
                {
                    ApplicationManager.Instance.itemCurr.gameObject.tag = "Stairs";
                }
                else
                {
                    if (ApplicationManager.Instance.itemCurr.itemCategory.itemCategoryName == "Interest Point")
                    {
                        ApplicationManager.Instance.itemCurr.gameObject.tag = "InterestPoint";
                    }
                    else
                    {
                        if (ApplicationManager.Instance.itemCurr.itemCategory.itemCategoryName == "Control Point")
                        {
                            ApplicationManager.Instance.itemCurr.gameObject.tag = "ControlPoint";
                        }
                    }
                }
            }

            if (ApplicationManager.Instance.reselectPlacement == false)
            {
                if (ApplicationManager.Instance.itemCurr.itemCategory.itemCategoryName == "Interest Point")
                {
                    if (FloorList.Instance.canvasInterestPointList.transform.childCount < ApplicationManager.Instance.interestPointCount)
                    {
                        FloorList.Instance.AddInterestPoint();
                    }
                }

                if (ApplicationManager.Instance.itemCurr.itemCategory.itemCategoryName == "Stairs")
                {
                    if (FloorList.Instance.canvasStairsList.transform.childCount < ApplicationManager.Instance.stairsCount)
                    {
                        FloorList.Instance.AddStairs("", "1", "2");
                    }
                }

                if (ApplicationManager.Instance.itemCurr.itemCategory.itemCategoryName == "Elevator")
                {
                    if (FloorList.Instance.edit != 0)
                    {
                        FloorList.Instance.ResetMap(FloorList.Instance.edit, 0);
                        FloorList.Instance.ResetMap(0, FloorList.Instance.edit);
                        //    reset = true;
                    }
                    else
                    {
                        if (FloorList.Instance.floors.Count > 1)
                        {
                            FloorList.Instance.ResetMap(FloorList.Instance.edit, 1);
                            FloorList.Instance.ResetMap(1, FloorList.Instance.edit);
                        }
                    }

                    FloorList.Instance.AddElevator(ApplicationManager.Instance.itemCurr.gameObject.transform.GetChild(0).gameObject.GetComponent<TextMesh>().text, ApplicationManager.Instance.elevatorCount, int.Parse(ApplicationManager.Instance.itemCurr.floor), ApplicationManager.Instance.itemCurr.position, ApplicationManager.Instance.itemCurr.rotation, "1");
                }
            }
        }

        LogMessage.LogDebug("User left clicked on the ground.");
    }
}

public class JunctionHoverEvent : IEvent
{
    public Junction junction { get; }

    public JunctionHoverEvent(Junction junction)
    {
        this.junction = junction;
    }
}

public class JunctionLeftClickEvent : IEvent
{
    public Junction junction { get; }

    public JunctionLeftClickEvent(Junction junction)
    {
        this.junction = junction;

        LogMessage.LogDebug("User left clicked on a junction.");
    }
}

public class WallHoverEvent : IEvent
{
    public Wall wall { get; }
    public Vector2 position { get; }

    public WallHoverEvent(Wall wall, Vector2 position)
    {
        this.wall = wall;
        this.position = position;
    }
}

/* === OK === */
public class WallLeftClickEvent : IEvent
{
    public Wall wall { get; }
    public Vector2 position { get; }

    public WallLeftClickEvent(Wall wall, Vector2 position, GameObject model3D)
    {
        this.wall = wall;
        this.position = position;

        if (ApplicationManager.Instance.reselectPlacement == false)
        { 
            if (ApplicationManager.Instance.doorCurr != null)
            {
                FloorList.Instance.AddDoor("1.5", model3D);
            }

            if (ApplicationManager.Instance.windowCurr != null)
            {
                FloorList.Instance.AddWindow("3", model3D);
            }
        }

        LogMessage.LogDebug("User left clicked on a wall.");
    }
}

public class DoorLeftClickEvent : IEvent
{
    public Door door { get; }

    public DoorLeftClickEvent(Door door)
    {
        this.door = door;

        LogMessage.LogDebug("User left clicked on a door.");
    }
}

public class DoorLeftClickReselectEvent : IEvent
{
    public Door door { get; }

    public DoorLeftClickReselectEvent(Door door)
    {
        this.door = door;

        LogMessage.LogDebug("User left clicked on a door and reselected it.");
    }
}

public class WindowLeftClickEvent : IEvent
{
    public Window window { get; }

    public WindowLeftClickEvent(Window window)
    {
        this.window = window;

        LogMessage.LogDebug("User left clicked on a window and reselected it.");
    }
}

public class ItemHoverEvent : IEvent
{
    public Vector2 position { get; }

    public ItemHoverEvent(Vector2 position)
    {
        this.position = position;
    }
}

public class ItemLeftClickEvent : IEvent
{
    public Item item { get; }

    public ItemLeftClickEvent(Item item)
    {
        this.item = item;

        LogMessage.LogDebug("User left clicked on a special item.");
    }
}

public class ItemLeftClickReselectEvent : IEvent
{
    public Item item { get; }

    public ItemLeftClickReselectEvent(Item item)
    {
        this.item = item;

        LogMessage.LogDebug("User left clicked on a special item and reselected it.");
    }
}