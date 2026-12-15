using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public LayerMask groundLayer;
    public Transform cameraRig;
    public float CameraSpeed = 5f;

    void Update()
    {
        // MOVIMIENTO DE LA LUZ DEL FARO
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit, 500f, groundLayer))
        {
            transform.LookAt(hit.point);
        }

        // MOVIMIENTO DE LA CAMARA (faltaria ponerle limites para que no sobresalga del area de juego)
        if (cameraRig != null)
        {
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");
            cameraRig.Translate(new Vector3(x, 0, z) * CameraSpeed * Time.deltaTime, Space.World);
        }
    }
}