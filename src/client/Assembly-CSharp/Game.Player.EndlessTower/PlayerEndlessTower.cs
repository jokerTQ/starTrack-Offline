#define LOG_DEBUG
using System.Collections.Generic;
using Defines;
using Game.Common;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Extension;
using Game.Core.Player;
using Game.Gui.Panel;
using Game.Player.Battle;
using Game.Player.Currency;
using Game.Player.Role;
using LitJson;
using TitanStack;
using TitanUtil;

namespace Game.Player.EndlessTower
{
	public sealed class PlayerEndlessTower : PlayerBase<PlayerEndlessTower>
	{
		private interface IReplyHandler
		{
			void HandleReply(List<int> intArgs, List<string> strArgs);
		}

		public class TowerErrorHandler
		{
			public void Handle(List<int> intargs, List<string> strargs)
			{
				int num = intargs[0];
				switch (num)
				{
				case 3:
				{
					int num2 = intargs[1];
					int num3 = intargs[2];
					PlayerEndlessTowerEvent playerEndlessTowerEvent = new PlayerEndlessTowerEvent(num, num2);
					playerEndlessTowerEvent.WipeOut = num3 == 1;
					SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(2, playerEndlessTowerEvent);
					break;
				}
				case 7:
					SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(4, new PlayerEndlessTowerEvent(num));
					break;
				case 15:
					BR.GSceneMgr.ShowConfirmMsg(9618, null);
					SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(6, new PlayerEndlessTowerEvent(num));
					break;
				case 13:
					BR.GSceneMgr.ShowConfirmMsg(9619, null);
					SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(6, new PlayerEndlessTowerEvent(num));
					break;
				case 11:
					BR.GSceneMgr.ShowConfirmMsg(9620, null);
					SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(6, new PlayerEndlessTowerEvent(num));
					break;
				case 17:
				{
					string currencyTextString = CommonUtil.GetCurrencyTextString((CurrencyType)intargs[2]);
					BR.GSceneMgr.ShowConfirmMsg(1146, null, UnitSettingOption.TextFormatParam(currencyTextString));
					SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(6, new PlayerEndlessTowerEvent(num));
					break;
				}
				case 255:
					BR.GSceneMgr.ShowConfirmMsg(200011717, null);
					SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(6, new PlayerEndlessTowerEvent(num));
					break;
				case 1:
				case 2:
				case 4:
				case 5:
				case 6:
				case 8:
				case 9:
				case 10:
				case 12:
				case 14:
				case 16:
					BR.GSceneMgr.ShowConfirmMsg(9616, null, UnitSettingOption.TextFormatParam(num.ToString()));
					break;
				}
			}
		}

		private class StageStartReply : IReplyHandler
		{
			public void HandleReply(List<int> intArgs, List<string> strArgs)
			{
				Log.Debug("************stage start intargs:{0} strargs:{1}", IListExtension.ToString(intArgs), IListExtension.ToString(strArgs));
				int num = intArgs[0];
				int num2 = intArgs[1];
				bool flag = intArgs[2] == 1;
				if (num == 0 && flag && strArgs.Count > 0)
				{
					string text = strArgs[0];
					Log.Debug("***Wipe out reward:{0}", text);
					SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(7, new PlayerEndlessTowerEvent(num, num2, text));
				}
				TowerErrorHandler towerErrorHandler = new TowerErrorHandler();
				towerErrorHandler.Handle(intArgs, strArgs);
				if (num != 0 || flag)
				{
					return;
				}
				BR.GCorePanelMgr.ClosePanel("panel_tower");
				SingletonBase<PlayerBattle>.Instance.TeamRoles = new List<RoleData>[2]
				{
					new List<RoleData>(),
					new List<RoleData>()
				};
				List<RoleData> teamRoles = SingletonBase<PlayerEndlessTower>.Instance.GetTeamRoles();
				for (int i = 0; i < teamRoles.Count; i++)
				{
					if (i < 4)
					{
						SingletonBase<PlayerBattle>.Instance.TeamRoles[0].Add(teamRoles[i]);
					}
					else
					{
						SingletonBase<PlayerBattle>.Instance.TeamRoles[1].Add(teamRoles[i]);
					}
				}
			}
		}

