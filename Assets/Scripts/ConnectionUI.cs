using UnityEngine;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Robotics.ROSTCPConnector;

public class RosIpConnectorUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField ipInputField;
    [SerializeField] private TMP_InputField portInputField;
    [SerializeField] private Button connectButton;

    private ROSConnection ros;

    private void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();

        // Pre-fill the UI with saved or default values
        ipInputField.text = PlayerPrefs.GetString("SavedRosIP", ros.RosIPAddress);
        if (portInputField != null)
        {
            portInputField.text = PlayerPrefs.GetInt("SavedRosPort", ros.RosPort).ToString();
        }

        connectButton.onClick.AddListener(OnConnectButtonClicked);
    }

    public void OnConnectButtonClicked()
    {
        string newIp = ipInputField.text.Trim();
        if (string.IsNullOrEmpty(newIp))
        {
            Debug.LogWarning("Please enter a valid ROS IP address.");
            return;
        }

        int newPort = ros.RosPort;
        if (portInputField != null && int.TryParse(portInputField.text, out int parsedPort))
        {
            newPort = parsedPort;
        }

        // Disconnect if already active, update settings, and reconnect
        ros.Disconnect();
        ros.RosIPAddress = newIp;
        ros.RosPort = newPort;
        ros.Connect();

        // Save for future sessions
        PlayerPrefs.SetString("SavedRosIP", newIp);
        PlayerPrefs.SetInt("SavedRosPort", newPort);
        PlayerPrefs.Save();

        Debug.Log($"Attempting to connect to ROS 2 at {newIp}:{newPort}");
    }
}
