using UnityEngine;

public abstract class BuildingEntity
{
    public GameObject gameObject;
    public bool isReal;

    public abstract void ConvertToRealBuilding();
    public abstract void UpdateGameObject(Vector2 position);
    public abstract void DeleteBuilding();

    public static bool IsGhostBuilding(BuildingEntity buildingEntity)
    {
        if (buildingEntity != null && !buildingEntity.isReal)
        {
            return true;
        }

        return false;
    }

    public static void DeleteBuildingIfGhost(BuildingEntity buildingEntity)
    {
        if (IsGhostBuilding(buildingEntity))
        {
            buildingEntity.DeleteBuilding();
        }
    }

    public static void ConvertToRealBuildingIfGhost(BuildingEntity buildingEntity)
    {
        if (IsGhostBuilding(buildingEntity))
        {
            buildingEntity.ConvertToRealBuilding();
        }
    }

    public static void UpdateGameObjectIfGhost(BuildingEntity buildingEntity, Vector2 position)
    {
        if (IsGhostBuilding(buildingEntity))
        {
            buildingEntity.UpdateGameObject(position);
        }
    }
}
