using System.Collections.Generic;
using UnityEngine;

public class ConveyorFeed : MonoBehaviour
{
    public Transform[] initialPackages;

    private readonly List<Transform> waiting = new List<Transform>();
    private GameObject[] packageTemplates;
    private GameObject templateRoot;
    private Transform packageParent;
    private long spawnedProducts;
    private int nextTemplateIndex;

    private const float SpawnX = -23.45f;
    private const float PickupX = -0.85f;
    private const float ProductY = 0.955f;
    private const float ProductSpacing = 0.48f;
    private const float BeltSpeed = 0.42f;

    public Vector3 PickupPosition => new Vector3(PickupX, ProductY, 0f);
    public bool HasProductAtPickup => waiting.Count > 0 && waiting[0].position.x >= PickupX - 0.002f;
    public long SpawnedCount => spawnedProducts;

    private void Start()
    {
        if (initialPackages == null || initialPackages.Length == 0 || initialPackages[0] == null)
        {
            Debug.LogError("Conveyor Feed needs at least one initial package.", this);
            enabled = false;
            return;
        }

        packageParent = initialPackages[0].parent;
        templateRoot = new GameObject("Product Templates");
        templateRoot.transform.SetParent(transform, false);
        templateRoot.SetActive(false);
        packageTemplates = new GameObject[initialPackages.Length];
        for (int i = 0; i < initialPackages.Length; i++)
        {
            if (initialPackages[i] == null)
            {
                Debug.LogError("Conveyor Feed contains a missing initial package.", this);
                enabled = false;
                return;
            }

            packageTemplates[i] = Instantiate(initialPackages[i].gameObject, templateRoot.transform);
            waiting.Add(initialPackages[i]);
        }
        waiting.Sort((a, b) => b.position.x.CompareTo(a.position.x));
    }

    public Transform TakeProduct()
    {
        if (!HasProductAtPickup) return null;

        Transform product = waiting[0];
        waiting.RemoveAt(0);
        return product;
    }

    public void Tick(float dt)
    {
        if (packageTemplates == null || !enabled) return;

        for (int i = 0; i < waiting.Count; i++)
        {
            Transform product = waiting[i];
            float stopX = i == 0 ? PickupX : waiting[i - 1].position.x - ProductSpacing;
            float x = Mathf.Min(product.position.x + BeltSpeed * dt, stopX);
            product.position = new Vector3(x, product.position.y, product.position.z);
        }

        if (waiting.Count > 0 && waiting[waiting.Count - 1].position.x < SpawnX + ProductSpacing - 0.002f)
            return;

        GameObject source = packageTemplates[nextTemplateIndex];
        Transform productInstance = Instantiate(source, packageParent).transform;
        productInstance.name = "Package " + (initialPackages.Length + spawnedProducts + 1);
        productInstance.position = new Vector3(SpawnX, ProductY, 0f);
        productInstance.gameObject.SetActive(true);
        waiting.Add(productInstance);

        spawnedProducts++;
        nextTemplateIndex = (nextTemplateIndex + 1) % packageTemplates.Length;
    }

    private void OnDestroy()
    {
        if (templateRoot != null) Destroy(templateRoot);
    }
}
