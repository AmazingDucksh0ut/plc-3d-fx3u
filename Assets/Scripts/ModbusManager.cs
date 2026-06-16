using System.Collections;
using UnityEngine;
using EasyModbus;

public class ModbusManager : MonoBehaviour
{
    public static ModbusManager Instance { get; private set; }

    [Header("Connection")]
    [SerializeField] private string ipAddress = "127.0.0.1";
    [SerializeField] private int port = 502;

    [Header("Polling")]
    [Tooltip("讀取 PLC 狀態的間隔(秒),0.1 = 每 100ms 讀一次")]
    [SerializeField] private float pollInterval = 0.02f;
    [SerializeField] private int connectionTimeoutMs = 1000;

    [Header("Status (Runtime)")]
    [SerializeField] private bool isConnected = false;

    public bool IsConnected => isConnected;

    // 16 個 coil 的最新狀態:[0~7] = 8 個 switch,[8~15] = 8 個 light
    public bool[] CoilStates { get; private set; } = new bool[32];

    private ModbusClient modbusClient;
    private Coroutine pollCoroutine;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        TryConnect();
        pollCoroutine = StartCoroutine(PollLoop());
    }

    void TryConnect()
    {
        try
        {
            modbusClient = new ModbusClient(ipAddress, port);
            modbusClient.ConnectionTimeout = connectionTimeoutMs;
            modbusClient.Connect();
            isConnected = modbusClient.Connected;
            if (isConnected)
                Debug.Log($"[Modbus] Connected to {ipAddress}:{port}");
        }
        catch (System.Exception e)
        {
            isConnected = false;
            Debug.LogWarning($"[Modbus] Connect failed: {e.Message}");
        }
    }

    IEnumerator PollLoop()
    {
        var wait = new WaitForSeconds(pollInterval);
        var retryWait = new WaitForSeconds(1f);

        while (true)
        {
            // 斷線就重連
            if (!isConnected || modbusClient == null || !modbusClient.Connected)
            {
                TryConnect();
                yield return retryWait;
                continue;
            }

            try
            {
                bool[] result = modbusClient.ReadCoils(0, 32);  // 一次讀 32 個
                if (result != null && result.Length == 32)
                    System.Array.Copy(result, CoilStates, 32);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[Modbus] ReadCoils failed: {e.Message}");
                isConnected = false;
            }

            yield return wait;
        }
    }

    /// <summary>由 ToggleSwitch 呼叫,寫入單一 coil</summary>
    public void WriteCoil(int address, bool value)
    {
        if (!isConnected || modbusClient == null || !modbusClient.Connected)
        {
            Debug.LogWarning("[Modbus] WriteCoil aborted: not connected.");
            return;
        }

        try
        {
            modbusClient.WriteSingleCoil(address, value);
            CoilStates[address] = value;  // 樂觀更新:不等下次輪詢
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[Modbus] WriteCoil({address}) failed: {e.Message}");
            isConnected = false;
        }
    }

    void OnDestroy() => Cleanup();
    void OnApplicationQuit() => Cleanup();

    void Cleanup()
    {
        if (pollCoroutine != null) { StopCoroutine(pollCoroutine); pollCoroutine = null; }
        if (modbusClient != null && modbusClient.Connected)
        {
            try { modbusClient.Disconnect(); } catch { }
        }
        isConnected = false;
    }
}