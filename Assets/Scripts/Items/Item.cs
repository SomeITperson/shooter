using UnityEngine;

public abstract class Item : MonoBehaviour
{
  public abstract void PickUp(Transform slot);
}