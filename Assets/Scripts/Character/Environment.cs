using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Environment : MonoBehaviour
{
    private IPickable _nearbyPickable;
    bool canPick = false;
    [SerializeField] Transform _weaponSlot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPickUp(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed && canPick && _nearbyPickable != null)
        {
            _nearbyPickable.PickUp(_weaponSlot);
            canPick = false;
            _nearbyPickable = null;
        }
    }

  private void OnTriggerEnter(Collider other)
  {
    IPickable pickable = other.GetComponent<IPickable>();
    _nearbyPickable = pickable;
    canPick = true;
  }

  private void OnTriggerExit(Collider other)
  {
    _nearbyPickable = null;
    canPick = false;
  }
}