		private class SyncReply : IReplyHandler
		{
			public void HandleReply(List<int> intArgs, List<string> strArgs)
			{
				SingletonBase<PlayerEndlessTower>.Instance.CleanTeams();
				JsonData jsonData = JsonMapper.ToObject(strArgs[0]);
				if (jsonData.IsObject)
				{
					List<string> list = new List<string>(jsonData.Keys);
					for (int i = 0; i < list.Count; i++)
					{
						int groupid = int.Parse(list[i]);
						JsonData jsonData2 = jsonData[groupid.ToString()];
						List<string> list2 = new List<string>();
						for (int j = 0; j < jsonData2.Count; j++)
						{
							list2.Add(jsonData2[j].ToString());
						}
						SingletonBase<PlayerEndlessTower>.Instance.SetTeamMembers(groupid, list2.ToArray());
					}
				}
				if (SingletonBase<PlayerEndlessTower>.Instance.RemainCronIDs == null)
				{
					SingletonBase<PlayerEndlessTower>.Instance.RemainCronIDs = new List<int>();
				}
				SingletonBase<PlayerEndlessTower>.Instance.RemainCronIDs.Clear();
				JsonData jsonData3 = JsonMapper.ToObject(strArgs[1]);
				if (jsonData3.IsArray)
				{
					for (int k = 0; k < jsonData3.Count; k++)
					{
						SingletonBase<PlayerEndlessTower>.Instance.RemainCronIDs.Add(int.Parse(jsonData3[k].ToString()));
					}
				}
				if (strArgs.Count >= 3)
				{
					jsonData = JsonMapper.ToObject(strArgs[2]);
					if (jsonData.IsObject)
					{
						List<string> list3 = new List<string>(jsonData.Keys);
						for (int l = 0; l < list3.Count; l++)
						{
							int groupid2 = int.Parse(list3[l]);
							JsonData jsonData4 = jsonData[groupid2.ToString()];
							if (jsonData4.IsArray)
							{
								List<int> list4 = new List<int>();
								for (int m = 0; m < jsonData4.Count; m++)
								{
									list4.Add(int.Parse(jsonData4[m].ToString()));
								}
								SingletonBase<PlayerEndlessTower>.Instance.SetTeamDeployments(groupid2, list4.ToArray());
							}
						}
					}
				}
				SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(1, new PlayerEndlessTowerEvent(0));
			}
		}

		private class BuyKeyRply : IReplyHandler
		{
			public void HandleReply(List<int> intArgs, List<string> strArgs)
			{
				Log.Debug("************buy key intargs:{0}", IListExtension.ToString(intArgs));
				if (intArgs.Count < 3)
				{
					Log.Warn("Endless Tower buy key Fail:{0}", IListExtension.ToString(intArgs));
					return;
				}
				int errorNo = intArgs[0];
				int num = intArgs[1];
				int num2 = intArgs[2];
				PlayerEndlessTowerEvent playerEndlessTowerEvent = new PlayerEndlessTowerEvent(errorNo, num);
				playerEndlessTowerEvent.WipeOut = num2 == 1;
				SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(3, playerEndlessTowerEvent);
				TowerErrorHandler towerErrorHandler = new TowerErrorHandler();
				towerErrorHandler.Handle(intArgs, strArgs);
			}
		}

		private class SystemNotOpenRply : IReplyHandler
		{
			public void HandleReply(List<int> intArgs, List<string> strArgs)
			{
				SingletonBase<PlayerEndlessTower>.Instance.Event.Dispatch(6, new PlayerEndlessTowerEvent(255));
			}
		}

		private class EditTeamRply : IReplyHandler
		{
			public void HandleReply(List<int> intArgs, List<string> strArgs)
			{
				List<string> list = new List<string>();
				List<int> list2 = new List<int>();
				if (intArgs[0] == 0)
				{
					JsonData jsonData = JsonMapper.ToObject(strArgs[0]);
					if (jsonData.IsArray)
					{
						for (int i = 0; i < jsonData.Count; i++)
						{
							list.Add(jsonData[i].ToString());
						}
					}
					jsonData = JsonMapper.ToObject(strArgs[1]);
					if (jsonData.IsArray)
					{
						for (int j = 0; j < jsonData.Count; j++)
						{
							list2.Add(int.Parse(jsonData[j].ToString()));
						}
					}
				}
				else
				{
					TowerErrorHandler towerErrorHandler = new TowerErrorHandler();
					towerErrorHandler.Handle(intArgs, strArgs);
				}
				SingletonBase<PlayerEndlessTower>.Instance.SetTeamMembers(list.ToArray());
				SingletonBase<PlayerEndlessTower>.Instance.SetTeamDeployments(list2.ToArray());
				SingletonBase<PlayerRole>.Instance.Event.Dispatch(4, new RoleEvent());
			}
		}

