using System;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.BraceInput;
using Game.Player.ChatRoom;
using Game.Player.Currency;
using UnityEngine;

namespace Game.Gui.Component.Telegram
{
	public class UITelegramCreate : MonoBehaviour
	{
		[SerializeField]
		private BRInput mInputName;

		[SerializeField]
		private BRInput mInputPassWord;

		[SerializeField]
		private BRInput mInputSlogan;

		[SerializeField]
		private BRInput mInputIntroduction;

		[SerializeField]
		private UILabel mTxtTopic;

		[SerializeField]
		private UILabel[] mQualifications;

		[SerializeField]
		private UIButton mBtnCreate;

		[SerializeField]
		private UIButton mBtnNext;

		[SerializeField]
		private UIButton mBtnPrev;

		[SerializeField]
		private UIPanel[] mTogPhase;

		[SerializeField]
		private GameObject[] mTogFollowType;

		[SerializeField]
		private GameObject[] mTogTagSelection;

		private uint mTag;

		private uint mType;

		private uint mRoomType;

		private uint mConditions;

		private R_DesignTextForm textTable;

		public void Init()
		{
			if (textTable == null)
			{
				textTable = RTDesignUtil.TextForm;
			}
			CheckQualification();
			InitPhase();
		}

		private void InitPhase()
		{
			mTogPhase[0].alpha = 1f;
			mTogPhase[1].alpha = 0f;
		}

		private void ActivePhase(bool isShow)
		{
			if (isShow)
			{
				mTogPhase[0].alpha = 1f;
				mTogPhase[1].alpha = 0f;
			}
			else
			{
				mTogPhase[0].alpha = 0f;
				mTogPhase[1].alpha = 1f;
			}
		}

		private bool WordFilter(BRInput input)
		{
			bool result = false;
			input.Submit();
			if (input.hasResidue)
			{
				result = true;
			}
			return result;
		}

		private void SettingRoomType()
		{
			if (mType == 0)
			{
				if (mInputPassWord.value.Length > 0)
				{
					mRoomType = 2u;
				}
				else
				{
					mRoomType = 3u;
				}
			}
			else
			{
				mRoomType = 1u;
			}
		}

		private void CreateMyRoom(UnitSettingOption[] settingOption)
		{
			string value = mInputName.value;
			string value2 = mInputPassWord.value;
			SingletonBase<PlayerChatRoom>.Instance.RequestServerCreateRoom(mRoomType, value, mInputIntroduction.value, mTag, mInputSlogan.value, value2);
		}

		private void CheckQualification()
		{
			int num = (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Mira);
			mConditions = 0u;
			int num2 = 0;
			num2 = 7058;
			if (num >= CostValue.NeedMira)
			{
				mConditions = 3u;
				num2 = 7059;
			}
			mQualifications[2].text = string.Format(textTable.GetText(num2), textTable.GetText(7057));
		}

		private void OnClick_URL(GameObject go)
		{
			string url = "http://www.hotelzaza.com/";
			CommonUtil.OpenUrl(url);
		}

		private void OnClick_Type(GameObject go, bool state)
		{
			mType = (uint)Array.IndexOf(mTogFollowType, go);
		}

		private void OnClick_Topic(GameObject go)
		{
			int num = int.Parse(go.name.Split('_')[1]);
			mTxtTopic.text = mTogTagSelection[num - 1].GetComponentInChildren<UILabel>().text;
			mTag = (uint)num;
		}

		private void OnClick_Next(GameObject go)
		{
			ActivePhase(isShow: false);
		}

		private void OnClick_Prev(GameObject go)
		{
			ActivePhase(isShow: true);
		}

		private void OnClick_Create(GameObject go)
		{
			if (mConditions < 3)
			{
				BR.GSceneMgr.ShowConfirmMsg(7018, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			bool flag = false;
			int num = 0;
			ActivePhase(isShow: true);
			SettingRoomType();
			num = 7009;
			if (!(mInputName.value == string.Empty))
			{
				num = 7010;
				if (!WordFilter(mInputName))
				{
					num = 7011;
					if (!WordFilter(mInputSlogan))
					{
						num = 7012;
						if (!WordFilter(mInputIntroduction))
						{
							num = 7013;
							if (mRoomType != 2 || (mInputPassWord.value.Length >= 4 && mInputPassWord.value.Length <= 10))
							{
								flag = true;
							}
						}
					}
				}
			}
			if (flag)
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(7008, CreateMyRoom, null, UnitSettingOption.TextFormatParam(mInputName.value));
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(num, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void Awake()
		{
			int num = 0;
			for (num = 0; num < mTogFollowType.Length; num++)
			{
				UIEventListener.Get(mTogFollowType[num]).onSelect = OnClick_Type;
			}
			for (num = 0; num < mTogTagSelection.Length; num++)
			{
				UIEventListener.Get(mTogTagSelection[num].gameObject).onClick = OnClick_Topic;
			}
			UIEventListener.Get(mBtnNext.gameObject).onClick = OnClick_Next;
			UIEventListener.Get(mBtnPrev.gameObject).onClick = OnClick_Prev;
			UIEventListener.Get(mBtnCreate.gameObject).onClick = OnClick_Create;
			mTag = 1u;
		}
	}
}
