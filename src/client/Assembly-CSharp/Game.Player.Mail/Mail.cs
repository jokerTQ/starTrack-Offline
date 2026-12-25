using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Util;
using Game.Design;
using Game.Player.Currency;
using Game.Player.Energy;

namespace Game.Player.Mail
{
	public class Mail
	{
		public long timestamp;

		public bool read;

		public string uid;

		public string subject;

		public string content;

		public string sender;

		public int eventAP;

		public Dictionary<int, int> currency;

		public Dictionary<int, int> item;

		public Dictionary<int, int> role;

		private int _format;

		private int _type;

		private bool _sticky;

		public int formatId
		{
			get
			{
				return _format;
			}
			set
			{
				_format = value;
				R_DesignMailForm mailForm = RTDesignUtil.MailForm;
				R_DesignMailRow row = mailForm.GetRow(_format);
				_type = (row.IsAvailable() ? row.Type : 0);
				_sticky = row.IsAvailable() && row.Sticky;
			}
		}

		public int Type => _type;

		public bool sticky => _sticky;

		public bool hasAttachment
		{
			get
			{
				if (currency.Count > 0 || item.Count > 0 || role.Count > 0 || eventAP > 0)
				{
					return true;
				}
				return false;
			}
		}

		public Mail()
		{
			eventAP = 0;
			currency = new Dictionary<int, int>();
			item = new Dictionary<int, int>();
			role = new Dictionary<int, int>();
			subject = string.Empty;
			content = string.Empty;
		}

		~Mail()
		{
			currency.Clear();
			currency = null;
			item.Clear();
			item = null;
			role.Clear();
			role = null;
		}

		public void AddCurrency(int type, int amount)
		{
			if (amount != 0)
			{
				if (currency.ContainsKey(type))
				{
					Dictionary<int, int> dictionary;
					Dictionary<int, int> dictionary2 = (dictionary = currency);
					int key;
					int key2 = (key = type);
					key = dictionary[key];
					dictionary2[key2] = key + amount;
				}
				else
				{
					currency[type] = amount;
				}
			}
		}

		public void AddItem(int itemId, int amount)
		{
			if (amount != 0)
			{
				if (item.ContainsKey(itemId))
				{
					Dictionary<int, int> dictionary;
					Dictionary<int, int> dictionary2 = (dictionary = item);
					int key;
					int key2 = (key = itemId);
					key = dictionary[key];
					dictionary2[key2] = key + amount;
				}
				else
				{
					item[itemId] = amount;
				}
			}
		}

		public void AddRole(int roleId, int amount)
		{
			if (amount != 0)
			{
				if (role.ContainsKey(roleId))
				{
					Dictionary<int, int> dictionary;
					Dictionary<int, int> dictionary2 = (dictionary = role);
					int key;
					int key2 = (key = roleId);
					key = dictionary[key];
					dictionary2[key2] = key + amount;
				}
				else
				{
					role[roleId] = amount;
				}
			}
		}

		public string GetTimeString()
		{
			R_DesignTextForm textForm = RTDesignUtil.TextForm;
			double totalSeconds = (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds;
			double num = totalSeconds - (double)timestamp;
			string text;
			if (num < 60.0)
			{
				text = textForm.GetRow(8501).Text;
				return string.Format(text, "0");
			}
			if (num < 3600.0)
			{
				text = textForm.GetRow(8501).Text;
				return string.Format(text, ((int)num / 60).ToString());
			}
			if (num < 86400.0)
			{
				text = textForm.GetRow(8502).Text;
				return string.Format(text, ((int)num / 3600).ToString());
			}
			text = textForm.GetRow(8503).Text;
			return string.Format(text, ((int)num / 86400).ToString());
		}

		public string GetExpireTimeString()
		{
			R_DesignMailForm mailForm = RTDesignUtil.MailForm;
			int expiredDay = mailForm.GetRow(formatId).ExpiredDay;
			double epochTime = (double)(expiredDay * 86400) + (double)timestamp;
			return EpochTime.ToDateTime(epochTime).ToLocalTime().ToString("yyyy/MM/dd HH:mm");
		}

		public string GetAttachmentString()
		{
			R_DesignItemForm itemForm = RTDesignUtil.ItemForm;
			R_DesignRoleForm roleForm = RTDesignUtil.RoleForm;
			string text = string.Empty;
			foreach (int key in currency.Keys)
			{
				if (currency[key] > 0)
				{
					text = ((!(text == string.Empty)) ? ((key == 1 || key == 48 || key == 16) ? $"{text}, {currency[key]} {CurrencyUtil.GetCurrencyName((CurrencyType)key)}" : $"{text}, {CurrencyUtil.GetCurrencyName((CurrencyType)key)} x {currency[key]}") : ((key == 1 || key == 48 || key == 16) ? $"{currency[key]} {CurrencyUtil.GetCurrencyName((CurrencyType)key)}" : $"{CurrencyUtil.GetCurrencyName((CurrencyType)key)} x {currency[key]}"));
				}
			}
			foreach (int key2 in item.Keys)
			{
				if (item[key2] > 0)
				{
					R_DesignItemRow row = itemForm.GetRow(key2);
					text = ((!(text == string.Empty)) ? $"{text}, {row.ItemName} x {item[key2]}" : $"{row.ItemName} x {item[key2]}");
				}
			}
			foreach (int key3 in role.Keys)
			{
				if (role[key3] > 0)
				{
					R_DesignRoleRow row2 = roleForm.GetRow(key3);
					text = ((!(text == string.Empty)) ? $"{text}, {row2.Name} x {role[key3]}" : $"{row2.Name} x {role[key3]}");
				}
			}
			if (eventAP > 0)
			{
				text = ((!(text == string.Empty)) ? $"{text}, {CommonUtil.GetEnergyTextString(EnergyType.EventAP)} x {eventAP}" : $"{CommonUtil.GetEnergyTextString(EnergyType.EventAP)} x {eventAP}");
			}
			if (text != string.Empty)
			{
				text = $"\n\n[FF0000]{text}[-]";
			}
			return text;
		}
	}
}
