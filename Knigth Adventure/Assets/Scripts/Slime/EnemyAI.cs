using UnityEngine;
using UnityEngine.AI;
using KnghtAdventure.Utils;

public class EnemyAI : MonoBehaviour {
    [SerializeField] private State startingStart;
    [SerializeField] private float roamingDistancMax =  7f;
    [SerializeField] private float roamingDistancMin =  3f;
    [SerializeField] private float roamingTimeMax =  2f;

    private NavMeshAgent navMeshAgent;
    private State state;
    private float roamingTime;
    private Vector3 roamPosition;
    private Vector3 startingPositin;
    
    
    private enum State
    {
 
        Roaming
    }

    private void Awake(){
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.updateRotation = false;
        navMeshAgent.updateUpAxis = false;
        state = startingStart;
    } 


    private void Update(){
        switch (state)
        {default:
            case State.Roaming:
           roamingTime -= Time.deltaTime;
            if(roamingTime < 0) {
                Roaming();
                roamingTime = roamingTimeMax;
            }
            break;
        }
    }

    private void Roaming(){
        startingPositin = transform.position;
        roamPosition = GetRoamingPosition();
        ChangeFacingDirection(startingPositin,roamPosition);
        navMeshAgent.SetDestination(roamPosition);
    }

    private Vector3 GetRoamingPosition(){
        return startingPositin + Utils.GetRandomDir() * UnityEngine.Random.Range(roamingDistancMin, roamingDistancMax);
    }

    private void ChangeFacingDirection(Vector3 sourcePosition, Vector3 targetPosition){
        if(sourcePosition.x > targetPosition.x){
            transform.rotation = Quaternion.Euler(0, -180, 0);
        }else{
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
}