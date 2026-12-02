using System;
using System.Diagnostics;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    [SerializeField] private int number;
    public event Action<Vector2> OnMove;
    private InputSystem_Actions inputActions;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        inputActions = new InputSystem_Actions();
    }
    void Start()
    {
        inputActions.Enable();

        inputActions.Player.Move.performed += ctx => Move(ctx.ReadValue<Vector2>());
    }

    private void Move(Vector2 vector2)
    {
        UnityEngine.Debug.Log($"Move: {vector2}");
        OnMove?.Invoke(vector2);
    }

    void Update()
    {

    }
}
