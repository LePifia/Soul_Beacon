using UnityEngine;

public class PlayerSelect : MonoBehaviour
{
    public GameObject almaSeleccionada;
    public LayerMask groundLayer;
    public float radioDeLuz = 3f;

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit, 500f, groundLayer))
        {
            Collider[] objetosTocados = Physics.OverlapSphere(hit.point, radioDeLuz);

            foreach (Collider col in objetosTocados)
            {
                if (col.CompareTag("Ghost"))
                {
                    almaSeleccionada = col.gameObject;
                    return;
                }
            }
        }

        almaSeleccionada = null;
    }
}