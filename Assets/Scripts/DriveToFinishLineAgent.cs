
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class DriveToFinishLineAgent : Agent
{
    [Header("Target")]
    [SerializeField] private Transform targetTransform;

    [Header("Driving Settings")]
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float deceleration = 15f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float friction = 5f;
    [SerializeField] private float steeringSpeed = 100f;

    private float currentSpeed;

    public override void OnEpisodeBegin()
    {
        // Fixed starting position and rotation.
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        currentSpeed = 0f;

        // The target position is not randomized.
        // Set its position in the Unity Inspector.
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Car position and target position.
        sensor.AddObservation(transform.localPosition);
        sensor.AddObservation(targetTransform.localPosition);

        // Car forward direction and current speed.
        sensor.AddObservation(transform.forward);
        sensor.AddObservation(currentSpeed / maxSpeed);
    }

    public override void OnActionReceived(ActionBuffers actionBuffers)
    {
        // Continuous action 0: acceleration/braking.
        float driveInput = Mathf.Clamp(
            actionBuffers.ContinuousActions[0], -1f, 1f
        );

        // Continuous action 1: steering.
        float steeringInput = Mathf.Clamp(
            actionBuffers.ContinuousActions[1], -1f, 1f
        );

        // Accelerate, decelerate, or apply friction.
        if (driveInput > 0f)
        {
            currentSpeed += driveInput * acceleration * Time.deltaTime;
        }
        else if (driveInput < 0f)
        {
            currentSpeed += driveInput * deceleration * Time.deltaTime;
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(
                currentSpeed,
                0f,
                friction * Time.deltaTime
            );
        }

        currentSpeed = Mathf.Clamp(currentSpeed, 0f, maxSpeed);

        // Steer more effectively when moving faster.
        float speedFactor = currentSpeed / maxSpeed;

        transform.Rotate(
            Vector3.up,
            steeringInput * steeringSpeed * speedFactor * Time.deltaTime
        );

        // Move forward in the car's local direction.
        transform.position += transform.forward * currentSpeed * Time.deltaTime;
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<float> actions = actionsOut.ContinuousActions;

        // W = accelerate, S = decelerate.
        actions[0] = 0f;

        if (Input.GetKey(KeyCode.W))
            actions[0] = 1f;
        else if (Input.GetKey(KeyCode.S))
            actions[0] = -1f;

        // A = steer left, D = steer right.
        actions[1] = 0f;

        if (Input.GetKey(KeyCode.A))
            actions[1] = -1f;
        else if (Input.GetKey(KeyCode.D))
            actions[1] = 1f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Goal")
        {
            SetReward(10.0f);
            EndEpisode();
        }
        else if (other.gameObject.name == "Checkpoint")
        {
            AddReward(0.2f);
        }
        else if (other.gameObject.name == "Wall")
        {
            SetReward(-1.0f);
            EndEpisode();
        }
    }
}
