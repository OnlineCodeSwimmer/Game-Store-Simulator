using UnityEngine;
using UnityEngine.AI;

public class Shelf : Facility
{
    [Header("Customer Stand")]
    public BoxCollider customerArea;

    [HideInInspector] public int shelfVersion;

    private void OnDisable()
    {
        shelfVersion++;
    }

    //Recycling Decision
    public override bool CanPack()
    {
        ShelfSpace[] shelfSpaces = GetComponentsInChildren<ShelfSpace>(true);

        foreach (ShelfSpace shelfSpace in shelfSpaces)
        {
            if (shelfSpace.currentStockAmount > 0)
            {
                return false;
            }
        }

        return true;
    }


    //Shopping Area
    public Vector3 GetRandomCustomerPosition()
    {
        Vector3 center = customerArea.center;
        Vector3 size = customerArea.size;

        float randomX = Random.Range(center.x - size.x / 2, center.x + size.x / 2);
        float randomZ = Random.Range(center.z - size.z / 2, center.z + size.z / 2);
        Vector3 localPosition = new Vector3(randomX, center.y, randomZ);
        Vector3 worldPosition = customerArea.transform.TransformPoint(localPosition);
        worldPosition.y = 1f;

        int walkableArea = NavMesh.GetAreaFromName("StoreWalkable");
        int walkableMask = 1 << walkableArea;

        NavMesh.SamplePosition(worldPosition, out NavMeshHit hit, 0.8f, walkableMask);
        return hit.position;
    }
}
