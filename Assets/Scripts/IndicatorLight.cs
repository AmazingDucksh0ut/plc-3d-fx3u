using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class IndicatorLight : MonoBehaviour
{
    [Header("Modbus")]
    [Tooltip("Coil address 8~15 πÔ¿≥ %QX1.0 ~ %QX1.7")]
    [SerializeField] private int coilAddress = 8;

    [Header("Colors")]
    [SerializeField] private Color offColor = new Color(0.4f, 0.1f, 0.1f);
    [SerializeField] private Color onColor = new Color(1f, 0.2f, 0.2f);

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    private MeshRenderer mr;
    private MaterialPropertyBlock pb;
    private bool lastState = false;

    void Awake()
    {
        mr = GetComponent<MeshRenderer>();
        pb = new MaterialPropertyBlock();
        ApplyColor(false);
    }

    void Update()
    {
        var mgr = ModbusManager.Instance;
        if (mgr == null) return;

        bool plcState = mgr.CoilStates[coilAddress];
        if (plcState != lastState)
        {
            lastState = plcState;
            ApplyColor(plcState);
        }
    }

    void ApplyColor(bool on)
    {
        mr.GetPropertyBlock(pb);
        var c = on ? onColor : offColor;
        pb.SetColor(BaseColorId, c);
        pb.SetColor(ColorId, c);
        mr.SetPropertyBlock(pb);
    }
}