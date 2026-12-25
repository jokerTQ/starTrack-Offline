using UnityEngine;

namespace Game.Gui.Component.Battle.Common
{
	public class UISkillName : MonoBehaviour
	{
		[SerializeField]
		private UIWidget _widget;

		[SerializeField]
		private UILabel _label;

		public void Play(string skillName)
		{
			_label.text = skillName;
			Play(base.gameObject, 1);
		}

		private void Play(GameObject target, int id)
		{
			UITweener[] componentsInChildren = target.GetComponentsInChildren<UITweener>();
			if (componentsInChildren == null)
			{
				return;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].tweenGroup == id)
				{
					componentsInChildren[i].ResetToBeginning();
					componentsInChildren[i].Play(forward: true);
				}
			}
		}
	}
}
