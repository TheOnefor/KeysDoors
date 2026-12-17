using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour {

    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private float maxSpeed = 3f;
    [SerializeField] private float acceleration = 12f;

    private CharacterController controller;
    private float currentSpeed = 0f;

    private void Awake() {
        controller = GetComponent<CharacterController>();
    }

    private void OnEnable() {
        moveAction.action.Enable();
    }

    private void OnDisable() {
        moveAction.action.Disable();
        currentSpeed = 0f;
    }

    private void Update() {
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        input = Vector2.ClampMagnitude(input, 1f);

        float targetSpeed = maxSpeed * input.magnitude;

        currentSpeed = Mathf.Min(
            currentSpeed + acceleration * Time.deltaTime,
            targetSpeed
        );

        Vector3 direction = new Vector3(
            input.x, 0f, input.y
        ).normalized;

        controller.Move(
            direction * currentSpeed * Time.deltaTime
        );
    }
}
