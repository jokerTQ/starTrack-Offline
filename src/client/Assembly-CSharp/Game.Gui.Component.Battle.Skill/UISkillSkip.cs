using System.Collections.Generic;
using Game.Battle.Skill.Cinematic;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.Battle.Skill
{
	public class UISkillSkip : MonoBehaviour
	{
		private UIWidget _widget;

		private UIWidget Widget
		{
			get
			{
				if (!_widget)
				{
					_widget = GetComponent<UIWidget>();
				}
				return _widget;
			}
		}

		private BscDirector Director { get; set; }

		public void Show(BscDirector director)
		{
			if ((bool)director)
			{
				Timing.RunCoroutine(OnShow());
				Director = director;
			}
		}

		public void Hide()
		{
			Widget.alpha = 0f;
			Director = null;
		}

		public void OnSkipClickCb()
		{
			if ((bool)Director)
			{
				Director.Stop();
			}
			Hide();
		}

		private void Start()
		{
			Hide();
		}

		private IEnumerator<float> OnShow()
		{
			yield return Timing.WaitForSeconds(0.5f);
			Widget.alpha = 1f;
		}
	}
}
