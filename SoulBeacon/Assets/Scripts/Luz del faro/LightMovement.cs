//using UnityEngine;

//public class LightMovement : MonoBehaviour
//{
//    [SerializeField] private float moveSpeed = 5f;
//    [SerializeField] private float rotationSpeed = 100f;
//    [SerializeField] private GameObject lightObject;

//    private void OnEnable()
//    {
//        InputManager.Instance.OnMove += HandleMove;
//    }

//    private void HandleMove(Vector2 vector2)
//    {
//        lightObject.transform.Rotate(Vector3.up, vector2.x * rotationSpeed * Time.deltaTime);
//    }
//}
