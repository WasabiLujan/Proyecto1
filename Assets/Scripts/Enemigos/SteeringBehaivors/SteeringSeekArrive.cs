using UnityEngine;

public class SteeringSeekArrive : MonoBehaviour
{
    [Header("Objetivo a Perseguir:")]
    [SerializeField] private Transform presa;

    [Header("Parametros de Arrive:")]
    [Tooltip("Distancia a partir de la cual el NPC empieza a desacelerar.")]
    [SerializeField] private float radioFrenado = 3.0f;

    [Tooltip("Distancia mínima a la que el NPC se detiene por completo.")]
    [SerializeField] private float radioDetencion = 0.5f;

    [Header("Evasión de Obstáculos:")]
    [Tooltip("Multiplicador de fuerza para priorizar no chocar contra paredes.")]
    [SerializeField] private float pesoObstaculo = 3.0f;

    [Header ("Propiedades Fisicas:")]
    [SerializeField] private float maxSpeed = 4.0f;
    [SerializeField] private float maxForce = 5.0f;

    private Vector2 velocidadActual; 
    private SteeringObstacleAvoidance obstacleAvoidance;

    private void Awake()
    {
        obstacleAvoidance = GetComponent<SteeringObstacleAvoidance>();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       if (presa == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) presa = p.transform;

        }

       velocidadActual = (Vector2)transform.up * maxSpeed;

    }

    // Update is called once per frame
    void Update()
    {
        if (presa == null) return;

        //Fuerza de Arrive
        Vector2 fuerzaArrive = CalcularArrive();

        //Fuerza de evacion de Obstaculos
        Vector2 fuerzaObstaculo = (obstacleAvoidance != null)
            ? obstacleAvoidance.CalcularObstacleoAvoidance(velocidadActual)
            : Vector2.zero;

        //Blending de fuerzas
        Vector2 fuerzaTotal = fuerzaArrive + (fuerzaObstaculo * pesoObstaculo);

        //Apliocacion de velocidad
        velocidadActual = Vector2.ClampMagnitude(velocidadActual + fuerzaTotal * Time.deltaTime, maxSpeed);
        transform.position += (Vector3)velocidadActual * Time.deltaTime;

        //Rotacion del sprite eje z
        if(velocidadActual.sqrMagnitude > 0.01f)
        {
            float angulo = Mathf.Atan2(velocidadActual.y, velocidadActual.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angulo);

        }


    }

    private Vector2 CalcularArrive()
    {

        Vector2 vectorHaciaObjetivo = (Vector2)presa.position - (Vector2)transform.position; 
        float distancia = vectorHaciaObjetivo.magnitude;

        //Si ya se enceuntra en la zona de detencion, la velociedad deseada es 0
        if (distancia <= radioDetencion)
        {
            Vector2 fuerzaFrenado = -velocidadActual; 
            return Vector2.ClampMagnitude(fuerzaFrenado, maxForce);

        }

        //Calculo de velocidad rampa 
        float velocidadCalculada = maxSpeed; 
        if (distancia < radioFrenado)
        {
            velocidadCalculada = maxSpeed * (distancia / radioFrenado);

        }

        Vector2 velocidadDeseada = vectorHaciaObjetivo.normalized * velocidadCalculada; 
        Vector2 fuerzaResultante = velocidadDeseada - velocidadActual;

        return Vector2.ClampMagnitude(fuerzaResultante, maxForce);

    }

    private void OnDrawGizmosSelected()
    {
        //Visualizar los radios de Arrive en la escena
        Gizmos.color = Color.yellow; 
        Gizmos.DrawWireSphere(transform.position, radioFrenado); 
        
        Gizmos.color = Color.red; 
        Gizmos.DrawWireSphere(transform.position, radioDetencion);

    }


}
