using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Friend;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Helper
{
	public class UIHelperItem : MonoBehaviour
	{
		public delegate void ItemOnClick(int index, string uid, string name);

		[SerializeField]
		private UILabel mPlayerName;

		[SerializeField]
		private UILabel mOID;

		[SerializeField]
		private UILabel mPlayerLevel;

		[SerializeField]
		private UILabel mShipRank;

		[SerializeField]
		private UILabel mFriendPoint;

		[SerializeField]
		private UILabel mStrength;

		[SerializeField]
		private UILabel mAttrBonus;

		[SerializeField]
		private UISprite mHeadShot;

		[SerializeField]
		private UIButton mButton;

		[SerializeField]
		private GameObject mFFlag;

		[SerializeField]
		private RarityComponent mRarity;

		public ItemOnClick EnsureHelper;

		private string mUID;

		private string mName;

		public void SetHelperInfo(string fPoint, string oid, Friend friend, RoleData helper)
		{
			mUID = friend.uid;
			mName = friend.playername;
			string text = friend.playername;
			if (text.Contains("─"))
			{
				text = RTDesignUtil.TextForm.GetText(2000543);
			}
			mPlayerName.text = text;
			mOID.text = oid;
			mPlayerLevel.text = helper.level.ToString();
			mShipRank.text = friend.alv.ToString();
			mFriendPoint.text = fPoint;
			mStrength.text = friend.rbp.ToString();
			mAttrBonus.text = friend.GetAttrBonusText();
			AtlasUtil.LoadAtlas(helper.Portrait110, mHeadShot);
			mRarity.SetRarity(helper);
			if (friend.isFriend)
			{
				mFFlag.SetGoActive(bActive: true);
			}
			else
			{
				mFFlag.SetGoActive(bActive: false);
			}
			EventDelegate.Add(mButton.onClick, OnClick);
		}

		public void OnClick()
		{
			int index = base.gameObject.GetComponent<UICustomScrollViewItem>().Index;
			if (EnsureHelper != null)
			{
				EnsureHelper(index, mUID, mName);
			}
		}
	}
}
