using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Camping
{
	public class UICampFriendshipItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mAmount;

		[SerializeField]
		private UISprite mIcon;

		public int Index;

		public void SetInfo(int uid, int icon, string name, string amount)
		{
			if (icon != 0)
			{
				AtlasUtil.LoadAtlas(icon, mIcon);
			}
			mName.text = name;
			mAmount.text = amount;
		}
	}
}
