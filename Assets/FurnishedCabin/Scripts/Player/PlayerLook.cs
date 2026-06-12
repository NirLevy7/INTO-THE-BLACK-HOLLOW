using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private string mouseXInputName = "Mouse X";
    [SerializeField] private string mouseYInputName = "Mouse Y";
    [SerializeField] private float mouseSensitivity = 2f;

    [SerializeField] private Transform playerBody;

    private float xRotation = 0f;
    private bool m_cursorIsLocked = true;

    private void Awake()
    {
        LockCursor();
    }

    private void Update()
    {
        LockCursor();
        LookAround();
    }

    private void LockCursor()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
            m_cursorIsLocked = false;
        else if (Input.GetMouseButtonUp(0))
            m_cursorIsLocked = true;

        Cursor.lockState = m_cursorIsLocked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !m_cursorIsLocked;
    }

    private void LookAround()
    {
        float mouseX = Input.GetAxis(mouseXInputName) * mouseSensitivity;
        float mouseY = Input.GetAxis(mouseYInputName) * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Up/down
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        // Left/right
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
