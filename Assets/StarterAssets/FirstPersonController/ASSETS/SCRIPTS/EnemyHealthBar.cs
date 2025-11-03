using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("References")]
    public Slider healthSlider;
    public Transform target; // El enemigo
    public Vector3 offset = new Vector3(0, 2.5f, 0); // Altura sobre el enemigo

    [Header("Settings")]
    public bool alwaysFaceCamera = true;
    public bool hideWhenFull = true;

    private Camera mainCamera;
    private EnemyHealth enemyHealth;

    void Start()
    {
        mainCamera = Camera.main;

        // Si no se asignó un target, usar el padre
        if (target == null && transform.parent != null)
        {
            target = transform.parent;
        }

        // Obtener referencia al EnemyHealth
        if (target != null)
        {
            enemyHealth = target.GetComponent<EnemyHealth>();
        }

        UpdateHealthBar();
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        // Posicionar la barra sobre el enemigo
        transform.position = target.position + offset;

        // Hacer que la barra siempre mire a la cámara
        if (alwaysFaceCamera && mainCamera != null)
        {
            transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward,
                           mainCamera.transform.rotation * Vector3.up);
        }

        UpdateHealthBar();
    }

    public void UpdateHealthBar()
    {
        if (healthSlider == null || enemyHealth == null)
            return;

        // Actualizar el valor del slider
        healthSlider.value = (float)enemyHealth.currentHealth / enemyHealth.maxHealth;

        // Ocultar si está lleno
        if (hideWhenFull && enemyHealth.currentHealth >= enemyHealth.maxHealth)
        {
            healthSlider.gameObject.SetActive(false);
        }
        else
        {
            healthSlider.gameObject.SetActive(true);
        }
    }
}