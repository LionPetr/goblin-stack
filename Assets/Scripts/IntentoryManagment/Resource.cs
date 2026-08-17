using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

/*
 * Resource class is responsible for all the things a resource should do 
 * - has a TravelToInventory method which allows the resource to travel 
 *   to a position assigned by the inventory 
 * - contains ResourceData object which contains information about the current resource 
 * 1/5/2026
 */
public class Resource : MonoBehaviour
{
    //pos and variables for adjusting resource travel mechanic
    Transform mount;
    int slotIndex;
    public float travelTime = 4f;
    public float arcHeight = 1.0f;
    public float t;
    private Vector3 start;

    public ResourceData resourceData;
    public bool traveling = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (traveling)
        {
            TravelToInventory();
        }
    }

    public void startTravel(Transform mount, int slotIndex)
    {
        this.mount = mount;
        this.slotIndex = slotIndex;
        start = transform.position;
        t = 0f;
        traveling = true;
    }

    void TravelToInventory() 
    {
        t += Time.deltaTime / travelTime;
        t = Mathf.Clamp01(t);

        Vector3 end = mount.position + (slotIndex * resourceData.offset);

        Vector3 linearPos = Vector3.Lerp(start, end, t);

        float height = arcHeight * 4f * (t - t * t);  // Parabola

        Vector3 finalPos = linearPos + Vector3.up * height;
        transform.position = finalPos;
        transform.rotation = Quaternion.Slerp(transform.rotation, mount.rotation, Time.deltaTime * 5f);

        if (t >= 1f)
        {
            traveling = false;
            t = 0;
        }
    }


}
