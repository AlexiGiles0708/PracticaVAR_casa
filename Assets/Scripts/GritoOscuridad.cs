using System.Collections.Generic;
using UnityEngine;

// Reproduce un grito cuando TODAS las luces de la lista quedan apagadas.
// Suena cada vez que se apaga la última luz (no al iniciar el juego).
public class GritoOscuridad : MonoBehaviour
{
    [Header("Luces que deben estar apagadas")]
    [SerializeField] private List<GameObject> luces = new List<GameObject>();

    [Header("Sonido")]
    [SerializeField] private AudioClip grito;
    [SerializeField, Range(0f, 1f)] private float volumen = 1f;
    [SerializeField] private bool soloUnaVez = false;

    private AudioSource audioSource;
    private bool estabanApagadas;
    private bool yaSono;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;   // 3D: se oye desde la cocina
        audioSource.minDistance = 3f;
        audioSource.maxDistance = 30f;
    }

    private void Start()
    {
        estabanApagadas = TodasApagadas(); // si ya empiezan apagadas, no grita al iniciar
    }

    private void Update()
    {
        bool apagadas = TodasApagadas();

        // Solo en el momento en que se apaga la última luz
        if (apagadas && !estabanApagadas && grito != null && !(soloUnaVez && yaSono))
        {
            audioSource.PlayOneShot(grito, volumen);
            yaSono = true;
        }

        estabanApagadas = apagadas;
    }

    private bool TodasApagadas()
    {
        if (luces.Count == 0) return false;
        foreach (GameObject l in luces)
            if (l != null && l.activeSelf) return false;
        return true;
    }
}
