using UnityEngine;

public class NPCCoward : FSMEnemigo
{
    [Header("Histeresis de Deteccion:")]
    [Tooltip("Distancia a la que debe alejarse el NPC para sentirse a salvo y volver a patrullar.")]
    [SerializeField] private float rangoSeguridad = 7.5f; //Debe ser mayor que rangoDetenccion
    
    
    //Sobreesribe la evaluacion de transiciones especificas para el Coward
    protected override void EvaluarTransiciones()
    {
        if (jugador == null)
        {
            estadoActual = EstadoIA.Patrullar;
            return;
        }

        float distanciaAJugador = Vector2.Distance(transform.position, jugador.position);

        //Histeresis: Condicional dependiente del estado actual
        if (estadoActual == EstadoIA.Patrullar)
        {
            //Solo pasa a huir si el jugador entra al rango de detenccion inicial
            if (distanciaAJugador <= rangoDeteccion)
            {
                estadoActual = EstadoIA.Huir;
            }

        }
        else if (estadoActual == EstadoIA.Huir)
        {
            //Solo vuelve a Ptrullar si logra alejarse mas alla del arango de seguridad
            if (distanciaAJugador > rangoSeguridad)
            {
                estadoActual = EstadoIA.Patrullar;
            }

        }

    }   

}
