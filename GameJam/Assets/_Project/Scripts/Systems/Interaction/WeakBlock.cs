using UnityEngine;

public sealed class WeakBlock : MonoBehaviour, IBreakable
{
    public void Break() => gameObject.SetActive(false);
}
