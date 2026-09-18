using UnityEngine.AI;
using UnityEngine;

public class Facility : MonoBehaviour
{
    //Move Variable
    [Header("Move Variable")]
    public float offsetY;
    public float offsetX;

    //Materials
    [Header("Ghost Material")]
    public Material ghostMaterial;

    //Render
    private MeshRenderer[] meshRenderers;
    private Material[][] originalMaterials; //Since each material may have multiple material slots, a two‑dimensional array is adopted.

    //Collider
    [Header("Customer Stand")]
    public BoxCollider customerArea;

    private void Start()
    {
    }
    public void MoveTo(Vector3 planePoint)
    {
        planePoint.y += offsetY;
        planePoint.x += offsetX;
        transform.position = planePoint;
    }
    public void Rotate(float rotateAmount)
    {
        transform.Rotate(Vector3.up, rotateAmount);
    }
    private void MeshRenderInit()
    {
        meshRenderers = GetComponentsInChildren<MeshRenderer>();
        originalMaterials = new Material[meshRenderers.Length][];

        for (int i = 0; i < meshRenderers.Length; i++)
        {
            originalMaterials[i] = meshRenderers[i].sharedMaterials;
        }
    }



    public void SetHUDVisible(bool visible)
    {

        Canvas[] facilityHUDs = GetComponentsInChildren<Canvas>(true);

        for (int i = 0; i < facilityHUDs.Length; i++)
        {
            facilityHUDs[i].enabled = visible;
        }
    }
    public void SetGhost(bool showGhost)
    {
        if (showGhost)
        {
            MeshRenderInit();
        }

        SetHUDVisible(!showGhost);

        for (int i = 0; i < meshRenderers.Length; i++)
        {
            if (showGhost)
            {
                Material[] ghostMaterials = new Material[originalMaterials[i].Length];

                for (int j = 0; j < ghostMaterials.Length; j++)
                {
                    ghostMaterials[j] = ghostMaterial;
                }

                meshRenderers[i].sharedMaterials = ghostMaterials;
            }
            else
            {
                meshRenderers[i].sharedMaterials = originalMaterials[i];
            }
        }
    }

    //Shopping Area
    public Vector3 GetRandomCustomerPosition()
    {
        Vector3 center = customerArea.center;
        Vector3 size = customerArea.size;

        float randomX = Random.Range( center.x - size.x / 2,center.x + size.x / 2);
        float randomZ = Random.Range(center.z - size.z / 2,center.z + size.z / 2);
        Vector3 localPosition = new Vector3( randomX, center.y,randomZ);
        Vector3 worldPosition =customerArea.transform.TransformPoint(localPosition);
        worldPosition.y = 1f;

        int walkableArea =NavMesh.GetAreaFromName("Walkable");
        int walkableMask = 1 << walkableArea;

        NavMesh.SamplePosition(worldPosition,out NavMeshHit hit,0.8f, walkableMask);
        return hit.position;
    }
}


