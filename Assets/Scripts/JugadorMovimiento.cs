using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class JugadorMovimiento : MonoBehaviour
{
    public float speed = 5f;

    private void Update()
    {
        float x = 0f, z = 0f;
#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        if (k == null) return;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) z -= 1f;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) z += 1f;
#else
        x = Input.GetAxisRaw("Horizontal");
        z = Input.GetAxisRaw("Vertical");
#endif
        // W avanza hacia donde mira la cámara
        Quaternion giroCamara = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y, 0f);
        Vector3 direction = giroCamara * new Vector3(x, 0f, z).normalized;

        if (direction != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(direction);

        transform.position += direction * speed * Time.deltaTime;
    }
}