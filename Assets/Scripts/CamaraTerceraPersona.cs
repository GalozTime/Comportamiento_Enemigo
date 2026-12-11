using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CamaraTerceraPersona : MonoBehaviour
{
    public Transform jugador;
    public float distancia = 8f;
    public float sensibilidad = 2f;
    public float anguloMinimo = 5f;
    public float anguloMaximo = 60f;

    private float giroX = 0f;   // izquierda / derecha
    private float giroY = 25f;  // arriba / abajo

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // oculta y fija el cursor
    }

    private void LateUpdate()
    {
        if (jugador == null) return;

        float mouseX = 0f, mouseY = 0f;
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue() * 0.05f;
            mouseX = delta.x;
            mouseY = delta.y;
        }
#else
        mouseX = Input.GetAxis("Mouse X");
        mouseY = Input.GetAxis("Mouse Y");
#endif
        giroX += mouseX * sensibilidad;
        giroY = Mathf.Clamp(giroY - mouseY * sensibilidad, anguloMinimo, anguloMaximo);

        Quaternion rotacion = Quaternion.Euler(giroY, giroX, 0f);
        Vector3 centro = jugador.position + Vector3.up;
        transform.position = centro + rotacion * new Vector3(0f, 0f, -distancia);
        transform.rotation = rotacion;
    }
}