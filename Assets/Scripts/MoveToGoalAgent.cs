using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class MoveToGoalAgent : Agent
{
    [SerializeField] private Transform targetTransform;
    [SerializeField] private float moveSpeed = 1.0f;
    [SerializeField] private Material winMaterial;
    [SerializeField] private Material loseMaterial;
    [SerializeField] private MeshRenderer floorMeshRenderer;

    // Resets the agent and randomly places the goal at the start of each episode.
    public override void OnEpisodeBegin()
    {
        transform.localPosition = new Vector3(Random.Range(-4f, 0), 0, Random.Range(0, 2f));
        targetTransform.localPosition = new Vector3(Random.Range(-4f, 0), 0, Random.Range(4f, 6f));
    }

    // Provides the agent's position and the goal's position as observations for learning.
    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.localPosition);
        sensor.AddObservation(targetTransform.localPosition);
    }

    // Executes the movement actions chosen by the trained policy.
    public override void OnActionReceived(ActionBuffers actionBuffers)
    {
        // Small penalty per step to encourage faster solutions.
        AddReward(-0.001f);

        float moveX = actionBuffers.ContinuousActions[0];
        float moveZ = actionBuffers.ContinuousActions[1];

        transform.localPosition += new Vector3(moveX, 0, moveZ) * Time.deltaTime * moveSpeed;
    }

    // Allows manual keyboard control to test the agent without training.
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<float> continuousActions = actionsOut.ContinuousActions;
        continuousActions[0] = Input.GetAxisRaw("Horizontal");
        continuousActions[1] = Input.GetAxisRaw("Vertical");
    }

    // Rewards reaching the goal and penalizes hitting a wall, ending the episode either way.
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Goal")
        {
            SetReward(1.0f);
            floorMeshRenderer.material = winMaterial;
            EndEpisode();
        }
        else if (other.gameObject.name == "Wall")
        {
            SetReward(-1.0f);
            floorMeshRenderer.material = loseMaterial;
            EndEpisode();
        }
    }
}
