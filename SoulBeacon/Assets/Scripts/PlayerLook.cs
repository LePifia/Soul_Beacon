using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public LayerMask groundLayer;
    public Transform cameraRig;
    public float moveCameraSpeed = 5f;

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit, 500f, groundLayer))
        {
            transform.LookAt(hit.point);
        }

        if (cameraRig != null)
        {
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");
            cameraRig.Translate(new Vector3(x, 0, z) * moveCameraSpeed * Time.deltaTime, Space.World);
        }
    }
}