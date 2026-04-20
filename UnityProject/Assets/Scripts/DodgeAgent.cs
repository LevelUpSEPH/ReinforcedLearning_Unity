using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class DodgeAgent : Agent
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    private Rigidbody rb;

    [Header("Training Environment")]
    [SerializeField] private Transform projectileSpawner;
    [SerializeField] private GameObject projectilePrefab;
    
    private GameObject currentProjectile;

    public override void Initialize()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void OnEpisodeBegin()
    {
        this.transform.localPosition = new Vector3(0, 0.5f, -4f);
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        SpawnNewProjectile();
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(this.transform.localPosition);

        if (currentProjectile != null)
        {
            sensor.AddObservation(currentProjectile.transform.localPosition - this.transform.localPosition);
            sensor.AddObservation(currentProjectile.GetComponent<Rigidbody>().linearVelocity);
        }
        else
        {
            sensor.AddObservation(Vector3.zero);
            sensor.AddObservation(Vector3.zero);
        }
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        float moveX = actions.ContinuousActions[0];
        
        Vector3 nextPosition = transform.position + new Vector3(moveX, 0, 0) * Time.deltaTime * moveSpeed;
        rb.MovePosition(nextPosition);

        if (currentProjectile != null)
        {
            if (currentProjectile.transform.localPosition.z < this.transform.localPosition.z - 1f)
            {
                AddReward(1.0f);
                EndEpisode(); 
            }
        }

        AddReward(0.002f);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continuousActions = actionsOut.ContinuousActions;
        continuousActions[0] = Input.GetAxisRaw("Horizontal"); 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Projectile"))
        {
            SetReward(-1.0f);
            EndEpisode();
        }
        else if (other.CompareTag("Wall"))
        {
            SetReward(-0.8f);
            EndEpisode();
        }
    }

    private void SpawnNewProjectile()
    {
        if (currentProjectile != null) Destroy(currentProjectile);
        
        float randomX = Random.Range(-3.5f, 3.5f);
        Vector3 spawnPos = projectileSpawner.position + new Vector3(randomX, 0, 0);

        currentProjectile = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        
        Rigidbody projRb = currentProjectile.GetComponent<Rigidbody>();
        
        projRb.linearVelocity = new Vector3(0, 0, Random.Range(-12f, -8f)); 
    }
}