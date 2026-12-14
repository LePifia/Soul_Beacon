using UnityEngine;

public class ChoiceGhost : MonoBehaviour
{
    public PlayerSelect CabezaFaro;
    public LayerMask groundLayer;
    public float speed = 4f;
    public GameObject fantasmaElegido;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && CabezaFaro != null && CabezaFaro.fantasma != null)
        {
            fantasmaElegido = CabezaFaro.fantasma;
        }

        if (fantasmaElegido != null && CabezaFaro.fantasma == fantasmaElegido)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 500f, groundLayer))
            {
                Vector3 destino = new Vector3(hit.point.x, fantasmaElegido.transform.position.y, hit.point.z);
                fantasmaElegido.transform.position = Vector3.MoveTowards(
                    fantasmaElegido.transform.position,
                    destino,
                    speed * Time.deltaTime
                );
            }
        }
    }
}