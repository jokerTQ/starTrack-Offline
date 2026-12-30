using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Utility;
using TitanStack;
using UnityEngine;

namespace Game.Player.Quest
{
	public class CTutorialTriggerQuestHnd : MonoBehaviour
	{
		[Flags]
		[ComVisible(false)]
		private enum E_HndState
		{
			None = 0,
			DesignSkipRead = 1,
			PlayerQuestSync = 2,
			SkipPanelGot = 4,
			TQPMerged = 8,
			HndReady = 0xF
		}

		private const string c_skip_btn_path_name = "Skip/Button_Complete";

		private const string c_step_split = "____";

		private static CTutorialTriggerQuestHnd _inst;

		private UIPanel _mcSkipPnl;

		private E_HndState _meHndState;

		private List<int> _mLstSendTriggerIds;

		private Dictionary<int, int[]> _mtNeedSkipMap;

		private List<int> _mtWatchingCompleteQuestLst;

		internal static CTutorialTriggerQuestHnd Instance
		{
			get
			{
				if (!_inst && (bool)BR.GRTDesignMgr)
				{
					_inst = BR.GRTDesignMgr.gameObject.GetComponent<CTutorialTriggerQuestHnd>();
					if (!_inst)
					{
						_inst = BR.GRTDesignMgr.gameObject.AddComponent<CTutorialTriggerQuestHnd>();
					}
				}
				return _inst;
			}
		}

		public static CTutorialTriggerQuestHnd FInstanced => _inst;

		private int CompleteState(E_HndState eState)
		{
			_meHndState |= eState;
			if (BR.GDeveLogTrigger && _meHndState == E_HndState.HndReady)
			{
				Debug.Log("全部新手教學略過所需條件都已備妥", this);
			}
			return (int)_meHndState;
		}

		private void Awake()
		{
			if (RTDesignUtil.TutorialQuestSkip.IsReadComplete)
			{
				CompleteState(E_HndState.DesignSkipRead);
				PrepairQuestsSkipTriggers();
			}
		}

		private void OnDestroy()
		{
			if (_mtNeedSkipMap != null)
			{
				_mtNeedSkipMap.Clear();
				_mtNeedSkipMap = null;
			}
			if (_mLstSendTriggerIds != null)
			{
				_mLstSendTriggerIds.Clear();
				_mLstSendTriggerIds = null;
			}
		}

		private void PrepairQuestsSkipTriggers()
		{
			_mtNeedSkipMap = new Dictionary<int, int[]>(RTDesignUtil.TutorialQuestSkip.NeedSkipMap);
			if (_mtNeedSkipMap == null || _mtNeedSkipMap.Count <= 0)
			{
				return;
			}
			Dictionary<int, List<string>> dictionary = new Dictionary<int, List<string>>(_mtNeedSkipMap.Count);
			foreach (int key in _mtNeedSkipMap.Keys)
			{
				R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(key);
				if (!row.IsAvailable() && BR.GDeveLog)
				{
					Debug.LogWarning("注意! TutorialSkipQuestIds內存在無效的新手任務ID!" + key);
				}
				else
				{
					dictionary[key] = new List<string>(row.StepCount);
				}
			}
			foreach (R_DesignTriggerRow value2 in RTDesignUtil.TriggerForm.Rows.Values)
			{
				if (value2 == null || !value2.QuestEnabled)
				{
					continue;
				}
				int questId = value2.QuestId;
				if (_mtNeedSkipMap.ContainsKey(questId) && value2.ClientTriggerable)
				{
					if (value2.QuestAtype == 3)
					{
						dictionary[questId].Add(value2.QuestStep.ToString("D2") + "____" + value2.Id);
					}
					else if (value2.QuestAtype == 1 || value2.QuestAtype == 5)
					{
						dictionary[questId].Add((dictionary[questId].Capacity + 1).ToString("D2") + "____" + value2.Id);
					}
				}
			}
			if (dictionary.Count > 0)
			{
				using (Dictionary<int, List<string>>.Enumerator enumerator3 = dictionary.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						int current = enumerator3.Current.Key;
						List<string> value = enumerator3.Current.Value;
						if (value != null && value.Count > 0)
						{
							value.Sort();
						}
						try
						{
							_mtNeedSkipMap[current] = new int[value.Count];
							for (int i = 0; i < value.Count; i++)
							{
								string strText = value[i];
								GlobalFunc.CutStrBeforeKey(ref strText, "____");
								_mtNeedSkipMap[current][i] = int.Parse(strText);
							}
							value.Clear();
						}
						catch (Exception message)
						{
							Debug.LogError(message, this);
						}
					}
				}
				dictionary.Clear();
			}
			CompleteState(E_HndState.TQPMerged);
		}

