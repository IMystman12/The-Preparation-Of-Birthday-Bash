
using UnityEngine;

public class CameraScript : MonoBehaviour
{
	public GameObject player;

	public PlayerScript ps;

	public Transform baldi;

	public float initVelocity;

	public float velocity;

	public float gravity;

	private int lookBehind;

	public Vector3 offset;

	public float jumpHeight;

	public Vector3 jumpHeightV3;
	public float oaf;
	public Vector3 shakeOffset;
	private void Start()
	{
		offset = base.transform.position - player.transform.position;
	}

	[SerializeField]
	private AudioSource audioSource => ps.gc.learnMusic;

	private AudioClip currentClip;

	public float bufferTime = 0.1f;

	private float[] clipData;

	private float volume;

	private int lastSample;

	private int sampleBuffer;

	public bool fullControl;

	private void Update()
	{
		if (fullControl) return;
		if (audioSource.isPlaying)
		{
			if (audioSource.clip != currentClip)
			{
				currentClip = audioSource.clip;
				clipData = new float[currentClip.samples * currentClip.channels];
				currentClip.GetData(clipData, 0);
				lastSample = 0;
				sampleBuffer = Mathf.RoundToInt((float)currentClip.samples / currentClip.length * bufferTime);
			}
			volume = 0f;
			for (int i = Mathf.Max(lastSample - sampleBuffer, 0); i < audioSource.timeSamples * currentClip.channels && i < clipData.Length; i++)
			{
				volume = Mathf.Abs(clipData[i]);
			}
			lastSample = audioSource.timeSamples * currentClip.channels;
		}
		shakeOffset = Random.insideUnitSphere * (Mathf.Sin(Time.time * 99) * oaf * Time.timeScale + Mathf.Max(volume) * 10);
		if (ps.jumpRope)
		{
			velocity -= gravity * Time.deltaTime;
			jumpHeight += velocity * Time.deltaTime;
			if (jumpHeight <= 0f)
			{
				jumpHeight = 0f;
				if (Input.GetKeyDown(KeyCode.Mouse0))
				{
					velocity = initVelocity;
				}
			}
			jumpHeightV3 = new Vector3(0f, jumpHeight, 0f);
		}
		Camera.main.cullingMask = Input.GetKey(KeyCode.Tab) ? -1 : 1847;
		lookBehind = Input.GetKey(KeyCode.Space) ? 180 : 0;
	}

	private void LateUpdate()
	{
		if (fullControl) return;
		if (!ps.gameOver & !ps.jumpRope)
		{
			base.transform.position = player.transform.position + offset + shakeOffset;
			base.transform.rotation = player.transform.rotation * Quaternion.Euler(0f, lookBehind, 0f);
		}
		else if (ps.gameOver)
		{
			base.transform.position = baldi.transform.position + baldi.transform.forward * 2f + new Vector3(0f, 5f, 0f);
			base.transform.LookAt(new Vector3(baldi.position.x, baldi.position.y + 5f, baldi.position.z));
		}
		else if (ps.jumpRope)
		{
			base.transform.position = player.transform.position + offset + jumpHeightV3;
			base.transform.rotation = player.transform.rotation;
		}
	}
}
