using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Select
{
	public class DungeonName : MonoBehaviour
	{
		[SerializeField]
		private UILabel _text;

		public UIButton Button;

		public int Id;

		public void setText(string str)
		{
			_text.text = str;
		}
	}
}
