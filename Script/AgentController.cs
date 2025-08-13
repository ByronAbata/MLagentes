using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class AgentController : Agent
{
    public float moveSpeed = 5f;
    public Transform[] obstacles;

    public override void OnEpisodeBegin()
    {
        // Reiniciar posición del agente
        transform.localPosition = new Vector3(0, 0.5f, 0);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Observaciones: posición del agente y distancia a los obstáculos
        sensor.AddObservation(transform.localPosition);
        foreach (var obstacle in obstacles)
        {
            sensor.AddObservation(Vector3.Distance(transform.localPosition, obstacle.position));
        }
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        // Acción: mover en las direcciones X y Z
        var move = new Vector3(actions.ContinuousActions[0], 0, actions.ContinuousActions[1]);
        transform.localPosition += move * moveSpeed * Time.deltaTime;

        // Definir recompensas
        float distanceToGoal = Vector3.Distance(transform.localPosition, Vector3.zero);
        SetReward(-distanceToGoal); // Penaliza mientras más lejos esté del objetivo
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        // Controles manuales (opcional)
        actionsOut.ContinuousActions.Array[0] = Input.GetAxis("Horizontal");
        actionsOut.ContinuousActions.Array[1] = Input.GetAxis("Vertical");
    }
}
