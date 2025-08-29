using System;
using UnityEngine;

public class Window : BuildingEntity
{
    public Vector2 position;
    public float rotationAngle;
    public float width;
    public string _id;

    /* === OK === */
    public Window(Vector2 position, float rotationAngle, float width, string _id, bool isReal)
    {
        this.position = position;
        this.rotationAngle = rotationAngle;
        this.isReal = false;
        this.width = width;
        this._id = _id;

        gameObject = GameObject.Instantiate(ApplicationManager.Instance.windowPrefab, ApplicationManager.Instance.buildingsContainer.transform);
        gameObject.GetComponent<WindowReference>().window = this;
        UpdateGameObject(position);

        if (isReal)
        {
            FloorList.Instance.AddWindow(width.ToString(), gameObject);
            ConvertToRealBuilding();
        }
    }

    /* === OK === */
    public override void ConvertToRealBuilding()
    {
        if (isReal)
        {
            throw new Exception("Window is already a real entity.");
        }

        gameObject.transform.GetChild(0).GetComponent<MeshRenderer>().material = ApplicationManager.Instance.windowNormalMaterial;
        gameObject.transform.GetChild(1).GetComponent<MeshRenderer>().material = ApplicationManager.Instance.buildingNormalMaterial;
        gameObject.transform.GetChild(2).GetComponent<MeshRenderer>().material = ApplicationManager.Instance.buildingNormalMaterial;
        gameObject.GetComponent<BoxCollider>().enabled = true;
        gameObject.transform.localScale = new Vector3(gameObject.transform.localScale.x, gameObject.transform.localScale.y, width);
        gameObject.tag = "Window";

        if (ApplicationManager.Instance.reselectPlacement == false)
        {
            ApplicationManager.Instance.windows.Add(this);
        }

        isReal = true;
    }

    /* === OK === */
    public override void UpdateGameObject(Vector2 position)
    {
        this.position = position;
        gameObject.transform.position = new Vector3(position.x, Constant.BUILDING_HEIGHT / 2, position.y);
        gameObject.transform.rotation = Quaternion.AngleAxis(rotationAngle, Vector3.up);

        if (ApplicationManager.Instance.windowCurr == null)
        {
            gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, Constant.BUILDING_HEIGHT, Constant.WINDOW_LENGTH);
        }
    }

    public override void DeleteBuilding()
    {
        if (isReal)
        {
            ApplicationManager.Instance.windows.Remove(this);
        }

        GameObject.Destroy(gameObject);
    }
}
