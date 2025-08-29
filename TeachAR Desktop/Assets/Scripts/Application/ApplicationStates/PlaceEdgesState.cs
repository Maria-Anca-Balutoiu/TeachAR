using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.InteropServices.ComTypes;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PlaceEdgesState : State,
    IListener<GroundHoverEvent>,
    IListener<ItemHoverEvent>,
    IListener<ItemLeftClickEvent>,
    IListener<DoorLeftClickEvent>,
    IListener<RightClickEvent>
{
    private static PlaceEdgesState instance = null;

    public static PlaceEdgesState Instance { get { if (instance == null) { instance = new PlaceEdgesState(); } return instance; } }

    private PlaceEdgesState()
    {
        stateName = "Place Edges";

        AddPublisher(Publisher<GroundHoverEvent>.Instance);
        AddPublisher(Publisher<ItemHoverEvent>.Instance);
        AddPublisher(Publisher<ItemLeftClickEvent>.Instance);
        AddPublisher(Publisher<DoorLeftClickEvent>.Instance);
        AddPublisher(Publisher<RightClickEvent>.Instance);
    }

    protected override void OnEntry()
    {
        ApplicationManager.Instance.drawGraph = true;
        ApplicationManager.Instance.nodeCurr = null;
    }

    protected override void OnExit()
    {
        BuildingEntity.DeleteBuildingIfGhost(ApplicationManager.Instance.edgeCurr);
        ApplicationManager.Instance.itemCurr = null;
        ApplicationManager.Instance.doorCurr = null;
        ApplicationManager.Instance.edgeCurr = null;
    }

    public void OnEvent(GroundHoverEvent iEvent)
    {
        if (ApplicationManager.Instance.nodeCurr != null)
        {
            ApplicationManager.Instance.edgeCurr.positionTwo = iEvent.position;
            BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.edgeCurr, iEvent.position);
        }
    }

    public void OnEvent(ItemHoverEvent iEvent)
    {
        if (ApplicationManager.Instance.nodeCurr != null)
        {
            ApplicationManager.Instance.edgeCurr.positionTwo = iEvent.position;
            BuildingEntity.UpdateGameObjectIfGhost(ApplicationManager.Instance.edgeCurr, iEvent.position);
        }
    }

    public void OnEvent(ItemLeftClickEvent iEvent)
    {
        if (ApplicationManager.Instance.nodeCurr == null)
        {
            ApplicationManager.Instance.nodeCurr = iEvent.item;
            ApplicationManager.Instance.edgeCurr = new Edge(ApplicationManager.Instance.nodeCurr.position, iEvent.item.position, 
                ApplicationManager.Instance.nodeCurr.gameObject.transform.GetChild(0).gameObject.GetComponent<TextMesh>().text, "",
                int.Parse(ApplicationManager.Instance.nodeCurr.floor), int.Parse(ApplicationManager.Instance.nodeCurr.floor), "", false);
        }
        else
        {
            ApplicationManager.Instance.edgeCurr.positionTwo = iEvent.item.position;
            ApplicationManager.Instance.edgeCurr.nameTwo = iEvent.item.gameObject.transform.GetChild(0).gameObject.GetComponent<TextMesh>().text;
            BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.edgeCurr);
            ApplicationManager.Instance.nodeCurr = iEvent.item;
            ApplicationManager.Instance.edgeCurr = new Edge(ApplicationManager.Instance.nodeCurr.position, iEvent.item.position, 
                ApplicationManager.Instance.nodeCurr.gameObject.transform.GetChild(0).gameObject.GetComponent<TextMesh>().text, "",
                int.Parse(ApplicationManager.Instance.nodeCurr.floor), int.Parse(ApplicationManager.Instance.nodeCurr.floor), "", false);
        }
    }

    public void OnEvent(DoorLeftClickEvent iEvent)
    {
        if (ApplicationManager.Instance.nodeCurr == null)
        {
            ApplicationManager.Instance.nodeCurr = new Item(iEvent.door.position, false);
            ApplicationManager.Instance.edgeCurr = new Edge(ApplicationManager.Instance.nodeCurr.position, iEvent.door.position,
                "Door", "", int.Parse(iEvent.door.floor), int.Parse(iEvent.door.floor), "", false);
        }
        else
        {
            ApplicationManager.Instance.edgeCurr.positionTwo = iEvent.door.position;
            ApplicationManager.Instance.edgeCurr.nameTwo = "Door";
            BuildingEntity.ConvertToRealBuildingIfGhost(ApplicationManager.Instance.edgeCurr);
            ApplicationManager.Instance.nodeCurr = new Item(iEvent.door.position, false);
            ApplicationManager.Instance.edgeCurr = new Edge(ApplicationManager.Instance.nodeCurr.position, iEvent.door.position,
                "Door", "", int.Parse(iEvent.door.floor), int.Parse(iEvent.door.floor), "", false);
        }

        iEvent.door.gameObject.transform.gameObject.tag = "Door";
    }

    public void OnEvent(RightClickEvent iEvent)
    {
        if (ApplicationManager.Instance.nodeCurr == null)
        {
            ApplicationManager.Instance.graph.CreateGraph();
            ApplicationManager.Instance.drawGraph = false;
            BuildingModeState.Instance.ChangeChildState(SelectBuildingState.Instance);

            // TODO mutat la save
            //if (ApplicationManager.Instance.graph.ConnectedComponents() == 1)
            //{
            //    ApplicationManager.Instance.drawGraph = false;
            //    BuildingModeState.Instance.ChangeChildState(SelectBuildingState.Instance);
            //}
            //else
            //{
            //    ApplicationManager.Instance.StartCoroutine(ApplicationManager.Instance.ConnectedComponentsError());
            //}
        }
        else
        {
            RestartState();
        }
    }
}
