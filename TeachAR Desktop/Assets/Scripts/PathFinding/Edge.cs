using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Edge : BuildingEntity
{
    public Vector2 positionOne;
    public Vector2 positionTwo;
    public string nameOne;
    public string nameTwo;
    public int floorOne;
    public int floorTwo;
    public Line line;
    public string _id;
    //public bool reconstruct; 

    public Edge(Vector2 positionOne, Vector2 positionTwo, string nameOne, string nameTwo, int floorOne, int floorTwo, string _id, bool isReal)
    {
        this.positionOne = positionOne;
        this.positionTwo = positionTwo;
        this.nameOne = nameOne;
        this.nameTwo = nameTwo;
        this.floorOne = floorOne;
        this.floorTwo = floorTwo;
        this.isReal = false;
        this._id = _id;
        //this.reconstruct = reconstruct;

        if (floorOne == floorTwo)
        {
            gameObject = GameObject.Instantiate(ApplicationManager.Instance.edgePrefab, ApplicationManager.Instance.buildingsContainer.transform);
            gameObject.GetComponent<EdgeReference>().edge = this;
            UpdateGameObject(new Vector2());

            if (isReal)
            {
                ConvertToRealBuilding();
            }
        }
    }

    public override void ConvertToRealBuilding()
    {
        if (isReal)
        {
            throw new Exception("Edge is already a real entity.");
        }

        gameObject.GetComponent<MeshRenderer>().material = ApplicationManager.Instance.buildingNormalMaterial;
        gameObject.GetComponent<BoxCollider>().enabled = true;
        gameObject.tag = "Edge";
        ApplicationManager.Instance.edges.Add(this);
        isReal = true;
    }

    public override void UpdateGameObject(Vector2 position)
    {
        Vector2 midpoint = (positionOne + positionTwo) / 2;

        gameObject.transform.position = new Vector3(midpoint.x, Constant.BUILDING_HEIGHT / 2, midpoint.y);
        gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, 0.5f, Vector2.Distance(positionOne, positionTwo));
        gameObject.transform.LookAt(new Vector3(positionOne.x, Constant.BUILDING_HEIGHT / 2, positionOne.y));
    }

    public override void DeleteBuilding()
    {
        GameObject.Destroy(gameObject);
    }
}
