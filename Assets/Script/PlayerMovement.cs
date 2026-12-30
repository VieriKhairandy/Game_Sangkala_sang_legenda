using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 5f;

    private Rigidbody2D body;
    private Vector2 keyboardDirection;
    private Vector2 mouseTarget;
    private bool hasMouseTarget;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        ReadKeyboardInput();
        ReadMouseInput();
    }

    private void FixedUpdate()
    {
        Vector2 position = body.position;

        if (keyboardDirection.sqrMagnitude > 0f)
        {
            body.MovePosition(position + keyboardDirection * (moveSpeed * Time.fixedDeltaTime));
            return;
        }

        if (!hasMouseTarget)
        {
            return;
        }

        Vector2 nextPosition = Vector2.MoveTowards(
            position,
            mouseTarget,
            moveSpeed * Time.fixedDeltaTime);

        body.MovePosition(nextPosition);

        if (nextPosition == mouseTarget)
        {
            hasMouseTarget = false;
        }
    }

    private void ReadKeyboardInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            keyboardDirection = Vector2.zero;
            return;
        }

        float horizontal = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
                         - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
        float vertical = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
                       - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);

        keyboardDirection = new Vector2(horizontal, vertical).normalized;
        if (keyboardDirection.sqrMagnitude > 0f)
        {
            hasMouseTarget = false;
        }
    }

    private void ReadMouseInput()
    {
        Mouse mouse = Mouse.current;
        Camera mainCamera = Camera.main;
        if (mouse == null || mainCamera == null || !mouse.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(mouse.position.ReadValue());
        Plane movementPlane = new Plane(Vector3.forward, new Vector3(0f, 0f, transform.position.z));
        if (movementPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            mouseTarget = new Vector2(hitPoint.x, hitPoint.y);
            hasMouseTarget = true;
        }
    }
}
