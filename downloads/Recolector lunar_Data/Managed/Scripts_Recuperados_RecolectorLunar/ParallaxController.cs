using System;
using UnityEngine;

public class ParallaxController : MonoBehaviour
{
	[Serializable]
	public class ParallaxLayer
	{
		public string name;

		public Transform layerTransform;

		[Range(0f, 1f)]
		public float horizontalFactor;

		[Range(0f, 1f)]
		public float verticalFactor;

		[HideInInspector]
		public Vector3 initialPosition;
	}

	public Camera targetCamera;

	public ParallaxLayer[] layers;

	private Vector3 initialCameraPos;

	private void Start()
	{
		if (targetCamera == null)
		{
			targetCamera = Camera.main;
		}
		if (targetCamera != null)
		{
			initialCameraPos = targetCamera.transform.position;
		}
		if (layers == null)
		{
			return;
		}
		ParallaxLayer[] array = layers;
		foreach (ParallaxLayer parallaxLayer in array)
		{
			if (parallaxLayer.layerTransform != null)
			{
				parallaxLayer.initialPosition = parallaxLayer.layerTransform.position;
			}
		}
	}

	private void LateUpdate()
	{
		if (targetCamera == null || layers == null)
		{
			return;
		}
		Vector3 vector = targetCamera.transform.position - initialCameraPos;
		ParallaxLayer[] array = layers;
		foreach (ParallaxLayer parallaxLayer in array)
		{
			if (!(parallaxLayer.layerTransform == null))
			{
				float num = vector.x * (1f - parallaxLayer.horizontalFactor);
				float num2 = vector.y * (1f - parallaxLayer.verticalFactor);
				parallaxLayer.layerTransform.position = new Vector3(parallaxLayer.initialPosition.x + num, parallaxLayer.initialPosition.y + num2, parallaxLayer.initialPosition.z);
			}
		}
	}
}
