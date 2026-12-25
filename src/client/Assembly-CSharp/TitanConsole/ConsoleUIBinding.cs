using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

namespace TitanConsole
{
	public class ConsoleUIBinding : MonoBehaviour
	{
		public GameObject consoleGameObject;

		private static float accelerometerUpdateInterval = 1f / 60f;

		private static float lowPassKernelWidthInSeconds = 1f;

		private static float shakeDetectionThreshold = 2f;

		private static float lowPassFilterFactor = accelerometerUpdateInterval / lowPassKernelWidthInSeconds;

		private static float detectionWaitInterval = 0.6f;

		private Vector3 lowPassValue = Vector3.zero;

		private bool isShakeDetected;

		private IEnumerator<float> ShakeDetected()
		{
			isShakeDetected = true;
			yield return Timing.WaitForSeconds(detectionWaitInterval);
			isShakeDetected = false;
		}

		private void Start()
		{
			isShakeDetected = false;
			lowPassValue = Input.acceleration;
			if (Console.instance.isDefaultHide || !Console.instance.isOpenable)
			{
				consoleGameObject.SetActive(value: false);
			}
		}

		private void Update()
		{
			if (!Console.instance.isOpenable)
			{
				return;
			}
			bool flag = false;
			if (!isShakeDetected)
			{
				Vector3 acceleration = Input.acceleration;
				lowPassValue = Vector3.Lerp(lowPassValue, acceleration, lowPassFilterFactor);
				if ((acceleration - lowPassValue).sqrMagnitude >= shakeDetectionThreshold)
				{
					Timing.RunCoroutine(ShakeDetected());
					flag = true;
				}
			}
			if (flag && !UICamera.inputHasFocus && (bool)consoleGameObject)
			{
				consoleGameObject.SetActive(!consoleGameObject.activeSelf);
			}
		}
	}
}
