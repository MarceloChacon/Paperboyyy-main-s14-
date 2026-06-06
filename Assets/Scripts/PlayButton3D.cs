using UnityEngine;

public class PlayButton3D : MonoBehaviour
{
    [SerializeField] private MainMenuIntroController menuController;

    [Header("Hover Effect")]
    [SerializeField] private float hoverScale = 1.08f;

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;

        if (menuController == null)
        {
            Debug.LogWarning("PlayButton3D: Menu Controller no está asignado.");
        }
    }

    void OnMouseEnter()
    {
        transform.localScale = originalScale * hoverScale;
        Debug.Log("Mouse encima del botón Play.");
    }

    void OnMouseExit()
    {
        transform.localScale = originalScale;
    }

    void OnMouseDown()
    {
        Debug.Log("Botón Play presionado.");

        if (menuController != null)
        {
            menuController.PressPlay();
        }
        else
        {
            Debug.LogWarning("No se puede iniciar: Menu Controller no está asignado.");
        }
    }
}