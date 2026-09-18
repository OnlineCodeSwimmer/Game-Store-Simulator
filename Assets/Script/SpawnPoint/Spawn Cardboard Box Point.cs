using UnityEngine;

public class SpawnCardboardBoxPoint : MonoBehaviour
{
    public void SpawnStockBox(GameObject boxPrefab, StockData stockData)
    {
        GameObject box = PrepareBox(boxPrefab);
        box.GetComponent<StockCardboardBox>().CreateStock(stockData);
    }

    public void SpawnFacilityBox( GameObject boxPrefab,FacilityData facilityData)
    {
        GameObject box = PrepareBox(boxPrefab);
        FacilityCardboardBox facilityCardboardBox =box.GetComponent<FacilityCardboardBox>();
        facilityCardboardBox.facilityData = facilityData;
    }


    private GameObject PrepareBox(GameObject boxPrefab)
    {
        GameObject box =PoolManager.instance.Get(boxPrefab.name);
        box.transform.SetParent(transform);
        box.transform.localPosition = Vector3.zero;
        box.transform.localRotation = Quaternion.identity;

        Rigidbody boxRb = box.GetComponent<Rigidbody>();
        boxRb.linearVelocity = Vector3.zero;
        boxRb.angularVelocity = Vector3.zero;
        boxRb.isKinematic = false;

        return box;
    }
}

