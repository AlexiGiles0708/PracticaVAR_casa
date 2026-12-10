using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro;

public class SwitchButton : MonoBehaviour
{
    [Header("Luces que controla el switch")]
    [SerializeField] private List<GameObject> lights = new List<GameObject>();

    [Header("Acción de interacción")]
    [SerializeField] private InputActionReference interaction;

    [Header("Texto en pantalla")]
    [SerializeField] private TextMeshProUGUI interactionText;

    private bool playerInside = false;

    private void OnEnable()
    {
        if (interaction != null)
        {
            interaction.action.Enable();
            interaction.action.performed += OnInteract;
        }
    }

    private void OnDisable()
    {
        if (interaction != null)
        {
            interaction.action.performed -= OnInteract;
            interaction.action.Disable();
        }
    }

    private void Start()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;

            if (interactionText != null)
            {
                interactionText.gameObject.SetActive(true);
                UpdateText(); // actualiza el mensaje al entrar
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;

            if (interactionText != null)
                interactionText.gameObject.SetActive(false);
        }
    }

    private void OnInteract(InputAction.CallbackContext ctx)
    {
        if (!playerInside) return;
        if (lights.Count == 0) return;

        bool newState = !lights[0].activeSelf;

        foreach (GameObject l in lights)
        {
            if (l != null)
                l.SetActive(newState);
        }

        UpdateText(); // actualiza después de interactuar
    }

    private void UpdateText()
    {
        if (interactionText == null || lights.Count == 0) return;

        bool isOn = lights[0].activeSelf;

        interactionText.text = isOn ? "Apagar luz" : "Encender luz";
    }
}