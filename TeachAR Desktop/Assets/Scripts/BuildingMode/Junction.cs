using System;
using UnityEngine;

public class Junction : BuildingEntity
{
    public int id;
    public Vector2 position;
    public float rotationAngle;
    public bool isLink;
    public string _id;
    
    public Junction()
    {

    }

    /* === OK === */
    public Junction(Vector2 position, float rotationAngle, string _id, bool isReal, bool isLink)
    {
        this.position = position;
        this.rotationAngle = rotationAngle;
        this.isReal = false;
        this.isLink = isLink;
        this._id = _id;

        gameObject = GameObject.Instantiate(isLink ? ApplicationManager.Instance.linkPrefab : ApplicationManager.Instance.junctionPrefab, ApplicationManager.Instance.buildingsContainer.transform);
        gameObject.GetComponent<JunctionReference>().junction = this;
        UpdateGameObject(position);

        if (isReal)
        {
            ConvertToRealBuilding();
        }
    }

    /* === OK === */
    public override void ConvertToRealBuilding()
    {
        if (isReal)
        {
            throw new Exception("Junction is already a real entity.");
        }

        gameObject.GetComponent<MeshRenderer>().material = ApplicationManager.Instance.buildingNormalMaterial;

        if (!isLink)
        {
            gameObject.GetComponent<CapsuleCollider>().enabled = true;
            gameObject.tag = "Junction";
        }
        else
        {
            gameObject.GetComponent<BoxCollider>().enabled = true;
            gameObject.tag = "Link";
        }

        ApplicationManager.Instance.junctions.Add(this);

        isReal = true;
    }

    /* === OK === */
    public override void UpdateGameObject(Vector2 position)
    {
        this.position = position;
        gameObject.transform.position = new Vector3(position.x, Constant.BUILDING_HEIGHT / 2, position.y);
        gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, isLink ? Constant.BUILDING_HEIGHT : Constant.BUILDING_HEIGHT / 2, Constant.BUILDING_WIDTH);
        gameObject.transform.rotation = Quaternion.AngleAxis(rotationAngle, Vector3.up);
    }

    public override void DeleteBuilding()
    {
        if (isReal)
        {
            ApplicationManager.Instance.junctions.Remove(this);
        }

        GameObject.Destroy(gameObject);
    }
}
