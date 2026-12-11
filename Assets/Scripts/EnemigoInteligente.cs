using UnityEngine;

public class EnemigoInteligente : MonoBehaviour
{
    private enum Estado { Patrulla, Persecucion, Retorno }

    [Header("Referencias")]
    public Transform posA;
    public Transform posB;
    public Transform targetCharacter;

    [Header("Movimiento")]
    public float speed = 3f;
    public float minDistance = 1.5f;

    [Header("Detección")]
    public float viewDistance = 7f;
    [Range(1f, 360f)] public float viewAngle = 90f;

    [Header("Abandono (X)")]
    public float maxChaseDistance = 8f;

    [SerializeField] private Estado estado = Estado.Patrulla;
    private Vector3 puntoA, puntoB;
    private Vector3 target;   // destino de la patrulla
    private Vector3 origen;   // donde dejó de patrullar

    private void Start()
    {
        // Todos los puntos a la altura del enemigo para que no suba ni baje
        puntoA = Nivelar(posA.position);
        puntoB = Nivelar(posB.position);
        transform.position = puntoA;
        target = puntoB;
    }

    private void Update()
    {
        switch (estado)
        {
            case Estado.Patrulla:
                if (Looking())
                {
                    origen = transform.position;
                    estado = Estado.Persecucion;
                }
                else PingPong();
                break;

            case Estado.Persecucion:
                float limite = maxChaseDistance * maxChaseDistance;
                if (targetCharacter == null || (transform.position - origen).sqrMagnitude > limite)
                    estado = Estado.Retorno;
                else Follower();
                break;

            case Estado.Retorno:   // aquí NO se llama a Looking()
                Mover(origen);
                if ((origen - transform.position).sqrMagnitude < .001f)
                    estado = Estado.Patrulla;
                break;
        }
    }

    private void PingPong()
    {
        Mover(target);
        if ((target - transform.position).sqrMagnitude < .001f)
            target = (target == puntoB) ? puntoA : puntoB;
    }

    private void Follower()
    {
        if (targetCharacter == null) return;

        Vector3 destino = Nivelar(targetCharacter.position);
        Vector3 direction = destino - transform.position;
        Mirar(direction);

        if (direction.sqrMagnitude > minDistance * minDistance)
            Mover(destino);
    }

    private bool Looking()
    {
        if (targetCharacter == null) return false;

        Vector3 direction = Nivelar(targetCharacter.position) - transform.position;

        if (direction.sqrMagnitude > viewDistance * viewDistance) return false;
        if (direction.sqrMagnitude < .0001f) return true; // están en el mismo punto

        float dot = Vector3.Dot(transform.forward, direction.normalized);
        float umbral = Mathf.Cos(viewAngle * 0.5f * Mathf.Deg2Rad);
        return dot >= umbral;
    }

    private void Mover(Vector3 destino)
    {
        Mirar(destino - transform.position);
        transform.position = Vector3.MoveTowards(transform.position, destino, speed * Time.deltaTime);
    }

    private void Mirar(Vector3 direction)
    {
        if (direction.sqrMagnitude > .0001f)
            transform.rotation = Quaternion.LookRotation(direction);
    }

    private Vector3 Nivelar(Vector3 p)
    {
        p.y = transform.position.y;
        return p;
    }

    // Dibuja la visión (amarillo) y el límite de persecución (rojo) en la vista Scene
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector3 frente = transform.forward * viewDistance;
        Gizmos.DrawRay(transform.position, Quaternion.Euler(0, viewAngle / 2, 0) * frente);
        Gizmos.DrawRay(transform.position, Quaternion.Euler(0, -viewAngle / 2, 0) * frente);

        Gizmos.color = Color.red;
        if (estado != Estado.Patrulla)
            Gizmos.DrawWireSphere(origen, maxChaseDistance);
    }
}