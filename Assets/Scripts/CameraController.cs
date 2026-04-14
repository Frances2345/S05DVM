using UnityEngine;
using Unity.Cinemachine;
using System.Collections.Generic;


public class CameraController : MonoBehaviour
{
    public CinemachineCamera CameraDolly;

    public List<CinemachineCamera> cameras;
    public int CurrentCameraIndex = 0;
    public int timer = 0;

    public float timePerCamera = 12;
    public bool secuenceStart;
    public float LoopManager = 0f;

    void Start()
    {
        CameraDolly.Priority = 12;

        secuenceStart = false;
        LoopManager = 0f;
    }

    public void SetNextCamera()
    {
        CameraDolly.Priority = 0;

        for (int i = 0; i < cameras.Count; i++)
        {
            if (i == CurrentCameraIndex)
            {
                cameras[i].Priority = 10;
            }
            else
            {
                cameras[i].Priority = 0;
            }
        }
        CurrentCameraIndex++;

        if(CurrentCameraIndex <= cameras.Count)
        {
            CurrentCameraIndex = 0;
        }
    }

    void Update()
    {
        LoopManager = Time.deltaTime;

        if (!secuenceStart)
        {
            return;
        }
    }
}
