using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.General;
using Newtonsoft.Json;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.Record
{
	public class UIGuildRecordQuestStatus
	{
		public bool IsQuestRead(int questID)
		{
			List<int> questReadList = GetQuestReadList();
			return questReadList.Contains(questID);
		}

		public void SetQuestBeRead(int questID)
		{
			List<int> questReadList = GetQuestReadList();
			if (!questReadList.Contains(questID))
			{
				questReadList.Add(questID);
				SetQuestReadList(questReadList);
			}
		}

		public void SetQuestBeUnRead(int questID)
		{
			List<int> questReadList = GetQuestReadList();
			if (questReadList.Contains(questID))
			{
				questReadList.Remove(questID);
				SetQuestReadList(questReadList);
			}
		}

		public void SetQuestReadList(List<int> questReadList)
		{
			string empty = string.Empty;
			try
			{
				empty = JsonConvert.SerializeObject(questReadList);
			}
			catch (JsonSerializationException ex)
			{
				string text = string.Empty;
				for (int i = 0; i < questReadList.Count; i++)
				{
					text = ((i != 0) ? $"{text}, {questReadList[i]}" : $"{questReadList[i]}");
				}
				Log.Error("result serialize error: {0} List content: '{1}'", ex.Message, text);
				return;
			}
			string key = string.Format("{0}_{1}", SingletonBase<PlayerGeneral>.Instance.Uid, "UIBGRecordQuestStatusKey");
			PlayerPrefs.SetString(key, empty);
		}

		public List<int> GetQuestReadList()
		{
			string key = string.Format("{0}_{1}", SingletonBase<PlayerGeneral>.Instance.Uid, "UIBGRecordQuestStatusKey");
			string @string = PlayerPrefs.GetString(key);
			if (string.IsNullOrEmpty(@string))
			{
				return new List<int>();
			}
			List<int> list = new List<int>();
			try
			{
				return JsonConvert.DeserializeObject<List<int>>(@string);
			}
			catch (JsonSerializationException ex)
			{
				Log.Error("result deserialize error: {0} raw json: '{1}'", ex.Message, @string);
				return new List<int>();
			}
		}

		public void ClearQuestReadList()
		{
			string key = string.Format("{0}_{1}", SingletonBase<PlayerGeneral>.Instance.Uid, "UIBGRecordQuestStatusKey");
			PlayerPrefs.DeleteKey(key);
		}
	}
}
