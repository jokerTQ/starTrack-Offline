using System.Collections.Generic;
using Game.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Player;
using Game.Design;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Game.Player.Mail
{
	public sealed class PlayerMail : PlayerBase<PlayerMail>
	{
		public EventDispatcher<MailEvent> Event;

		private List<Mail> _mailList = new List<Mail>();

		private int _mailCount;

		private int _unreadMailCount;

		private Dictionary<ulong, string> _packageStrarg = new Dictionary<ulong, string>();

		public int MailCount => _mailCount;

		public bool IsMailFull => MailCount >= 100;

		public int UnreadMailCount
		{
			get
			{
				return _unreadMailCount;
			}
			private set
			{
				if (value > _unreadMailCount)
				{
					_unreadMailCount = value;
					Event.Dispatch(7, new MailEvent());
				}
				_unreadMailCount = value;
				Event.Dispatch(2, new MailEvent());
			}
		}

		public List<Mail> MailList => _mailList;

		public PlayerMail()
		{
			Event = new EventDispatcher<MailEvent>();
		}

		public Mail GetMail(int index)
		{
			if (index >= 0 && index < _mailList.Count)
			{
				return _mailList[index];
			}
			Debug.LogWarning("Invalid index.");
			return null;
		}

		public void RemoveExpiredMail()
		{
		}

		public void RemoveReadMail()
		{
			if (_mailList == null)
			{
				return;
			}
			List<Mail> list = new List<Mail>();
			for (int i = 0; i < _mailList.Count; i++)
			{
				if (_mailList[i].read)
				{
					list.Add(_mailList[i]);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				_mailList.Remove(list[j]);
			}
			_mailCount = _mailList.Count;
			Event.Dispatch(2, new MailEvent());
		}

		public void SetMailRead(string uid)
		{
			ReceiveAttachment(uid);
		}

		private void SetMailList(ulong id, int dataEnd, string strArg)
		{
			BR.gMemStart("PlayerMail.SetMailList " + id);
			try
			{
				string arg = strArg;
				if (!_packageStrarg.ContainsKey(id))
				{
					_packageStrarg.Add(id, string.Empty);
				}
				_packageStrarg[id] = $"{_packageStrarg[id]}{arg}";
				if (dataEnd != 1)
				{
					return;
				}
				arg = _packageStrarg[id].ToString();
				_packageStrarg.Remove(id);
				R_DesignGiftboxForm giftboxForm = RTDesignUtil.GiftboxForm;
				R_DesignItemForm itemForm = RTDesignUtil.ItemForm;
				R_DesignRoleForm roleForm = RTDesignUtil.RoleForm;
				_mailList = new List<Mail>();
				List<JObject> obj = new List<JObject>();
				if (!JsonSerializationUtil.DeserializeObject(arg, ref obj))
				{
					return;
				}
				for (int i = 0; i < obj.Count; i++)
				{
					JObject jObject = obj[i];
					Mail mail = new Mail();
					mail.formatId = (int)jObject["1"];
					mail.uid = (string)jObject["2"];
					mail.sender = (string)jObject["12"];
					mail.subject = (string)jObject["10"];
					mail.timestamp = (long)jObject["5"];
					mail.read = (bool)jObject["3"];
					string json = jObject["4"].ToString();
					List<string> obj2 = null;
					if (!JsonSerializationUtil.DeserializeObject(json, ref obj2))
					{
						return;
					}
					if (obj2 != null && obj2.Count > 0)
					{
						mail.content = obj2[0];
					}
					string json2 = ConvertJsonTable(jObject["6"].ToString());
					JObject obj3 = null;
					if (!JsonSerializationUtil.DeserializeObject(json2, ref obj3))
					{
						return;
					}
					mail.eventAP = ((obj3 != null) ? ((int)obj3["11"]) : 0);
					int num = ((obj3 != null) ? ((int)obj3["7"]) : 0);
					string json3 = ((obj3 == null) ? "{}" : ConvertJsonTable(obj3["8"].ToString()));
					string json4 = ((obj3 == null) ? "{}" : ConvertJsonTable(obj3["9"].ToString()));
					string json5 = ((obj3 == null) ? "{}" : ConvertJsonTable(obj3["13"].ToString()));
					Dictionary<int, int> obj4 = null;
					Dictionary<int, int> obj5 = null;
					Dictionary<int, int> obj6 = null;
					if (!JsonSerializationUtil.DeserializeObject(json3, ref obj4) || !JsonSerializationUtil.DeserializeObject(json4, ref obj5) || !JsonSerializationUtil.DeserializeObject(json5, ref obj6))
					{
						return;
					}
					if (num != 0)
					{
						R_DesignGiftboxRow row = giftboxForm.GetRow(num);
						if (row.IsAvailable())
						{
							mail.AddCurrency(1, row.KCoin);
							mail.AddCurrency(16, row.Mira);
							mail.AddCurrency(32, row.SepithEarth);
							mail.AddCurrency(34, row.SepithFire);
							mail.AddCurrency(33, row.SepithWater);
							mail.AddCurrency(35, row.SepithWind);
							mail.AddCurrency(36, row.SepithTime);
							mail.AddCurrency(37, row.SepithSpace);
							mail.AddCurrency(38, row.SepithMirage);
							mail.AddCurrency(48, row.KP);
							foreach (int key in row.Items.Keys)
							{
								if (itemForm.HasRow(key))
								{
									mail.AddItem(key, row.Items[key]);
								}
							}
							foreach (int key2 in row.Roles.Keys)
							{
								if (roleForm.HasRow(key2))
								{
									mail.AddRole(key2, row.Roles[key2]);
								}
							}
						}
					}
					if (obj4 != null)
					{
						foreach (int key3 in obj4.Keys)
						{
							if (obj4[key3] > 0)
							{
								mail.AddCurrency(key3, obj4[key3]);
							}
						}
					}
					if (obj5 != null)
					{
						foreach (int key4 in obj5.Keys)
						{
							if (obj5[key4] > 0)
							{
								mail.AddItem(key4, obj5[key4]);
							}
						}
					}
					if (obj6 != null)
					{
						foreach (int key5 in obj6.Keys)
						{
							if (obj6[key5] > 0)
							{
								mail.AddRole(key5, obj6[key5]);
							}
						}
					}
					_mailList.Add(mail);
				}
				if (_mailList.Count > 0)
				{
					_mailList.Sort(SortBySticky);
				}
				_mailCount = _mailList.Count;
				Event.Dispatch(1, new MailEvent());
			}
			finally
			{
				BR.gMemStop("PlayerMail.SetMailList " + id);
			}
		}

		private static int SortBySticky(Mail a, Mail b)
		{
			if (a.sticky && !b.sticky)
			{
				return -1;
			}
			if (!a.sticky && b.sticky)
			{
				return 1;
			}
			if (a.timestamp > b.timestamp)
			{
				return -1;
			}
			if (a.timestamp < b.timestamp)
			{
				return 1;
			}
			return 0;
		}

		private void ReceiveAttachment(string uid)
		{
			for (int i = 0; i < _mailList.Count; i++)
			{
				if (_mailList[i].uid == uid)
				{
					_mailList[i].read = true;
					if (_unreadMailCount > 0)
					{
						_unreadMailCount--;
					}
					if (_mailList[i].hasAttachment)
					{
						BR.GSceneMgr.ShowConfirmMsg(8521, null);
					}
					Event.Dispatch(3, new MailEvent(i));
					break;
				}
			}
		}

		private void ReceiveAllAttachments(string strArg)
		{
			List<string> obj = new List<string>();
			if (!JsonSerializationUtil.DeserializeObject(strArg, ref obj))
			{
				return;
			}
			bool flag = false;
			List<int> list = new List<int>();
			for (int i = 0; i < obj.Count; i++)
			{
				for (int j = 0; j < _mailList.Count; j++)
				{
					if (_mailList[j].uid == obj[i])
					{
						if (_mailList[j].hasAttachment)
						{
							flag = true;
						}
						_mailList[j].read = true;
						list.Add(j);
						break;
					}
				}
			}
			if (_unreadMailCount >= list.Count)
			{
				_unreadMailCount -= list.Count;
			}
			Event.Dispatch(4, new MailEvent(list));
			if (flag)
			{
				BR.GSceneMgr.ShowConfirmMsg(8521, null);
			}
		}

		private void DeleteMail(string uid)
		{
			int num = -1;
			for (int i = 0; i < _mailList.Count; i++)
			{
				if (_mailList[i].uid == uid)
				{
					num = i;
					_mailList.Remove(_mailList[i]);
					break;
				}
			}
			_mailCount = _mailList.Count;
			Event.Dispatch(5, new MailEvent(num));
		}

		private void DeleteAllMails(string strArg)
		{
			List<string> obj = new List<string>();
			if (!JsonSerializationUtil.DeserializeObject(strArg, ref obj))
			{
				return;
			}
			List<Mail> list = new List<Mail>();
			for (int i = 0; i < obj.Count; i++)
			{
				for (int j = 0; j < _mailList.Count; j++)
				{
					if (_mailList[j].uid == obj[i])
					{
						list.Add(_mailList[j]);
						break;
					}
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				_mailList.Remove(list[k]);
			}
			_mailCount = _mailList.Count;
			Event.Dispatch(6, new MailEvent());
		}

		private void ReceiveErrorHandle(MailRpcCmd cmd, List<uint> intArgs, List<string> strArgs)
		{
			for (int i = 0; i < intArgs.Count; i++)
			{
				switch ((MailRpcErrno)intArgs[i])
				{
				case MailRpcErrno.BackpackIsFull:
					if (cmd == MailRpcCmd.ReceiveRply)
					{
						BR.GSceneMgr.ShowConfirmMsg(8514, null);
					}
					else
					{
						BR.GSceneMgr.ShowConfirmMsg(8515, null);
					}
					break;
				case MailRpcErrno.MailExpired:
					if (cmd == MailRpcCmd.ReceiveRply)
					{
						BR.GSceneMgr.ShowConfirmMsg(8516, null);
					}
					else
					{
						BR.GSceneMgr.ShowConfirmMsg(8517, null);
					}
					SendMailListReq();
					break;
				case MailRpcErrno.RoleIsFull:
					BR.GSceneMgr.ShowConfirmMsg(83, null);
					break;
				default:
				{
					UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(intArgs[i].ToString());
					BR.GSceneMgr.ShowConfirmMsg(8518, null, unitSettingOption);
					break;
				}
				}
			}
			if (cmd == MailRpcCmd.ReceiveAllRply && strArgs != null && strArgs.Count > 0)
			{
				ReceiveAllAttachments(strArgs[0]);
			}
		}

		private void DeleteErrorHandle(MailRpcCmd cmd, List<uint> intArgs, List<string> strArgs)
		{
			UnitSettingOption unitSettingOption = UnitSettingOption.TextFormatParam(intArgs[0].ToString());
			BR.GSceneMgr.ShowConfirmMsg(8519, null, unitSettingOption);
		}

		public MailRpcReq SendMailListReq()
		{
			BR.GPanelMgr.RegPureNeedShow("Mail");
			return SendServerReq(MailRpcCmd.MailListReq, null, null);
		}

		public MailRpcReq SendMailCountReq()
		{
			return SendServerReq(MailRpcCmd.UnreadMailCountReq, null, null);
		}

		public MailRpcReq SendReceiveReq(string uid)
		{
			BR.GPanelMgr.RegPureNeedShow("Mail");
			List<string> list = new List<string>();
			list.Add(uid);
			return SendServerReq(MailRpcCmd.ReceiveReq, null, list);
		}

		public MailRpcReq SendReceiveAllReq()
		{
			BR.GPanelMgr.RegPureNeedShow("Mail");
			return SendServerReq(MailRpcCmd.ReceiveAllReq, null, null);
		}

		public MailRpcReq SendDeleteReq(string uid)
		{
			BR.GPanelMgr.RegPureNeedShow("Mail");
			List<string> list = new List<string>();
			list.Add(uid);
			return SendServerReq(MailRpcCmd.DeleteReq, null, list);
		}

		public MailRpcReq SendDeleteAllReq()
		{
			BR.GPanelMgr.RegPureNeedShow("Mail");
			return SendServerReq(MailRpcCmd.DeleteAllReq, null, null);
		}

		public MailRpcReq SendServerReq(MailRpcCmd cmd, List<uint> intArgs, List<string> strArgs)
		{
			MailRpcReq mailRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<MailRpcReq>(0f, new object[0]);
			if (mailRpcReq.Error == null)
			{
				mailRpcReq.Execute(cmd, intArgs, strArgs);
			}
			return mailRpcReq;
		}

		public void OnClientCmdReceived(MailRpcCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			BR.GPanelMgr.UnRegPureNeedShow("Mail");
			if (BR.GDeveLog)
			{
				Debug.Log("PlayerMail:OnClientCmdReceived: cmd = " + cmd);
			}
			MailRpcErrno mailRpcErrno = (MailRpcErrno)intArgs[0];
			if (mailRpcErrno != 0)
			{
				Debug.Log($"PlayerMail:OnClientCmdReceived: get error({mailRpcErrno}) cmd = {cmd}");
				switch (cmd)
				{
				case MailRpcCmd.ReceiveRply:
				case MailRpcCmd.ReceiveAllRply:
					ReceiveErrorHandle(cmd, intArgs, strArgs);
					break;
				case MailRpcCmd.DeleteRply:
				case MailRpcCmd.DeleteAllRply:
					DeleteErrorHandle(cmd, intArgs, strArgs);
					break;
				}
			}
			else
			{
				switch (cmd)
				{
				case MailRpcCmd.MailListRply:
					SetMailList(id, (int)intArgs[1], strArgs[0]);
					break;
				case MailRpcCmd.UnreadMailCountRply:
					UnreadMailCount = (int)intArgs[1];
					Event.Dispatch(2, new MailEvent());
					break;
				case MailRpcCmd.ReceiveRply:
					ReceiveAttachment(strArgs[0]);
					break;
				case MailRpcCmd.ReceiveAllRply:
					ReceiveAllAttachments(strArgs[0]);
					break;
				case MailRpcCmd.DeleteRply:
					DeleteMail(strArgs[0]);
					break;
				case MailRpcCmd.DeleteAllRply:
					DeleteAllMails(strArgs[0]);
					break;
				}
			}
			if (BR.GAsyncOpMgr.HasManagedAsyncOp(id))
			{
				MailRpcReq managedAsyncOp = BR.GAsyncOpMgr.GetManagedAsyncOp<MailRpcReq>(id);
				managedAsyncOp.Done(MailRpcReq.ToMailException(mailRpcErrno));
			}
		}

		private string ConvertJsonTable(string str)
		{
			if (!string.IsNullOrEmpty(str) && str == "[]")
			{
				str = "{}";
			}
			return str;
		}

		private string ConvertJsonArray(string str)
		{
			if (!string.IsNullOrEmpty(str) && str == "{}")
			{
				str = "[]";
			}
			return str;
		}
	}
}
