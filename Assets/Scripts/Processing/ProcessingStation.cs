using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class ProcessingStation : MonoBehaviour
{
    public ProcessingRecipe recipe;
    public Inventory input;
    public Inventory output;

    public float processingTime = 1.0f;
    public bool isProcessing = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input.OnInventoryBecameNonEmpty += StartProcessing;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void StartProcessing()
    {
        if (!isProcessing)
        {
            isProcessing = true;
            Debug.Log("Processing Started");
            StartCoroutine(ProcessInventory());
        }
    }

    private System.Collections.IEnumerator ProcessInventory()
    {
        while (!input.IsEmpty())
        {
            Resource resource = input.GetFirstResource();

            if (resource != null)
            {
                input.removeResource();
                Destroy(resource.gameObject);
                Debug.Log($"Processing resource: {resource.name}");
                yield return new WaitForSeconds(processingTime);
                GameObject outputObject = Instantiate(recipe.output, transform.position, Quaternion.identity);
                output.addResource(outputObject.GetComponent<Resource>());
            }
        }

        isProcessing = false;
        Debug.Log("Processing finished");
    }
}

