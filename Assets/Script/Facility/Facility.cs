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

    //NavMesh 
    public NavMeshObstacle placementObstacle;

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
    public virtual void SetGhost(bool showGhost)
    {
        enabled = !showGhost;

        placementObstacle.enabled = !showGhost; //After placement, it acts as an obstacle that customers avoid during pathfinding.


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


}


