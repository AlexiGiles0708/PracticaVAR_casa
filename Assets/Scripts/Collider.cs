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

    [Header("Sonido al presionar")]
    [SerializeField] private AudioClip sonido;
    [SerializeField, Range(0f, 1f)] private float volumen = 0.8f;

    // Switches que tienen al jugador dentro de su zona: solo responde el más cercano
    private static readonly List<SwitchButton> conJugador = new List<SwitchButton>();

    private bool playerInside = false;
    private Transform jugador;
    private AudioSource audioSource;

    private void Awake()
    {
        // Fuente de audio 3D en el propio switch (se crea sola si no existe)
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.minDistance = 1f;
        audioSource.maxDistance = 15f;
    }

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
        conJugador.Remove(this);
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
            jugador = other.transform;
            if (!conJugador.Contains(this)) conJugador.Add(this);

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
            conJugador.Remove(this);

            if (interactionText != null)
                interactionText.gameObject.SetActive(false);
        }
    }

    private bool EsElMasCercano()
    {
        if (jugador == null) return true;
        float miDistancia = Vector3.Distance(jugador.position, transform.position);
        foreach (var s in conJugador)
            if (s != this && Vector3.Distance(jugador.position, s.transform.position) < miDistancia)
                return false;
        return true;
    }

    private GameObject PrimeraLuz()
    {
        foreach (GameObject l in lights)
            if (l != null) return l;
        return null;
    }

    private void OnInteract(InputAction.CallbackContext ctx)
    {
        if (!playerInside) return;
        if (!EsElMasCercano()) return; // evita que dos switches juntos se activen a la vez

        GameObject primera = PrimeraLuz();
        if (primera == null) return;

        bool newState = !primera.activeSelf;

        foreach (GameObject l in lights)
        {
            if (l != null)
                l.SetActive(newState);
        }

        if (sonido != null)
            audioSource.PlayOneShot(sonido, volumen);

        UpdateText(); // actualiza después de interactuar
    }

    // Leyenda en pantalla: "Presiona ESPACIO para ..." (solo el switch más cercano la muestra)
    private static GUIStyle estiloLeyenda;

    private void OnGUI()
    {
        if (!playerInside || !EsElMasCercano()) return;

        GameObject primera = PrimeraLuz();
        string accion = primera == null ? "usar el interruptor"
                      : primera.activeSelf ? "apagar la luz" : "encender la luz";
        string leyenda = $"Presiona  <b>ESPACIO</b>  para {accion}";

        int tam = Mathf.Max(18, Mathf.RoundToInt(Screen.height * 0.032f));
        if (estiloLeyenda == null)
            estiloLeyenda = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, richText = true };
        estiloLeyenda.fontSize = tam;
        estiloLeyenda.normal.textColor = Color.white;

        Vector2 medida = estiloLeyenda.CalcSize(new GUIContent(leyenda));
        float ancho = medida.x + tam * 2f, alto = medida.y + tam * 0.8f;
        var caja = new Rect((Screen.width - ancho) / 2f, Screen.height * 0.78f, ancho, alto);

        Color anterior = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(caja, Texture2D.whiteTexture);   // fondo semitransparente
        GUI.color = anterior;
        GUI.Label(caja, leyenda, estiloLeyenda);
    }

    private void UpdateText()
    {
        GameObject primera = PrimeraLuz();
        if (interactionText == null || primera == null) return;

        bool isOn = primera.activeSelf;

        interactionText.text = isOn ? "Apagar luz" : "Encender luz";
    }
}
