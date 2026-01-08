using UnityEngine;
using UnityEngine.AI;

public class WhirlPoolSnap : MonoBehaviour
{
    public float speed = 10;
    public float maxDist = 20;
    public LayerMask mask = Physics.AllLayers;
    public Vector3 _vector;
    public RaycastHit hit;
    private void OnTriggerStay(Collider other)
    {
        _vector = other.transform.position - transform.position;
        if (Physics.Raycast(transform.position, _vector, out hit, 20, mask, QueryTriggerInteraction.Ignore))
        {
            _vector = transform.position - other.transform.position;
            if (other.transform.tag.Contains("NPC"))
            {
                other.GetComponent<NavMeshAgent>()?.Move(_vector * speed * Time.deltaTime);
            }
            if (other.transform.tag.Contains("Player"))
            {
                other.GetComponent<CharacterController>()?.Move(_vector * speed * Time.deltaTime);
            }
        }
    }
}
