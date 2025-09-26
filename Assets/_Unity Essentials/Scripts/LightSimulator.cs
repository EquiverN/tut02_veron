using UnityEngine;

/// <summary>
/// Añádelo a una Light direccional para simular el paso del día.
/// - secondsPerDay: cuántos segundos reales tarda un día completo (360°).
/// - startTimeOfDay: fracción del día al iniciar (0 = medianoche, 0.25 = 6:00, 0.5 = mediodía, etc).
/// </summary>
[ExecuteAlways] // Permite ver el efecto en modo Editor
public class LightSimulator : MonoBehaviour
{
    [Tooltip("Segundos reales que dura un día completo (360°). Editable desde el Inspector.")]
    [Min(0.01f)]
    public float secondsPerDay = 120f;

    [Tooltip("Avance inicial del día como fracción [0..1). 0 = medianoche, 0.25 = 6:00, 0.5 = mediodía.")]
    [Range(0f, 1f)]
    public float startTimeOfDay = 0.5f;

    [Tooltip("Multiplicador de tiempo (por si quieres acelerar/ralentizar desde el Inspector).")]
    public float timeMultiplier = 1f;

    [Tooltip("Pausar el ciclo (útil para editar la escena).")]
    public bool paused = false;

    [Tooltip("Eje Y (rotación horizontal) para orientar el sol alrededor del mundo.")]
    public float yaw = 0f;

    // Valor interno [0,1)
    [SerializeField, HideInInspector]
    private float timeOfDay;

    void OnValidate()
    {
        // Evitar divisiones por cero y valores insanos
        if (secondsPerDay < 0.01f) secondsPerDay = 0.01f;
        timeMultiplier = Mathf.Max(0f, timeMultiplier);
    }

    void Start()
    {
        // Inicializamos con el valor que pongas en el Inspector
        timeOfDay = Mathf.Repeat(startTimeOfDay, 1f);
        ApplyRotation();
    }

    void Update()
    {
        // En modo Edit (sin jugar) ExecuteAlways todavía llama a Update en el editor,
        // pero muchas veces querrás que no avance a menos que estés en Play. Aquí lo dejamos avanzar
        // tanto en Editor como en Play; si quieres limitarlo solo a Play, envuelve con if(Application.isPlaying).
        if (paused) return;

        // Avanza el tiempo: delta real dividido por segundos por día, multiplicado por el multiplicador.
        float delta = Time.deltaTime * timeMultiplier;
        timeOfDay += delta / secondsPerDay;
        timeOfDay = Mathf.Repeat(timeOfDay, 1f);

        ApplyRotation();
    }

    // Calcula la rotación del sol basado en timeOfDay y la aplica a la transform.
    private void ApplyRotation()
    {
        // Mapeamos timeOfDay [0..1) a ángulo de -90 a 270:
        // -90 -> amanecer (sol en horizonte bajo)
        //  0 ->  amanecer/noche transitorio (dependiendo de mapeo)
        // 90 -> mediodía (sol encima)
        // 270 -> anochecer de nuevo
        float sunAngle = (timeOfDay * 360f) - 90f;

        // Aplicamos rotación: rotación en X para simular altura del sol, Y definida en yaw.
        transform.rotation = Quaternion.Euler(sunAngle, yaw, 0f);
    }

    // Métodos públicos útiles
    /// <summary>Establece el tiempo del día como fracción [0..1)</summary>
    public void SetTimeOfDayFraction(float fraction)
    {
        timeOfDay = Mathf.Repeat(fraction, 1f);
        ApplyRotation();
    }

    /// <summary>Establece el tiempo del día usando hora (0-24)</summary>
    public void SetTimeOfDayHour(float hour)
    {
        SetTimeOfDayFraction(hour / 24f);
    }

    /// <summary>Devuelve la hora aproximada del día en formato 0..24</summary>
    public float GetHourOfDay()
    {
        return timeOfDay * 24f;
    }
}
