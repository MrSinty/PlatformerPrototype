using UnityEngine;
using System.Collections.Generic;

public class ReplayManager : MonoBehaviour
{
    public PlayerRecorder recorder;
    public GameObject ghostPrefab;

    private PlayerGhost ghostComponent;

    public void SpawnGhost(Vector2 playerPos)
    {
        GameObject ghost = Instantiate(ghostPrefab);
        ghostComponent = ghost.GetComponent<PlayerGhost>();
        ghostComponent.Init(playerPos);
    }

    public void StartRecording()
    {
        recorder.StartRecording();
    }

    public void StopRecordingAndStartAgain()
    {
        recorder.StopRecording();
        recorder.StartRecording();
    }

    public void StopRecordingAndActivateGhost(Vector2 playerPos)
    {
        recorder.StopRecording();

        // GameObject ghost = Instantiate(ghostPrefab);
        // PlayerGhost ghostComponent = ghost.GetComponent<PlayerGhost>();
        // ghostComponent.Init(playerPos);
        ghostComponent.frames = new List<FrameData>(recorder.recordedFrames);
    }
}