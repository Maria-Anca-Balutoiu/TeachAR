using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Item : BuildingEntity
{
    public ItemCategory itemCategory;
    public Vector2 position;
    public Quaternion rotation;
    public float width;
    public float length;
    public int connectionFloor;
    public string label;
    public string floor;
    public string connectionName;
    public Info info;
    public string _id;

    /* === OK === */
    public Item(ItemCategory itemCategory, Vector2 position, bool isReal)
    {
        this.info = new Info("", "", "", new List<string>(), "", new List<string>(), new List<string>(), new List<string>(), new List<List<string>>());
        int count = 0;
        this.itemCategory = itemCategory;
        this.position = position;
        this.rotation = Quaternion.identity;
        this.width = 1;
        this.length = 2;
        this.connectionFloor = 0;
        this.label = "";
        this.floor = FloorList.Instance.floors[FloorList.Instance.edit].level.ToString();
        this.connectionName = "";
        this.isReal = false;
        this._id = "";

        if (itemCategory.itemCategoryName == "Elevator")
        {
            gameObject = GameObject.Instantiate(ApplicationManager.Instance.elevatorPrefab, ApplicationManager.Instance.buildingsContainer.transform);
            ApplicationManager.Instance.elevatorCount += 1;
            count = ApplicationManager.Instance.elevatorCount;
        }
        else
        {
            if (itemCategory.itemCategoryName == "Stairs")
            {
                gameObject = GameObject.Instantiate(ApplicationManager.Instance.stairsPrefab, ApplicationManager.Instance.buildingsContainer.transform);
                ApplicationManager.Instance.stairsCount += 1;
                count = ApplicationManager.Instance.stairsCount;
            }
            else
            {
                if (itemCategory.itemCategoryName == "Control Point")
                {
                    gameObject = GameObject.Instantiate(ApplicationManager.Instance.controlPointPrefab, ApplicationManager.Instance.buildingsContainer.transform);
                    ApplicationManager.Instance.controlPointCount += 1;
                    count = ApplicationManager.Instance.controlPointCount;
                }
                else
                {
                    if (itemCategory.itemCategoryName == "Interest Point")
                    {
                        gameObject = GameObject.Instantiate(ApplicationManager.Instance.interestPointPrefab, ApplicationManager.Instance.buildingsContainer.transform);
                        ApplicationManager.Instance.interestPointCount += 1;
                        count = ApplicationManager.Instance.interestPointCount;
                    }
                }
            }
        }
        
        gameObject.GetComponent<ItemReference>().item = this;
        gameObject.GetComponent<ItemReference>().textMesh.text = itemCategory.itemCategoryName + " " + count.ToString();
        UpdateGameObject(position);

        if (isReal)
        {
            ConvertToRealBuilding();
        }
    }

    /* === OK === */
    //public Item(ItemCategory itemCategory, Vector2 position, Quaternion rotation, String label, String description, String floor, String connectionName, bool isReal)
    //{
    //    int count = 0;
    //    this.itemCategory = itemCategory;
    //    this.position = position;
    //    this.rotation = rotation;
    //    this.width = 1;
    //    this.length = 1;
    //    this.label = label;
    //    this.description = description;
    //    this.floor = floor;
    //    this.connectionName = connectionName;
    //    this.isReal = false;

    //    if (itemCategory.itemCategoryName == "Elevator")
    //    {
    //        gameObject = GameObject.Instantiate(ApplicationManager.Instance.elevatorPrefab, ApplicationManager.Instance.buildingsContainer.transform);
    //        ApplicationManager.Instance.elevatorCount += 1;
    //        count = ApplicationManager.Instance.elevatorCount;
    //    }
    //    else
    //    {
    //        if (itemCategory.itemCategoryName == "Stairs")
    //        {
    //            gameObject = GameObject.Instantiate(ApplicationManager.Instance.stairsPrefab, ApplicationManager.Instance.buildingsContainer.transform);
    //            ApplicationManager.Instance.stairsCount += 1;
    //            count = ApplicationManager.Instance.stairsCount;
    //        }
    //        else
    //        {
    //            if (itemCategory.itemCategoryName == "Control Point")
    //            {
    //                gameObject = GameObject.Instantiate(ApplicationManager.Instance.controlPointPrefab, ApplicationManager.Instance.buildingsContainer.transform);
    //                ApplicationManager.Instance.controlPointCount += 1;
    //                count = ApplicationManager.Instance.controlPointCount;
    //            }
    //            else
    //            {
    //                if (itemCategory.itemCategoryName == "Interest Point")
    //                {
    //                    gameObject = GameObject.Instantiate(ApplicationManager.Instance.interestPointPrefab, ApplicationManager.Instance.buildingsContainer.transform);
    //                    ApplicationManager.Instance.interestPointCount += 1;
    //                    count = ApplicationManager.Instance.interestPointCount;
    //                    FloorList.Instance.AddInterestPoint(label, description);
    //                }
    //            }
    //        }
    //    }

    //    gameObject.GetComponent<ItemReference>().item = this;
    //    gameObject.transform.rotation = rotation;
    //    gameObject.GetComponent<ItemReference>().textMesh.text = itemCategory.itemCategoryName + " " + count.ToString();
    //    UpdateGameObject(position);

    //    if (isReal)
    //    {
    //        if (itemCategory.itemCategoryName == "Stairs")
    //        {
    //            FloorList.Instance.AddStairs(floor, width.ToString(), length.ToString());
    //        }

    //        if (itemCategory.itemCategoryName == "Elevator")
    //        {
    //            FloorList.Instance.AddElevator("Elevator " + count.ToString(), count, int.Parse(floor), position, rotation, width.ToString(), length.ToString());
    //        }

    //        ConvertToRealBuilding();
    //    }
    //}

    /* === TODO AddInfoPoint === */
    public Item(ItemCategory itemCategory, Vector2 position, Quaternion rotation, float width, float length, int connectionFloor, String label, String floor, String connectionName, bool isReal, 
        string title, string description, string audio, List<string> images, string video, List<string> obj, List<string> mtl, List<string> pngInfo, List<List<string>> png, string _id, bool load)
    {
        this.info = new Info(title, description, audio, images, video, obj, mtl, pngInfo, png);
        int count = 0;
        this.itemCategory = itemCategory;
        this.position = position;
        this.rotation = rotation;
        this.width = width;
        this.length = length;
        this.connectionFloor = connectionFloor;
        this.label = label;
        this.floor = floor;
        this.connectionName = connectionName;
        this.isReal = false;
        this._id = _id;

        if (itemCategory.itemCategoryName == "Elevator")
        {
            gameObject = GameObject.Instantiate(ApplicationManager.Instance.elevatorPrefab, ApplicationManager.Instance.buildingsContainer.transform);
            gameObject.transform.localScale = new Vector3(width, 2.0f, width);
            ApplicationManager.Instance.elevatorCount += 1;
            count = ApplicationManager.Instance.elevatorCount;
        }
        else
        {
            if (itemCategory.itemCategoryName == "Stairs")
            {
                gameObject = GameObject.Instantiate(ApplicationManager.Instance.stairsPrefab, ApplicationManager.Instance.buildingsContainer.transform);
                ApplicationManager.Instance.stairsCount += 1;
                gameObject.transform.localScale = new Vector3(length, 1.0f, width);
                count = ApplicationManager.Instance.stairsCount;
            }
            else
            {
                if (itemCategory.itemCategoryName == "Control Point")
                {
                    gameObject = GameObject.Instantiate(ApplicationManager.Instance.controlPointPrefab, ApplicationManager.Instance.buildingsContainer.transform);
                    ApplicationManager.Instance.controlPointCount += 1;
                    count = ApplicationManager.Instance.controlPointCount;
                }
                else
                {
                    if (itemCategory.itemCategoryName == "Interest Point")
                    {
                        gameObject = GameObject.Instantiate(ApplicationManager.Instance.interestPointPrefab, ApplicationManager.Instance.buildingsContainer.transform);
                        ApplicationManager.Instance.interestPointCount += 1;
                        count = ApplicationManager.Instance.interestPointCount;
                        FloorList.Instance.AddInterestPoint();
                    }
                }
            }
        }

        gameObject.GetComponent<ItemReference>().item = this;
        gameObject.transform.rotation = rotation;
        gameObject.GetComponent<ItemReference>().textMesh.text = itemCategory.itemCategoryName + " " + count.ToString();
        UpdateGameObject(position);

        if (isReal)
        {
            if (itemCategory.itemCategoryName == "Stairs")
            {
                FloorList.Instance.AddStairs(connectionFloor.ToString(), width.ToString(), length.ToString());
                
                if (connectionFloor != FloorList.Instance.floors[FloorList.Instance.edit].level && load == true)
                {
                    int index = 0;

                    for (int i = 0; i < ApplicationManager.Instance.itemCategories.Count; i++)
                    {
                        if (ApplicationManager.Instance.itemCategories[i].itemCategoryName == "Stairs")
                        {
                            index += ApplicationManager.Instance.itemCategories[i].items.Count;
                        }
                    }

                    int found = -1;

                    for (int i = 0; i < FloorList.Instance.floors.Count; i++)
                    {
                        if (FloorList.Instance.floors[i].level == connectionFloor)
                        {
                            found = i;
                            break;
                        }
                    }

                    if (found != -1)
                    {
                        FloorList.Instance.CreateConnection(index, found, FloorList.Instance.floors[FloorList.Instance.edit].level.ToString(), position, rotation, width, length,
                            FloorList.Instance.floors[FloorList.Instance.edit].level, true);
                    }
                }
            }

            if (itemCategory.itemCategoryName == "Elevator")
            {
                FloorList.Instance.AddElevator("Elevator " + count.ToString(), count, int.Parse(floor), position, rotation, width.ToString());
            }

            ConvertToRealBuilding();
        }
    }

    /* === OK === */
    public Item(ItemCategory itemCategory, Vector2 position, Quaternion rotation, String floor, String connectionName, float width, float length, int connectionFloor)
    {
        this.info = new Info("", "", "", new List<string>(), "", new List<string>(), new List<string>(), new List<string>(), new List<List<string>>());
        this.itemCategory = itemCategory;
        this.position = position;
        this.rotation = rotation;
        this.width = width;
        this.length = length;
        this.connectionFloor = connectionFloor;
        this.label = "";
        this.floor = floor;
        this.connectionName = connectionName;
        this.isReal = false;
        this._id = "";
        ApplicationManager.Instance.graph.AddNode(position, connectionName, int.Parse(floor));
    }

    /* === OK === */
    public Item(Vector2 position, bool isReal)
    {
        this.position = position;
        this.isReal = false;
        this._id = "";
    }

    /* === OK === */
    public override void ConvertToRealBuilding()
    {
        if (isReal)
        {
            throw new Exception("Item is already a real entity.");
        }

        if (itemCategory.itemCategoryName == "Elevator")
        {
            gameObject.tag = "Elevator";
        }
        else
        {
            if (itemCategory.itemCategoryName == "Stairs")
            {
                gameObject.tag = "Stairs";
            }
            else
            {
                if (itemCategory.itemCategoryName == "Control Point")
                {
                    gameObject.tag = "ControlPoint";
                }
                else
                {
                    if (itemCategory.itemCategoryName == "Interest Point")
                    {
                        gameObject.tag = "InterestPoint";
                    }
                }
            }
        }

        if (gameObject.GetComponent<BoxCollider>() != null)
        {
            gameObject.GetComponent<BoxCollider>().enabled = true;
        }
        else
        {
            gameObject.GetComponent<SphereCollider>().enabled = true;
        }

        if (ApplicationManager.Instance.itemCurr != null)
        {
            this.rotation = ApplicationManager.Instance.itemCurr.gameObject.transform.rotation;
        }

        if (ApplicationManager.Instance.reselectPlacement == false)
        {
            itemCategory.items.Add(this);
            ApplicationManager.Instance.graph.AddNode(position, gameObject.transform.GetChild(0).gameObject.GetComponent<TextMesh>().text, int.Parse(floor));
        }
        else
        {
            for (int i = 0; i < ApplicationManager.Instance.graph.graphList.Count; i++)
            {
                if (int.Parse(this.floor) == ApplicationManager.Instance.graph.graphList[i].floor &&
                    gameObject.GetComponent<ItemReference>().textMesh.text == ApplicationManager.Instance.graph.graphList[i].name)
                {
                    ApplicationManager.Instance.graph.graphList[i].position = position;
                    break;
                }
            }

            for (int i = 0; i < ApplicationManager.Instance.edges.Count; i++)
            {
                if (int.Parse(this.floor) == ApplicationManager.Instance.edges[i].floorOne &&
                    gameObject.GetComponent<ItemReference>().textMesh.text == ApplicationManager.Instance.edges[i].nameOne)
                {
                    ApplicationManager.Instance.edges[i].positionOne = position;

                    Vector2 midpoint = (ApplicationManager.Instance.edges[i].positionOne + ApplicationManager.Instance.edges[i].positionTwo) / 2;
                    ApplicationManager.Instance.edges[i].gameObject.transform.position = new Vector3(midpoint.x, Constant.BUILDING_HEIGHT / 2, midpoint.y);
                    ApplicationManager.Instance.edges[i].gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, 0.5f, Vector2.Distance(ApplicationManager.Instance.edges[i].positionOne, ApplicationManager.Instance.edges[i].positionTwo));
                    ApplicationManager.Instance.edges[i].gameObject.transform.LookAt(new Vector3(ApplicationManager.Instance.edges[i].positionOne.x, Constant.BUILDING_HEIGHT / 2, ApplicationManager.Instance.edges[i].positionOne.y));
                }

                if (int.Parse(this.floor) == ApplicationManager.Instance.edges[i].floorTwo &&
                    gameObject.GetComponent<ItemReference>().textMesh.text == ApplicationManager.Instance.edges[i].nameTwo)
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
        this.position = position;

        if (this.itemCategory.itemCategoryName == "Elevator")
        {
            gameObject.transform.position = new Vector3(position.x, 1.0f, position.y);
        }
        else
        {
            gameObject.transform.position = new Vector3(position.x, 0.5f, position.y);
        }

        for (int i = 0; i < ApplicationManager.Instance.edges.Count; i++)
        {
            if (int.Parse(this.floor) == ApplicationManager.Instance.edges[i].floorOne &&
                ApplicationManager.Instance.edges[i].floorOne == ApplicationManager.Instance.edges[i].floorTwo &&
                gameObject.GetComponent<ItemReference>().textMesh.text == ApplicationManager.Instance.edges[i].nameOne)
            {
                ApplicationManager.Instance.edges[i].positionOne = position;

                Vector2 midpoint = (ApplicationManager.Instance.edges[i].positionOne + ApplicationManager.Instance.edges[i].positionTwo) / 2;
                ApplicationManager.Instance.edges[i].gameObject.transform.position = new Vector3(midpoint.x, Constant.BUILDING_HEIGHT / 2, midpoint.y);
                ApplicationManager.Instance.edges[i].gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, 0.5f, Vector2.Distance(ApplicationManager.Instance.edges[i].positionOne, ApplicationManager.Instance.edges[i].positionTwo));
                ApplicationManager.Instance.edges[i].gameObject.transform.LookAt(new Vector3(ApplicationManager.Instance.edges[i].positionOne.x, Constant.BUILDING_HEIGHT / 2, ApplicationManager.Instance.edges[i].positionOne.y));
            }

            if (int.Parse(this.floor) == ApplicationManager.Instance.edges[i].floorTwo &&
                gameObject.GetComponent<ItemReference>().textMesh.text == ApplicationManager.Instance.edges[i].nameTwo)
            {
                ApplicationManager.Instance.edges[i].positionTwo = position;

                Vector2 midpoint = (ApplicationManager.Instance.edges[i].positionOne + ApplicationManager.Instance.edges[i].positionTwo) / 2;
                ApplicationManager.Instance.edges[i].gameObject.transform.position = new Vector3(midpoint.x, Constant.BUILDING_HEIGHT / 2, midpoint.y);
                ApplicationManager.Instance.edges[i].gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, 0.5f, Vector2.Distance(ApplicationManager.Instance.edges[i].positionOne, ApplicationManager.Instance.edges[i].positionTwo));
                ApplicationManager.Instance.edges[i].gameObject.transform.LookAt(new Vector3(ApplicationManager.Instance.edges[i].positionOne.x, Constant.BUILDING_HEIGHT / 2, ApplicationManager.Instance.edges[i].positionOne.y));
            }
        }
    }

    /* === OK === */
    public override void DeleteBuilding()
    {
        if (isReal)
        {
            itemCategory.items.Remove(this);
        }

        GameObject.Destroy(gameObject);
    }
}
