using UnityEngine;

/// <summary>
/// Manages the collectible objects, their sound effects and collection behavior.
/// </summary>
public class ObjetoRecolectable : MonoBehaviour
{
    [Header("Sonido")]
    /// <summary>Stores the sound effect played when the object is collected.</summary>
    public AudioClip sonidoRecoleccion;

    /// <summary>Defines the volume of the collection sound effect.</summary>
    [Range(0f, 1f)]
    public float volumen = 0.8f;

    /// <summary>
    /// Indicates whether this object has already been collected.
    /// Prevents multiple collection events.
    /// </summary>
    private bool recolectado = false;

    /// <summary>
    /// Called when another collider enters the trigger.
    /// Collects the object if the colliding object to the player (has a Camera).
    /// </summary>
    /// <param name="other">The collider that entered the trigger.</param>
    void OnTriggerEnter(Collider other)
    {
        if (recolectado) return;
        if (other.GetComponentInParent<Camera>() == null) return;

        recolectado = true;

        if (sonidoRecoleccion != null)
            AudioSource.PlayClipAtPoint(sonidoRecoleccion, transform.position, volumen);

        GameManager.Instance.ObjetoRecolectado();
        Destroy(gameObject);
    }
}