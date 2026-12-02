using UnityEngine;

public class DragAndDrop : MonoBehaviour
{
    [SerializeField] private Camera camera;
    private TargetJoint2D targetJoint;
    [SerializeField] private float maxGrabDistance;
    public LayerMask draggableLayer;
    public float frequency = 5f;
    [Range(0f, 1f)] public float dampingRatio = 0.7f;
    public float maxForce = 1000f;


    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryGrabObject();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            RealeaseObject();
        }
    }

    private void FixedUpdate()
    {
        if (targetJoint != null)
        {
            Vector2 mouseWorldPos = GetMouseWorldPosition();
            targetJoint.target = mouseWorldPos;
        }
    }

    private void TryGrabObject()
    {
        Vector2 mouseWorldPos = GetMouseWorldPosition();
        Collider2D hitCollider = Physics2D.OverlapPoint(mouseWorldPos);

        if (hitCollider != null && hitCollider.attachedRigidbody != null)
        {
            Rigidbody2D rb = hitCollider.attachedRigidbody;

            if (rb.bodyType != RigidbodyType2D.Dynamic)
            {
                return;
            }

            targetJoint = rb.gameObject.AddComponent<TargetJoint2D>();
            targetJoint.autoConfigureTarget = false;

            targetJoint.anchor = rb.transform.InverseTransformPoint(mouseWorldPos);
            targetJoint.target = mouseWorldPos;

            targetJoint.frequency = frequency;
            targetJoint.dampingRatio = dampingRatio;
            targetJoint.maxForce = maxForce;
        }
    }

    private void RealeaseObject()
    {
        if (targetJoint != null)
        {
            Destroy(targetJoint);
            targetJoint = null;
        }
    }

    private Vector2 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Mathf.Abs(camera.transform.position.z);

        return camera.ScreenToWorldPoint(mousePos);
    }
}
