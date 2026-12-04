using UnityEngine;

/// <summary>
/// Manages collision sound effects and plays audio when objects collide.
/// </summary>
public class CollisionSound : MonoBehaviour
{
    [Header("Sonido de impacto")]
    /// <summary>Stores the sound effect played when a collision occurs.</summary>
    public AudioClip impactSound;

    /// <summary>Defines the volume of the collision sound effect.</summary>
    [Range(0f, 1f)]
    public float volume = 0.8f;

    /// <summary>
    /// Minimum collision force required to trigger the sound.
    /// Prevents the sound from playing on very light contacts.
    /// </summary>
    [Tooltip("Fuerza mínima para que suene (evita sonidos muy suaves)")]
    public float minForce = 1.2f;

    private AudioSource audioSource;

    /// <summary>Initializes the AudioSource component and configures its audio settings.</summary>
    void Awake()
    {
        //Searches for or creates an AudioSource component.
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;      // Enable 3D spatial audio (important for VR)
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.minDistance = 0.5f;     
        audioSource.maxDistance = 12f;     
        audioSource.volume = volume;
    }

    /// <summary>
    /// Called when this object collides with another.
    /// Plays the impact spund if the collision force is strong enough.
    /// </summary>
    /// <param name="collision">Information about the collision.</param>
    void OnCollisionEnter(Collision collision)
    {
        // Plays the sound only if the impact has sufficient force.
        if (collision.relativeVelocity.magnitude >= minForce && impactSound != null)
        {
            audioSource.PlayOneShot(impactSound, volume);
        }
    }
}