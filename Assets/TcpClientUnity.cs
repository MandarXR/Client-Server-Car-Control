using UnityEngine;
using System.Net.Sockets;
using System.Text;
using TMPro;

public class TcpClientUnity : MonoBehaviour
{
    TcpClient client;
    NetworkStream stream;

    public string serverIP = "192.168.1.7";
    public int port = 5000;
    public TMP_InputField severIPFromUser;
     
    [Header("References")]
    // public SocketClient socketClient;
    public Joystick steeringJoystick;   
    public Joystick acceleratingJoystick;

    private bool isBraking = false;
    private bool isHorn = false;
    public float currentCam_Value = 0f;

    [Header("Switch UI")]
    public GameObject controlPanel,inputScreen;
    void Start()
    {
       
    }
     public void connectToServer()
    {
        try
        {
            client = new TcpClient(severIPFromUser.text, port);
            stream = client.GetStream();
            Debug.Log("Connected to server!");
            controlPanel.SetActive(true);
            inputScreen.SetActive(false);
        }
        catch (SocketException e)
        {
            controlPanel.SetActive(false);
            inputScreen.SetActive(true);
            Debug.Log("SocketException: " + e);
        }
    }
    void Update()
    {
        float steer = steeringJoystick.Horizontal;
        //float accel = isAccelerating ? 1f : 0f;
        float accel = acceleratingJoystick.Vertical;

        SendData($"{steer},{accel},{isBraking},{isHorn},{currentCam_Value}");

   /*     if (Input.GetKeyDown(KeyCode.Space))
        {
            SendData("Hello from Client!");
        }*/
    }

    public void Paasvalue(TMP_InputField tMP_Inputfield)
    {
        SendData(tMP_Inputfield.text);
    }
    public void SendData(string message)
    {
        if (stream == null) return;

        byte[] data = Encoding.ASCII.GetBytes(message);
        stream.Write(data, 0, data.Length);
        Debug.Log("Sent: " + message);
    
        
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
        currentCam_Value++;

        if (currentCam_Value > 3f)
            currentCam_Value = 0f;
    
    }
 
    public void OnHornPressed()
    {
        isHorn = true;
    }
    public void OnHornRealese()
    {
        isHorn = false;
    }

    private void OnApplicationQuit()
    {
        stream?.Close();
        client?.Close();
    }
}
