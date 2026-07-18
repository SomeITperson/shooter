using UnityEngine;

public class Weapon: Item, IPickable
{
  [SerializeField] GameObject _weaponPrefab;
  [SerializeField] Collider _triggerCollider;

  public override void PickUp(Transform slot)
  {
    GameObject attachWeapon = Instantiate(_weaponPrefab, slot.position, slot.rotation, slot);
    attachWeapon.transform.localPosition = Vector3.zero;
    attachWeapon.transform.localRotation = Quaternion.identity;
    Destroy(gameObject, 0.1f);
    _triggerCollider.enabled = false;
  }
}