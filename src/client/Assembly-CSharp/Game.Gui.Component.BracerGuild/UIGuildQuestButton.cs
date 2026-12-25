using System.Collections.Generic;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.RewardReport;
using Game.Gui.Panel;
using Game.Player.Backpack;
using Game.Player.Quest;
using Game.Player.Role;
using Game.Player.Trigger.Action;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIGuildQuestButton : MonoBehaviour
	{
		[SerializeField]
		private PanelDelegation _panelDelegation;

		[SerializeField]
		private GameObject _buttonToLeave;

		[SerializeField]
		private UIButton _buttonGiveUp;

		[SerializeField]
		private UIButton _buttonToUndertake;

		[SerializeField]
		private UIButton _buttonReturn;

		[SerializeField]
		private UIPlayTween _stampAccept;

		[SerializeField]
		private UIPlayTween _stampComplete;

		[SerializeField]
		private UIPlayTween _stampGiveUP;

		private int _questID;

		private void Awake()
		{
			_panelDelegation = GetComponentInParent<PanelDelegation>();
			_buttonGiveUp.GetComponent<UIClickDelegate>().DoLeftClick = DoButtonGiveUp;
			_buttonToUndertake.GetComponent<UIClickDelegate>().DoLeftClick = DoButtonToUndertake;
			_buttonReturn.GetComponent<UIClickDelegate>().DoLeftClick = DoButtonReturn;
			_buttonToLeave.GetComponent<UIClickDelegate>().DoLeftClick = DoButtonToLeave;
		}

		private void OnEnable()
		{
			HideButton();
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnBackpackChanged);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(20, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(17, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(32, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(34, OnQuestStatusChange);
			SingletonBase<PlayerQuest>.Instance.Event.AddNotExistListener(18, OnQuestStatusChange);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnBackpackChanged);
				SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(20, OnQuestStatusChange);
				SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(17, OnQuestStatusChange);
				SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(32, OnQuestStatusChange);
				SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(34, OnQuestStatusChange);
				SingletonBase<PlayerQuest>.Instance.Event.RemoveExistListener(18, OnQuestStatusChange);
			}
		}

		public void ChangeButtonDeploy(int questID)
		{
			_questID = questID;
			switch (QuestUtil.GetStatus(questID))
			{
			case QuestStatus.Startable:
				_buttonGiveUp.gameObject.SetGoActive(bActive: true);
				_buttonGiveUp.isEnabled = false;
				_buttonToUndertake.gameObject.SetGoActive(bActive: true);
				_buttonToUndertake.isEnabled = true;
				_buttonReturn.gameObject.SetGoActive(bActive: false);
				break;
			case QuestStatus.Pending:
			{
				Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(questID);
				if (quest.AllStepsCompleted)
				{
					_buttonGiveUp.gameObject.SetGoActive(bActive: false);
					_buttonToUndertake.gameObject.SetGoActive(bActive: false);
					_buttonReturn.gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_buttonGiveUp.gameObject.SetGoActive(bActive: false);
					_buttonGiveUp.isEnabled = true;
					_buttonToUndertake.gameObject.SetGoActive(bActive: false);
					_buttonToUndertake.isEnabled = false;
					_buttonReturn.gameObject.SetGoActive(bActive: false);
				}
				break;
			}
			case QuestStatus.Failed:
				_buttonGiveUp.gameObject.SetGoActive(bActive: true);
				_buttonGiveUp.isEnabled = true;
				_buttonToUndertake.gameObject.SetGoActive(bActive: true);
				_buttonToUndertake.isEnabled = false;
				_buttonReturn.gameObject.SetGoActive(bActive: false);
				break;
			case QuestStatus.Completed:
				_buttonGiveUp.gameObject.SetGoActive(bActive: false);
				_buttonToUndertake.gameObject.SetGoActive(bActive: false);
				_buttonReturn.gameObject.SetGoActive(bActive: false);
				break;
			case QuestStatus.Unstartable:
				HideButton();
				break;
			}
		}

		public void HideButton()
		{
			_buttonGiveUp.gameObject.SetGoActive(bActive: false);
			_buttonToUndertake.gameObject.SetGoActive(bActive: false);
			_buttonReturn.gameObject.SetGoActive(bActive: false);
			HideAllStamp();
		}

		public void HideAllStamp()
		{
			_stampAccept.gameObject.SetGoActive(bActive: false);
			_stampComplete.gameObject.SetGoActive(bActive: false);
			_stampGiveUP.gameObject.SetGoActive(bActive: false);
		}

		public void ReturnQuestAfterConfirming()
		{
			_panelDelegation.BulletinQuestCtrl.Reorganization();
		}

		public void OnGiveUpTweenUse()
		{
			PlayListTween(forward: false, "GiveUpTweenUse");
		}

		public void OnToUndertakeTweenUse()
		{
			PlayListTween(forward: false, "ToUndertakeTweenUse");
		}

		public void OnReturnTweenUse()
		{
			PlayListTween(forward: false, "ReturnTweenUse");
		}

		public void GiveUpTweenUse()
		{
			ReturnQuestAfterConfirming();
			PlayStamp();
		}

		public void ReturnTweenUse()
		{
			if (RTDesignUtil.QuestForm.HasRow(_questID))
			{
				R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(_questID);
				RewardUtil.ShowQuestRewardContent(_questID, row.Name, ReportType.Delegation, ReturnQuestAfterConfirming);
			}
		}

		private void DoButtonToLeave()
		{
		}

		private void DoButtonGiveUp()
		{
			Timing.RunCoroutine(GiveUpQuest());
		}

		private void DoButtonToUndertake()
		{
			Timing.RunCoroutine(ToUndertakeQuest());
		}

		private void DoButtonReturn()
		{
			if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull() && !SingletonBase<PlayerRole>.Instance.IsRoleOverflow(showMsg: true))
			{
				ReturnTweenUse();
				Timing.RunCoroutine(ReturnQuest());
			}
		}

		private IEnumerator<float> GiveUpQuest()
		{
			PanelDelegation delegation = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
			AsyncOpBase ops = SingletonBase<PlayerQuest>.Instance.SendAbortCmd(_questID, 0f);
			while (!ops.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (ops.Error != null)
			{
			}
			_stampGiveUP.gameObject.SetGoActive(bActive: false);
			delegation.BulletinQuestContent.SetBulletinQuestContent(_questID);
		}

		private IEnumerator<float> ToUndertakeQuest()
		{
			AsyncOpBase ops = SingletonBase<PlayerQuest>.Instance.SendStartCmd(_questID, 0f);
			while (!ops.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (ops.Error != null)
			{
			}
			_stampAccept.gameObject.SetGoActive(bActive: true);
			_stampAccept.Play(forward: true);
		}

		private IEnumerator<float> ReturnQuest()
		{
			AsyncOpBase ops = SingletonBase<PlayerQuest>.Instance.SendCompleteCmd(_questID, 0f);
			while (!ops.IsDone)
			{
				yield return Timing.WaitForOneFrame;
			}
			if (ops.Error != null)
			{
			}
			_stampAccept.gameObject.SetGoActive(bActive: false);
			_stampComplete.gameObject.SetGoActive(bActive: true);
			_stampComplete.Play(forward: true);
		}

		private bool HasAnyItemInReward(int questID)
		{
			if (!QuestUtil.QuestOnRewardHasAnyAction(questID))
			{
				return false;
			}
			ITriggerAction[] actionsOnReward = QuestUtil.GetActionsOnReward(questID, 8208);
			if (actionsOnReward != null && actionsOnReward.Length > 0)
			{
				for (int i = 0; i < actionsOnReward.Length; i++)
				{
					ModifyItemAction modifyItemAction = actionsOnReward[i] as ModifyItemAction;
					if (modifyItemAction.Val > 0)
					{
						return true;
					}
				}
			}
			ITriggerAction[] actionsOnReward2 = QuestUtil.GetActionsOnReward(questID, 8209);
			if (actionsOnReward2 != null && actionsOnReward2.Length > 0)
			{
				for (int j = 0; j < actionsOnReward2.Length; j++)
				{
					OpenGiftboxAction openGiftboxAction = actionsOnReward2[j] as OpenGiftboxAction;
					int id = openGiftboxAction.Id;
					if (!RTDesignUtil.GiftboxForm.HasRow(id))
					{
						continue;
					}
					R_DesignGiftboxRow row = RTDesignUtil.GiftboxForm.GetRow(id);
					if (row.Items.Count > 0)
					{
						return true;
					}
					for (int k = 0; k < row.Drops.Count; k++)
					{
						int iRowId = row.Drops[k];
						if (RTDesignUtil.ItemDropForm.HasRow(iRowId) && RTDesignUtil.ItemDropForm.GetRow(iRowId).Items.Count > 0)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		private bool HasAnyRoleInReward(int questID)
		{
			if (!QuestUtil.QuestOnRewardHasAnyAction(questID))
			{
				return false;
			}
			if (QuestUtil.OnRewardHasAction(questID, 8352))
			{
				return true;
			}
			ITriggerAction[] actionsOnReward = QuestUtil.GetActionsOnReward(questID, 8209);
			if (actionsOnReward != null && actionsOnReward.Length > 0)
			{
				for (int i = 0; i < actionsOnReward.Length; i++)
				{
					OpenGiftboxAction openGiftboxAction = actionsOnReward[i] as OpenGiftboxAction;
					int id = openGiftboxAction.Id;
					if (!RTDesignUtil.GiftboxForm.HasRow(id))
					{
						continue;
					}
					R_DesignGiftboxRow row = RTDesignUtil.GiftboxForm.GetRow(id);
					if (row.Roles.Count > 0)
					{
						return true;
					}
					for (int j = 0; j < row.Drops.Count; j++)
					{
						int iRowId = row.Drops[j];
						if (RTDesignUtil.ItemDropForm.HasRow(iRowId) && RTDesignUtil.ItemDropForm.GetRow(iRowId).Roles.Count > 0)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		private void OnQuestStatusChange(QuestEvent evt)
		{
			_panelDelegation.BulletinQuestCtrl.Reorganization();
			ChangeButtonDeploy(_questID);
		}

		private void OnBackpackChanged(BackpackEvent evt)
		{
			_panelDelegation.BulletinQuestCtrl.Reorganization();
			_panelDelegation.BulletinQuestContent.SetBulletinQuestContent(_questID);
			ChangeButtonDeploy(_questID);
		}

		private void PlayStamp()
		{
			_panelDelegation.BulletinQuestContent.ContentSliderHoming();
			PlayListTween(forward: true, string.Empty);
		}

		private void PlayListTween(bool forward, string methodName)
		{
			UIPlayTween playTween = _panelDelegation.BulletinQuestCtrl.playTween;
			if (!forward)
			{
				playTween.onFinished.Add(new EventDelegate(this, methodName));
				playTween.Play(forward: false);
			}
			else
			{
				playTween.Play(forward: true);
				playTween.onFinished.RemoveAt(playTween.onFinished.Count - 1);
			}
		}
	}
}
