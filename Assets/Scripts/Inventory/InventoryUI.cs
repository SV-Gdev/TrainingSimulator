using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Everything visual about the inventory: slots, item icons, open/close, drag & drop.
/// Holds NO inventory data - it draws whatever InventoryManager sends via GameEvents.
/// LISTENS: OnInventoryChanged
/// RAISES:  OnInventoryMoveRequested, OnInventoryDropRequested, OnInventoryToggled
///
/// Put this on the SAME GameObject the old InventoryManager was on (so pointer events keep
/// arriving) - NOT on 'inventoryParent', because that object gets deactivated.
/// </summary>
public class InventoryUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] GameObject[] slots = new GameObject[20];
    [SerializeField] GameObject inventoryParent;
    [SerializeField] GameObject itemPrefab;   // must have an InventoryItem component on its ROOT
    [SerializeField] KeyCode toggleKey = KeyCode.Tab;
    [SerializeField] string dropAreaName = "DropItem";

    bool isOpen;
    GameObject draggedObject;
    int dragFromIndex = -1;
    ItemSO[] lastSnapshot;

    private void OnEnable()
    {
        GameEvents.OnInventoryChanged += Render;
    }

    private void OnDisable()
    {
        GameEvents.OnInventoryChanged -= Render;
    }

    private void Start()
    {
        if (inventoryParent != null) inventoryParent.SetActive(false);
        if (lastSnapshot != null) Render(lastSnapshot);
    }

    private void Update()
    {
        if (draggedObject != null)
            draggedObject.transform.position = Input.mousePosition;

        // Don't open the inventory behind a paused panel (level cleared / victory)
        if (Input.GetKeyDown(toggleKey) && Time.timeScale > 0f)
            SetOpen(!isOpen, true);
    }

    // ---------------- Open / close ----------------
    private void SetOpen(bool open, bool touchCursor)
    {
        if (!open && draggedObject != null) ReturnDragged();

        isOpen = open;
        if (inventoryParent != null) inventoryParent.SetActive(open);

        if (touchCursor)
            Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;

        GameEvents.InventoryToggled(open);
    }

    // ---------------- Drawing ----------------
    private void Render(ItemSO[] snapshot)
    {
        lastSnapshot = snapshot;
        if (snapshot == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (i == dragFromIndex) continue;   // that item is in the player's hand right now
            if (slots[i] == null) continue;

            InventorySlot slot = slots[i].GetComponent<InventorySlot>();
            if (slot == null) continue;

            ItemSO desired = i < snapshot.Length ? snapshot[i] : null;
            ItemSO shown = GetItemData(slot.HeldItem);

            if (shown == desired) continue;   // already correct, leave it alone

            if (slot.HeldItem != null)
            {
                Destroy(slot.HeldItem);
                slot.HeldItem = null;
            }

            if (desired != null)
            {
                if (itemPrefab == null)
                {
                    Debug.LogError("[InventoryUI] Item Prefab is not assigned!", this);
                    continue;
                }

                if (inventoryParent == null)
                {
                    Debug.LogError("[InventoryUI] Inventory Parent is not assigned!", this);
                    continue;
                }

                GameObject newItem = Instantiate(itemPrefab, inventoryParent.transform);
                InventoryItem invItem = newItem.GetComponent<InventoryItem>();

                if (invItem == null)
                {
                    Debug.LogError("[InventoryUI] Item Prefab is missing an InventoryItem component on its root object!", itemPrefab);
                    Destroy(newItem);
                    continue;
                }

                invItem.Initialize(desired);
                slot.SetHeldItem(newItem);
            }
        }
    }

    private ItemSO GetItemData(GameObject heldItem)
    {
        if (heldItem == null) return null;
        InventoryItem ui = heldItem.GetComponent<InventoryItem>();
        return ui != null ? ui.ItemScriptableObject : null;
    }

    // ---------------- Drag & drop ----------------
    private int SlotIndexOf(GameObject clicked)
    {
        if (clicked == null) return -1;

        InventorySlot slot = clicked.GetComponent<InventorySlot>();
        if (slot == null) slot = clicked.GetComponentInParent<InventorySlot>();
        if (slot == null) return -1;

        return System.Array.IndexOf(slots, slot.gameObject);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        int index = SlotIndexOf(eventData.pointerCurrentRaycast.gameObject);
        if (index < 0) return;

        InventorySlot slot = slots[index].GetComponent<InventorySlot>();
        if (slot == null || slot.HeldItem == null) return;

        draggedObject = slot.HeldItem;
        dragFromIndex = index;
        slot.HeldItem = null;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (draggedObject == null || eventData.button != PointerEventData.InputButton.Left) return;

        GameObject clicked = eventData.pointerCurrentRaycast.gameObject;
        int from = dragFromIndex;
        int to = SlotIndexOf(clicked);

        if (to >= 0 && to != from)
        {
            // Swap: the manager updates the data and sends a fresh snapshot
            EndDrag(destroyObject: true);
            GameEvents.InventoryMoveRequested(from, to);
        }
        else if (to < 0 && clicked != null && clicked.name == dropAreaName)
        {
            EndDrag(destroyObject: true);
            GameEvents.InventoryDropRequested(from, Input.mousePosition);
        }
        else
        {
            ReturnDragged();   // same slot, empty space, or pointer over nothing
        }
    }

    private void ReturnDragged()
    {
        if (draggedObject != null && dragFromIndex >= 0 && dragFromIndex < slots.Length && slots[dragFromIndex] != null)
        {
            InventorySlot slot = slots[dragFromIndex].GetComponent<InventorySlot>();
            if (slot != null) slot.SetHeldItem(draggedObject);
        }
        draggedObject = null;
        dragFromIndex = -1;
    }

    private void EndDrag(bool destroyObject)
    {
        if (destroyObject && draggedObject != null) Destroy(draggedObject);
        draggedObject = null;
        dragFromIndex = -1;
    }
}