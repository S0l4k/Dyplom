using UnityEngine;
using UnityEngine.UI;

public class DoorInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;

    [Header("Interaction")]
    [SerializeField] private float interactionDistance = 3.5f;
    [SerializeField] private LayerMask doorLayer = ~0;

    [Header("Crosshair")]
    [SerializeField] private Image doorCrosshair;
    [SerializeField] private Sprite openHandSprite;

    private SimpleDoor currentDoor;

    private void Start()
    {
        if (doorCrosshair != null)
            doorCrosshair.gameObject.SetActive(false);
    }

    private void Update()
    {
        CheckForDoor();

        if (currentDoor != null && Input.GetMouseButtonDown(0))
        {
            currentDoor.ToggleDoor();
        }
    }

    private void CheckForDoor()
    {
        currentDoor = null;

        Ray ray = playerCamera.ScreenPointToRay(
            new Vector3(Screen.width / 2f, Screen.height / 2f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance, doorLayer))
        {
            currentDoor = hit.collider.GetComponentInParent<SimpleDoor>();
        }

        if (doorCrosshair != null)
        {
            doorCrosshair.gameObject.SetActive(currentDoor != null);

            if (currentDoor != null && openHandSprite != null)
                doorCrosshair.sprite = openHandSprite;
        }
    }
}
