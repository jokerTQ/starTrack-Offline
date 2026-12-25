using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.Global;
using Game.Core.Event;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Common
{
	[GameGlobal(typeof(GlobalTutorialCtrl))]
	public class GlobalTutorialCtrl : MonoBehaviour
	{
		public const int EXIT_BTN_REDUCE_DEPTH_VALUE = 3;

		public static bool FDenyAllClick;

		public static bool FAllowBattleClick;

		public List<GameObject> Clickable;

		private List<string> _outCaseTopPanel;

		private bool _isToggleChangeExitBtn;

		private int _nowTutorialDepth;

		public EventDispatcher<TutorialEvent> Event { get; private set; }

		private void Awake()
		{
			Clickable = new List<GameObject>();
			Event = new EventDispatcher<TutorialEvent>();
			InitOutCaseTopPanel();
		}

		private void Start()
		{
			Event.AddNotExistListener(1, OnTutorialToggleActive);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				Event.RemoveExistListener(1, OnTutorialToggleActive);
			}
		}

		private void InitOutCaseTopPanel()
		{
			_outCaseTopPanel = new List<string>();
			_outCaseTopPanel.Add("panel_show_npc_info");
			_outCaseTopPanel.Add("panel_reward_report");
			_outCaseTopPanel.Add("panel_main_chat");
			_outCaseTopPanel.Add("panel_utility_tutorial");
		}

		private bool CheckOutCaseTopPanel(string panelName)
		{
			if (panelName == null)
			{
				return false;
			}
			for (int i = 0; i < _outCaseTopPanel.Count; i++)
			{
				if (panelName == _outCaseTopPanel[i])
				{
					return true;
				}
			}
			return false;
		}

		private void OnTutorialToggleActive(TutorialEvent e)
		{
		}

		private void OnTutorialToggleNotActive(TutorialEvent e)
		{
		}

		public bool AllClickAble()
		{
			return Clickable == null || Clickable.Count <= 0;
		}

		public bool IsClickable(GameObject oTarget)
		{
			if (FAllowBattleClick)
			{
				return true;
			}
			if (Clickable == null && Clickable.Count <= 0)
			{
				return true;
			}
			bool flag = Clickable.Contains(oTarget);
			if (!flag && (oTarget.GetComponentInParent<PanelAvg>() != null || oTarget.GetComponentInParent<PanelTutorialSkip>() != null || oTarget.GetComponentInParent<PanelBulletin>() != null || oTarget.GetComponentInParent<PanelBulletinBeginnerReward>() != null || oTarget.GetComponentInParent<PanelBulletinLoginReward>() != null || oTarget.GetComponentInParent<PanelRewardReport>() != null))
			{
				flag = true;
			}
			return flag;
		}
	}
}
