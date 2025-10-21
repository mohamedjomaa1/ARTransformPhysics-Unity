using UnityEngine;

public class ResetAndLookAt : MonoBehaviour
{
    private Vector3 initPos;
    private Quaternion initRot;
    private Vector3 initScale;

    void Start()
    {
        initPos = transform.position;
        initRot = transform.rotation;
        initScale = transform.localScale;
    }

    public void ResetTransform()
    {
        transform.position = initPos;
        transform.rotation = initRot;
        transform.localScale = initScale;
    }

    public void LookAtCameraLockY()
    {
        var cam = Camera.main;
        if (!cam) return;
        Vector3 target = cam.transform.position;
        target.y = transform.position.y;
        transform.LookAt(target);
    }
}