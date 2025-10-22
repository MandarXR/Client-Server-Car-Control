using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CarInputHandler : MonoBehaviour
{
    [Header("References")]
   // public SocketClient socketClient;
    public Joystick steeringJoystick;   // or your own joystick script

    private bool isAccelerating = false;
    private bool isBraking = false;
    private bool isSwitchCam = false;
    private bool isHorn = false;
    private void Start()
    {
        
    }

    private void Update()
    {
        float steer = steeringJoystick.Horizontal;
        float accel = isAccelerating ? 1f : 0f;

    }
    public void OnAcceleratePressed()
    {
        isAccelerating = true;
    }
    public void OnAccelerateReleased()
    {
        isAccelerating = false;
    }
    public void OnBrakePressed()
    {
        isBraking = true;
    }
    public void OnBrakeReleased()
    {
        isBraking = false;
    }
    public void OnSwitchCam()
    {
        isSwitchCam = true;
    }
    public void OnHorn()
    {
        isHorn = true;
    }

}
