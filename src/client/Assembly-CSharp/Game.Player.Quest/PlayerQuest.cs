using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Defines;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Design;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using Game.Player.Common;
using Game.Player.RoleShop;
using Game.Player.Trigger;
using Newtonsoft.Json;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Quest
{
	public sealed class PlayerQuest : PlayerBase<PlayerQuest>
	{
		public class DateSetting
		{
			public DateTime UtcDateStart { get; private set; }

			public DateTime UtcDateEnd { get; private set; }

			public int Cycle { get; private set; }

			public DateSetting(DateTime utcDateStart, DateTime utcDateEnd, int cycle)
			{
				UtcDateStart = utcDateStart;
				UtcDateEnd = utcDateEnd;
				Cycle = cycle;
			}
		}

		[JsonObject(MemberSerialization.OptIn)]
		private sealed class QuestSyncData
		{
			[JsonProperty("quests")]
			[JsonConverter(typeof(LuaTableConverter))]
			public Dictionary<int, Quest> quests;
		}

		private Dictionary<int, Quest> _quests;

		private Dictionary<int, DateSetting> _questDateSettingLookup;

		private ILookup<int, int> _qualificationConditionLookup;

		private DataSegment<QuestSyncData> _syncDataSegment;

		public EventDispatcher<QuestEvent> Event { get; private set; }

		public bool NodateMode { get; private set; }

		public int LastGuildQuestID { get; set; }

		public bool HasAnyQuest()
		{
			return _quests.Count > 0;
		}

		public bool HasQuest(int id)
		{
			return _quests.ContainsKey(id);
		}

		public Quest GetQuest(int id, bool bThrowErr = true)
		{
			if (!_quests.TryGetValue(id, out var value))
			{
				if (bThrowErr)
				{
					throw new QuestException(1, id);
				}
				return null;
			}
			return value;
		}

		public DateSetting GetQuestDateSetting(int id)
		{
			if (_questDateSettingLookup.ContainsKey(id))
			{
				return _questDateSettingLookup[id];
			}
			R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(id);
			return new DateSetting(row.UtcDateStart, row.UtcDateEnd, row.Cycle);
		}

		public IEnumerable<Quest> IterateQuests()
		{
			return _quests.Values.AsEnumerable();
		}

		public void OnClientCmdReceived(QuestRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case QuestRpcClientCmd.Sync:
				HandleSyncCmd(intargs, strargs);
				break;
			case QuestRpcClientCmd.Start:
				HandleStartCmd(intargs, strargs);
				break;
			case QuestRpcClientCmd.Complete:
				HandleCompleteCmd(intargs, strargs);
				break;
			case QuestRpcClientCmd.Fail:
				HandleFailCmd(intargs, strargs);
				break;
			case QuestRpcClientCmd.Abort:
				HandleAbortCmd(intargs, strargs);
				break;
			case QuestRpcClientCmd.Reset:
				HandleResetCmd(intargs, strargs);
				break;
			case QuestRpcClientCmd.StartStep:
				HandleStartStepCmd(intargs, strargs);
				break;
			case QuestRpcClientCmd.UpdateStep:
				HandleUpdateStepCmd(intargs, strargs);
				break;
			case QuestRpcClientCmd.CompleteStep:
				HandleCompleteStepCmd(intargs, strargs);
				break;
			case QuestRpcClientCmd.Date:
				HandleDateCmd(intargs, strargs);
				break;
			case QuestRpcClientCmd.Nodate:
				HandleNodateCmd(intargs, strargs);
				break;
			case QuestRpcClientCmd.Error:
				HandleErrorCmd(intargs, strargs);
				break;
			default:
				Log.Warn("Unknown RPC cmd '{0}' received", cmd);
				break;
			}
		}

		public void SendSyncCmd()
		{
			ServerRpc.PlayerQuestServerCmd(256u, null);
			if (BR.GDeveLogQuest)
			{
				Debug.Log("Quest Sync Send.");
			}
		}

		public AsyncOpBase SendSyncCmd(float timeout)
		{
			SendSyncCmd();
			return WaitRpcEvents(timeout, 16);
		}

		public void SendStartCmd(int id)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)id);
			ServerRpc.PlayerQuestServerCmd(257u, list);
			if (BR.GDeveLogQuest)
			{
				Debug.Log("Quest Start " + id + " Send.");
			}
		}

		public AsyncOpBase SendStartCmd(int id, float timeout)
		{
			SendStartCmd(id);
			return WaitRpcEvents(timeout, 17);
		}

		public void SendCompleteCmd(int id)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)id);
			ServerRpc.PlayerQuestServerCmd(258u, list);
			if (BR.GDeveLogQuest)
			{
				Debug.Log("send Quest complete " + id);
			}
		}

		public AsyncOpBase SendCompleteCmd(int id, float timeout)
		{
			SendCompleteCmd(id);
			return WaitRpcEvents(timeout, 18);
		}

		public void SendAbortCmd(int id)
		{
			List<uint> list = new List<uint>();
			list.Add((uint)id);
			ServerRpc.PlayerQuestServerCmd(259u, list);
			if (BR.GDeveLogQuest)
			{
				Debug.Log("Quest abort " + id + " Send.");
			}
		}

		public AsyncOpBase SendAbortCmd(int id, float timeout)
		{
			SendAbortCmd(id);
			return WaitRpcEvents(timeout, 20);
		}

		private void HandleSyncCmd(List<uint> intargs, List<string> strargs)
		{
			string segment = strargs[0];
			if (_syncDataSegment == null)
			{
				_syncDataSegment = new DataSegment<QuestSyncData>();
			}
			_syncDataSegment.Recover(segment);
			if (!_syncDataSegment.IsRecovered)
			{
				return;
			}
			_quests = _syncDataSegment.Data.quests;
			_syncDataSegment = null;
			if (BR.GDeveLogQuest)
			{
				if (_quests != null && _quests.Count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					int num = 0;
					using (Dictionary<int, Quest>.Enumerator enumerator = _quests.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Quest value = enumerator.Current.Value;
							if (!value.QuestFinished)
							{
								num++;
								stringBuilder.Append("QID=").Append(enumerator.Current.Key).Append(",");
								stringBuilder.Append("pending step=").Append(value.PendingStep).Append(",");
								stringBuilder.Append("total step=").Append(value.StepCount).Append(",");
								stringBuilder.Append("now step=").Append(value.CompletedStep).Append(",");
								stringBuilder.Append("\r\n");
							}
						}
					}
					stringBuilder.Append("Total Not Complete = ").Append(num);
					Debug.Log(stringBuilder);
				}
				Debug.Log("recv Quest Synced", this);
			}
			RaiseQuestSyncedEvent();
			CTutorialTriggerQuestHnd.Instance.OnInGameLaunchPanel();
		}

		private void HandleStartCmd(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (!HasQuest(num))
			{
				_quests[num] = new Quest(num);
			}
			Quest quest = GetQuest(num);
			quest.Status = QuestStatus.Pending;
			quest.CompletedStep = 0;
			quest.PendingStep = 1;
			quest.PendingStepData = null;
			if (BR.GDeveLogQuest)
			{
				Debug.Log("recv Quest id " + num + " started");
			}
			RaiseQuestStartedEvent(num);
		}

		private void HandleCompleteCmd(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (!HasQuest(num))
			{
				return;
			}
			Quest quest = GetQuest(num);
			quest.Status = QuestStatus.Completed;
			RaiseQuestCompletedEvent(num);
			SingletonBase<PlayerRoleShop>.Instance.ReLoadRoleShopDataFromQuest(num);
			BR.GTutorialHnd.OnPlayerQuestComplete(num);
			if (BR.GDeveLogQuest)
			{
				Debug.Log("recv Quest id " + num + " completed");
			}
			if (BR.Edition == E_Edition.ZHTW)
			{
				if (9001 <= num && num <= 9999)
				{
					FacebooksdkLogEvent.CompletedTutorial(num);
					GoogleAdsLogEvent.instance.CompletedTutorial(num);
				}
				if (num == 41061)
				{
					FacebooksdkLogEvent.UnlockedAchievement();
				}
			}
			else if (BR.Edition == E_Edition.JAPAN)
			{
				if (num == 9070)
				{
					AppsFlyerLogEvent.CompletedTutorial();
				}
				if (num == 9074)
				{
					AppsFlyerLogEvent.UnlockedAchievement();
				}
			}
		}

		private void HandleFailCmd(List<uint> intargs, List<string> strargs)
		{
			int id = (int)intargs[0];
			if (HasQuest(id))
			{
				Quest quest = GetQuest(id);
				quest.Status = QuestStatus.Failed;
				RaiseQuestFailedEvent(id);
				if (BR.GDeveLogQuest)
				{
					Debug.Log("recv Quest id " + id + " failed");
				}
			}
		}

		private void HandleAbortCmd(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (HasQuest(num))
			{
				_quests.Remove(num);
				RaiseQuestAbortedEvent(num);
				if (BR.GDeveLogQuest)
				{
					Debug.Log("recv Quest id " + num + " abort");
				}
			}
		}

		private void HandleResetCmd(List<uint> intargs, List<string> strargs)
		{
			int num = (int)intargs[0];
			if (HasQuest(num))
			{
				_quests.Remove(num);
				RaiseQuestResetEvent(num);
				if (BR.GDeveLogQuest)
				{
					Debug.Log("recv Quest id " + num + " reset");
				}
			}
		}

		private void HandleStartStepCmd(List<uint> intargs, List<string> strargs)
		{
			int id = (int)intargs[0];
			int num = (int)intargs[1];
			if (HasQuest(id))
			{
				Quest quest = GetQuest(id);
				quest.PendingStep = num;
				RaiseQuestStepStartedEvent(id, num);
				if (BR.GDeveLogQuest)
				{
					Debug.Log("recv Quest id " + id + " start step = " + num);
				}
			}
		}

		private void HandleUpdateStepCmd(List<uint> intargs, List<string> strargs)
		{
			int id = (int)intargs[0];
			string json = strargs[0];
			if (!HasQuest(id))
			{
				return;
			}
			Quest quest = GetQuest(id);
			QuestPendingStepData obj = null;
			if (JsonSerializationUtil.DeserializeObject(json, ref obj))
			{
				quest.PendingStepData = obj;
				RaiseQuestStepUpdatedEvent(id, quest.PendingStep);
				if (BR.GDeveLogQuest)
				{
					Debug.Log("recv Quest id " + id + " pending update = " + obj.ToString());
				}
			}
		}

		private void HandleCompleteStepCmd(List<uint> intargs, List<string> strargs)
		{
			int id = (int)intargs[0];
			int num = (int)intargs[1];
			if (HasQuest(id))
			{
				Quest quest = GetQuest(id);
				quest.CompletedStep = num;
				quest.PendingStep = 0;
				quest.PendingStepData = null;
				RaiseQuestStepCompletedEvent(id, num);
				if (BR.GDeveLogQuest)
				{
					Debug.Log("recv Quest id " + id + " complete step = " + num);
				}
			}
		}

		private void HandleDateCmd(List<uint> intargs, List<string> strargs)
		{
			int key = (int)intargs[0];
			int tz = (int)intargs[1];
			int cycle = (int)intargs[2];
			string text = strargs[0];
			string text2 = strargs[1];
			_questDateSettingLookup[key] = new DateSetting(QuestUtil.ToUtcDate(text, tz), QuestUtil.ToUtcDate(text2, tz), cycle);
			if (BR.GDeveLogQuest)
			{
				Debug.Log("recv Quest id " + key + " Date Zone=" + tz + ", Start=" + text + ", End=" + text2 + ", cycle=" + cycle);
			}
		}

		private void HandleNodateCmd(List<uint> intargs, List<string> strargs)
		{
			NodateMode = ((intargs[0] != 0) ? true : false);
			if (BR.GDeveLogQuest)
			{
				Debug.Log("recv No Date = " + NodateMode);
			}
		}

		private void HandleErrorCmd(List<uint> intargs, List<string> strargs)
		{
			QuestRpcErrno questRpcErrno = (QuestRpcErrno)intargs[0];
			QuestRpcErrorEventArgs questRpcErrorEventArgs = new QuestRpcErrorEventArgs();
			questRpcErrorEventArgs.Errno = questRpcErrno;
			QuestEvent evt = new QuestEvent(questRpcErrorEventArgs);
			Event.Dispatch(255, evt);
			if (BR.GDeveLogQuest)
			{
				Debug.Log("recv Quest Error = " + questRpcErrno);
			}
		}

		private EventWaiter<QuestEvent> WaitRpcEvents(float timeout, params int[] evtTypes)
		{
			EventWaiter<QuestEvent> eventWaiter = BR.GAsyncOpMgr.CreateManagedAsyncOp<EventWaiter<QuestEvent>>(timeout, new object[0]);
			eventWaiter.Event = SingletonBase<PlayerQuest>.Instance.Event;
			for (int i = 0; i < evtTypes.Length; i++)
			{
				eventWaiter.AddEventToWait(evtTypes[i]);
			}
			eventWaiter.AddEventToInterrupt(255);
			eventWaiter.OnInterrupted = delegate(QuestEvent evt)
			{
				QuestRpcErrorEventArgs questRpcErrorEventArgs = (QuestRpcErrorEventArgs)evt.EventArgs;
				return RpcErrorToException(questRpcErrorEventArgs.Errno);
			};
			eventWaiter.Execute();
			return eventWaiter;
		}

		private QuestException RpcErrorToException(QuestRpcErrno errno)
		{
			if (errno == QuestRpcErrno.CooldownNotOver)
			{
				return new QuestException(16);
			}
			return new QuestException(17, errno);
		}

		private void Awake()
		{
			_quests = new Dictionary<int, Quest>();
			_questDateSettingLookup = new Dictionary<int, DateSetting>();
			_qualificationConditionLookup = GetQualificationConditionLookup();
			Event = new EventDispatcher<QuestEvent>();
			NodateMode = false;
			SingletonBase<PlayerTrigger>.Instance.Event.AddNotExistListener(3, OnTriggerConditionChanged);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerTrigger>.Instance.Event.RemoveExistListener(3, OnTriggerConditionChanged);
			}
		}

		public ILookup<int, int> GetQualificationConditionLookup()
		{
			List<Tuple<int, int>> list = new List<Tuple<int, int>>();
			using (IEnumerator<IDesignRTRow> enumerator = (IEnumerator<IDesignRTRow>)(object)RTDesignUtil.QuestForm.Rows.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignQuestRow r_DesignQuestRow = (R_DesignQuestRow)(object)enumerator.Current;
					if (!r_DesignQuestRow.HasTriggerOnQualify())
					{
						continue;
					}
					int triggerOnQualify = r_DesignQuestRow.TriggerOnQualify;
					int[] array = RTDesignUtil.TriggerForm.IEnuRowConditionIds(triggerOnQualify);
					if (array != null && array.Length > 0)
					{
						foreach (int item in array)
						{
							Tuple<int, int> item2 = new Tuple<int, int>(item, r_DesignQuestRow.Id);
							list.Add(item2);
						}
					}
				}
			}
			return list.ToLookup((Tuple<int, int> k) => k.Item1, (Tuple<int, int> v) => v.Item2);
		}

		private void OnTriggerConditionChanged(TriggerEvent e)
		{
			TriggerConditionChangedEventArgs triggerConditionChangedEventArgs = (TriggerConditionChangedEventArgs)e.EventArgs;
			if (_qualificationConditionLookup.Contains(triggerConditionChangedEventArgs.ConditionId))
			{
				IEnumerable<int> source = _qualificationConditionLookup[triggerConditionChangedEventArgs.ConditionId];
				source = source.Where((int item) => !HasQuest(item));
				RaiseQuestQualificationConditionChangedEvent(triggerConditionChangedEventArgs.ConditionId, source);
			}
		}

		private void RaiseQuestQualificationConditionChangedEvent(int conditionId, IEnumerable<int> questIds)
		{
			QuestQualificationConditionChangedEventArgs questQualificationConditionChangedEventArgs = new QuestQualificationConditionChangedEventArgs();
			questQualificationConditionChangedEventArgs.ConditionId = conditionId;
			questQualificationConditionChangedEventArgs.QuestIds = questIds;
			QuestEvent evt = new QuestEvent(questQualificationConditionChangedEventArgs);
			Event.Dispatch(1, evt);
		}

		private void RaiseQuestSyncedEvent()
		{
			Event.Dispatch(16, new QuestEvent());
		}

		private void RaiseQuestStartedEvent(int id)
		{
			QuestResetEventArgs questResetEventArgs = new QuestResetEventArgs();
			questResetEventArgs.Id = id;
			QuestEvent evt = new QuestEvent(questResetEventArgs);
			Event.Dispatch(17, evt);
			SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4144);
		}

		private void RaiseQuestCompletedEvent(int id)
		{
			QuestResetEventArgs questResetEventArgs = new QuestResetEventArgs();
			questResetEventArgs.Id = id;
			QuestEvent evt = new QuestEvent(questResetEventArgs);
			Event.Dispatch(18, evt);
			SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4144);
		}

		private void RaiseQuestFailedEvent(int id)
		{
			QuestResetEventArgs questResetEventArgs = new QuestResetEventArgs();
			questResetEventArgs.Id = id;
			QuestEvent evt = new QuestEvent(questResetEventArgs);
			Event.Dispatch(19, evt);
			SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4144);
		}

		private void RaiseQuestAbortedEvent(int id)
		{
			QuestResetEventArgs questResetEventArgs = new QuestResetEventArgs();
			questResetEventArgs.Id = id;
			QuestEvent evt = new QuestEvent(questResetEventArgs);
			Event.Dispatch(20, evt);
			SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4144);
		}

		private void RaiseQuestResetEvent(int id)
		{
			QuestResetEventArgs questResetEventArgs = new QuestResetEventArgs();
			questResetEventArgs.Id = id;
			QuestEvent evt = new QuestEvent(questResetEventArgs);
			Event.Dispatch(21, evt);
			SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4144);
		}

		private void RaiseQuestStepStartedEvent(int id, int step)
		{
			QuestStepCompletedEventArgs questStepCompletedEventArgs = new QuestStepCompletedEventArgs();
			questStepCompletedEventArgs.Id = id;
			questStepCompletedEventArgs.Step = step;
			QuestEvent evt = new QuestEvent(questStepCompletedEventArgs);
			Event.Dispatch(32, evt);
			SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4144);
		}

		private void RaiseQuestStepUpdatedEvent(int id, int step)
		{
			QuestStepCompletedEventArgs questStepCompletedEventArgs = new QuestStepCompletedEventArgs();
			questStepCompletedEventArgs.Id = id;
			questStepCompletedEventArgs.Step = step;
			QuestEvent evt = new QuestEvent(questStepCompletedEventArgs);
			Event.Dispatch(33, evt);
			SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4144);
			SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4146);
		}

		private void RaiseQuestStepCompletedEvent(int id, int step)
		{
			QuestStepCompletedEventArgs questStepCompletedEventArgs = new QuestStepCompletedEventArgs();
			questStepCompletedEventArgs.Id = id;
			questStepCompletedEventArgs.Step = step;
			QuestEvent evt = new QuestEvent(questStepCompletedEventArgs);
			Event.Dispatch(34, evt);
			SingletonBase<PlayerTrigger>.Instance.OnConditionChanged(4144);
		}
	}
}
