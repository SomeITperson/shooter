using Game.Constants;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Renderer : MonoBehaviour
{
  [Header("Aim settings")]
  [SerializeField] private CinemachineCamera _camera;
  [SerializeField] private float _zoomFOV;
  [SerializeField] private float _normalFOV;
  [SerializeField] private float _zoomSpeed;
  public bool isAiming;
  private CharacterHUD _characterHUD;
  private bool _hasWeapon;

  void Start()
  {
    _normalFOV = IndexConstants.NormalCameraFOV;
    _zoomSpeed = IndexConstants.ZoomSpeed;
    _camera.Lens.FieldOfView = _normalFOV;
  }

  public bool HasWeapon
  {
    set
    {
      _hasWeapon = value;
    }
  }

  public void Hip(InputAction.CallbackContext context)
  {
    if (context.phase == InputActionPhase.Performed && _hasWeapon)
    {
      isAiming = true;
      _camera.Lens.FieldOfView = IndexConstants.HipAimingCameraFOV;
    }
  }

  public void Aim(InputAction.CallbackContext context)
  {
    if (context.phase == InputActionPhase.Performed && _hasWeapon)
    {
      isAiming = true;
      _camera.Lens.FieldOfView = IndexConstants.AimingCameraFOV;
    }
  }

  public void StopHip(InputAction.CallbackContext context)
  {
    if (context.phase == InputActionPhase.Canceled)
    {
      isAiming = true;
      _camera.Lens.FieldOfView = IndexConstants.NormalCameraFOV;
    }
  }

  public void StopAim(InputAction.CallbackContext context)
  {
    if (context.phase == InputActionPhase.Canceled)
    {
      isAiming = true;
      _camera.Lens.FieldOfView = IndexConstants.NormalCameraFOV;
    }
  }
}
