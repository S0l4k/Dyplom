
using UnityEngine;

public class SimpleDoor : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private float openAngle = 100f;
    [SerializeField] private float animationSpeed = 3f;

    [Header("Opening Direction")]
    [SerializeField] private bool openPositive = true;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private bool isOpen = false;

    private void Start()
    {
        closedRotation = transform.localRotation;

        float angle = openPositive ? openAngle : -openAngle;

        openRotation = closedRotation * Quaternion.Euler(0f, angle, 0f);
    }

    private void Update()
    {
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            Time.deltaTime * animationSpeed
        );
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
    }
}
