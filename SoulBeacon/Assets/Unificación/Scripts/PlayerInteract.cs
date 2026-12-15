using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public PlayerSelect CabezaFaro;
    public GameObject destelloLight;

    void Update()
    {
        // CUANDO PULSAMOS EL CLICK LLAMAMOS A "LANZAR DESTELLO"
        if (Input.GetMouseButtonDown(0))
        {
            LanzarDestello();
        }
    }
    // ACTIVAMOS EL DESTELLO Y SE APAGA EN 5 SEGUNDOS
    void LanzarDestello()
    {
        if (destelloLight != null)
        {
            destelloLight.SetActive(true);
            Invoke("ApagarDestello", 0.5f);
        }
    }

    void ApagarDestello()
    {
        if (destelloLight != null) destelloLight.SetActive(false);
    }
}