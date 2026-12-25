using UnityEngine;

namespace Game.Avg
{
	public sealed class AvgUIItem : MonoBehaviour
	{
		[Header("AvgLog Item")]
		[SerializeField]
		private UILabel _name;

		[SerializeField]
		private UILabel _dialogue;

		private int _itemIndex;

		public void SetItem(int index, string name, string dialogue)
		{
			_itemIndex = index;
			_name.text = name;
			_dialogue.text = dialogue;
		}
	}
}
