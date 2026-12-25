using System;
using System.Collections.Generic;
using Game.Common.Effect;
using MovementEffects;
using UnityEngine;

namespace Game.AirshipSimulation
{
	public class CabinLevelUpEffect : ShaderValueTween
	{
		public GameObject cabinLevelFx;

		public Action OnParticleEnd { get; set; }

		public void PlayLevelFx(Transform transform)
		{
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(cabinLevelFx);
			Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>();
			gameObject.layer = 10;
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = 10;
			}
			gameObject.transform.position = transform.position + new Vector3(0f, 1.5f, 2.5f);
			gameObject.particleSystem.Play();
			Timing.RunCoroutine(ReleaseParticle(gameObject.particleSystem));
			Play(forward: true);
		}

		private IEnumerator<float> ReleaseParticle(ParticleSystem particle)
		{
			while (particle.IsAlive())
			{
				yield return Timing.WaitForOneFrame;
			}
			UnityEngine.Object.Destroy(particle.gameObject);
			if (OnParticleEnd != null)
			{
				OnParticleEnd();
			}
		}
	}
}
