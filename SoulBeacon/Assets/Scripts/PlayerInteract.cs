using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public PlayerSelect playerSelect;
    public GameObject destelloLight;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            LanzarDestello();
        }
    }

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