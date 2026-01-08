using System.Collections;
using UnityEngine;

public class BalloonScript : MonoBehaviour, IClickable
{
	public int mutiply;
	public float height;
	public Rigidbody rb;
	public Collider colliderBase;
	public SpriteRenderer sprite;
	public Sprite[] sprites = new Sprite[0];
	public AudioSource popAudio;
	private GameControllerScript gc;
	private BaldiScript bsc => gc.baldiScrpt;
	private Transform player => gc.player.transform;
	public float respawnTime;
	public MathGameScript learningGame;
	public bool tracking;
	public static bool RemoveMathGame = true;
	public Vector3 direction;
	public LineRenderer line;
	[HideInInspector] public Basket basket;
	public void OnSighted(PlayerScript ps)
	{
		gc = ps.gc;
		height = -3;
	}

	public void OnUnSighted()
	{
		height = 0;
	}
	private void FixedUpdate()
	{
		rb.velocity = direction * mutiply * 1.6f;
		if (!tracking && !basket)
		{
			sprite.transform.localPosition = Vector3.MoveTowards(sprite.transform.localPosition, Vector3.up * height, Time.deltaTime * 32);
		}
	}
	public void Start()
	{
		if (colliderBase.enabled)
		{
			direction = Random.insideUnitCircle;
			direction.z = direction.y;
			direction.y = 0;
		}
		popAudio.Play();
		mutiply = Random.Range(0, sprites.Length);
		sprite.sprite = sprites[mutiply];
		if (mutiply > 9)
		{
			mutiply = 1;
		}
		if (mutiply <= 0)
		{
			mutiply = 10;
		}
	}
	private IEnumerator Respawn()
	{
		gameObject.SetActive(false);
		while (respawnTime > 0f)
		{
			while ((base.transform.position - player.position).magnitude < 60f)
			{
				yield return null;
			}
			respawnTime -= Time.deltaTime;
			yield return null;
		}
		gameObject.SetActive(true);
		Start();
	}
	public void Click()
	{
		if (basket)
		{
			return;
		}
		gc.player.balloon.Add(this);
		respawnTime = 120f;
		gc.CollectNotebook(mutiply);
		if (RemoveMathGame)
		{
			bsc.GetAngry(0.2f);
			gc.player.stamina = gc.player.maxStamina;
			gc.ActivateLearningGame();
			gc.DeactivateLearningGame(null);
			if (!gc.spoopMode)
			{
				gc.ActivateSpoopMode(false);
			}
		}
		if (!RemoveMathGame)
		{
			MathGameScript gameObject = Object.Instantiate(learningGame);
			gameObject.gc = gc;
			gameObject.baldiScript = bsc;
			gameObject.playerPosition = player.position;
		}
		if (gc.mode == "endless")
		{
			bsc.GetAngry(-1f);
			StartCoroutine(Respawn());
		}
		else
		{
			StartCoroutine(TrackPlayer());
		}
	}
	private IEnumerator TrackPlayer()
	{
		tracking = true;
		rb.constraints = RigidbodyConstraints.FreezeAll;
		colliderBase.enabled = false;
		Vector3 vector = Vector3.forward * 5 + Vector3.up * -3;
		while (tracking)
		{
			sprite.transform.localPosition = Vector3.MoveTowards(sprite.transform.localPosition, vector, Time.deltaTime * 64);
			transform.position = player.position;
			transform.rotation = player.rotation;
			yield return null;
		}
		rb.constraints = RigidbodyConstraints.None;
		vector = basket.privot.position;
		while (transform.position != vector)
		{
			transform.position = Vector3.MoveTowards(transform.position, vector, Time.deltaTime * 64f);
			yield return null;
		}
		while (sprite.transform.localPosition != Vector3.zero)
		{
			sprite.transform.localPosition = Vector3.MoveTowards(sprite.transform.localPosition, Vector3.zero, Time.deltaTime * 64);
			yield return null;
		}
		colliderBase.enabled = true;
		line.enabled = true;
		while (true)
		{
			direction = Vector3.up;
			line.SetPosition(0, transform.position);
			line.SetPosition(1, basket.privot.position);
			if (Vector3.Distance(transform.position, basket.privot.position) > basket.floatDistance)
			{
				transform.position = basket.privot.position + (transform.position - basket.privot.position).normalized * basket.floatDistance;
			}
			yield return null;
		}
	}
	private void OnCollisionEnter(Collision other)
	{
		direction = Vector3.Reflect(direction, other.contacts[0].normal);
	}
}

