using UnityEditor.UI;
using UnityEngine;
using UnityEngine.AI;

public class InputManager : MonoBehaviour
{
    [SerializeField] private Character _character;
    [SerializeField] private Character _enemy;
    [SerializeField] private AgentCharacter _agentEnemy;

    private Controller _characterController;
    private Controller _enemyController;
    private Controller _agentEnemyController;

    //private NavMeshPath _path;

    private void Awake()
    {
        //_path = new NavMeshPath();

        //_playerCharacterController = new PlayerCharacterController(_character);
        //_characterController = new RandomAICharacterController(_character, 1.5f);

        _characterController = new CompositeController(
            new PlayerDirectionalMovableController(_character),
            new AlongMovableVelocityRotatableController(_character, _character));

        //_characterController = new CompositeController(
        //    new RandomAIDirectionalMovableController(_character, 1.5f),
        //    new AlongMovableVelocityRotatableController(_character, _character));

        _characterController.Enable();

        NavMeshQueryFilter queryFilter = new NavMeshQueryFilter();
        queryFilter.agentTypeID = 0;
        queryFilter.areaMask = NavMesh.AllAreas;

        _enemyController = new CompositeController(
            new DirectionMovableAgroController(_enemy, _character.transform, 30, 2, queryFilter, 1), 
            new AlongMovableVelocityRotatableController(_enemy, _enemy));

        _enemyController.Enable();

        _agentEnemyController = new AgnetCharacterAgroController(_agentEnemy,_character.transform, 30, 2, 1);

        _agentEnemyController.Enable();
    }

    private void Start()
    {
        _enemy.gameObject.SetActive(false);
    }

    private void Update()
    {
        _characterController.Update(Time.deltaTime);
        _enemyController.Update(Time.deltaTime);
        _agentEnemyController.Update(Time.deltaTime);
    }

    //private void OnDrawGizmosSelected()
    //{
    //    NavMeshQueryFilter queryFilter = new NavMeshQueryFilter();
    //    queryFilter.agentTypeID = 0;
    //    queryFilter.areaMask = NavMesh.AllAreas;

    //    NavMesh.CalculatePath(_enemy.transform.position, _character.transform.position, queryFilter, _path);

    //    Gizmos.color = Color.red;

    //    if (_path.status != NavMeshPathStatus.PathInvalid)
    //        foreach (Vector3 corner in _path.corners)
    //            Gizmos.DrawSphere(corner, 0.03f);
    //}
}
