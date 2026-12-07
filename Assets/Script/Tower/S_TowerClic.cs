using UnityEngine;

public class S_TowerClic : MonoBehaviour
{
    public Camera mainCamera;
    public Animator _animator;

    [Header("Focus")]
    public S_CameraFocus cameraFocus;
    public GameObject objectToHide;

    [Header("Réglages du cadrage")]
    [Tooltip("Décalage de la caméra dans son repère : X = droite, Y = haut. Garde l'angle intact.")]
    public Vector3 focusOffset = Vector3.zero;
    [Tooltip("Taille ortho (ou FOV) à l'arrivée. Plus petit = plus zoomé.")]
    public float focusZoom = 3f;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (cameraFocus == null)
            cameraFocus = mainCamera.GetComponent<S_CameraFocus>();
    }

    private void Update()
    {
        if (cameraFocus != null && (cameraFocus.IsFocused || cameraFocus.IsBusy))
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    Debug.Log("Tower clicked: " + gameObject.name);
                    _animator.SetTrigger("Clic");

                    if (cameraFocus != null)
                        cameraFocus.Focus(objectToHide, focusOffset, focusZoom);
                }
            }
        }
    }
}