using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(MeshRenderer))]
public class ToggleSwitch : MonoBehaviour
{
    [Header("Modbus")]
    [Tooltip("Coil address 0~7 對應 %QX0.0 ~ %QX0.7")]
    [SerializeField] private int coilAddress = 0;

    [Header("Colors")]
    [SerializeField] private Color offColor = new Color(0.3f, 0.3f, 0.3f);
    [SerializeField] private Color onColor = new Color(0.2f, 0.9f, 0.2f);

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // URP
    private static readonly int ColorId = Shader.PropertyToID("_Color");         // Built-in

    private MeshRenderer mr;
    private MaterialPropertyBlock pb;
    private bool currentState = false;

    void Awake()
    {
        mr = GetComponent<MeshRenderer>();
        pb = new MaterialPropertyBlock();
        ApplyColor();
    }

    void OnMouseDown()
    {
        var mgr = ModbusManager.Instance;
        if (mgr == null || !mgr.IsConnected)
        {
            Debug.LogWarning($"[Switch {coilAddress}] Modbus not connected.");
            return;
        }

        currentState = !currentState;          // 翻轉
        mgr.WriteCoil(coilAddress, currentState);
        ApplyColor();
    }

    void Update()
    {
        // 與 PLC 狀態同步(如果 PLC 程式反向改 coil,UI 也跟著變)
        var mgr = ModbusManager.Instance;
        if (mgr == null) return;

        bool plcState = mgr.CoilStates[coilAddress];
        if (plcState != currentState)
        {
            currentState = plcState;
            ApplyColor();
        }
    }

    void ApplyColor()
    {
        mr.GetPropertyBlock(pb);
        var c = currentState ? onColor : offColor;
        pb.SetColor(BaseColorId, c);
        pb.SetColor(ColorId, c);
        mr.SetPropertyBlock(pb);
    }
}