using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class IncompletoBot : MonoBehaviour
{
    NavMeshAgent agent;
    public GameObject target; // target sera el cop que lo pondremos en Unity

    // Parametros generales
    public float viewDistance = 12f;
    public float targetViewAngle = 90f;
    public float complexRange = 14f;

    // Wander
    Vector3 wanderTarget = Vector3.zero;
    public float wanderRadius = 2.0f;
    public float wanderDistance = 4.0f;
    public float wanderJitter = 1.0f;

    // Complex: evitar comportamiento nervioso
    float lastStateChangeTime = -999f;
    public float complexCooldown = 1.5f;

    // Start is called before the first frame update
    void Start()
    {
        agent = this.GetComponent<NavMeshAgent>();
        wanderTarget = transform.forward * wanderRadius;
    }

    void Seek(Vector3 location)
    {
        agent.SetDestination(location);
    }

    // En Flee huimos en la direccion contraria a la localizacion recibida
    void Flee(Vector3 location)
    {
        Vector3 fleeDir = (transform.position - location).normalized;
        Vector3 targetPos = transform.position + fleeDir * 10f;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(targetPos, out hit, 10f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
        else
            agent.SetDestination(targetPos);
    }

    void Pursue()
    {
        Drive drive = target.GetComponent<Drive>();

        Vector3 toTarget = target.transform.position - transform.position;
        float dist = toTarget.magnitude;

        float mySpeed = Mathf.Max(agent.speed, 0.1f);
        float targetSpeed = 0f;

        if (drive != null)
            targetSpeed = Mathf.Abs(drive.currentSpeed) / Mathf.Max(Time.deltaTime, 0.0001f);

        float prediction = dist / (mySpeed + Mathf.Max(targetSpeed, 0.1f));
        Vector3 futurePos = target.transform.position + target.transform.forward * targetSpeed * prediction;

        Seek(futurePos);
    }

    // Evade es practicamente igual a Pursue solo que se debe ir en la direccion contraria
    void Evade()
    {
        Drive drive = target.GetComponent<Drive>();

        Vector3 toTarget = target.transform.position - transform.position;
        float dist = toTarget.magnitude;

        float mySpeed = Mathf.Max(agent.speed, 0.1f);
        float targetSpeed = 0f;

        if (drive != null)
            targetSpeed = Mathf.Abs(drive.currentSpeed) / Mathf.Max(Time.deltaTime, 0.0001f);

        float prediction = dist / (mySpeed + Mathf.Max(targetSpeed, 0.1f));
        Vector3 futurePos = target.transform.position + target.transform.forward * targetSpeed * prediction;

        Flee(futurePos);
    }

    // Para Wander necesitamos una var. que recordemos en cada llamada y por lo
    // tanto no puede ser local al metodo.
    void Wander()
    {
        wanderTarget += new Vector3(
            Random.Range(-1f, 1f) * wanderJitter,
            0,
            Random.Range(-1f, 1f) * wanderJitter
        );

        wanderTarget = wanderTarget.normalized * wanderRadius;

        Vector3 targetLocal = wanderTarget + Vector3.forward * wanderDistance;
        Vector3 targetWorld = transform.TransformPoint(targetLocal);

        NavMeshHit hit;
        if (NavMesh.SamplePosition(targetWorld, out hit, 5f, NavMesh.AllAreas))
            Seek(hit.position);
        else
            Seek(targetWorld);
    }

    void Hide()
    {
        GameObject[] spots = World.Instance.GetHidingSpots();
        if (spots == null || spots.Length == 0)
            return;

        GameObject bestSpot = null;
        Vector3 bestHidePos = Vector3.zero;
        float closest = Mathf.Infinity;

        foreach (GameObject spot in spots)
        {
            Vector3 hideDir = (spot.transform.position - target.transform.position).normalized;
            Vector3 hidePos = spot.transform.position + hideDir * 2f;

            float dist = Vector3.Distance(transform.position, hidePos);
            if (dist < closest)
            {
                closest = dist;
                bestSpot = spot;
                bestHidePos = hidePos;
            }
        }

        if (bestSpot != null)
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(bestHidePos, out hit, 5f, NavMesh.AllAreas))
                Seek(hit.position);
            else
                Seek(bestHidePos);
        }
    }

    // Version mejorada: usa el tamanyo del obstaculo para esconderse detras de objetos de distinto tamanyo
    void CleverHide()
    {
        GameObject[] spots = World.Instance.GetHidingSpots();
        if (spots == null || spots.Length == 0)
        {
            Evade();
            return;
        }

        GameObject bestSpot = null;
        Vector3 bestHidePos = Vector3.zero;
        float closest = Mathf.Infinity;

        foreach (GameObject spot in spots)
        {
            Collider col = spot.GetComponent<Collider>();
            float offset = 2f;

            if (col != null)
                offset = col.bounds.extents.magnitude + 1f;

            Vector3 hideDir = (spot.transform.position - target.transform.position).normalized;
            Vector3 hidePos = spot.transform.position + hideDir * offset;

            NavMeshHit hit;
            if (!NavMesh.SamplePosition(hidePos, out hit, 5f, NavMesh.AllAreas))
                continue;

            float dist = Vector3.Distance(transform.position, hit.position);
            if (dist < closest)
            {
                closest = dist;
                bestSpot = spot;
                bestHidePos = hit.position;
            }
        }

        if (bestSpot != null)
            Seek(bestHidePos);
        else
            Evade();
    }

    bool CanSeeTarget()
    {
        Vector3 dir = target.transform.position - transform.position;

        if (dir.magnitude > viewDistance)
            return false;

        Ray ray = new Ray(transform.position + Vector3.up * 0.5f, dir.normalized);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, viewDistance))
            return hit.transform == target.transform;

        return false;
    }

    // El cop ve al robber si esta en su angulo de vision y no hay nada tapando
    bool TargetCanSeeMe()
{
    Vector3 dir = transform.position - target.transform.position;
    float dist = dir.magnitude;

    if (dist > viewDistance)
        return false;

    float angle = Vector3.Angle(target.transform.forward, dir);

    // Un poco más permisivo para que funcione de verdad en escena
    if (angle > 90f)
        return false;

    RaycastHit hit;
    Vector3 origin = target.transform.position + Vector3.up * 1.0f;
    Vector3 destination = transform.position + Vector3.up * 1.0f;
    Vector3 rayDir = (destination - origin).normalized;

    if (Physics.Raycast(origin, rayDir, out hit, viewDistance))
    {
        // Aceptamos tanto el objeto exacto como alguno de sus hijos/padres
        if (hit.transform == transform || hit.transform.IsChildOf(transform) || transform.IsChildOf(hit.transform))
            return true;
    }

    return false;
}

    bool CanSwitchComplex()
    {
        return Time.time - lastStateChangeTime > complexCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.H))
        {
            Hide();
            return;
        }

        if (Input.GetKey(KeyCode.P))
        {
            Pursue();
            return;
        }

        if (Input.GetKey(KeyCode.E))
        {
            Evade();
            return;
        }

        if (Input.GetKey(KeyCode.R))
        {
            Wander();
            return;
        }

        if (Input.GetKey(KeyCode.C))
        {
             float dist = Vector3.Distance(transform.position, target.transform.position);

            // Si estan muy lejos, vaga aleatoriamente
            if (dist > complexRange)
            {
                Wander();
                return;
            }

            // Si el target puede verme, huyo y me escondo
            if (TargetCanSeeMe())
{
    Debug.Log("EL COP ME ESTA VIENDO");
    if (CanSwitchComplex())
    {
        lastStateChangeTime = Time.time;
    }

    CleverHide();
    return;
}

            // Si no me ve, me acerco
            if (CanSwitchComplex())
            {
                lastStateChangeTime = Time.time;
            }

            Pursue();
        }
    }
}