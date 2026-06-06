using UnityEngine;
using System.IO.Ports;
using System.Globalization;

public class ArduinoReader : MonoBehaviour
{
    [Header("Serial Settings")]
    public string portName = "/dev/cu.usbmodem141021";
    public int baudRate = 9600;
    public bool autoFindArduinoPort = true;

    [Header("Read Value")]
    [Range(-1f, 1f)]
    public float potentiometerInput = 0f;

    [Header("Debug")]
    [SerializeField] private bool testVibrationWithB = true;

    private SerialPort serialPort;

    void Start()
    {
        OpenPort();
    }

    void OpenPort()
    {
        string selectedPort = portName;
        string[] availablePorts = SerialPort.GetPortNames();

        Debug.Log("Available ports: " + string.Join(", ", availablePorts));

        if (availablePorts.Length == 0)
        {
            Debug.LogWarning("No serial ports found. Arduino will be skipped.");
            return;
        }

        if (autoFindArduinoPort)
        {
            foreach (string port in availablePorts)
            {
                if (port.Contains("usbmodem") || port.Contains("usbserial"))
                {
                    selectedPort = port;
                    Debug.Log("Arduino-like port found: " + selectedPort);
                    break;
                }
            }
        }

        bool portExists = false;

        foreach (string port in availablePorts)
        {
            if (port == selectedPort)
            {
                portExists = true;
                break;
            }
        }

        if (!portExists)
        {
            Debug.LogWarning("Selected port not found: " + selectedPort);
            return;
        }

        try
        {
            serialPort = new SerialPort(selectedPort, baudRate);
            serialPort.ReadTimeout = 50;
            serialPort.WriteTimeout = 50;
            serialPort.NewLine = "\n";
            serialPort.Open();

            serialPort.DiscardInBuffer();
            serialPort.DiscardOutBuffer();

            Debug.Log("Serial port opened correctly: " + selectedPort);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Could not open serial port: " + selectedPort + " | " + e.Message);
        }
    }

    void Update()
    {
        if (testVibrationWithB && Input.GetKeyDown(KeyCode.B))
        {
            VibrateMotor();
        }

        if (serialPort == null || !serialPort.IsOpen)
            return;

        try
        {
            string data = serialPort.ReadLine().Trim();

            if (float.TryParse(data, NumberStyles.Float, CultureInfo.InvariantCulture, out float posicion))
            {
                // Arduino sends 0.00 to 2.00
                // Unity converts it to -1 to 1
                potentiometerInput = Mathf.Clamp(1f - posicion, -1f, 1f);

                Debug.Log("Arduino: " + data + " | Input: " + potentiometerInput);
            }
        }
        catch
        {
            // Ignore timeout / incomplete line errors
        }
    }

    public void SendCommand(string command)
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            try
            {
                serialPort.WriteLine(command);
                Debug.Log("Command sent to Arduino: " + command);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Could not send command to Arduino: " + e.Message);
            }
        }
        else
        {
            Debug.LogWarning("Could not send command. Serial port is not open.");
        }
    }

    public void VibrateMotor()
    {
        SendCommand("VIBRATE");
    }

    void OnApplicationQuit()
    {
        ClosePort();
    }

    void OnDisable()
    {
        ClosePort();
    }

    void ClosePort()
    {
        if (serialPort != null)
        {
            if (serialPort.IsOpen)
            {
                serialPort.Close();
                Debug.Log("Serial port closed.");
            }

            serialPort = null;
        }
    }
}