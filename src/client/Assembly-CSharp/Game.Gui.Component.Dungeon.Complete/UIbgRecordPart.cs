using UnityEngine;

namespace Game.Gui.Component.Dungeon.Complete
{
	public class UIbgRecordPart : MonoBehaviour
	{
		[SerializeField]
		private UILabel _labelName;

		[SerializeField]
		private UILabel _labelValue;

		public UILabel LabelName => _labelName;

		public UILabel LabelValue => _labelValue;
	}
}
