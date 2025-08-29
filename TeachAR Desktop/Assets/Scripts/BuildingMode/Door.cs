using System;
using UnityEngine;
using System.Collections.Generic;

public class Door : BuildingEntity
{
    public Vector2 position;
    public float rotationAngle;
    public string floor;
    public float width;
    public Info info;
    public string _id;

    public Door()
    {

    }

    /* === OK === */
    public Door(Vector2 position, float rotationAngle, float width, String floor, bool isReal, string title, string description, string audio, 
        List<string> images, string video, List<string> obj, List<string> mtl, List<string> pngInfo, List<List<string>> png, string _id)
    {
        this.info = new Info(title, description, audio, images, video, obj, mtl, pngInfo, png);
        this.position = position;
        this.rotationAngle = rotationAngle;
        this.floor = floor;
        this.isReal = false;
        this.width = width;
        this._id = _id;

        gameObject = GameObject.Instantiate(ApplicationManager.Instance.doorPrefab, ApplicationManager.Instance.buildingsContainer.transform);
        gameObject.GetComponent<DoorReference>().door = this;
        UpdateGameObject(position);

        if (isReal)
        {
            FloorList.Instance.AddDoor(width.ToString(), gameObject);
            ConvertToRealBuilding();
        }
    }

    ///* === OK === */
    //public Door(Vector2 position, float rotationAngle, String floor, float width, bool isReal)
    //{
    //    this.position = position;
    //    this.rotationAngle = rotationAngle;
    //    this.floor = floor;
    //    this.isReal = false;
    //    this.width = width;

    //    gameObject = GameObject.Instantiate(ApplicationManager.Instance.doorPrefab, ApplicationManager.Instance.buildingsContainer.transform);
    //    gameObject.GetComponent<DoorReference>().door = this;
    //    UpdateGameObject(position);

    //    if (isReal)
    //    {
    //        FloorList.Instance.AddDoor(width.ToString(), gameObject);
    //        ConvertToRealBuilding();
    //    }
    //}

