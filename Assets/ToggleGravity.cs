using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public class ToggleGravity : MonoBehaviour
{
    public Button toggleButton;
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (toggleButton) toggleButton.onClick.AddListener(Toggle);
    }

    public void Toggle()
    {
        rb.useGravity = !rb.useGravity;
        if (!rb.useGravity) rb.velocity = Vector3.zero;
    }
}