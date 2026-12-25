using System;
using System.Collections.Generic;
using System.Linq;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.RewardReport;
using Game.Player.Achievement;
using Game.Utility;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelAdvancingGuide : PanelBase
	{
		private const string c_group_selection_obj_name = "Button_ViewReward/Sprite_Selected";

		private const string c_selection_label_obj_name = "Label_AchievementBefore";

		private const string c_detail_label_obj_name = "Label_AchievementAfter";

		private const string c_detail_label_Percent = "Label_CompletePer";

		private const string c_group_get_reward_btn_name = "Button_GetReward";

		private const string c_detail_reward_btn_name = "Sprite_bg/Button_receive";

		private const string c_detail_complete_name = "Sprite_Complete_Mark";

		private const string c_notifier_obj_name = "_Notifier";

		private const string c_split_name_num_key = "_";

		private const int c_default_page_idx = 0;

		private const int c_box_close_child_idx = 0;

		private const int c_box_open_child_idx = 1;

		private const int c_refresh_all_idx = -1;

		[SerializeField]
		private UIGrid _groupGrid;

		[SerializeField]
		private GameObject _groupObj1St;

		[SerializeField]
		private UIGrid _detailGrid;

		[SerializeField]
		private GameObject _detailObj1St;

		[SerializeField]
		private UIGrid _pageGrid;

		[SerializeField]
		private GameObject _pageObj1St;

		private static Color c_page_select_color = new Color(1f, 1f, 0.5f);

		private static int _FSelectGroupIdx = -1;

		private static List<RAchievementGroup> _msDesignAdvancingGuideData = null;

		private static int _FNotifierCount = 0;

		private List<GameObject> _mtGroupBtnObjs;

		private List<GameObject> _mtPageBtnObjs;

		private List<GameObject> _mtDetailBtnObjs;

		private int _miSelectedPage = -1;

		private static List<RAchievementGroup> FDesignAdvGuideData
		{
			get
			{
				if (_msDesignAdvancingGuideData == null)
				{
					_msDesignAdvancingGuideData = RTDesignUtil.AdvancingGuide.GetFullData();
				}
				return _msDesignAdvancingGuideData;
			}
		}

		public static bool HasRewardNotify => _FNotifierCount > 0;

		private int CurrPage
		{
			get
			{
				return _miSelectedPage;
			}
			set
			{
				if (_miSelectedPage != value)
				{
					_miSelectedPage = value;
					OnSelectPageDoUI();
				}
			}
		}

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
			InitGroupItem();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
			RefreshPagebyGroupSelection(_FSelectGroupIdx);
			SingletonBase<PlayerAchievement>.FInstanced.Event.AddNotExistListener(2, OnReceiveAchResuRefresh);
			SingletonBase<PlayerAchievement>.FInstanced.Event.AddNotExistListener(4, OnReceiveRewardSucc);
		}

		protected override void OnPanelDisable()
		{
			SingletonBase<PlayerAchievement>.FInstanced.Event.RemoveExistListener(2, OnReceiveAchResuRefresh);
			SingletonBase<PlayerAchievement>.FInstanced.Event.RemoveExistListener(4, OnReceiveRewardSucc);
		}

		protected override void OnPanelDestroy()
		{
			DestroyAllClone();
		}

		private void ClosePanel()
		{
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_advancing_guide");
		}

		private List<int> GetGroupItemAchievement()
		{
			if (FDesignAdvGuideData == null || FDesignAdvGuideData.Count <= 0)
			{
				return null;
			}
			List<int> list = new List<int>(FDesignAdvGuideData.Count);
			for (int i = 0; i < FDesignAdvGuideData.Count; i++)
			{
				list.Add(FDesignAdvGuideData[i].GroupAchievementID);
			}
			return list;
		}

		private List<string> GetPageItemNames(int iGroupIdx)
		{
			if (FDesignAdvGuideData == null || FDesignAdvGuideData.Count <= 0 || iGroupIdx < 0 || iGroupIdx >= FDesignAdvGuideData.Count)
			{
				return null;
			}
			int[][] dataID = FDesignAdvGuideData[iGroupIdx].DataID;
			List<string> list = new List<string>(dataID.Length);
			for (int i = 0; i < dataID.Length; i++)
			{
				if (dataID[i].Length > 0)
				{
					int iRowId = dataID[i][0];
					list.Add(CommonUtil.GetText(RTDesignUtil.AchievementForm.GetRow(iRowId).AchvNameBefore));
				}
			}
			return list;
		}

		private List<int> GetDetailAchievementIDs(int iGroupIdx, int iPageIdx)
		{
			if (FDesignAdvGuideData == null || FDesignAdvGuideData.Count <= 0 || iGroupIdx < 0 || iGroupIdx >= FDesignAdvGuideData.Count || iPageIdx < 0)
			{
				return null;
			}
			RAchievementGroup rAchievementGroup = FDesignAdvGuideData[iGroupIdx];
			if (iPageIdx >= rAchievementGroup.DataID.Length)
			{
				return null;
			}
			return rAchievementGroup.DataID[iPageIdx].ToList();
		}

		private static Achievement DoUILogicGetAchievement(int iGroupIdx, int iPageIdx, int iDetailIdx)
		{
			if (FDesignAdvGuideData == null || FDesignAdvGuideData.Count <= 0)
			{
				return null;
			}
			int num = 0;
			try
			{
				if (iPageIdx < 0 || iDetailIdx < 0)
				{
					if (iGroupIdx < 0)
					{
						return null;
					}
					num = FDesignAdvGuideData[iGroupIdx].GroupAchievementID;
				}
				else
				{
					if (iGroupIdx < 0 || iGroupIdx >= FDesignAdvGuideData.Count || iPageIdx < 0 || iPageIdx >= FDesignAdvGuideData[iGroupIdx].DataID.Length || iDetailIdx < 0 || iDetailIdx >= FDesignAdvGuideData[iGroupIdx].DataID[iPageIdx].Length)
					{
						return null;
					}
					num = FDesignAdvGuideData[iGroupIdx].DataID[iPageIdx][iDetailIdx];
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message + ex.StackTrace);
				return null;
			}
			return SingletonBase<PlayerAchievement>.FInstanced.GetAchievement(num);
		}

		public static void UpdateNotifyCount()
		{
			if (FDesignAdvGuideData == null || FDesignAdvGuideData.Count <= 0)
			{
				return;
			}
			_FNotifierCount = 0;
			for (int i = 0; i < FDesignAdvGuideData.Count; i++)
			{
				for (int j = 0; j < FDesignAdvGuideData[i].DataID.Length; j++)
				{
					for (int k = 0; k < FDesignAdvGuideData[i].DataID[j].Length; k++)
					{
						Achievement achievement = DoUILogicGetAchievement(i, j, k);
						if (achievement != null && achievement.IsAchieved && achievement.IsUnrewarded)
						{
							_FNotifierCount++;
						}
					}
				}
			}
		}

		private static bool DoCorrectScrollItem<T>(List<T> lstSrcData, GameObject oSample, UIGrid tarGrid, ref List<GameObject> tarContainLst)
		{
			if (!oSample || !tarGrid)
			{
				return false;
			}
			if (lstSrcData == null)
			{
				lstSrcData = new List<T>(0);
			}
			if (tarContainLst == null)
			{
				tarContainLst = new List<GameObject>(lstSrcData.Count);
				tarContainLst.Add(oSample);
			}
			if (lstSrcData.Count > tarContainLst.Count)
			{
				string strText = oSample.name;
				strText = GlobalFunc.CutStrBeforeKey(ref strText, "_");
				for (int i = 1; i < lstSrcData.Count; i++)
				{
					GameObject gameObject = tarGrid.gameObject.AddChild(oSample);
					tarContainLst.Add(gameObject);
					gameObject.name = strText + "_" + i.ToString("D2");
				}
			}
			else if (lstSrcData.Count < tarContainLst.Count)
			{
				for (int num = tarContainLst.Count - 1; num >= lstSrcData.Count; num--)
				{
					tarContainLst[num].SetGoActive(bActive: false);
				}
			}
			for (int j = 0; j < lstSrcData.Count; j++)
			{
				tarContainLst[j].SetGoActive(bActive: true);
			}
			if ((bool)tarGrid)
			{
				tarGrid.Reposition();
			}
			return true;
		}

		private void InitGroupItem()
		{
			List<int> groupItemAchievement = GetGroupItemAchievement();
			if (!DoCorrectScrollItem(groupItemAchievement, _groupObj1St, _groupGrid, ref _mtGroupBtnObjs))
			{
				return;
			}
			for (int i = 0; i < _mtGroupBtnObjs.Count; i++)
			{
				UILabel childComponent = GlobalFunc.GetChildComponent<UILabel>(_mtGroupBtnObjs[i], "Label_AchievementBefore", bRecurrence: true);
				if ((bool)childComponent)
				{
					childComponent.text = CommonUtil.GetText(RTDesignUtil.AchievementForm.GetRow(groupItemAchievement[i]).AchvNameBefore);
				}
			}
			RefreshGroupItemBox(-1);
		}

		private void RefreshPagebyGroupSelection(int iGroupIndex)
		{
			if (iGroupIndex < 0)
			{
				iGroupIndex = 0;
			}
			_FSelectGroupIdx = iGroupIndex;
			for (int i = 0; i < _mtGroupBtnObjs.Count; i++)
			{
				if ((bool)_mtGroupBtnObjs[i] && _mtGroupBtnObjs[i].activeInHierarchy)
				{
					Transform go = _mtGroupBtnObjs[i].transform.FindChild("Button_ViewReward/Sprite_Selected");
					GlobalFunc.SetGOActive(go, i == _FSelectGroupIdx);
				}
			}
			List<string> pageItemNames = GetPageItemNames(iGroupIndex);
			if (!DoCorrectScrollItem(pageItemNames, _pageObj1St, _pageGrid, ref _mtPageBtnObjs))
			{
				return;
			}
			for (int j = 0; j < pageItemNames.Count; j++)
			{
				UILabel childComponent = GlobalFunc.GetChildComponent<UILabel>(_mtPageBtnObjs[j], "Label_AchievementBefore", bRecurrence: true);
				if ((bool)childComponent)
				{
					childComponent.text = pageItemNames[j];
				}
			}
			int iPageIndex = ((CurrPage >= 0) ? CurrPage : 0);
			RefreshPageDetailFromSelection(ref iGroupIndex, iPageIndex);
			RefreshNotify();
		}

		private void RefreshPageDetailFromSelection(ref int iGroupIndex, int iPageIndex)
		{
			List<int> detailAchievementIDs = GetDetailAchievementIDs(iGroupIndex, iPageIndex);
			if (detailAchievementIDs == null || detailAchievementIDs.Count <= 0)
			{
				iPageIndex = 0;
				detailAchievementIDs = GetDetailAchievementIDs(iGroupIndex, iPageIndex);
			}
			CurrPage = iPageIndex;
			if (!DoCorrectScrollItem(detailAchievementIDs, _detailObj1St, _detailGrid, ref _mtDetailBtnObjs))
			{
				return;
			}
			for (int i = 0; i < _mtDetailBtnObjs.Count; i++)
			{
				UILabel childComponent = GlobalFunc.GetChildComponent<UILabel>(_mtDetailBtnObjs[i], "Label_AchievementAfter", bRecurrence: true);
				if ((bool)childComponent)
				{
					if (detailAchievementIDs == null || i >= detailAchievementIDs.Count)
					{
						GlobalFunc.SetGOActive(childComponent, bActive: false);
						continue;
					}
					childComponent.text = CommonUtil.GetText(RTDesignUtil.AchievementForm.GetRow(detailAchievementIDs[i]).AchvNameAfter);
					GlobalFunc.SetGOActive(childComponent, bActive: true);
				}
			}
			RefreshDetailBtn(-1);
		}

		private void subSetUIGroupBoxTexture(GameObject objGrp, bool bOpen)
		{
			Transform transform = objGrp.transform.FindChild("Button_GetReward");
			if ((bool)transform)
			{
				Transform child = transform.GetChild(0);
				Transform child2 = transform.GetChild(1);
				if (bOpen)
				{
					GlobalFunc.SetGOActive(child, _bActive: false);
					GlobalFunc.SetGOActive(child2, _bActive: true);
				}
				else
				{
					GlobalFunc.SetGOActive(child, _bActive: true);
					GlobalFunc.SetGOActive(child2, _bActive: false);
				}
			}
		}

		private void RefreshGroupItemBox(int iGroupIndex)
		{
			if (FDesignAdvGuideData == null || FDesignAdvGuideData.Count <= 0 || _mtGroupBtnObjs == null || _mtGroupBtnObjs.Count <= 0)
			{
				return;
			}
			Achievement achievement = null;
			bool flag = false;
			if (iGroupIndex < 0)
			{
				for (int i = 0; i < _mtGroupBtnObjs.Count; i++)
				{
					if ((bool)_mtGroupBtnObjs[i] && _mtGroupBtnObjs[i].activeInHierarchy)
					{
						achievement = DoUILogicGetAchievement(i, -1, -1);
						flag = achievement != null && achievement.IsAchieved && !achievement.IsUnrewarded;
						subSetUIGroupBoxTexture(_mtGroupBtnObjs[i], flag);
					}
				}
			}
			else if (iGroupIndex < FDesignAdvGuideData.Count)
			{
				achievement = DoUILogicGetAchievement(iGroupIndex, -1, -1);
				flag = achievement.IsAchieved && !achievement.IsUnrewarded;
				subSetUIGroupBoxTexture(_mtGroupBtnObjs[iGroupIndex], flag);
			}
		}

		private void subSetDetailGetBtn(GameObject detailObj, Achievement ach)
		{
			if (ach == null)
			{
				return;
			}
			UILabel childComponent = GlobalFunc.GetChildComponent<UILabel>(detailObj, "Label_CompletePer");
			if ((bool)childComponent)
			{
				childComponent.text = ach.Percentage.ToString();
			}
			UIButton childComponent2 = GlobalFunc.GetChildComponent<UIButton>(detailObj, "Sprite_bg/Button_receive");
			UISprite childComponent3 = GlobalFunc.GetChildComponent<UISprite>(detailObj, "Sprite_Complete_Mark");
			if (ach.IsAchieved)
			{
				if (!ach.IsUnrewarded)
				{
					GlobalFunc.SetGOActive(childComponent2, bActive: false);
					GlobalFunc.SetGOActive(childComponent3, bActive: true);
				}
				else
				{
					GlobalFunc.SetGOActive(childComponent2, bActive: true);
					childComponent2.isEnabled = true;
					GlobalFunc.SetGOActive(childComponent3, bActive: false);
				}
			}
			else
			{
				GlobalFunc.SetGOActive(childComponent2, bActive: true);
				childComponent2.isEnabled = false;
				GlobalFunc.SetGOActive(childComponent3, bActive: false);
			}
		}

		private void RefreshDetailBtn(int iDetailIdx)
		{
			if (FDesignAdvGuideData == null || FDesignAdvGuideData.Count <= 0 || _mtDetailBtnObjs == null || _mtDetailBtnObjs.Count <= 0)
			{
				return;
			}
			Achievement achievement = null;
			if (iDetailIdx < 0)
			{
				for (int i = 0; i < _mtDetailBtnObjs.Count; i++)
				{
					if ((bool)_mtDetailBtnObjs[i] && _mtDetailBtnObjs[i].activeInHierarchy)
					{
						achievement = DoUILogicGetAchievement(_FSelectGroupIdx, CurrPage, i);
						subSetDetailGetBtn(_mtDetailBtnObjs[i], achievement);
					}
				}
			}
			else if (_FSelectGroupIdx <= FDesignAdvGuideData.Count && CurrPage < FDesignAdvGuideData[_FSelectGroupIdx].DataID.Length && iDetailIdx < FDesignAdvGuideData[_FSelectGroupIdx].DataID[CurrPage].Length)
			{
				achievement = DoUILogicGetAchievement(_FSelectGroupIdx, CurrPage, iDetailIdx);
				subSetDetailGetBtn(_mtDetailBtnObjs[iDetailIdx], achievement);
			}
		}

		private void subSetNotifyShow(GameObject oContainer, bool bShow)
		{
			GameObject gameObject = GlobalFunc.FindObjChild(oContainer, "_Notifier", bRecurrence: true);
			if ((bool)gameObject)
			{
				GlobalFunc.SetGOActive(gameObject, bShow);
			}
		}

		private void RefreshNotify()
		{
			for (int i = 0; i < _mtGroupBtnObjs.Count; i++)
			{
				if (!_mtGroupBtnObjs[i] || !_mtGroupBtnObjs[i].activeInHierarchy)
				{
					continue;
				}
				int num = 0;
				for (int j = 0; j < _mtPageBtnObjs.Count; j++)
				{
					int num2 = 0;
					if (!_mtPageBtnObjs[j] || !_mtPageBtnObjs[j].activeInHierarchy)
					{
						continue;
					}
					for (int k = 0; k < _mtDetailBtnObjs.Count; k++)
					{
						if ((bool)_mtDetailBtnObjs[k] && _mtDetailBtnObjs[k].activeInHierarchy)
						{
							Achievement achievement = DoUILogicGetAchievement(i, j, k);
							if (achievement != null && achievement.IsAchieved && achievement.IsUnrewarded)
							{
								num++;
								num2++;
							}
						}
					}
					if (i == _FSelectGroupIdx)
					{
						subSetNotifyShow(_mtPageBtnObjs[j], num2 > 0);
					}
				}
				subSetNotifyShow(_mtGroupBtnObjs[i], num > 0);
			}
		}

		private void OnSelectPageDoUI()
		{
			if (_mtPageBtnObjs == null || _mtPageBtnObjs.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < _mtPageBtnObjs.Count; i++)
			{
				UIButton component = _mtPageBtnObjs[i].GetComponent<UIButton>();
				if ((bool)component)
				{
					if (i == _miSelectedPage)
					{
						component.defaultColor = c_page_select_color;
					}
					else
					{
						component.defaultColor = Color.white;
					}
				}
			}
		}

		private void subDestroyList(List<GameObject> tarLst)
		{
			if (tarLst != null && tarLst.Count > 0)
			{
				for (int num = tarLst.Count - 1; num > 0; num--)
				{
					UnityEngine.Object.DestroyImmediate(tarLst[num]);
					tarLst.RemoveAt(num);
				}
			}
		}

		private void DestroyAllClone()
		{
			subDestroyList(_mtGroupBtnObjs);
			subDestroyList(_mtPageBtnObjs);
			subDestroyList(_mtDetailBtnObjs);
		}

		private bool TryGetObjIndex(GameObject objTar, ref int iIndex)
		{
			string strText = objTar.name;
			string s = GlobalFunc.CutStrAfterKey(ref strText, "_");
			if (!int.TryParse(s, out iIndex))
			{
				return false;
			}
			return true;
		}

		public void OnClickGroupViewBtn(GameObject oClick)
		{
			int iIndex = _FSelectGroupIdx;
			if (TryGetObjIndex(oClick, ref iIndex) && iIndex != _FSelectGroupIdx)
			{
				RefreshPagebyGroupSelection(iIndex);
			}
		}

		public void OnClickGroupReward(GameObject oClick)
		{
			int iIndex = _FSelectGroupIdx;
			if (!TryGetObjIndex(oClick, ref iIndex))
			{
				return;
			}
			Achievement achievement = DoUILogicGetAchievement(iIndex, -1, -1);
			if (achievement != null)
			{
				if (achievement.IsAchieved && achievement.IsUnrewarded)
				{
					SingletonBase<PlayerAchievement>.FInstanced.ReceiveReward(achievement.ID, 0f);
				}
				else
				{
					RewardUtil.ShowAchievementRewardContent(achievement.ID, string.Empty, ReportType.BeginnerCarnivalPreview);
				}
			}
		}

		public void OnClickPage(GameObject oClick)
		{
			int iIndex = 0;
			if (TryGetObjIndex(oClick, ref iIndex))
			{
				RefreshPageDetailFromSelection(ref _FSelectGroupIdx, iIndex);
			}
		}

		public void OnClickViewDetailReward(GameObject oClick)
		{
			int iIndex = 0;
			if (TryGetObjIndex(oClick, ref iIndex))
			{
				Achievement achievement = DoUILogicGetAchievement(_FSelectGroupIdx, CurrPage, iIndex);
				if (achievement != null)
				{
					RewardUtil.ShowAchievementRewardContent(achievement.ID, string.Empty, ReportType.BeginnerCarnivalPreview);
				}
			}
		}

		public void OnClickGetDetailReward(GameObject oClick)
		{
			int iIndex = 0;
			if (TryGetObjIndex(oClick, ref iIndex))
			{
				Achievement achievement = DoUILogicGetAchievement(_FSelectGroupIdx, CurrPage, iIndex);
				if (achievement != null && achievement.IsAchieved && achievement.IsUnrewarded)
				{
					SingletonBase<PlayerAchievement>.FInstanced.ReceiveReward(achievement.ID, 0f);
				}
			}
		}

		private void OnReceiveAchResuRefresh(AchievementEvent evt)
		{
			RefreshPageDetailFromSelection(ref _FSelectGroupIdx, CurrPage);
		}

		private void OnReceiveRewardSucc(AchievementEvent evt)
		{
			if (evt != null)
			{
				RewardReceivingSuccessEventArgs rewardReceivingSuccessEventArgs = (RewardReceivingSuccessEventArgs)evt.EventArgs;
				if (rewardReceivingSuccessEventArgs != null)
				{
					int achvID = rewardReceivingSuccessEventArgs.AchvID;
					AchievementUtil.ShowAchievementReward(achvID);
				}
			}
			RefreshGroupItemBox(-1);
			RefreshPageDetailFromSelection(ref _FSelectGroupIdx, CurrPage);
			RefreshNotify();
		}
	}
}