    /* === OK === */
    public override void ConvertToRealBuilding()
    {
        if (isReal)
        {
            throw new Exception("Door is already a real entity.");
        }

        gameObject.transform.GetChild(0).GetComponent<MeshRenderer>().material = ApplicationManager.Instance.doorNormalMaterial;
        gameObject.transform.GetChild(1).GetComponent<MeshRenderer>().material = ApplicationManager.Instance.buildingNormalMaterial;
        gameObject.GetComponent<BoxCollider>().enabled = true;
        gameObject.transform.localScale = new Vector3(gameObject.transform.localScale.x, gameObject.transform.localScale.y, width);
        gameObject.tag = "Door";

        if (ApplicationManager.Instance.reselectPlacement == false)
        {
            ApplicationManager.Instance.doors.Add(this);
            ApplicationManager.Instance.graph.AddNode(position, "Door", int.Parse(floor));
        }
        else
        {
            for (int i = 0; i < ApplicationManager.Instance.graph.graphList.Count; i++)
            {
                if (int.Parse(this.floor) == ApplicationManager.Instance.graph.graphList[i].floor &&
                    new Vector2(ApplicationManager.Instance.oldPosition.x, ApplicationManager.Instance.oldPosition.z) == 
                    ApplicationManager.Instance.graph.graphList[i].position)
                {
                    ApplicationManager.Instance.graph.graphList[i].position = position;
                    break;
                }
            }

            for (int i = 0; i < ApplicationManager.Instance.edges.Count; i++)
            {
                if (int.Parse(this.floor) == ApplicationManager.Instance.edges[i].floorOne &&
                    new Vector2(ApplicationManager.Instance.tempPosition.x, ApplicationManager.Instance.tempPosition.z) == ApplicationManager.Instance.edges[i].positionOne)
                {
                    ApplicationManager.Instance.edges[i].positionOne = position;

                    Vector2 midpoint = (ApplicationManager.Instance.edges[i].positionOne + ApplicationManager.Instance.edges[i].positionTwo) / 2;
                    ApplicationManager.Instance.edges[i].gameObject.transform.position = new Vector3(midpoint.x, Constant.BUILDING_HEIGHT / 2, midpoint.y);
                    ApplicationManager.Instance.edges[i].gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, 0.5f, Vector2.Distance(ApplicationManager.Instance.edges[i].positionOne, ApplicationManager.Instance.edges[i].positionTwo));
                    ApplicationManager.Instance.edges[i].gameObject.transform.LookAt(new Vector3(ApplicationManager.Instance.edges[i].positionOne.x, Constant.BUILDING_HEIGHT / 2, ApplicationManager.Instance.edges[i].positionOne.y));
                }

                if (int.Parse(this.floor) == ApplicationManager.Instance.edges[i].floorTwo &&
                    new Vector2(ApplicationManager.Instance.tempPosition.x, ApplicationManager.Instance.tempPosition.z) == ApplicationManager.Instance.edges[i].positionTwo)
                {
                    ApplicationManager.Instance.edges[i].positionTwo = position;

                    Vector2 midpoint = (ApplicationManager.Instance.edges[i].positionOne + ApplicationManager.Instance.edges[i].positionTwo) / 2;
                    ApplicationManager.Instance.edges[i].gameObject.transform.position = new Vector3(midpoint.x, Constant.BUILDING_HEIGHT / 2, midpoint.y);
                    ApplicationManager.Instance.edges[i].gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, 0.5f, Vector2.Distance(ApplicationManager.Instance.edges[i].positionOne, ApplicationManager.Instance.edges[i].positionTwo));
                    ApplicationManager.Instance.edges[i].gameObject.transform.LookAt(new Vector3(ApplicationManager.Instance.edges[i].positionOne.x, Constant.BUILDING_HEIGHT / 2, ApplicationManager.Instance.edges[i].positionOne.y));
                }
            }
        }

        isReal = true;
    }

    /* === OK === */
    public override void UpdateGameObject(Vector2 position)
    {
        bool updated = false;

        this.position = position;
        gameObject.transform.position = new Vector3(position.x, Constant.BUILDING_HEIGHT / 2, position.y);
        gameObject.transform.rotation = Quaternion.AngleAxis(rotationAngle, Vector3.up);

        if (ApplicationManager.Instance.doorCurr == null)
        {
            gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, Constant.BUILDING_HEIGHT, Constant.DOOR_LENGTH);
        }

        for (int i = 0; i < ApplicationManager.Instance.edges.Count; i++)
        {
            if (int.Parse(this.floor) == ApplicationManager.Instance.edges[i].floorOne &&
                ApplicationManager.Instance.edges[i].floorOne == ApplicationManager.Instance.edges[i].floorTwo &&
                new Vector2(ApplicationManager.Instance.tempPosition.x, ApplicationManager.Instance.tempPosition.z) == ApplicationManager.Instance.edges[i].positionOne)
            {
                ApplicationManager.Instance.edges[i].positionOne = position;
                updated = true;

                Vector2 midpoint = (ApplicationManager.Instance.edges[i].positionOne + ApplicationManager.Instance.edges[i].positionTwo) / 2;
                ApplicationManager.Instance.edges[i].gameObject.transform.position = new Vector3(midpoint.x, Constant.BUILDING_HEIGHT / 2, midpoint.y);
                ApplicationManager.Instance.edges[i].gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, 0.5f, Vector2.Distance(ApplicationManager.Instance.edges[i].positionOne, ApplicationManager.Instance.edges[i].positionTwo));
                ApplicationManager.Instance.edges[i].gameObject.transform.LookAt(new Vector3(ApplicationManager.Instance.edges[i].positionOne.x, Constant.BUILDING_HEIGHT / 2, ApplicationManager.Instance.edges[i].positionOne.y));
            }

            if (int.Parse(this.floor) == ApplicationManager.Instance.edges[i].floorTwo &&
                new Vector2(ApplicationManager.Instance.tempPosition.x, ApplicationManager.Instance.tempPosition.z) == ApplicationManager.Instance.edges[i].positionTwo)
            {
                ApplicationManager.Instance.edges[i].positionTwo = position;
                updated = true;

                Vector2 midpoint = (ApplicationManager.Instance.edges[i].positionOne + ApplicationManager.Instance.edges[i].positionTwo) / 2;
                ApplicationManager.Instance.edges[i].gameObject.transform.position = new Vector3(midpoint.x, Constant.BUILDING_HEIGHT / 2, midpoint.y);
                ApplicationManager.Instance.edges[i].gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, 0.5f, Vector2.Distance(ApplicationManager.Instance.edges[i].positionOne, ApplicationManager.Instance.edges[i].positionTwo));
                ApplicationManager.Instance.edges[i].gameObject.transform.LookAt(new Vector3(ApplicationManager.Instance.edges[i].positionOne.x, Constant.BUILDING_HEIGHT / 2, ApplicationManager.Instance.edges[i].positionOne.y));
            }
        }

        if (updated == true)
        {
            ApplicationManager.Instance.tempPosition = new Vector3(position.x, ApplicationManager.Instance.tempPosition.y, position.y);
        }
    }

    /* === OK === */
    public override void DeleteBuilding()
    {
        if (isReal)
        {
            ApplicationManager.Instance.doors.Remove(this);
        }

        GameObject.Destroy(gameObject);
    }
}
