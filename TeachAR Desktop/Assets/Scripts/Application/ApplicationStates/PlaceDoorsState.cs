using MongoDB.Driver;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.ComTypes;
using Unity.VisualScripting;
using UnityEngine;

public class PlaceDoorsState : State,
    IListener<GroundHoverEvent>,
    IListener<WallHoverEvent>,
    IListener<WallLeftClickEvent>,
    IListener<RightClickEvent>
{
    private static PlaceDoorsState instance = null;

    public static PlaceDoorsState Instance { get { if (instance == null) { instance = new PlaceDoorsState(); } return instance; } }

    private PlaceDoorsState()
    {
        stateName = "Place Doors";

        AddPublisher(Publisher<GroundHoverEvent>.Instance);
        AddPublisher(Publisher<WallHoverEvent>.Instance);
        AddPublisher(Publisher<WallLeftClickEvent>.Instance);
        AddPublisher(Publisher<RightClickEvent>.Instance);
    }

    protected override void OnEntry()
    {
        if (ApplicationManager.Instance.reselect == true)
        {
            ApplicationManager.Instance.oldPosition = ApplicationManager.Instance.doorCurr.gameObject.transform.position;
            ApplicationManager.Instance.oldForward = ApplicationManager.Instance.doorCurr.gameObject.transform.forward;
            ApplicationManager.Instance.doorCurr.gameObject.transform.GetChild(0).GetComponent<MeshRenderer>().material = ApplicationManager.Instance.buildingGhostMaterial;
            ApplicationManager.Instance.doorCurr.gameObject.transform.GetChild(1).GetComponent<MeshRenderer>().material = ApplicationManager.Instance.buildingGhostMaterial;
            ApplicationManager.Instance.doorCurr.isReal = false;
            ApplicationManager.Instance.reselect = false;
            ApplicationManager.Instance.reselectPlacement = true;
        }
        else
        {
            ApplicationManager.Instance.doorCurr = new Door(ApplicationManager.Instance.mousePositionWorld, 0, 1.5f, FloorList.Instance.floors[FloorList.Instance.edit].level.ToString(), 
                false, "", "", "", new List<string>(), "", new List<string>(), new List<string>(), new List<string>(), new List<List<string>>(), "");
        }
    }
    protected override void OnExit()
    {
        BuildingEntity.DeleteBuildingIfGhost(ApplicationManager.Instance.doorCurr);
        ApplicationManager.Instance.doorCurr = null;
    }
    public void OnEvent(GroundHoverEvent iEvent)
    {
        ApplicationManager.Instance.doorCurr.rotationAngle = 0;

        BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.doorCurr, iEvent.position);
    }

    public void OnEvent(WallHoverEvent iEvent)
    {
        Vector2 wallDir = (iEvent.wall.junctionTwo.position - iEvent.wall.junctionOne.position).normalized;

        float rotationAngle = 90 - Mathf.Rad2Deg * Mathf.Atan2(wallDir.y, wallDir.x);

        ApplicationManager.Instance.doorCurr.rotationAngle = rotationAngle;

        BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.doorCurr, iEvent.position);
    }

    public void RecreateWalls()
    {
        /* Find the junctions surrounding the old door */
        Vector3 positionOne = ApplicationManager.Instance.oldPosition - (ApplicationManager.Instance.oldForward * (ApplicationManager.Instance.doorCurr.gameObject.transform.localScale.z + Constant.BUILDING_WIDTH) / 2);
        Vector3 positionTwo = ApplicationManager.Instance.oldPosition + (ApplicationManager.Instance.oldForward * (ApplicationManager.Instance.doorCurr.gameObject.transform.localScale.z + Constant.BUILDING_WIDTH) / 2);

        Junction junctionOne = new Junction();
        Junction junctionTwo = new Junction();

        /* Find the walls surrounding the old door and destroy them. Find the exterior junctions of these walls */
        for (int i = 0; i < ApplicationManager.Instance.walls.Count; i++)
        {
            /* Check if the wall has the first junction among the ones surrounding the old door */
            if (ApplicationManager.Instance.walls[i].junctionOne.position == new Vector2(positionOne.x, positionOne.z) ||
                ApplicationManager.Instance.walls[i].junctionOne.position == new Vector2(positionTwo.x, positionTwo.z))
            {
                /* Remove the lines */
                for (int j = 0; j < ApplicationManager.Instance.lines.Count; j++)
                {
                    if (ApplicationManager.Instance.walls[i].line == ApplicationManager.Instance.lines[j])
                    {
                        GameObject.Destroy(ApplicationManager.Instance.lines[j].gameObject);
                        ApplicationManager.Instance.lines.RemoveAt(j);
                        j -= 1;
                        break;
                    }
                }

                /* Find the other junction from the wall */
                if (ApplicationManager.Instance.walls[i].junctionOne.position == new Vector2(positionOne.x, positionOne.z))
                {
                    for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                    {
                        if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionTwo.position)
                        {
                            junctionOne = ApplicationManager.Instance.junctions[j];
                            break;
                        }
                    }
                }
                else
                {
                    for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                    {
                        if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionTwo.position)
                        {
                            junctionTwo = ApplicationManager.Instance.junctions[j];
                            break;
                        }
                    }
                }

                /* Destroy the wall */
                GameObject.Destroy(ApplicationManager.Instance.walls[i].gameObject);
                ApplicationManager.Instance.walls.RemoveAt(i);
                i -= 1;
            }
            else
            {
                /* Check if the wall has the second junction among the ones surrounding the old door */
                if (ApplicationManager.Instance.walls[i].junctionTwo.position == new Vector2(positionOne.x, positionOne.z) ||
                    ApplicationManager.Instance.walls[i].junctionTwo.position == new Vector2(positionTwo.x, positionTwo.z))
                {
                    /* Remove the lines */
                    for (int j = 0; j < ApplicationManager.Instance.lines.Count; j++)
                    {
                        if (ApplicationManager.Instance.walls[i].line == ApplicationManager.Instance.lines[j])
                        {
                            GameObject.Destroy(ApplicationManager.Instance.lines[j].gameObject);
                            ApplicationManager.Instance.lines.RemoveAt(j);
                            j -= 1;
                            break;
                        }
                    }

                    /* Find the other junction from the wall */
                    if (ApplicationManager.Instance.walls[i].junctionTwo.position == new Vector2(positionOne.x, positionOne.z))
                    {
                        for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                        {
                            if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionOne.position)
                            {
                                junctionOne = ApplicationManager.Instance.junctions[j];
                                break;
                            }
                        }
                    }
                    else
                    {
                        for (int j = 0; j < ApplicationManager.Instance.junctions.Count; j++)
                        {
                            if (ApplicationManager.Instance.junctions[j].position == ApplicationManager.Instance.walls[i].junctionOne.position)
                            {
                                junctionTwo = ApplicationManager.Instance.junctions[j];
                                break;
                            }
                        }
                    }

                    /* Destroy the wall */
                    GameObject.Destroy(ApplicationManager.Instance.walls[i].gameObject);
                    ApplicationManager.Instance.walls.RemoveAt(i);
                    i -= 1;
                }
            }
        }

        /* Destroy the junctions surrounding the old door */
        for (int i = 0; i < ApplicationManager.Instance.junctions.Count; i++)
        {
            if (ApplicationManager.Instance.junctions[i].position == new Vector2(positionOne.x, positionOne.z) ||
                ApplicationManager.Instance.junctions[i].position == new Vector2(positionTwo.x, positionTwo.z))
            {
                GameObject.Destroy(ApplicationManager.Instance.junctions[i].gameObject);
                ApplicationManager.Instance.junctions.RemoveAt(i);
                i -= 1;
            }
        }

        /* Recreate the wall */
        new Wall(junctionOne, junctionTwo, "", true);
    }

    public void OnEvent(WallLeftClickEvent iEvent)
    {
        /* Place the new door and recreate the walls surrounding it */
        Vector2 wallDir = (iEvent.wall.junctionTwo.position - iEvent.wall.junctionOne.position).normalized;

        float rotationAngle = 90 - Mathf.Rad2Deg * Mathf.Atan2(wallDir.y, wallDir.x);

        ApplicationManager.Instance.doorCurr.rotationAngle = rotationAngle;

        BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.doorCurr, iEvent.position);

        Junction newJunctionOne = new Junction(iEvent.position - wallDir * (ApplicationManager.Instance.doorCurr.gameObject.transform.localScale.z + Constant.BUILDING_WIDTH) / 2, rotationAngle, "", true, true);
        Junction newJunctionTwo = new Junction(iEvent.position + wallDir * (ApplicationManager.Instance.doorCurr.gameObject.transform.localScale.z + Constant.BUILDING_WIDTH) / 2, rotationAngle, "", true, true);

        new Wall(iEvent.wall.junctionOne, newJunctionOne, "", true);
        new Wall(iEvent.wall.junctionTwo, newJunctionTwo, "", true);
        iEvent.wall.DeleteBuilding();

        BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.doorCurr);

        if (ApplicationManager.Instance.reselectPlacement == true)
        {
            /* Recreate the walls sorrounding the old door */
            RecreateWalls();

            ApplicationManager.Instance.reselectPlacement = false;
            ApplicationManager.Instance.oldPosition = Vector3.zero;
            ApplicationManager.Instance.oldForward = Vector3.forward;
            FloorList.Instance.doorMenu.gameObject.SetActive(false);
            BuildingModeState.Instance.ChangeChildState(SelectBuildingState.Instance);
        }
        else
        {
            RestartState();
        }
    }

    public void OnEvent(RightClickEvent iEvent)
    {
        BuildingModeState.Instance.ChangeChildState(SelectBuildingState.Instance);
    }
}