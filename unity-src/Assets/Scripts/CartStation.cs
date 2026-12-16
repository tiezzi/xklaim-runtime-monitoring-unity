using System.Collections.Generic;
using UnityEngine;

public class CartStation : MonoBehaviour
{
    public Transform cartLoad;

    private enum CartState { Ready, Departing, Arriving }

    private const int CartCapacity = 12;
    private const float CartSpeed = 5f;
    private const float CartTravel = 7f;

    private CartState state = CartState.Ready;
    private Transform currentCart;
    private Transform currentLoad;
    private Transform departingCart;
    private GameObject emptyCartTemplate;
    private Vector3 homePosition;
    private int loadedCount;
    private int completedCarts;
    private int totalLoaded;

    public bool IsReady => state == CartState.Ready && currentCart != null;
    public int LoadedCount => loadedCount;
    public int Capacity => CartCapacity;
    public int CompletedCarts => completedCarts;
    public int TotalLoaded => totalLoaded;
    public Transform CurrentCart => currentCart;
    public Transform CurrentLoad => currentLoad;
    public Vector3 HomePosition => homePosition;

    private void Start()
    {
        if (cartLoad == null || cartLoad.parent != transform)
        {
            Debug.LogError("Cart Station needs its Cart Load child assigned.", this);
            enabled = false;
            return;
        }

        homePosition = transform.position;
        var parts = new List<Transform>();
        foreach (Transform child in transform) parts.Add(child);

        currentCart = new GameObject("Active Cart").transform;
        currentCart.SetParent(transform, false);
        foreach (Transform part in parts) part.SetParent(currentCart, true);
        currentLoad = cartLoad;

        emptyCartTemplate = Instantiate(currentCart.gameObject, transform);
        emptyCartTemplate.name = "Empty Cart Template";
        emptyCartTemplate.SetActive(false);
    }

    public Vector3 GetNextSlot()
    {
        if (!IsReady || loadedCount >= CartCapacity)
        {
            Debug.LogError("No cart slot is available for loading.", this);
            return homePosition;
        }

        int column = loadedCount % 3;
        int row = (loadedCount / 3) % 2;
        int level = loadedCount / 6;
        Vector3 local = new Vector3(2.08f + column * 0.52f,
            0.84f + level * 0.32f, row == 0 ? -0.33f : 0.33f);
        return currentCart.TransformPoint(local);
    }

    public void PlaceProduct(Transform product)
    {
        if (product == null || !IsReady || loadedCount >= CartCapacity)
        {
            Debug.LogError("Cannot place a product without an available cart slot.", this);
            return;
        }

        Vector3 slot = GetNextSlot();
        product.SetParent(currentLoad, true);
        product.position = slot;
        loadedCount++;
        totalLoaded++;
    }

    public void BeginExchange()
    {
        if (!IsReady || loadedCount != CartCapacity)
        {
            Debug.LogError("Only a full cart can be exchanged.", this);
            return;
        }

        departingCart = currentCart;
        currentCart = null;
        currentLoad = null;
        loadedCount = 0;
        completedCarts++;
        state = CartState.Departing;
    }

    public void Tick(float dt)
    {
        Vector3 exit = homePosition + transform.right * CartTravel;
        if (state == CartState.Departing)
        {
            departingCart.position = Vector3.MoveTowards(departingCart.position, exit, CartSpeed * dt);
            if (departingCart.position != exit) return;

            Destroy(departingCart.gameObject);
            departingCart = null;

            GameObject replacement = Instantiate(emptyCartTemplate, transform);
            replacement.name = "Active Cart";
            currentCart = replacement.transform;
            currentCart.position = exit;
            currentLoad = currentCart.Find("Cart Load");
            if (currentLoad == null)
            {
                Debug.LogError("The empty cart template is missing Cart Load.", this);
                enabled = false;
                return;
            }
            replacement.SetActive(true);
            state = CartState.Arriving;
        }
        else if (state == CartState.Arriving)
        {
            currentCart.position = Vector3.MoveTowards(currentCart.position, homePosition, CartSpeed * dt);
            if (currentCart.position == homePosition) state = CartState.Ready;
        }
    }

    private void OnDestroy()
    {
        if (emptyCartTemplate != null) Destroy(emptyCartTemplate);
    }
}
