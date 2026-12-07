using UnityEngine;

public class SteeringObstacleAvoidance : MonoBehaviour
{
    [Header("Evasion de Obstaculos:")]
    [SerializeField] private LayerMask wall;
    [SerializeField] private float distanciaRayo = 1.8f;
    [SerializeField] private float anguloRayoDiagonal = 30.0f;
    [SerializeField] private float maxSpeed = 4.0f;
    [SerializeField] private float maxForce = 5.0f;

    public Vector2 CalcularObstacleoAvoidance(Vector2 velocidadActual)
    {
        Vector2 fuerzaObstaculoTotal = Vector2.zero;

        Vector2 frente = transform.up;
        Vector2 izquierda = Quaternion.Euler(0, 0, anguloRayoDiagonal) * frente;
        Vector2 derecha = Quaternion.Euler(0, 0, -anguloRayoDiagonal) * frente;

        fuerzaObstaculoTotal += EvaluarRayoObstaculo(frente, distanciaRayo, velocidadActual);
        fuerzaObstaculoTotal += EvaluarRayoObstaculo(izquierda, distanciaRayo * 0.8f, velocidadActual); fuerzaObstaculoTotal += EvaluarRayoObstaculo(derecha, distanciaRayo * 0.8f, velocidadActual); 
        
        return Vector2.ClampMagnitude(fuerzaObstaculoTotal, maxForce);



    }

    private Vector2 EvaluarRayoObstaculo(Vector2 direccion, float distancia, Vector2 velocidadActual)
    { 
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direccion, distancia, wall); 
        
        if (hit.collider != null) 
        { 
            float factorDistancia = 1.0f - (hit.distance / distancia); 
            Vector2 velocidadDeseada = hit.normal * maxSpeed; 
            return (velocidadDeseada - velocidadActual) * factorDistancia; 

        }
        return Vector2.zero;







    }
}