		private sealed class EndlessTowerEventWaiter : AsyncOpBase
		{
			private EventDispatcher<PlayerEndlessTowerEvent> _event;

			public EndlessTowerEventWaiter(ulong id, float timeout)
				: base(id, timeout)
			{
			}

			protected override void OnExecute(params object[] args)
			{
				_event = (EventDispatcher<PlayerEndlessTowerEvent>)args[0];
				AddEventListeners();
			}

			private void AddEventListeners()
			{
				_event.AddNotExistListener(1, OnEventReceived);
			}

			private void OnEventReceived(PlayerEndlessTowerEvent evt)
			{
				_event.RemoveExistListener(1, OnEventReceived);
				Done();
			}
		}

		private Dictionary<int, IReplyHandler> _hanlders = new Dictionary<int, IReplyHandler>
		{
			{
				4097,
				new StageStartReply()
			},
			{
				4098,
				new SyncReply()
			},
			{
				4099,
				new BuyKeyRply()
			},
			{
				255,
				new SystemNotOpenRply()
			},
			{
				4100,
				new EditTeamRply()
			}
		};

		private EventDispatcher<PlayerEndlessTowerEvent> _event = new EventDispatcher<PlayerEndlessTowerEvent>();

		public bool IsTopStage = true;

		private Dictionary<int, List<string>> Teams = new Dictionary<int, List<string>>();

		private Dictionary<int, List<int>> Deployments = new Dictionary<int, List<int>>();

		public List<int> RemainCronIDs = new List<int>();

		public bool IsTowerEnabled => false;

		public bool IsCurrentQuestComplete { get; set; }

		public int LastQuestID { get; set; }

		public int LastIndex { get; set; }

		public EventDispatcher<PlayerEndlessTowerEvent> Event => _event;

		public int TotalAchievedStarValue { get; set; }

		public void CleanTeams()
		{
			Teams.Clear();
			Deployments.Clear();
		}

		public bool IsGroupOpend(int groupid)
		{
			return Teams.ContainsKey(groupid);
		}

		public List<RoleData>[] GetTeamRolesSeparate()
		{
			return GetTeamRolesSeparate(PanelEndlessTower.OpenGroupId);
		}

		public List<RoleData>[] GetTeamRolesSeparate(int groupid)
		{
			List<RoleData>[] array = new List<RoleData>[2]
			{
				new List<RoleData>(),
				new List<RoleData>()
			};
			string[] teamRoleUIDs = GetTeamRoleUIDs(groupid);
			for (int i = 0; i < teamRoleUIDs.Length && i < 4; i++)
			{
				array[0].Add(SingletonBase<PlayerRole>.Instance.GetRoleClone(teamRoleUIDs[i]));
			}
			for (int j = 4; j < teamRoleUIDs.Length; j++)
			{
				array[1].Add(SingletonBase<PlayerRole>.Instance.GetRoleClone(teamRoleUIDs[j]));
			}
			return array;
		}

		public List<RoleData> GetTeamRoles()
		{
			return GetTeamRoles(PanelEndlessTower.OpenGroupId);
		}

		public List<RoleData> GetTeamRoles(int groupid)
		{
			List<RoleData> list = new List<RoleData>();
			string[] teamRoleUIDs = GetTeamRoleUIDs(groupid);
			for (int i = 0; i < teamRoleUIDs.Length; i++)
			{
				list.Add(SingletonBase<PlayerRole>.Instance.GetRoleClone(teamRoleUIDs[i]));
			}
			return list;
		}

		public string[] GetTeamRoleUIDs()
		{
			return GetTeamRoleUIDs(PanelEndlessTower.OpenGroupId);
		}

		public string[] GetTeamRoleUIDs(int groupid)
		{
			if (Teams.ContainsKey(groupid))
			{
				return Teams[groupid].ToArray();
			}
			return new string[0];
		}

		public List<int> GetTeamDeployments()
		{
			return GetTeamDeployments(PanelEndlessTower.OpenGroupId);
		}

		public List<int> GetTeamDeployments(int groupid)
		{
			if (Deployments.ContainsKey(groupid))
			{
				return Deployments[groupid];
			}
			return PubConsts.C_DEPLOYMENT_POSITION_WITH_Y;
		}

