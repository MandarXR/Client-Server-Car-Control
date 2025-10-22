using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using TMPro;

public class TcpServer : MonoBehaviour
{
    private TcpListener server;
    private Thread serverThread;
    TcpClient client;
    public bool IsClientConnected => client != null && client.Connected;
    private bool isRunning = false;


    public CarController carController;
    public TMP_Text tMP_Text;
    public string temp;
    public GameObject ConnectingUI;
    void Start()
    {
        serverThread = new Thread(new ThreadStart(StartServer));
        serverThread.IsBackground = true;
        serverThread.Start();
    }

    void StartServer()
    {
        try
        {
            server = new TcpListener(IPAddress.Any, 5000); // Port 5000
            server.Start();
            isRunning = true;
            Debug.Log("Server started on port 5000...");

            while (isRunning)
            {
                client = server.AcceptTcpClient();
                Debug.Log("Client connected!");
                Thread clientThread = new Thread(() => HandleClient(client));
                clientThread.Start();
            }
        }
        catch (SocketException e)
        {
            Debug.Log("SocketException: " + e);
        }
    }

    void HandleClient(TcpClient client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];
        int bytesRead;

        while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) != 0)
        {
            string data = Encoding.ASCII.GetString(buffer, 0, bytesRead);
            Debug.Log("Received: " + data);
            temp = data;
   
        }

        client.Close();
    }
    private void FixedUpdate()
    {
        connectionCheck();
 
    }

    void connectionCheck()
    {
        if (IsClientConnected)
        {
            Debug.Log("Client is connected.");
            tMP_Text.text = temp;
            TriggerCar_Action();
            ConnectingUI.SetActive(false);
        }
        else
        {
            Debug.Log("Client is disconnected.");
            carController.brakeInput = true;
            carController.SetInput(0f, 0f);
            carController.hornInput = false;
            ConnectingUI.SetActive(true);
        }
           
    }
    public void TriggerCar_Action()
    {
        string data = temp;
        string[] parts = data.Split(',');
        carController.SetInput(float.Parse(parts[0]), float.Parse(parts[1]));
        carController.brakeInput = bool.Parse(parts[2]);
        carController.hornInput = bool.Parse(parts[3]);

        if (float.Parse(parts[4]) != carController.currentCamIndex)
        {
            carController.HandleCamera(float.Parse(parts[4]));
        }
    }

    private void OnApplicationQuit()
    {
        isRunning = false;
        server?.Stop();
        serverThread?.Abort();
    }
}
