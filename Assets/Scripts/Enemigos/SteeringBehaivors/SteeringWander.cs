using UnityEngine;

public class SteeringWander : MonoBehaviour
{
    [Header("Parametros de Wander:")]
    [Tooltip("Disatncia del circulo proyectado frente al personaje.")]
    [SerializeField] private float wanderDistance = 3.0f;

    [Tooltip("Radio del circulo de desviacion.")]
    [SerializeField] private float wanderRadius = 1.5f;

    [Tooltip("Intensidad de la variacion aleatoria por segundo")]
    [SerializeField] private float wanderJintter = 5.0f;

    [Header("Evasión de Paredes / Obstáculos:")]
    [Tooltip("Multiplicador de fuerza para priorizar no chocar contra paredes.")]
    [SerializeField] private float pesoObstaculo = 3.0f;

    //[Header("Evasion de Paredes:")]
    //[SerializeField] private LayerMask wall;
    //[Tooltip("Longitud del rayo de deteccion de paredes.")]
    //[SerializeField] private float distanciaRayo = 1.8f;
    //[Tooltip("Angulo de inclinacion para los rayos diagonales.")]
    //[SerializeField] private float anguloRayoDiagonal = 30.0f;
    //[Tooltip("Multiplicador de fuerza para priorizar no chocar contra paredes.")]
    //[SerializeField] private float pesoPared = 2.5f;


    [Header("Propiedades Fisicas del NPC:")]
    [SerializeField] private float maxSpeed = 4.0f;
    [SerializeField] private float maxForce = 5.0f;

    private Vector2 velocidadActual;
    private Vector2 wanderTargetLocal;

    private void Start()
    {
        //Inicialidacion del punto en el plano 2D
        float anguloInicial = Random.Range(0f, Mathf.PI * 2f);
        wanderTargetLocal = new Vector2(Mathf.Cos(anguloInicial), Mathf.Sin(anguloInicial)) * wanderRadius;

        velocidadActual = (Vector2)transform.up * maxSpeed;


    }

    private SteeringObstacleAvoidance obstacleAvoidance;

    private void Awake()
    {
        obstacleAvoidance = GetComponent<SteeringObstacleAvoidance>();

    }

    private void Update()
    {
        Vector2 fuerzaWander = CalcularWander();
        Vector2 fuerzaObstaculo = (obstacleAvoidance != null) ? obstacleAvoidance.CalcularObstacleoAvoidance(velocidadActual) : Vector2.zero;

        //Blending ponderado (Capa de steering de reynoalds)
        Vector2 fuerzaTotal = fuerzaWander + (fuerzaObstaculo * pesoObstaculo);

        //Aplicamos la aceleracion reasultante a la velocidad actual
        velocidadActual = Vector2.ClampMagnitude(velocidadActual + fuerzaTotal * Time.deltaTime, maxSpeed);

        //Movimiento basicos medainte Transform
        transform.position += (Vector3)velocidadActual * Time.deltaTime;

        //Orientar el GameObject hacia la direccion de movimiento
        if (velocidadActual.sqrMagnitude > 0.01f)
        {
            float angulo = Mathf.Atan2(velocidadActual.y, velocidadActual.x) * Mathf.Rad2Deg - 90f; // -90° por su el frente del sprite mira arriba
            transform.rotation = Quaternion.Euler(0f, 0f, angulo); //Rotacion en Z
        }

    }

    private Vector2 CalcularWander()
    {
        //Proyecta el centro del circulo hacia adelante en el espacio global del agente
        Vector2 centroCirculo = (Vector2)transform.position + (Vector2)transform.up * wanderDistance;

        //Variacion aleatoria (jitter)
        Vector2 desplazamientoAleatorio = new Vector2(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f)
                ).normalized * (wanderJintter * Time.deltaTime);

        wanderTargetLocal += desplazamientoAleatorio;

        //Limite de seguridad, fuerza que el punto nunca supere el radio
        wanderTargetLocal = wanderTargetLocal.normalized * wanderRadius;

        //Transforma el vector local alineandolo con la rotacion actual del sprite
        Vector2 puntoObjetivoMundo = centroCirculo + (Vector2)(transform.rotation * wanderTargetLocal);

        //Validacion de paredes
        //if (Physics2D.OverlapCircle(puntoObjetivoMundo, 0.2f, wall) || 
          //  Physics2D.Linecast(transform.position, puntoObjetivoMundo, wall))
        //{
          //  wanderTargetLocal = -wanderTargetLocal; //Guira 180° dentro del circulo
            //puntoObjetivoMundo = centroCirculo + (Vector2)(transform.rotation * wanderTargetLocal);

        //}

        //Fuerza steering
        Vector2 velocidadDesada = (puntoObjetivoMundo - (Vector2)transform.position).normalized * maxSpeed;
        Vector2 fuerzaResultante = velocidadDesada - velocidadActual;

        //Limita la fuerza maxima para suavizar los giros
        return Vector2.ClampMagnitude(fuerzaResultante, maxForce);

    }
 

    //Dibuja el circulo y el punto objetivo en la pestaña de scene para depuracion
    private void OnDrawGizmosSelected()
    {

        Vector3 centroCirculo = transform.position + transform.up * wanderDistance;

        //De esta forma se dibuja el circulo
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(centroCirculo, wanderRadius);

        //Dibuja la linea hacia el objetivo y el punto proyectado
        //Vector3 objetivoMundo = centroCirculo + (Vector3)wanderTargetLocal; abajo prueba
        Vector3 objetivoMundo = centroCirculo + (transform.rotation * (Vector3)wanderTargetLocal);
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(objetivoMundo, 0.2f);
        Gizmos.DrawLine(transform.position, objetivoMundo);

    }


}


