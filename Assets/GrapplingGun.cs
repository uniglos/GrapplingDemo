using UnityEngine;
using UnityEngine.InputSystem;

public class GrapplingGun : MonoBehaviour
{
    public LineRenderer lr;
    private Vector3 grapplePoint;
    public Transform gunTip, cam, player;
    private float maxDistance = 100f;
    private SpringJoint joint;
    public float springStrength = 50f;
    public float springDampener = 10f;
    public float springMassScale = 1f;
    private Vector3 currentGrapplePosition;

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse.leftButton.wasPressedThisFrame)
        {/// Call whenever we want to start a grapple
            RaycastHit hit;
            if (Physics.Raycast(cam.position, cam.forward, out hit, maxDistance))
            {
                grapplePoint = hit.point;
                joint = player.gameObject.AddComponent<SpringJoint>();
                joint.autoConfigureConnectedAnchor = false;
                joint.connectedAnchor = grapplePoint;
                float distanceFromPoint = Vector3.Distance(player.position, grapplePoint);
                joint.maxDistance = distanceFromPoint * 0.8f;
                joint.minDistance = distanceFromPoint * 0.25f;
                joint.spring = springStrength;
                joint.damper = springDampener;
                joint.massScale = springMassScale;
                lr.positionCount = 2;
                currentGrapplePosition = gunTip.position;
            }
        }
        else if (mouse.leftButton.wasReleasedThisFrame)
        { //Stop Grapple
            lr.positionCount = 0;
            Destroy(joint);
        }
    }

    void LateUpdate()
    { //Draw Rope
        if (!joint) return;
        currentGrapplePosition = Vector3.Lerp(currentGrapplePosition, grapplePoint, Time.deltaTime * 8f);
        lr.SetPosition(0, gunTip.position);
        lr.SetPosition(1, currentGrapplePosition);
    }
  
}