		public void SetTeamMembers(string[] memberUIDs)
		{
			SetTeamMembers(PanelEndlessTower.OpenGroupId, memberUIDs);
		}

		public void SetTeamMembers(int groupid, string[] memberUIDs)
		{
			if (Teams == null)
			{
				Teams = new Dictionary<int, List<string>>();
			}
			if (!Teams.ContainsKey(groupid))
			{
				Teams[groupid] = new List<string>();
			}
			Teams[groupid].Clear();
			for (int i = 0; i < memberUIDs.Length; i++)
			{
				if (memberUIDs[i] != null && memberUIDs[i].Length > 0)
				{
					Teams[groupid].Add(memberUIDs[i]);
				}
			}
		}

		public void SetTeamDeployments(int[] coordinate)
		{
			SetTeamDeployments(PanelEndlessTower.OpenGroupId, coordinate);
		}

		public void SetTeamDeployments(int groupid, int[] coordinate)
		{
			if (Deployments == null)
			{
				Deployments = new Dictionary<int, List<int>>();
			}
			if (!Deployments.ContainsKey(groupid))
			{
				Deployments[groupid] = new List<int>();
			}
			Deployments[groupid].Clear();
			for (int i = 0; i < coordinate.Length; i++)
			{
				Deployments[groupid].Add(coordinate[i]);
			}
			int num = Deployments[groupid].Count;
			if (num % 2 > 0)
			{
				num--;
				Deployments[groupid].RemoveAt(num);
			}
			for (int j = num; j < PubConsts.C_DEPLOYMENT_POSITION_WITH_Y.Count; j++)
			{
				Deployments[groupid].Add(PubConsts.C_DEPLOYMENT_POSITION_WITH_Y[j]);
			}
		}

		public bool IsInTeamMembers(string uid)
		{
			foreach (int key in Teams.Keys)
			{
				if (Teams[key] == null)
				{
					continue;
				}
				for (int i = 0; i < Teams[key].Count; i++)
				{
					if (uid.Equals(Teams[key][i]))
					{
						return true;
					}
				}
			}
			return false;
		}

		public void BuyKey(int towerId, int count, bool wipeOut = false)
		{
			ServerRpc.PlayerEndlessTowerServerCmd(3, new List<int>
			{
				towerId,
				count,
				wipeOut ? 1 : 0
			}, new List<string>());
		}

		public AsyncOpBase SendSyncReq(float timeout)
		{
			ServerRpc.PlayerEndlessTowerServerCmd(2, new List<int>(), new List<string>());
			return BR.GAsyncOpMgr.CreateManagedAsyncOpAndExecute<EndlessTowerEventWaiter>(timeout, new object[2] { Event, 1 });
		}

		public void SendSyncInGameReq()
		{
			ServerRpc.PlayerEndlessTowerServerCmd(2, new List<int>(), new List<string>());
		}

		public void SendEditTeamReq(List<string> memberUIDs, List<int> deployments)
		{
			SendEditTeamReq(PanelEndlessTower.OpenGroupId, memberUIDs, deployments);
		}

		public void SendEditTeamReq(int groupID, List<string> memberUIDs, List<int> deployments)
		{
			List<int> list = new List<int>();
			list.Add(groupID);
			for (int i = 0; i < deployments.Count; i++)
			{
				list.Add(deployments[i]);
			}
			ServerRpc.PlayerEndlessTowerServerCmd(4, list, memberUIDs);
		}

		public void SendUpdateEnergyReq(List<string> memberUIDs)
		{
			ServerRpc.PlayerEndlessTowerServerCmd(4, new List<int> { PanelEndlessTower.OpenGroupId }, memberUIDs);
		}

		public void StartStage(int towerId, bool wipeOut = false)
		{
			ServerRpc.PlayerEndlessTowerServerCmd(1, new List<int>
			{
				towerId,
				wipeOut ? 1 : 0
			}, new List<string>());
		}

		public void ReceieveServerRpc(int cmd, List<int> intArgs, List<string> strArgs)
		{
			if (!_hanlders.ContainsKey(cmd))
			{
				Log.Warn("cmd has no suitable handler to execute:{0}", cmd);
			}
			else
			{
				_hanlders[cmd].HandleReply(intArgs, strArgs);
			}
		}

		public void ResetIndexID()
		{
			LastIndex = 0;
		}
	}
}
