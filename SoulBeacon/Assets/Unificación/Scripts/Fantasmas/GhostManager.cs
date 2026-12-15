using UnityEngine;

public class GhostManager : MonoBehaviour
{

    //[Header("State")]
    //public GhostState currentGhostState;

    [Header("Ghost")]
    public GameObject ghostPrefab;
    public GhostController ghostController;

    [Header("Spawn Area")]
    public float minSpawnRadio = 8f;
    public float maxSpawnRadio = 20f;

    public Transform ghostTarget;


    private void Start()
    {

        //ghostController = ghostPrefab.GetComponent<GhostController>();

        //ghostController.ghostManager = this;
        //ghostController.ghostTarget = ghostTarget;

        //ghostController.ChoosePosition();

    }


    private void Update()
    {

    }


    public void GhostSpawn()
    {
        //Genero la úbicación donde van a spawnear los fantasmas
        Vector2 randomPoint = Random.insideUnitCircle.normalized * Random.Range(minSpawnRadio, maxSpawnRadio);
        Vector3 spawnPositon = new Vector3(ghostTarget.position.x + randomPoint.x, 1, ghostTarget.position.z + randomPoint.y);

        //Creo una instancia del prefab que esta dentro de este manager y digo que spawnee en la ubicación de arriba
        GameObject newGhost = Instantiate(ghostPrefab, spawnPositon, Quaternion.identity);


        ghostController = newGhost.GetComponent<GhostController>();

        ghostController.ghostManager = this;
        ghostController.ghostTarget = ghostTarget;



        ghostController.ChoosePosition();
    }


    private void OnDrawGizmos()
    {

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(ghostTarget.position, minSpawnRadio);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(ghostTarget.position, maxSpawnRadio);
    }


}
