using UnityEngine;

public class FSMEnemigo : MonoBehaviour
{
    public enum EstadoIA
    {
        Patrullar, //Wander 
        Perseguir, //Seek
        Huir, //Flee
        
    }

    [Header("Referencias de Base:")]
    [SerializeField] protected Transform jugador;
    [SerializeField] protected float rangoDeteccion = 6.0f;
    [SerializeField] protected float radioDesaceleracion = 2.0f;
    [SerializeField] protected float velocidad = 3.5f;

    [Header("Estado Actual:")]
    [SerializeField] protected EstadoIA estadoActual = EstadoIA.Patrullar;

    [Header("Componentes de Steering:")]
    [SerializeField] protected SteeringWander wanderBehavior;
    [SerializeField] protected SteeringSeekArrive seekBehavior;
    [SerializeField] protected SteeringFlee fleeBehavior;
    
    
    protected virtual void Start()
    {
        if (jugador == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) jugador = p.transform;
        }


    }

    private void Update()
    {
        EvaluarTransiciones();
        EjecutarEstadoActual();

    }

    // "protected virtual" permite que cada hijo defina sus propias reglas de cambio de estado
    protected virtual void EvaluarTransiciones()
    {
        //Por defecto no hace nada mas que mantener el estado actual de patrullar
    }


    private void EjecutarEstadoActual()
    {
        //Se deja a todos apagados por defecto y solo la FSM enciende el activo
        if (wanderBehavior != null) wanderBehavior.enabled = (estadoActual == EstadoIA.Patrullar); 
        if (seekBehavior != null) seekBehavior.enabled = (estadoActual == EstadoIA.Perseguir); 
        if (fleeBehavior != null) fleeBehavior.enabled = (estadoActual == EstadoIA.Huir); 
        
    }
}
        
