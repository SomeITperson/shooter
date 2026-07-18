using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Movement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float rotationSmoothTime = 0.05f;
    [SerializeField] private float animSmoothTime = 0.05f;
    [SerializeField] private float crouchSpeed = 2f;

    // Контроллер переключает Movement -> Run Fast при Speed > 0.6,
    // поэтому ходьба держится ниже порога, а спринт — выше
    const float WalkAnimSpeed = 0.4f;
    const float SprintAnimSpeed = 0.8f;

    // Кэшируем id параметров: SetFloat со строкой хэширует её на каждом вызове
    static readonly int SpeedParam = Animator.StringToHash("Speed");
    static readonly int XParam = Animator.StringToHash("x");
    static readonly int YParam = Animator.StringToHash("y");
    static readonly int SittingParam = Animator.StringToHash("isSitting");

    InputAction moveAction;
    InputAction sprintAction;
    InputAction sitAction;
    Animator animator;
    Rigidbody rb;
    Transform cameraTransform;

    Vector3 moveDirection;
    bool isSprinting;
    bool isSitting;
    float rotationVelocity;
    Vector2 currentAnimBlend;
    Vector2 animBlendVelocity;

    void Start()
    {
        var playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions.FindAction("Move");
        sprintAction = playerInput.actions.FindAction("Sprint");
        sitAction = playerInput.actions.FindAction("Sit");
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();

        // Поворотом управляет скрипт, а не физика — иначе персонаж заваливается при касании коллайдеров
        rb.freezeRotation = true;

        // CinemachineBrain двигает Main Camera, поэтому её forward/right —
        // это актуальное направление обзора FreeLook-камеры
        cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        Vector3 input = moveAction.ReadValue<Vector3>();
        isSprinting = sprintAction.IsPressed();
        isSitting = sitAction.IsPressed();

        // Оси камеры, спроецированные на плоскость земли
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = cameraTransform.right;
        right.y = 0f;
        right.Normalize();

        // W/S — вдоль взгляда камеры (input.z), A/D — вбок (input.x);
        // по диагонали скорость не суммируется
        moveDirection = forward * input.z + right * input.x;
        if (moveDirection.sqrMagnitude > 1f)
            moveDirection.Normalize();

        UpdateAnimator();
    }

    void UpdateAnimator()
    {
        // Blend tree ждёт направление в локальных осях персонажа:
        // (0,1) — бег вперёд, (±1,0) — стрейфы, (0,0) — idle.
        // Персонаж доворачивается к moveDirection, поэтому переводим
        // мировое направление в его систему координат
        Vector3 localDir = transform.InverseTransformDirection(moveDirection);

        currentAnimBlend.x = Mathf.SmoothDamp(currentAnimBlend.x, localDir.x, ref animBlendVelocity.x, animSmoothTime);
        currentAnimBlend.y = Mathf.SmoothDamp(currentAnimBlend.y, localDir.z, ref animBlendVelocity.y, animSmoothTime);

        // currentAnimBlend.x = localDir.x;
        // currentAnimBlend.y = localDir.z;

        animator.SetFloat(XParam, currentAnimBlend.x);
        animator.SetFloat(YParam, currentAnimBlend.y);
        // animator.SetFloat(SpeedParam, moveDirection.magnitude * (isSprinting ? SprintAnimSpeed : WalkAnimSpeed));
        animator.SetFloat(SpeedParam, isSprinting ? SprintAnimSpeed : WalkAnimSpeed);
        animator.SetBool(SittingParam, isSitting);
    }

    void FixedUpdate()
    {
        // Присед приоритетнее спринта
        float currentSpeed = isSitting ? crouchSpeed : (isSprinting ? sprintSpeed : speed);
        // Rigidbody двигаем только в FixedUpdate, иначе рывки на коллайдерах
        rb.MovePosition(rb.position + moveDirection * (currentSpeed * Time.fixedDeltaTime));

        if (moveDirection.sqrMagnitude > 0.0001f)
        {
            // Шутерная схема: персонаж смотрит туда же, куда камера,
            // а не по направлению движения. A/D/S дают стрейфы и бег назад
            // из blend tree, поворот камеры с зажатым W не тормозит бег
            float angle = Mathf.SmoothDampAngle(rb.rotation.eulerAngles.y, cameraTransform.eulerAngles.y,
                ref rotationVelocity, rotationSmoothTime);
            rb.MoveRotation(Quaternion.Euler(0f, angle, 0f));
        }
    }
}
