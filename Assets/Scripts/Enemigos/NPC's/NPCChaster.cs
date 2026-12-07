using UnityEngine;

public class NPCChaster : FSMEnemigo
{
    [Header("Histeresis de Persecución:")]
    [Tooltip("Distancia a la que debe alejarse el Jugador para que el Chaser rinda la búsqueda y vuelva a patrullar.")]
    [SerializeField] private float rangoPerdida = 8.0f; //Mayor que rangoDeteccion


    protected override void EvaluarTransiciones()
    {
        if (jugador == null)
        {
            estadoActual = EstadoIA.Patrullar;
            return;
        }

        float distanciaAlJugador = Vector2.Distance(transform.position, jugador.position);

        //Transiciones con histeresis: Evalua si esta patrullando
        if (estadoActual == EstadoIA.Patrullar)
        {

            if (distanciaAlJugador <= rangoDeteccion)
            {
                estadoActual = EstadoIA.Perseguir;
            }
        }
        //Evalua cuando esta persiguiendo 
        else if (estadoActual == EstadoIA.Perseguir)
        {
            //Solo vuelve a Patrullar si el jugador se aleja mas alla del rango de perdida
            if (distanciaAlJugador > rangoPerdida)
            {
                estadoActual = EstadoIA.Patrullar;

            }

        }
     
    }

}