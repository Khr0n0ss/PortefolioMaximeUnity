using System.Collections;
using UnityEngine;

public class S_CameraFocus : MonoBehaviour
{
    [Header("Références")]
    public Camera cam;
    public S_CameraLookAt orbitScript;

    [Header("Timing")]
    public float focusDuration = 1.1f;
    public float returnDuration = 0.9f;
    public float startDelay = 0.2f;

    [Header("Juice")]
    public float overshoot = 1.2f;
    [Range(0f, 1f)] public float hideAtProgress = 0.5f;

    [Header("Retour")]
    public KeyCode[] unfocusKeys = { KeyCode.Space, KeyCode.Escape };
    public bool rightClickToUnfocus = true;

    public bool IsFocused { get; private set; }
    public bool IsBusy { get; private set; }

    private Vector3 savedOffset;
    private float savedZoom;
    private GameObject hiddenObject;
    private Coroutine routine;

    private void Awake()
    {
        if (cam == null) cam = GetComponent<Camera>();
        if (orbitScript == null) orbitScript = GetComponent<S_CameraLookAt>();
    }

    private void Update()
    {
        if (!IsFocused || IsBusy) return;

        bool pressed = rightClickToUnfocus && Input.GetMouseButtonDown(1);

        foreach (KeyCode k in unfocusKeys)
            if (Input.GetKeyDown(k)) pressed = true;

        if (pressed) Unfocus();
    }

    /// <param name="screenOffset">Décalage dans le repère de la caméra (X droite, Y haut).</param>
    /// <param name="zoom">Taille ortho (ou FOV) à l'arrivée.</param>
    public void Focus(GameObject objectToHide, Vector3 screenOffset, float zoom)
    {
        if (IsFocused || IsBusy || orbitScript == null) return;

        savedOffset = orbitScript.screenOffset;
        savedZoom = GetZoom();

        hiddenObject = objectToHide;
        IsFocused = true;

        StartMove(screenOffset, zoom, focusDuration, startDelay, hiddenObject);
    }

    public void Unfocus()
    {
        if (!IsFocused || IsBusy) return;

        if (hiddenObject != null) hiddenObject.SetActive(true);
        hiddenObject = null;
        IsFocused = false;

        StartMove(savedOffset, savedZoom, returnDuration, 0f, null);
    }

    private void StartMove(Vector3 endOffset, float endZoom, float duration, float delay, GameObject toHide)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(MoveRoutine(endOffset, endZoom, duration, delay, toHide));
    }

    private IEnumerator MoveRoutine(Vector3 endOffset, float endZoom, float duration, float delay, GameObject toHide)
    {
        IsBusy = true;

        if (delay > 0f) yield return new WaitForSeconds(delay);

        Vector3 startOffset = orbitScript.screenOffset;
        float startZoom = GetZoom();
        bool hidden = false;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float k = Mathf.Clamp01(t);
            float e = EaseOutBack(k, overshoot);

            orbitScript.screenOffset = Vector3.LerpUnclamped(startOffset, endOffset, e);
            SetZoom(Mathf.LerpUnclamped(startZoom, endZoom, e));

            if (!hidden && toHide != null && k >= hideAtProgress)
            {
                toHide.SetActive(false);
                hidden = true;
            }

            yield return null;
        }

        orbitScript.screenOffset = endOffset;
        SetZoom(endZoom);

        if (toHide != null && !hidden) toHide.SetActive(false);

        IsBusy = false;
        routine = null;
    }

    private float GetZoom() => cam.orthographic ? cam.orthographicSize : cam.fieldOfView;

    private void SetZoom(float v)
    {
        if (cam.orthographic) cam.orthographicSize = Mathf.Max(0.01f, v);
        else cam.fieldOfView = v;
    }

    private static float EaseOutBack(float t, float s)
    {
        float c3 = s + 1f;
        float u = t - 1f;
        return 1f + c3 * u * u * u + s * u * u;
    }
}