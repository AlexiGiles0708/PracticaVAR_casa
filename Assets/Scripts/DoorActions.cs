using UnityEngine;
using UnityEngine.InputSystem;

public class DoorActions : MonoBehaviour
{
    Animator animator;
    bool state = false;
    [SerializeField] InputAction action;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip openSound;
    [SerializeField] AudioClip closeSound;

    private void OnEnable()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        if (action != null)
            action.Enable();
    }

    private void OnDisable()
    {
        if (action != null)
            action.Disable();
    }

    private void OnTriggerStay(Collider other)
    {
        if (animator != null)
        {
            if (action.WasPressedThisFrame())
            {
                state = !state;
                animator.SetBool("isActive", state);
                PlayDoorSound(state);
            }
        }
    }

    private void PlayDoorSound(bool isOpening)
    {
        if (audioSource == null) return;

        AudioClip clip = isOpening ? openSound : closeSound;

        if (clip != null)
        {
            audioSource.Stop();         // Evita solapamiento si se activa rápido
            audioSource.clip = clip;
            audioSource.Play();
        }
    }
}