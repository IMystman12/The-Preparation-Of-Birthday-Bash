using System;
using UnityEngine;

public class PickupAnimationScript : MonoBehaviour
{
	private Transform itemPosition;
	public Vector3 offset;
	public float val = 1;
	private void Start()
	{
		itemPosition = GetComponent<Transform>();
	}

	private void Update()
	{
		itemPosition.localPosition = new Vector3(0f, Mathf.Sin((float)Time.frameCount * ((float)Math.PI / 180f)) / 2f * val + 1f, 0f) + offset;
	}
}
