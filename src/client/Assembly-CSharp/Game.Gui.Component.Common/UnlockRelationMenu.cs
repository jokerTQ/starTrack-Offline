using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Level;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UnlockRelationMenu : MonoBehaviour
	{
		[SerializeField]
		private UnlockRelationInfo _relationInfoItem;

		[SerializeField]
		private GameObject _goEmpty;

		[SerializeField]
		private List<GameObject> _goInfoList;

		[SerializeField]
		private UISlider _sliderBar;

		[SerializeField]
		private UILabel _lbNowLevel;

		[SerializeField]
		private UILabel _lbNowLevelTitle;

		[SerializeField]
		private UILabel _lbPercentage;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UITable _table;

		private RoleData _role;

		private List<UnlockRelationInfo> _relationInfoItemList = new List<UnlockRelationInfo>();

		public RoleData Role
		{
			get
			{
				return _role;
			}
			set
			{
				_role = value;
				SetInfo();
			}
		}

		private void OnEnable()
		{
			_scrollView.ResetPosition();
			_table.Reposition();
		}

		private void SetInfo()
		{
			if (_role == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(_role.uid))
			{
				EnableFriendshipInfo(enable: false);
				return;
			}
			Level relationshipLevelData = SingletonBase<PlayerRole>.Instance.GetRelationshipLevelData(_role.uid);
			if (relationshipLevelData == null)
			{
				EnableFriendshipInfo(enable: false);
				return;
			}
			if (!RTDesignUtil.FriendshipUnlockForm.UnlockLookUp.ContainsKey(_role.RoleGroup))
			{
				EnableFriendshipInfo(enable: false);
				return;
			}
			EnableFriendshipInfo(enable: true);
			int lv = relationshipLevelData.Lv;
			float num = relationshipLevelData.Xp;
			float num2 = relationshipLevelData.XpCap;
			_lbNowLevel.text = ((num2 == 0f) ? (lv - 1).ToString() : lv.ToString());
			_sliderBar.value = ((num2 == 0f) ? 100f : (num / num2));
			_lbPercentage.text = ((num2 == 0f) ? "Max" : string.Format("{0}%", (num / num2 * 100f).ToString("F0")));
			_lbNowLevelTitle.text = ((num2 == 0f) ? CommonUtil.GetRelatioLevelName(lv - 1) : CommonUtil.GetRelatioLevelName(lv));
			List<R_DesignFriendshipUnlockRow> list = ((!RTDesignUtil.FriendshipUnlockForm.UnlockLookUp.ContainsKey(_role.RoleGroup)) ? new List<R_DesignFriendshipUnlockRow>() : RTDesignUtil.FriendshipUnlockForm.UnlockLookUp[_role.RoleGroup]);
			for (int i = 0; i < list.Count; i++)
			{
				if (_relationInfoItemList.Count <= i)
				{
					GameObject gameObject = _table.gameObject.AddChild(_relationInfoItem.gameObject);
					UnlockRelationInfo component = gameObject.GetComponent<UnlockRelationInfo>();
					_relationInfoItemList.Add(component);
				}
			}
			for (int j = 0; j < _relationInfoItemList.Count; j++)
			{
				if (j < list.Count)
				{
					_relationInfoItemList[j].gameObject.SetGoActive(bActive: true);
					_relationInfoItemList[j].SetRelationInfo(_role, j + 1, relationshipLevelData);
				}
				else
				{
					_relationInfoItemList[j].gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private void EnableFriendshipInfo(bool enable)
		{
			for (int i = 0; i < _goInfoList.Count; i++)
			{
				_goInfoList[i].SetGoActive(enable);
			}
			_goEmpty.SetGoActive(!enable);
		}
	}
}
