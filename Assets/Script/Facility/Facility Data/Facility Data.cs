using UnityEngine;

[CreateAssetMenu(fileName = "FacilityData", menuName = "Scriptable Objects/FacilityData")]
public class FacilityData : ScriptableObject
{
    public string facilityId;
    public string facilityName;
    public Sprite facilityIcon;
    public float purchasePrice;

    public GameObject prefab;

    

}
