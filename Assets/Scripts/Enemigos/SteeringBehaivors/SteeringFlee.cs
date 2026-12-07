using UnityEngine;

public class SteeringFlee : MonoBehaviour
{
    [Header("A quien le tiene miedo:")]
    [SerializeField] private Transform elCuco;

    [Header("Evasión de Paredes / Obstáculos:")]
    [Tooltip("Multiplicador de fuerza para priorizar no chocar contra paredes.")]
    [SerializeField] private float pesoObstaculo = 3.0f;

    [Header("Propiedades Fisicas del NPC")]
    [SerializeField] private float maxSpeed = 4.5f; //Un poco más rapido par huir
    [SerializeField] private float maxForce = 6.0f;

    private Vector2 velocidadActual;
    private SteeringObstacleAvoidance obstacleAvoidance;

    private void Awake()
    {
        obstacleAvoidance = GetComponent<SteeringObstacleAvoidance>();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (elCuco == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) elCuco = p.transform;

        }

        velocidadActual = (Vector2)transform.up * maxSpeed;

    }

    
    void Update()
    {
        if (elCuco == null) return;

        Vector2 fuerzaFlee = CalcularFlee();
        Vector2 fuerzaObstaculo = (obstacleAvoidance != null) ? obstacleAvoidance.CalcularObstacleoAvoidance(velocidadActual) : Vector2.zero;

        //Blending ponderado (Capa de steering de reynoalds)
        Vector2 fuerzaTotal = fuerzaFlee + (fuerzaObstaculo * pesoObstaculo);

        velocidadActual = Vector2.ClampMagnitude(velocidadActual + fuerzaTotal * Time.deltaTime, maxSpeed);
        transform.position += (Vector3)velocidadActual * Time.deltaTime;

        //Aplica aceleracion
        velocidadActual = Vector2.ClampMagnitude(velocidadActual + fuerzaFlee * Time.deltaTime, maxSpeed);

        //Movimiento 2D (XY)
        transform.position += (Vector3)velocidadActual * Time.deltaTime;

        //Orienta el Sprite alejandoce del jugador
        if (velocidadActual.sqrMagnitude > 0.01f)
        {
            float angulo = Mathf.Atan2(velocidadActual.y, velocidadActual.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angulo);

        }

    }

    
    private Vector2 CalcularFlee()
    {
        //Vector en direccion opuesta (Posicion Agente - Posicion Objetivo(elCuco))
        Vector2 direccionOpuesta = ((Vector2)transform.position - (Vector2)elCuco.position).normalized;

        //Velocidad deseada a maxima velocidad
        Vector2 velocidadDeseada = direccionOpuesta * maxSpeed;

        //Fuerza resultante Steering
        Vector2 fuerzaResultante = velocidadDeseada - velocidadActual;

        return Vector2.ClampMagnitude(fuerzaResultante, maxForce);


    }


}
