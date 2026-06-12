using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    [SerializeField] private string horizontalInputName = "Horizontal";
    [SerializeField] private string verticalInputName = "Vertical";
    [SerializeField] private float movementSpeed = 6f;
    [SerializeField] private float gravity = -18f;
    [SerializeField] private float jumpHeight = 0.7f;
    [SerializeField] private Transform playerWeapons;

    private CharacterController charController;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        Application.targetFrameRate = 120;
        QualitySettings.vSyncCount = 0;

        if (playerWeapons == null)
        {
            Transform weaponCameraTransform = transform.Find("WeaponCamera");
            if (weaponCameraTransform != null)
                playerWeapons = weaponCameraTransform.Find("PlayerWeapons");
        }
        if (playerWeapons != null && GameManager.Instance != null)
        {
            bool hasWeapon = false;
            foreach (Transform weapon in playerWeapons)
            {
                weapon.gameObject.SetActive(false);
                if (weapon.name == GameManager.Instance.currentWeapon.ToString())
                {
                    weapon.gameObject.SetActive(true);
                    hasWeapon = true;
                }
            }
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowCrosshair(hasWeapon);
            }
        }
    }

    private void Awake()
    {
        charController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        isGrounded = charController.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float moveZ = Input.GetAxis(verticalInputName);
        float moveX = Input.GetAxis(horizontalInputName);

        Vector3 move = transform.forward * moveZ + transform.right * moveX;
        charController.Move(move * movementSpeed * Time.deltaTime);

        // JUMP LOGIC
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        charController.Move(velocity * Time.deltaTime);
    }
}
