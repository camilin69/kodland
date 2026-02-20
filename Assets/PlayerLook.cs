using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [Header("Sensibilidad")]
    [SerializeField] private float mouseSensitivity = 2f;
    
    [Header("Referencias")]
    [SerializeField] private Transform playerBody; 
    [SerializeField] private Transform playerCamera; 
    
    [Header("Límites")]
    [SerializeField] private float minLookAngle = -90f;
    [SerializeField] private float maxLookAngle = 90f;
    
    private float xRotation = 0f;
    private bool isEnabled = true;

    void Start()
    {
        // Configurar cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Auto-asignar referencias si es necesario
        if (playerBody == null)
            playerBody = transform.parent; // Asume que el padre es el cuerpo
            
        if (playerCamera == null)
            playerCamera = transform; // Asume que este objeto es la cámara/brazos
    }

    void Update()
    {
        if (!isEnabled) return;

        // Obtener input del mouse
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Rotación vertical (cámara/brazos) - INVERTIDA para que sea natural
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minLookAngle, maxLookAngle);
        
        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }

        // Rotación horizontal (cuerpo del jugador)
        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * mouseX);
        }
    }

    public void SetEnabled(bool enabled)
    {
        isEnabled = enabled;
        if (!enabled)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}