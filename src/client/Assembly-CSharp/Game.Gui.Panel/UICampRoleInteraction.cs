using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Res;
using Game.Design;
using Game.Gui.Component.Camping;
using Game.Item;
using Game.Player.Camping;
using Game.Player.Role;
using Game.Res;
using Game.Res.CharacterBust;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class UICampRoleInteraction : MonoBehaviour
	{
		private const int CURRENT_UI_NONE = 0;

		private const int CURRENT_UI_MENU = 1;

		private const int CURRENT_UI_PRESENT = 2;

		private const int CURRENT_UI_LOVELIVE = 3;

		private const int LOVE_POINT_1 = 250;

		private const int LOVE_POINT_2 = 500;

		private const int LOVE_POINT_3 = 750;

		private const int LOVE_POINT_4 = 1000;

		private const string CHECK_GIFT = "gift_";

		private const string CHECK_TALK = "talk_";

		[SerializeField]
		private UILabel mApInfo;

		[SerializeField]
		private UILabel mCurrentInfo;

		[SerializeField]
		private UILabel mRoleName;

		[SerializeField]
		private UILabel mFriendLV;

		[SerializeField]
		private UILabel mFriendTitle;

		[SerializeField]
		private UILabel mFriendPercent;

		[SerializeField]
		private UISprite mSpFriendship;

		[SerializeField]
		private UISlider mSlLovePoint;

		[SerializeField]
		private UIButton mBtnTalking;

		[SerializeField]
		private UIButton mBtnPresent;

		[SerializeField]
		private UIButton mBtnCancel;

		[SerializeField]
		private UIButton mBtnLeave;

		[SerializeField]
		private GameObject mRoleCenter;

		[SerializeField]
		private GameObject mContent;

		[SerializeField]
		private GameObject mMainMenu;

		[SerializeField]
		private GameObject mInformation;

		[SerializeField]
		private ResAgent mResAgent;

		[SerializeField]
		private UICampFriendship mPresentMenu;

		[SerializeField]
		private UICampLoveLive mLoveLive;

		private int currentGiftID;

		private int currentUI;

		private int addFriendship;

		private int maxLovePoint;

		private GameObject roleBust;

		private RoleData currentRole;

		private R_DesignTextForm textTable;

		private string nowRoleUID;

		private List<ItemStruct> presentList;

		public string NowRoleUID
		{
			get
			{
				return nowRoleUID;
			}
			set
			{
				nowRoleUID = value;
			}
		}

		public List<ItemStruct> PresentData
		{
			get
			{
				return presentList;
			}
			set
			{
				presentList = value;
			}
		}

		public void UpdateFriendship(int friendship)
		{
			addFriendship = friendship;
			mContent.SetGoActive(bActive: true);
			if (friendship > 0)
			{
				showCurrentUI(3);
			}
			else
			{
				ShowInteraction();
			}
		}

		public void ShowInteraction()
		{
			initData();
			chkLoveGrade();
			showCurrentUI(1);
		}

		public void Hide()
		{
			mContent.SetGoActive(bActive: false);
		}

		public void Init()
		{
			if (textTable == null)
			{
				textTable = RTDesignUtil.TextForm;
			}
			initData();
			loadAsset();
			mLoveLive.initModel(currentRole);
			showCurrentUI(1);
		}

		public void OnSend_Present(int pid)
		{
			currentGiftID = pid;
			if (SingletonBase<PlayerCamping>.Instance.CampingUsedData.ContainsKey("gift_" + nowRoleUID))
			{
				requestCampingGift(null);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(7908, (Action<UnitSettingOption[]>)requestCampingGift, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void initData()
		{
			mApInfo.text = SingletonBase<PlayerCamping>.Instance.CampingUsedData["AP"].ToString();
			currentRole = SingletonBase<PlayerRole>.Instance.GetRole(nowRoleUID);
			mRoleName.text = currentRole.Name;
			mPresentMenu.ResourceList = presentList;
			mPresentMenu.Init();
		}

		private void loadAsset()
		{
			if (mRoleCenter.transform.childCount > 0)
			{
				roleBust = null;
				mRoleCenter.transform.DestroyChildren();
			}
			string portraitHalf = currentRole.PortraitHalf;
			ResAgentCmd<GameObject> resAgentCmd = new ResAgentCmd<GameObject>();
			resAgentCmd.Spec = new ChatacterBustSpec(currentRole.Portrait, portraitHalf);
			mResAgent.CallBack = initModel;
			mResAgent.AddCommand(Game.Res.ResType.CharBust, portraitHalf, resAgentCmd);
			mResAgent.AddCommand(resAgentCmd);
			mResAgent.ExecuteAllCmd(0f);
		}

		private void initModel()
		{
			roleBust = mResAgent.GetClone<GameObject>(Game.Res.ResType.CharBust, currentRole.PortraitHalf);
			if (!(roleBust == null))
			{
				roleBust.transform.parent = mRoleCenter.gameObject.transform;
				roleBust.transform.localScale = Vector3.one;
				roleBust.transform.localPosition = Vector3.one;
				roleBust.SetGoActive(bActive: true);
				chkLoveGrade();
			}
		}

		private void setExpressionet(int eID)
		{
			if (!(roleBust == null))
			{
				string[] array = new string[4] { "_04ser", "_01smi", "_05hap", "_06bas" };
				UISprite component = roleBust.transform.FindChild("face").GetComponent<UISprite>();
				component.spriteName = currentRole.Portrait + array[eID];
				component.MakePixelPerfect();
			}
		}

		private void chkLoveGrade()
		{
			int num = SingletonBase<PlayerRole>.Instance.GetRelationLevel(currentRole.uid) - 1;
			if (num > 3)
			{
				num = 3;
			}
			int friendship = SingletonBase<PlayerRole>.Instance.GetFriendship(currentRole.uid);
			string text = textTable.GetText(7913 + num);
			mFriendTitle.text = text;
			maxLovePoint = SingletonBase<PlayerRole>.Instance.GetFriendshipCap(currentRole.uid);
			mFriendLV.text = (num + 1).ToString();
			setExpressionet(num);
			mLoveLive.SetLoveInfo(num, friendship, maxLovePoint, text);
			int num2 = 0;
			num2 = ((maxLovePoint > 0) ? (friendship * 100 / maxLovePoint) : 100);
			mFriendPercent.text = $"{num2} %";
			mSlLovePoint.value = (float)num2 / 100f;
			if (!RTDesignUtil.FriendshipUnlockForm.UnlockLookUp.ContainsKey(currentRole.RoleGroup))
			{
				BR.GSceneMgr.ShowConfirmMsg(7917, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else if (num2 == 100)
			{
				BR.GSceneMgr.ShowConfirmMsg(7917, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void showCurrentUI(int id)
		{
			mMainMenu.SetGoActive(bActive: false);
			mInformation.SetGoActive(bActive: false);
			mLoveLive.gameObject.SetGoActive(bActive: false);
			mPresentMenu.gameObject.SetGoActive(bActive: false);
			switch (id)
			{
			case 1:
				mCurrentInfo.text = textTable.GetText(7906);
				mMainMenu.SetGoActive(bActive: true);
				mInformation.SetGoActive(bActive: true);
				break;
			case 2:
				mPresentMenu.Init();
				mPresentMenu.gameObject.SetGoActive(bActive: true);
				mInformation.SetGoActive(bActive: true);
				break;
			case 3:
			{
				string msg = string.Format(textTable.GetText(7909), addFriendship);
				mLoveLive.CB_AnimeFinish = ShowInteraction;
				mLoveLive.ShowLoveLive(addFriendship, msg);
				mInformation.SetGoActive(bActive: false);
				break;
			}
			}
		}

		private void uselessInteraction()
		{
			SingletonBase<PlayerCamping>.Instance.CampingUsedReply();
			Hide();
		}

		private void requestCampingGift(UnitSettingOption[] settingOption)
		{
			SingletonBase<PlayerCamping>.Instance.RequestServerCampingGift(nowRoleUID, currentGiftID);
			Hide();
		}

		private void requestCampingTalk(UnitSettingOption[] settingOption)
		{
			SingletonBase<PlayerCamping>.Instance.RequestServerCampingTalk(nowRoleUID);
			Hide();
		}

		private void onClick_Talking(GameObject go)
		{
			if (SingletonBase<PlayerCamping>.Instance.CampingUsedData.ContainsKey("talk_" + nowRoleUID))
			{
				uselessInteraction();
			}
			else
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(7907, (Action<UnitSettingOption[]>)requestCampingTalk, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private void onClick_Present(GameObject go)
		{
			if (SingletonBase<PlayerCamping>.Instance.CampingUsedData.ContainsKey("gift_" + nowRoleUID))
			{
				uselessInteraction();
			}
			else
			{
				showCurrentUI(2);
			}
		}

		private void onClick_Cancel(GameObject go)
		{
			showCurrentUI(1);
		}

		private void onClick_Leave(GameObject go)
		{
			SingletonBase<PlayerCamping>.Instance.CampingPartnerTalkEnd(currentRole);
		}

		private void Awake()
		{
			UIEventListener.Get(mBtnTalking.gameObject).onClick = onClick_Talking;
			UIEventListener.Get(mBtnPresent.gameObject).onClick = onClick_Present;
			UIEventListener.Get(mBtnCancel.gameObject).onClick = onClick_Cancel;
			UIEventListener.Get(mBtnLeave.gameObject).onClick = onClick_Leave;
		}
	}
}
