using TMPro;
using UnityEngine;

public class InputManagerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moveText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InputManager.Instance.OnMove += HandleMove;
    }

    private void HandleMove(Vector2 vector2)
    {
        // Handle the move event
        moveText.text = $"Move: {vector2}";
    }

    // Update is called once per frame
    void Update()
    {

    }
}
