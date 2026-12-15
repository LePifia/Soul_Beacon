using UnityEngine;

public class GhostController : MonoBehaviour
{
    [Header("GhostManager")]
    public GhostManager ghostManager;


    [Header("State")]
    public GhostState currentState;

    [Header("Movement")]
    public float moveSpeed = 2f;

    [Header("Random Position")]
    public Transform ghostTarget;
  

    public float minMovementRadio = 4f;
    public float maxMovementRadio = 8f;

    private Vector3 targetPosition;

    private void Start()
    {
       
    }

    private void Update()
    {
        switch (currentState)
        {
            case GhostState.Moving:
                MoveToPosition();
                break;

            case GhostState.Waiting:
                break;
        }
    }


    public void ChangeState(GhostState newState)
    {
        currentState = newState;
    }


    public void ChoosePosition()
    {
        Vector2 randomPoint = Random.insideUnitCircle.normalized * Random.Range(minMovementRadio, maxMovementRadio);
        

        targetPosition = new Vector3(ghostTarget.position.x + randomPoint.x, transform.position.y, ghostTarget.position.z + randomPoint.y);
        
        ChangeState(GhostState.Moving);
    }

    public void MoveToPosition()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            ChangeState(GhostState.Waiting);
        }

    }


    private void OnDrawGizmos()
    {

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(ghostTarget.position, minMovementRadio);

        Gizmos.color = Color.pink;
        Gizmos.DrawWireSphere(ghostTarget.position, maxMovementRadio);
    }



    //public void Movement()
    //{
    //    if (!isMoving) return;

    //    transform.position = Vector3.MoveTowards(transform.position, ghostTarget.position, speed * Time.deltaTime);


    //    if (Vector3.Distance(transform.position, ghostTarget.position) < distancia)
    //    {
    //        isMoving = false;
    //    }

    //}
}