		private void OnGotPanelCb(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (!resObj)
			{
				return;
			}
			_mcSkipPnl = resObj.gameObject.GetComponent<UIPanel>();
			if ((bool)_mcSkipPnl)
			{
				UIButton childComponent = GlobalFunc.GetChildComponent<UIButton>(resObj.gameObject, "Skip/Button_Complete");
				if (childComponent != null)
				{
					childComponent.onClick.Clear();
					childComponent.onClick.Add(new EventDelegate(OnBtnClick));
				}
				CompleteState(E_HndState.SkipPanelGot);
				// The panel is launched on every quest sync; it must stay hidden until a tutorial
				// trigger actually watches a live quest (NotifySkipPanel turns it back on).
				if (_mtWatchingCompleteQuestLst != null && _mtWatchingCompleteQuestLst.Count > 0)
				{
					_mcSkipPnl.depth = BR.GCorePanelMgr.GetGroupMaxDepth(0);
				}
				GlobalFunc.SetGOActive(_mcSkipPnl,
					_mtWatchingCompleteQuestLst != null && _mtWatchingCompleteQuestLst.Count > 0);
			}
		}

		public void OnInGameLaunchPanel()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_tutoriaSkip", PanelAnchor.Center, OnGotPanelCb, PanelControlOption.DontDo);
		}

		public void OnBtnClick()
		{
			GlobalFunc.SetGOActive(_mcSkipPnl, bActive: false);
			if (_mLstSendTriggerIds != null && _mLstSendTriggerIds.Count > 0)
			{
				List<uint> list = new List<uint>(_mLstSendTriggerIds.Count);
				for (int i = 0; i < _mLstSendTriggerIds.Count; i++)
				{
					list.Add((uint)_mLstSendTriggerIds[i]);
				}
				_mLstSendTriggerIds.Clear();
				ServerRpc.PlayerTriggerServerCmd(257u, list);
			}
		}

		public void NotifySkipPanel(int[] aryQuestIds)
		{
			if (_mtNeedSkipMap == null || _mtNeedSkipMap.Count <= 0)
			{
				return;
			}
			if (aryQuestIds == null || aryQuestIds.Length <= 0)
			{
				if (_mtWatchingCompleteQuestLst != null)
				{
					_mtWatchingCompleteQuestLst.Clear();
				}
				if (_mLstSendTriggerIds != null)
				{
					_mLstSendTriggerIds.Clear();
				}
				if ((bool)_mcSkipPnl)
				{
					GlobalFunc.SetGOActive(_mcSkipPnl, bActive: false);
				}
				return;
			}
			Dictionary<int, int[]> questGroupMap = RTDesignUtil.TutorialQuestSkip.QuestGroupMap;
			List<int> list = new List<int>(aryQuestIds);
			if (questGroupMap != null && questGroupMap.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (!questGroupMap.ContainsKey(list[i]))
					{
						continue;
					}
					int[] array = questGroupMap[list[i]];
					for (int j = 0; j < array.Length; j++)
					{
						if (!list.Contains(array[j]))
						{
							list.Add(array[j]);
						}
					}
				}
			}
			if (_mtWatchingCompleteQuestLst == null)
			{
				_mtWatchingCompleteQuestLst = new List<int>();
			}
			for (int k = 0; k < list.Count; k++)
			{
				int num = list[k];
				if (_mtNeedSkipMap.ContainsKey(num))
				{
					Quest quest = SingletonBase<PlayerQuest>.FInstanced.GetQuest(num, bThrowErr: false);
					// A quest the server never gave this save does not exist to be skipped; treating
					// it as pending lit the skip button in scenes with no live tutorial at all.
					if (quest != null && !quest.QuestFinished && !_mtWatchingCompleteQuestLst.Contains(list[k]))
					{
						_mtWatchingCompleteQuestLst.Add(list[k]);
					}
				}
			}
			if (_mtWatchingCompleteQuestLst.Count <= 0)
			{
				if (_mLstSendTriggerIds != null)
				{
					_mLstSendTriggerIds.Clear();
				}
				if ((bool)_mcSkipPnl)
				{
					GlobalFunc.SetGOActive(_mcSkipPnl, bActive: false);
				}
				return;
			}
			if (_mLstSendTriggerIds == null)
			{
				_mLstSendTriggerIds = new List<int>();
			}
			for (int l = 0; l < _mtWatchingCompleteQuestLst.Count; l++)
			{
				int[] array2 = _mtNeedSkipMap[_mtWatchingCompleteQuestLst[l]];
				if (array2 == null || array2.Length <= 0)
				{
					continue;
				}
				for (int m = 0; m < array2.Length; m++)
				{
					if (!_mLstSendTriggerIds.Contains(array2[m]))
					{
						_mLstSendTriggerIds.Add(array2[m]);
					}
				}
			}
			if (!(bool)_mcSkipPnl)
			{
				return;
			}
			_mcSkipPnl.depth = BR.GCorePanelMgr.GetGroupMaxDepth(0);
			GlobalFunc.SetGOActive(_mcSkipPnl, bActive: true);
		}

		public void OnPlayerQuestComplete(int iQId)
		{
			if (_mtWatchingCompleteQuestLst != null && _mtWatchingCompleteQuestLst.Count > 0 && _mtWatchingCompleteQuestLst.Contains(iQId))
			{
				_mtWatchingCompleteQuestLst.Remove(iQId);
				GlobalFunc.SetGOActive(_mcSkipPnl, _mtWatchingCompleteQuestLst.Count > 0);
			}
		}

		public bool IsBtnClickable()
		{
			return (bool)_mcSkipPnl && _mcSkipPnl.isActiveAndEnabled;
		}
	}
}
