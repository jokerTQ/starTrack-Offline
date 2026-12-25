using System;
using System.Collections.Generic;
using Game.Common;
using Game.Common.Button;
using Game.Core.Common;
using Game.Design;
using Game.Player.Airship;
using Game.Player.Expedition;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class SubContentStage : SubContentBase
	{
		private Action<R_DesignExpeditionRow> onChangeStageByTimeCB;

		[SerializeField]
		private ConfirmBtn stageBtn;

		[SerializeField]
		private ConfirmBtn rewardBtn;

		[SerializeField]
		private UILabel luckyLabel;

		[SerializeField]
		private UILabel memberTotalLvLabel;

		[SerializeField]
		private UILabel recommandLvLabel;

		[SerializeField]
		private UILabel timeLabel;

		[SerializeField]
		private UISprite rollPercentSprit;

		[SerializeField]
		private UIExploreTimePopItem[] m_TimePopList;

		[SerializeField]
		private UIGrid m_TimePopGrid;

		private Dictionary<string, R_DesignExpeditionRow> timeGroupStageRowDic = new Dictionary<string, R_DesignExpeditionRow>();

		private R_DesignExpeditionRow curStageRow;

		private List<string> curRoleUIDs;

		private float oriPercentSpriteWidth;

		public R_DesignExpeditionRow CurStageRow => curStageRow;

		public List<string> CurRoleUIDs
		{
			get
			{
				return curRoleUIDs;
			}
			set
			{
				curRoleUIDs = value;
				SetMemberTotalLvLabel();
			}
		}

		public void Init()
		{
			oriPercentSpriteWidth = rollPercentSprit.width;
			stageBtn.Init();
			stageBtn.EnableChangeLabelColor = false;
			rewardBtn.Init();
			for (int i = 0; i < m_TimePopList.Length; i++)
			{
				m_TimePopList[i].OnClick = CbOnTimePopListChanged;
			}
		}

		public void CaculateLuckyValue()
		{
			if (curStageRow.IsAvailable())
			{
				float num = SingletonBase<PlayerExpedition>.Instance.GetLuckByUIDList(curStageRow.Id, CurRoleUIDs);
				luckyLabel.text = num.ToString();
				SetMemberTotalLvLabel();
				float num2 = 1f;
				rollPercentSprit.width = (int)(num / num2 * oriPercentSpriteWidth);
			}
		}

		private void SetMemberTotalLvLabel()
		{
			List<RoleData> list = new List<RoleData>();
			for (int i = 0; i < CurRoleUIDs.Count; i++)
			{
				list.Add(SingletonBase<PlayerRole>.Instance.GetRole(CurRoleUIDs[i]));
			}
			memberTotalLvLabel.text = RoleUtil.GetTeamScore(list).ToString();
		}

		public void AddOnClickStageBtnCB(Action callback)
		{
			stageBtn.AddOnClickBtnCB(callback);
		}

		public void AddOnClickRewardBtnCB(Action callback)
		{
			rewardBtn.AddOnClickBtnCB(callback);
		}

		public void AddOnChangeStageByTimeCB(Action<R_DesignExpeditionRow> callback)
		{
			onChangeStageByTimeCB = (Action<R_DesignExpeditionRow>)Delegate.Combine(onChangeStageByTimeCB, callback);
		}

		public void SetEnableChangeStage(bool enabelState)
		{
			stageBtn.IsEnable = enabelState;
			for (int i = 0; i < m_TimePopList.Length; i++)
			{
				m_TimePopList[i].Enabled = enabelState;
			}
		}

		public void OnChangeStage(R_DesignExpeditionRow stageRow)
		{
			rewardBtn.IsEnable = stageRow.IsAvailable();
			if (!stageRow.IsAvailable())
			{
				ClearTimeData();
				SetEnableChangeStage(enabelState: false);
				return;
			}
			curStageRow = stageRow;
			stageBtn.SetLabelText(0, CommonUtil.GetText(stageRow.NameID));
			recommandLvLabel.text = stageRow.SectionLV.ToString();
			ClearTimeData();
			List<int> list = R_DesignExpeditionForm.SectionMap[stageRow.SectionID];
			for (int i = 0; i < list.Count; i++)
			{
				if (!RTDesignUtil.ExpeditionForm.HasRow(list[i]))
				{
					Log.Warn("RTDesignUtil.ExpeditionForm.HasRow = false. ID : " + list[i]);
					continue;
				}
				R_DesignExpeditionRow row = RTDesignUtil.ExpeditionForm.GetRow(list[i]);
				if (SingletonBase<PlayerAirship>.Instance.ShipRank >= row.LockCabinLv)
				{
					string timeStringFromSeconds = UICabinUtil.GetTimeStringFromSeconds(row.CostTime * 60);
					if (!timeGroupStageRowDic.ContainsKey(timeStringFromSeconds))
					{
						timeGroupStageRowDic.Add(timeStringFromSeconds, row);
						m_TimePopList[i].AddTime(timeStringFromSeconds);
					}
					else
					{
						Log.Warn("timeGroupStageRowDic.ContainsKey. " + timeStringFromSeconds);
						m_TimePopList[i].SetActive(active: false);
					}
				}
			}
			timeLabel.text = UICabinUtil.GetTimeStringFromSeconds(stageRow.CostTime * 60);
			m_TimePopGrid.Reposition();
		}

		private void ClearTimeData()
		{
			timeLabel.text = "--:--:--";
			for (int i = 0; i < m_TimePopList.Length; i++)
			{
				m_TimePopList[i].SetActive(active: false);
			}
			timeGroupStageRowDic.Clear();
		}

		private void CbOnTimePopListChanged(GameObject go)
		{
			UIExploreTimePopItem component = go.GetComponent<UIExploreTimePopItem>();
			if (component == null)
			{
				return;
			}
			string value = component.Value;
			timeLabel.text = value;
			if (!timeGroupStageRowDic.ContainsKey(value))
			{
				Log.Warn("timeGroupStageRowDic.ContainsKey = false. Key : " + value);
				return;
			}
			curStageRow = timeGroupStageRowDic[value];
			CaculateLuckyValue();
			if (onChangeStageByTimeCB != null)
			{
				onChangeStageByTimeCB(curStageRow);
			}
		}
	}
}
