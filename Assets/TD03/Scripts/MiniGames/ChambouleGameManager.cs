using System.Collections.Generic;
using UnityEngine;

// TD3 §7.3 / Annexe D — gestion du chamboule-tout. Reliez ResetGame() au bouton de reset.
public class ChambouleGameManager : MonoBehaviour
{
    public List<Transform> targetTransforms;   // canettes
    public List<Transform> ballSpawnPoints;
    public GameObject ballPrefab;              // prefab Ball (tag "Ball")

    readonly List<Vector3> targetStartPositions = new List<Vector3>();
    readonly List<Quaternion> targetStartRotations = new List<Quaternion>();

    void Start()
    {
        foreach (var t in targetTransforms)
        {
            targetStartPositions.Add(t.position);
            targetStartRotations.Add(t.rotation);
        }
        SpawnBalls();
    }

    public void ResetGame()
    {
        // Cibles : pose initiale + vitesses annulées (sinon elles repartent avec leur élan)
        for (int i = 0; i < targetTransforms.Count; i++)
        {
            var t = targetTransforms[i];
            t.SetPositionAndRotation(targetStartPositions[i], targetStartRotations[i]);
            if (t.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        // Balles : détruire les existantes (tag "Ball") puis en recréer une par spawn point
        foreach (var ball in GameObject.FindGameObjectsWithTag("Ball"))
            Destroy(ball);
        SpawnBalls();
    }

    void SpawnBalls()
    {
        foreach (var p in ballSpawnPoints)
            Instantiate(ballPrefab, p.position, p.rotation);
    }
}
