using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Expedition;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.ExpeditionReport
{
	public class UIExpeditReportBook : UIExpeditSubUIBase
	{
		private UITweener[] contentDisplayTweeners;

		[SerializeField]
		private UILabel stageNameLabel;

		[SerializeField]
		private UILabel partyLvLabel;

		[SerializeField]
		private UILabel luckyBuffLabel;

		[SerializeField]
		private UILabel missionCompelteLabel;

		[SerializeField]
		private UILabel playerExpLabel;

		[SerializeField]
		private UIResultStamp uiResultStamp;

		[SerializeField]
		private UIChaIcon[] uiChaIcons;

		public void Init()
		{
			InitBase();
			for (int i = 0; i < uiChaIcons.Length; i++)
			{
				uiChaIcons[i].Init();
			}
			List<UITweener> list = new List<UITweener>();
			UITweener[] componentsInChildren = base.gameObject.GetComponentsInChildren<UITweener>(includeInactive: true);
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (componentsInChildren[j].tweenGroup == 51)
				{
					list.Add(componentsInChildren[j]);
				}
			}
			contentDisplayTweeners = list.ToArray();
		}

		public override void Show()
		{
			base.Show();
			for (int i = 0; i < contentDisplayTweeners.Length; i++)
			{
				contentDisplayTweeners[i].ResetToBeginning();
				contentDisplayTweeners[i].PlayForward();
			}
		}

		public void SetContent(ExpeditionGetEventArgs expeditionArgs)
		{
			if (expeditionArgs == null)
			{
				Log.Warn("expeditionArgs == null");
				return;
			}
			partyLvLabel.text = expeditionArgs.LV.ToString();
			missionCompelteLabel.text = expeditionArgs.CRate.ToString();
			playerExpLabel.text = expeditionArgs.EXP.ToString();
			int num = 0;
			for (int i = 0; i < expeditionArgs.RewardDatas.Count; i += 2)
			{
				if (expeditionArgs.RewardDatas[i] != 0)
				{
					num++;
				}
			}
			uiResultStamp.ShowStamp(num);
			if (expeditionArgs.SuccessMode == 0)
			{
				luckyBuffLabel.text = "0";
			}
			else
			{
				luckyBuffLabel.text = "50";
			}
			if (SingletonBase<PlayerExpedition>.Instance.Tasks.ContainsKey(expeditionArgs.SID))
			{
				Expedition expedition = SingletonBase<PlayerExpedition>.Instance.Tasks[expeditionArgs.SID];
				int num2 = 0;
				using (Dictionary<string, bool>.KeyCollection.Enumerator enumerator = expedition.members.Keys.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(enumerator.Current);
						if (num2 < uiChaIcons.Length)
						{
							uiChaIcons[num2].SetValue(role, expeditionArgs);
							num2++;
						}
					}
				}
				if (num2 < uiChaIcons.Length)
				{
					for (int j = num2; j < uiChaIcons.Length; j++)
					{
						uiChaIcons[j].Hide();
					}
				}
			}
			int eID = (int)expeditionArgs.EID;
			if (!RTDesignUtil.ExpeditionForm.HasRow(eID))
			{
				Log.Warn("designExpeditionForm.HasRow = false. ID : " + eID);
				return;
			}
			R_DesignExpeditionRow row = RTDesignUtil.ExpeditionForm.GetRow(eID);
			stageNameLabel.text = CommonUtil.GetText(row.NameID);
		}
	}
}
