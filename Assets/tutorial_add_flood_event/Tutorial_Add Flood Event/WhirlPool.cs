using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class WhirlPool : MonoBehaviour
{
	public FloodEventMgr mgr;
	public WhirlPoolSnap snap;
	public float RotateSpeed = 10;
	public float sinSpeed = 10;
	public float maxScale = 1;
	public Vector3 _nextScale;
	private void Start()
	{
		snap = Instantiate(snap, transform.position, transform.rotation);
	}
	private void Update()
	{
		transform.Rotate(0, RotateSpeed * Time.deltaTime, 0);
		_nextScale = (Vector3.one - Vector3.up) * Mathf.Min(Mathf.Abs(Mathf.Sin(Time.time * sinSpeed)) + 0.1f, maxScale) + Vector3.up;
		transform.localScale = Vector3.MoveTowards(transform.localScale, _nextScale, Time.deltaTime * 4);
		if (transform.localScale == Vector3.up)
		{
			Destroy(gameObject);
		}
	}
	private void OnDestroy()
	{
		mgr.allPools.Remove(this);
		if (snap)
		{
			Destroy(snap.gameObject);
		}
	}
	private void OnTriggerEnter(Collider other)
	{
		if (mgr.whirlpools.Contains(this))
		{
			if (snap)
			{
				Destroy(snap.gameObject);
			}
			mgr._pool = this;
			if (other.transform.tag.Contains("NPC"))
			{
				mgr.StartCoroutine(mgr.Teleport(other.transform.GetComponent<NavMeshAgent>()));
			}
			if (other.transform.tag.Contains("Player"))
			{
				mgr.StartCoroutine(mgr.Teleport(other.transform.GetComponent<PlayerScript>()));
			}
		}
	}
}
