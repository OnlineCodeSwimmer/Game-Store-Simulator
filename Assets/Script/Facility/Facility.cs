using UnityEngine.AI;
using UnityEngine;

public class Facility : MonoBehaviour
{
    [Header("Facility Data")]
    public FacilityData facilityData;

    //Move Variable
    [Header("Move Variable")]
    public float offsetY;
    public float offsetX;

    //Materials
    [Header("Ghost Material")]
    public Material ghostMaterial;
    public Material invalidGhostMaterial;

    //Placement Check
    [Header("Placement Check")]
    public MeshCollider placementCollider;
    public LayerMask placementObstacleLayer;
    public bool canPlace;
    private int placementCheckLayer;

    //Render
    private MeshRenderer[] meshRenderers;
    private Material[][] originalMaterials; //Since each material may have multiple material slots, a two‑dimensional array is adopted.

    private Material[][] ghostMaterials;
    private Material currentGhostMaterial;

    //NavMesh 
    public NavMeshObstacle placementObstacle;

    private void Awake()
    {
        placementCheckLayer = LayerMask.NameToLayer("PlacementCheck");
    }
 

    private void MeshRenderInit()
    {
        meshRenderers = GetComponentsInChildren<MeshRenderer>();
        originalMaterials = new Material[meshRenderers.Length][];
        ghostMaterials = new Material[meshRenderers.Length][];

        for (int i = 0; i < meshRenderers.Length; i++)
        {
            originalMaterials[i] = meshRenderers[i].sharedMaterials;
            ghostMaterials[i] = new Material[originalMaterials[i].Length];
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


    //Placement Related

    public virtual bool CanPack()
    {
        return true;
    }

    public virtual void SetGhost(bool showGhost)
    {
        enabled = !showGhost;

        placementObstacle.enabled = !showGhost; //After placement, it acts as an obstacle that customers avoid during pathfinding.


        SetHUDVisible(!showGhost);

        if (showGhost)
        {
            MeshRenderInit();
            currentGhostMaterial = null;
            canPlace = false;
            RefreshGhostMaterial();
            return;
        }

        for (int i = 0; i < meshRenderers.Length; i++)
        {
            meshRenderers[i].sharedMaterials = originalMaterials[i];
        }
    }

    public void RefreshGhostMaterial()
    {
        Material targetMaterial = canPlace ? ghostMaterial : invalidGhostMaterial;

        if (currentGhostMaterial == targetMaterial)
        {
            return;
        }

        currentGhostMaterial = targetMaterial;

        for (int i = 0; i < meshRenderers.Length; i++)
        {
            for (int j = 0; j < ghostMaterials[i].Length; j++)
            {
                ghostMaterials[i][j] = targetMaterial;
            }

            meshRenderers[i].sharedMaterials = ghostMaterials[i];
        }
    }

    public void Rotate(float rotateAmount)
    {
        transform.Rotate(Vector3.up, rotateAmount);
    }

    public void MoveTo(Vector3 planePoint)
    {
        planePoint.y += offsetY;
        planePoint.x += offsetX;
        transform.position = planePoint;
    }

    public void CheckPlacement(FacilityCardboardBox heldBox)
    {
        Physics.SyncTransforms();

        Bounds bounds = placementCollider.bounds;

        Collider[] hits = Physics.OverlapBox(bounds.center, bounds.extents, Quaternion.identity, placementObstacleLayer, QueryTriggerInteraction.Collide);

        canPlace = true;

        foreach (Collider hit in hits)
        {
            if (hit.transform.IsChildOf(transform))
            {
                continue;
            }

            if (heldBox != null && hit.transform.IsChildOf(heldBox.transform))
            {
                continue;
            }

            if (hit.isTrigger && hit.gameObject.layer != placementCheckLayer)
            {
                continue;
            }

            if (Physics.ComputePenetration(placementCollider, placementCollider.transform.position, placementCollider.transform.rotation, hit, hit.transform.position, hit.transform.rotation, out _, out _))
            {
                canPlace = false;
                return;
            }
        }
    }
}


