using System;
using UnityEngine;

public class Wall : BuildingEntity
{
    public Junction junctionOne;
    public Junction junctionTwo;
    public Line line;
    public string _id;

    /* === OK === */
    public Wall(Junction junctionOne, Junction junctionTwo, string _id, bool isReal)
    {
        this.junctionOne = junctionOne;
        this.junctionTwo = junctionTwo;
        this.isReal = false;
        this._id = _id;

        gameObject = GameObject.Instantiate(ApplicationManager.Instance.wallPrefab, ApplicationManager.Instance.buildingsContainer.transform);
        gameObject.GetComponent<WallReference>().wall = this;
        UpdateGameObject(new Vector2());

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
            throw new Exception("Wall is already a real entity.");
        }

        gameObject.GetComponent<MeshRenderer>().material = ApplicationManager.Instance.buildingNormalMaterial;
        gameObject.GetComponent<BoxCollider>().enabled = true;
        gameObject.tag = "Wall";

        ApplicationManager.Instance.walls.Add(this);

        line = new Line(junctionOne.position, junctionTwo.position);
        ApplicationManager.Instance.lines.Add(line);

        isReal = true;
    }

    /* === OK === */
    public override void UpdateGameObject(Vector2 position)
    {
        Vector2 midpoint = (junctionOne.position + junctionTwo.position) / 2;

        gameObject.transform.position = new Vector3(midpoint.x, Constant.BUILDING_HEIGHT / 2, midpoint.y);
        gameObject.transform.localScale = new Vector3(Constant.BUILDING_WIDTH, Constant.BUILDING_HEIGHT, Vector2.Distance(junctionOne.position, junctionTwo.position));
        gameObject.transform.LookAt(new Vector3(junctionOne.position.x, Constant.BUILDING_HEIGHT / 2, junctionOne.position.y));
    }

    public override void DeleteBuilding()
    {
        if (isReal)
        {
            ApplicationManager.Instance.lines.Remove(line);

            GameObject.Destroy(line.gameObject);

            ApplicationManager.Instance.walls.Remove(this);
        }

        GameObject.Destroy(gameObject);
    }
}
