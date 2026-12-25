using UnityEngine;

namespace Game.Gui.Component.Chatroom
{
	public class UIBlockListItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel mName;

		public string mUID;

		public string mPlayerName;

		public void SetInfo(string uid, string name)
		{
			mUID = uid;
			mPlayerName = name;
			mName.text = name;
		}
	}
}
