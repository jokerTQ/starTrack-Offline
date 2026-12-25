using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Player.Gm;
using Game.Player.Trigger;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Gui.Component.Common
{
	public sealed class TriggerTogglable : MonoBehaviour
	{
		public enum ToggleCondition
		{
			AnyPassed,
			AllPassed
		}

		public enum ToggleTargetType
		{
			GameObject,
			Button
		}

		private const string _GM_TRIGGER_TOGGLE_CMD = "trigger";

		private const string _GM_TRIGGER_TOGGLE_SUB_CMD = "toggle";

		[SerializeField]
		private int[] _triggerIds = new int[0];

		[FormerlySerializedAs("_toggleType")]
		[SerializeField]
		private ToggleCondition _toggleCondition = ToggleCondition.AllPassed;

		[SerializeField]
		private bool _toggleInverted;

		[FormerlySerializedAs("_toggleTarget")]
		[SerializeField]
		private ToggleTargetType _toggleTargetType;

		[SerializeField]
		private GameObject[] _toggleTargets = new GameObject[0];

		[SerializeField]
		private bool _toggleByGmCmd;

		private GameObject[] _togglableGameObjects;

		private UIButton[] _togglableButtons;

		private GlobalTutorialCtrl _tutorialCtrl;

		private bool _isOnTutorial;

		private bool _mbReCheckOnEnable;

		private int _miActId;

		private List<int> _mtLogTmp;

		private int[] _mAryTutorialQIds;

		public Action<bool> OnToggleFinished { get; set; }

		public int[] TriggerIds => _triggerIds;

		private bool ToggleByGmCmd => _toggleByGmCmd;

		private GameObject[] TogglableGameObjects
		{
			get
			{
				if (_togglableGameObjects == null)
				{
					List<GameObject> list = new List<GameObject>();
					if (_toggleTargets.Length == 0)
					{
						list.Add(base.gameObject);
					}
					else
					{
						for (int i = 0; i < _toggleTargets.Length; i++)
						{
							GameObject gameObject = _toggleTargets[i];
							if (gameObject != null)
							{
								list.Add(gameObject);
							}
						}
					}
					_togglableGameObjects = list.ToArray();
				}
				return _togglableGameObjects;
			}
		}

		private UIButton[] TogglableButtons
		{
			get
			{
				if (_togglableButtons == null)
				{
					List<UIButton> list = new List<UIButton>();
					for (int i = 0; i < TogglableGameObjects.Length; i++)
					{
						UIButton component = TogglableGameObjects[i].GetComponent<UIButton>();
						if (component != null)
						{
							list.Add(component);
						}
					}
					_togglableButtons = list.ToArray();
				}
				return _togglableButtons;
			}
		}

		private bool IsTutorialQuestTrigger => _mAryTutorialQIds != null && _mAryTutorialQIds.Length > 0;

		private void subLogContinuous(int iTrigId)
		{
			if (BR.GDeveLogTrigger)
			{
				int num = TriggerUtil.OutputMaxHistroyContinuousCheck();
				if (num > 2)
				{
					Debug.Log(iTrigId + " 引發遞迴" + num + "層Trigger條件檢查", this);
				}
			}
		}

		private void ClearOnceTutorialRec()
		{
			_mAryTutorialQIds = null;
		}

		private void CheckTutorial(int triggerId, bool bForceChk = false)
		{
			if ((!_isOnTutorial || bForceChk) && triggerId >= 90001 && triggerId <= 96000)
			{
				_isOnTutorial = true;
			}
		}

		public bool CheckTriggers(bool bRecTutorial = false)
		{
			bRecTutorial = bRecTutorial && _toggleTargetType == ToggleTargetType.GameObject;
			bool flag = false;
			if (BR.GDeveLogTrigger)
			{
				if (_mtLogTmp == null)
				{
					_mtLogTmp = new List<int>();
				}
				_mtLogTmp.Clear();
			}
			for (int i = 0; i < _triggerIds.Length; i++)
			{
				int num = _triggerIds[i];
				flag = TriggerUtil.CheckAllConditions(num, bRecTutorial);
				subLogContinuous(num);
				if (BR.GDeveLogTrigger)
				{
					_mtLogTmp.Add(num);
				}
				if (_toggleCondition == ToggleCondition.AnyPassed)
				{
					if (flag)
					{
						_miActId = num;
						CheckTutorial(num, bForceChk: true);
						break;
					}
				}
				else if (_toggleCondition == ToggleCondition.AllPassed)
				{
					if (!flag)
					{
						break;
					}
					CheckTutorial(num);
				}
			}
			if (bRecTutorial)
			{
				TriggerUtil.OutputTutorialQuestIds(out _mAryTutorialQIds);
			}
			if (BR.GDeveLogTrigger && _mtLogTmp.Count > 5)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(base.name).Append(" TriggerTogglable 共遍歷檢查了 ").Append(_mtLogTmp.Count)
					.Append(" 項條件:");
				for (int j = 0; j < _mtLogTmp.Count; j++)
				{
					stringBuilder.Append(_mtLogTmp[j]);
					if (j < _mtLogTmp.Count - 1)
					{
						stringBuilder.Append(",");
					}
				}
				Debug.Log(stringBuilder, this);
			}
			return flag;
		}

		internal void SetOnEnableCheck(bool bVal)
		{
			if (_mbReCheckOnEnable != bVal)
			{
				_mbReCheckOnEnable = bVal;
			}
		}

		private void Awake()
		{
			SingletonBase<PlayerTrigger>.Instance.Event.AddNotExistListener(3, OnConditionChangedEvent);
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(255, OnClientGmCmdEvent);
		}

		private void Start()
		{
			_tutorialCtrl = BR.GGameRuntime.GetGlobalComponent<GlobalTutorialCtrl>();
			CheckThenToggle();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				OnToggleFinished = null;
				SingletonBase<PlayerTrigger>.Instance.Event.RemoveExistListener(3, OnConditionChangedEvent);
				SingletonBase<PlayerGm>.Instance.Event.RemoveExistListener(255, OnClientGmCmdEvent);
			}
		}

		private void OnEnable()
		{
			if (_mbReCheckOnEnable)
			{
				CheckThenToggle();
			}
		}

		private void SetCommExitButton(bool active)
		{
			if (_isOnTutorial)
			{
				if (_tutorialCtrl == null)
				{
					_tutorialCtrl = BR.GGameRuntime.GetGlobalComponent<GlobalTutorialCtrl>();
				}
				if (active && _toggleTargets != null)
				{
					_tutorialCtrl.Event.Dispatch(1, new TutorialEvent(_toggleTargets));
				}
			}
		}

		private void CheckThenToggle()
		{
			if (BR.GRTDesignMgr.HasForm<R_DesignTriggerForm>())
			{
				Toggle(CheckTriggers(bRecTutorial: true));
			}
		}

		private void Toggle(bool active)
		{
			if (_toggleInverted)
			{
				active = !active;
			}
			switch (_toggleTargetType)
			{
			case ToggleTargetType.Button:
				ToggleButtons(active);
				break;
			case ToggleTargetType.GameObject:
				if (active && !_toggleInverted && _toggleCondition == ToggleCondition.AnyPassed)
				{
					if (IsTutorialQuestTrigger)
					{
						BR.GTutorialHnd.NotifySkipPanel(_mAryTutorialQIds);
						if (BR.GDeveLogTrigger && BR.GDeveLogQuest)
						{
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.Append("新手教學任務(通過 ").Append(_toggleCondition.ToString()).Append(" 判定):");
							for (int i = 0; i < _mAryTutorialQIds.Length; i++)
							{
								stringBuilder.Append(_mAryTutorialQIds[i]);
								if (i < _mAryTutorialQIds.Length - 1)
								{
									stringBuilder.Append(",");
								}
							}
							Debug.Log(stringBuilder, this);
						}
					}
					if (BR.GDeveLogTrigger)
					{
						for (int j = 0; j < TogglableGameObjects.Length; j++)
						{
							if ((bool)TogglableGameObjects[j])
							{
								Debug.Log(base.name + " Trigger ID = " + _miActId + " 檢查通過，啟用物件 " + TogglableGameObjects[j].name, TogglableGameObjects[j]);
							}
						}
					}
				}
				SetCommExitButton(active);
				ToggleGameObjects(active);
				break;
			}
			OnToggleFinished.SafeInvoke(active);
			ClearOnceTutorialRec();
		}

		private void ToggleGameObjects(bool active)
		{
			for (int i = 0; i < TogglableGameObjects.Length; i++)
			{
				ToggleGameObject(TogglableGameObjects[i], active);
			}
		}

		private void ToggleGameObject(GameObject go, bool active)
		{
			if (!go.IsDestroyed() && (!active || !go.activeSelf) && (active || go.activeSelf))
			{
				go.SetGoActive(active);
			}
		}

		private void ToggleButtons(bool active)
		{
			for (int i = 0; i < TogglableButtons.Length; i++)
			{
				ToggleButton(TogglableButtons[i], active);
			}
		}

		private void ToggleButton(UIButton button, bool active)
		{
			if (!(button == null))
			{
				button.isEnabled = active;
			}
		}

		private void OnConditionChangedEvent(TriggerEvent e)
		{
			CheckThenToggle();
		}

		private void OnClientGmCmdEvent(GmEvent e)
		{
			if (!ToggleByGmCmd)
			{
				return;
			}
			ClientGmCmdExecEventArgs clientGmCmdExecEventArgs = (ClientGmCmdExecEventArgs)e.EventArgs;
			if (clientGmCmdExecEventArgs.Cmd.Equals("trigger") && clientGmCmdExecEventArgs.Inputs.Count >= 2)
			{
				string text = clientGmCmdExecEventArgs.Inputs[0];
				if (text.Equals("toggle"))
				{
					bool flag = Convert.ToBoolean(Convert.ToInt32(clientGmCmdExecEventArgs.Inputs[1]));
					Toggle(flag);
				}
			}
		}
	}
}
