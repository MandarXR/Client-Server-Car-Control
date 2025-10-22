using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeftCollider;
    public WheelCollider frontRightCollider;
    public WheelCollider rearLeftCollider;
    public WheelCollider rearRightCollider;

    [Header("Wheel Meshes")]
    public Transform frontLeftTransform;
    public Transform frontRightTransform;
    public Transform rearLeftTransform;
    public Transform rearRightTransform;

    [Header("Car Settings")]
    public float motorForce = 1500f;
    public float brakeForce = 3000f;
    public float maxSteerAngle = 30f;

    private float steerInput;
    private float accelInput;
    public bool brakeInput;
    public bool switchCamInput;
    public bool hornInput;

    [SerializeField]private Rigidbody rb;
    public AudioSource hornAudio;

    public int currentCamIndex = 0;
    public Camera[] cameras;
    private void Start()
    {
      //  rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.5f, 0);
    }

    public void SetInput(float steer, float accel)
    {
        steerInput = steer;
        accelInput = accel;

    }

    private void Update()
    {
    
    }
    private void FixedUpdate()
    {
        HandleMotor();
        HandleSteering();
        HandleBraking();
        HandleHorn();
        UpdateWheelMeshes();

    }

    void HandleMotor()
    {

        float torque = accelInput * motorForce;
        Debug.Log($"torque  { torque } , accelInput {accelInput}");
        frontLeftCollider.motorTorque = torque;
        frontRightCollider.motorTorque = torque;
    }

    void HandleSteering()
    {
        float steerAngle = steerInput * maxSteerAngle;
        Debug.Log($"  steerAngle { steerAngle } , steerAngle  {steerAngle}");
        frontLeftCollider.steerAngle = steerAngle;
        frontRightCollider.steerAngle = steerAngle;
    }

    void HandleBraking()
    {
        float brakeTorque = brakeInput ? brakeForce : 0f;
        frontLeftCollider.brakeTorque = brakeTorque;
        frontRightCollider.brakeTorque = brakeTorque;
        rearLeftCollider.brakeTorque = brakeTorque;
        rearRightCollider.brakeTorque = brakeTorque;
    }

    public void HandleCamera(float num)
    {
        for (int i = 0; i < cameras.Length; i++)
        {
            if (i == num)
            {
                cameras[i].transform.gameObject.SetActive(true);
            }
            else
            {
                cameras[i].transform.gameObject.SetActive(false);
            }
           
        }
    }
    void HandleHorn()
    {
        if (hornInput && !hornAudio.isPlaying) hornAudio.Play();
    }

    void UpdateWheelMeshes()
    {
        UpdateWheelPose(frontLeftCollider, frontLeftTransform);
        UpdateWheelPose(frontRightCollider, frontRightTransform);
        UpdateWheelPose(rearLeftCollider, rearLeftTransform);
        UpdateWheelPose(rearRightCollider, rearRightTransform);
    }

    void UpdateWheelPose(WheelCollider col, Transform wheel)
    {
        Vector3 pos;
        Quaternion rot;
        col.GetWorldPose(out pos, out rot);
        wheel.position = pos;
        wheel.rotation = rot;
    }
}
