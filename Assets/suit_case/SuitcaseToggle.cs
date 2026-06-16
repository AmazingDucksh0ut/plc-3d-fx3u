using UnityEngine;
using System.Collections;

public class SuitcaseToggle : MonoBehaviour
{
    [SerializeField] private Transform lidPivot;       // ©ì¤J LidPivot
    [SerializeField] private Vector3 openEuler = new Vector3(-110f, 0f, 0f);
    [SerializeField] private Vector3 closedEuler = Vector3.zero;
    [SerializeField] private float duration = 0.5f;

    private bool isOpen = false;
    private bool isAnimating = false;

    void Start()
    {
        Application.targetFrameRate = 120;
        QualitySettings.vSyncCount = 0;
    }
    void OnMouseDown()
    {
        if (isAnimating || lidPivot == null) return;
        StartCoroutine(Animate(isOpen ? openEuler : closedEuler,
                                isOpen ? closedEuler : openEuler));
    }

    IEnumerator Animate(Vector3 from, Vector3 to)
    {
        isAnimating = true;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / duration);
            lidPivot.localRotation = Quaternion.Euler(Vector3.Lerp(from, to, k));
            yield return null;
        }
        lidPivot.localRotation = Quaternion.Euler(to);
        isOpen = !isOpen;
        isAnimating = false;
    }
}