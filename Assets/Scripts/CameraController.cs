using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CameraViews
{
    cockpit = 0,
    close = 1,
    far = 2,
    locked = 3,
    wheel = 4
}

public class CameraController : MonoBehaviour
{
    [SerializeField] CameraViews currentCameraView = CameraViews.cockpit;

    [SerializeField] private GameObject[] cameras; // Assume cameras are in order: cockpit, close, far, locked, wheel

    private void Awake()
    {
        SetCameraView(CameraViews.close);
    }

    public void OnSwitchCamera()
    {
        currentCameraView = (CameraViews)(((int)currentCameraView + 1) % cameras.Length);
        SetCameraView(currentCameraView);
    }

    private void SetCameraView(CameraViews view)
    {
        for (int i = 0; i < cameras.Length; i++)
        {
            cameras[i].SetActive(i == (int)view);
        }
    }
}
