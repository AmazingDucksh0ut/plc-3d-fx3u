using UnityEngine;
using UnityEngine.Events;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class LeverSwitch : MonoBehaviour
{
    public enum Axis { X, Y, Z }

    [Header("撥桿（留空 = 自己）")]
    public Transform lever;

    [Header("旋轉軸")]
    public Axis rotationAxis = Axis.X;

    [Header("角度設定")]
    public float offAngle = -30f;
    public float onAngle = 30f;

    [Header("動畫速度")]
    public float speed = 8f;

    [Header("Modbus")]
    [Tooltip("對應的 Modbus Coil 位址（X0~X7 = 0~7、X10~X17 = 8~15）")]
    public int coilAddress = 0;

    [Tooltip("不接 Modbus 時可關掉，純當視覺元件")]
    public bool useModbus = true;

    [Header("初始狀態（只在 useModbus = false 時生效）")]
    public bool startOn = false;

    [Header("（可選）切換音效")]
    public AudioSource clickSound;

    [Header("事件")]
    public UnityEvent onTurnedOn;
    public UnityEvent onTurnedOff;
    public UnityEvent<bool> onToggled;

    private bool isOn;
    private Quaternion targetRot;
    private Camera cachedCam;
    private bool initialized = false;

    public bool IsOn => isOn;

    void Start()
    {
        if (lever == null) lever = transform;
        cachedCam = Camera.main;
        isOn = startOn;
        targetRot = BuildRotation(isOn);
        lever.localRotation = targetRot;
        initialized = true;
    }

    void Update()
    {
        // 1. Modbus 反向同步（PLC → UI）
        if (useModbus && initialized)
        {
            var mgr = ModbusManager.Instance;
            if (mgr != null && coilAddress >= 0 && coilAddress < mgr.CoilStates.Length)
            {
                bool plcState = mgr.CoilStates[coilAddress];
                if (plcState != isOn)
                {
                    SetStateInternal(plcState, writeToModbus: false);
                }
            }
        }

        // 2. 平滑動畫
        lever.localRotation = Quaternion.Slerp(
            lever.localRotation, targetRot, Time.deltaTime * speed);

        // 3. 點擊偵測
        bool clicked = false;
        Vector2 mousePos = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            clicked = true;
            mousePos = Mouse.current.position.ReadValue();
        }
#else
        if (Input.GetMouseButtonDown(0))
        {
            clicked = true;
            mousePos = Input.mousePosition;
        }
#endif

        if (clicked && cachedCam != null)
        {
            Ray ray = cachedCam.ScreenPointToRay(mousePos);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
            {
                if (hit.collider != null && hit.collider.transform == transform)
                    Toggle();
            }
        }
    }

    // ===== 公開 API =====
    public void Toggle() => SetState(!isOn);
    public void TurnOn() => SetState(true);
    public void TurnOff() => SetState(false);

    public void SetState(bool on) => SetStateInternal(on, writeToModbus: true);

    // ===== 內部 =====
    private void SetStateInternal(bool on, bool writeToModbus)
    {
        isOn = on;
        targetRot = BuildRotation(isOn);
        if (clickSound != null) clickSound.Play();

        if (writeToModbus && useModbus)
        {
            var mgr = ModbusManager.Instance;
            if (mgr != null) mgr.WriteCoil(coilAddress, on);
        }

        if (isOn) onTurnedOn?.Invoke();
        else onTurnedOff?.Invoke();
        onToggled?.Invoke(isOn);

        Debug.Log($"[LeverSwitch] {name} (coil {coilAddress}) → {(isOn ? "ON" : "OFF")}");
    }

    Quaternion BuildRotation(bool on)
    {
        float a = on ? onAngle : offAngle;
        switch (rotationAxis)
        {
            case Axis.X: return Quaternion.Euler(a, 0, 0);
            case Axis.Y: return Quaternion.Euler(0, a, 0);
            case Axis.Z: return Quaternion.Euler(0, 0, a);
            default: return Quaternion.identity;
        }
    }
}