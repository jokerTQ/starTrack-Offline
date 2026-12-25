using System;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIGuildFadeInFadeOut : MonoBehaviour
	{
		[SerializeField]
		private UIPlayTween _FadeInAgo;

		[SerializeField]
		private UIPlayTween _FadeInAfter;

		[SerializeField]
		private UIPlayTween _FadeOutAgo;

		[SerializeField]
		private UIPlayTween _FadeOutAfter;

		public Action OnFadeIn { get; set; }

		public Action OnFadeOut { get; set; }

		public void PlayFadeIn()
		{
			_FadeInAgo.Play(forward: true);
		}

		public void ToPlayTweenFadeIn()
		{
			OnFadeIn();
			_FadeInAfter.Play(forward: true);
		}

		public void PlayFadeOut()
		{
			_FadeOutAgo.Play(forward: true);
		}

		public void ToPlayTweenFadeOut()
		{
			OnFadeOut();
			_FadeOutAfter.Play(forward: true);
		}
	}
}
