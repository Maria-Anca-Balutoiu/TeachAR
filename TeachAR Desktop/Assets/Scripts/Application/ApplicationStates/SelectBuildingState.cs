using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectBuildingState : State
{
    private static SelectBuildingState instance = null;

    public static SelectBuildingState Instance { get { if (instance == null) { instance = new SelectBuildingState(); } return instance; } }

    private SelectBuildingState()
    {
        stateName = "Select Building";
    }

    protected override void OnEntry()
    {
        FloorList.Instance.interestsMenu.SetActive(false);
        FloorList.Instance.stairsMenu.SetActive(false);
        FloorList.Instance.elevatorMenu.SetActive(false);
        FloorList.Instance.doorMenu.SetActive(false);
        FloorList.Instance.windowMenu.SetActive(false);
    }

    protected override void OnExit() { }
}