using System;
using System.Collections.Generic;
using System.IO;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Design
{
	public class TextDesign_TutorialQuestSkip : IDesignRTText
	{
		private enum E_ReadSection
		{
			None,
			EscNoWork,
			NeedSkip,
			SkipMob
		}

		public const string C_SKIP_QUEST_ID_FILE_NAME = "TutorialSkipQuestIds";

		private const string c_key_esc_no_work = "ESCNOWORKID";

		private const string c_key_need_skip = "NEEDSKIPQID";

		private const string c_key_skip_mob = "SKIPMOBID";

		private const string c_key_end_section = "END";

		private const string c_step_split = "____";

		private const string c_qid_split = ",";

		private static readonly string[] c_qid_splits = new string[1] { "," };

		private List<int> _mtEscNoWorkIDs;

		private Dictionary<int, int[]> _mtNeedSkipMap;

		private Dictionary<int, int[]> _mtQuestGroupMap;

		private List<int> _mtSkipMobIDs;

		private bool _mbCompleteRead;

		public bool IsReadComplete => _mbCompleteRead;

		public Dictionary<int, int[]> NeedSkipMap => _mtNeedSkipMap;

		public Dictionary<int, int[]> QuestGroupMap => _mtQuestGroupMap;

		public List<int> SkipMobIDs => _mtSkipMobIDs;

		private int subAddToMap(string strQId, E_ReadSection eSect)
		{
			int result = 0;
			if (int.TryParse(strQId, out result))
			{
				switch (eSect)
				{
				case E_ReadSection.EscNoWork:
					if (!_mtEscNoWorkIDs.Contains(result))
					{
						_mtEscNoWorkIDs.Add(result);
					}
					break;
				case E_ReadSection.NeedSkip:
					if (!_mtNeedSkipMap.ContainsKey(result))
					{
						_mtNeedSkipMap.Add(result, null);
					}
					break;
				case E_ReadSection.SkipMob:
					if (!_mtSkipMobIDs.Contains(result))
					{
						_mtSkipMobIDs.Add(result);
					}
					break;
				}
				return result;
			}
			return 0;
		}

		private void subProcOneLine(string strQId, E_ReadSection eSect)
		{
			if (!strQId.Contains(","))
			{
				subAddToMap(strQId, eSect);
			}
			else
			{
				if (eSect != E_ReadSection.NeedSkip)
				{
					return;
				}
				string[] array = strQId.Split(c_qid_splits, StringSplitOptions.RemoveEmptyEntries);
				if (array == null || array.Length <= 0)
				{
					return;
				}
				List<int> list = new List<int>(array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					int num = subAddToMap(array[i], eSect);
					if (num > 0)
					{
						list.Add(num);
					}
				}
				if (list.Count > 1)
				{
					if (_mtQuestGroupMap == null)
					{
						_mtQuestGroupMap = new Dictionary<int, int[]>();
					}
					int[] value = list.ToArray();
					for (int j = 0; j < list.Count; j++)
					{
						_mtQuestGroupMap.Add(list[j], value);
					}
				}
			}
		}

		public string HandleReadTextBody(string strDecryptedText)
		{
			string text = string.Empty;
			E_ReadSection eSect = E_ReadSection.None;
			using (StringReader stringReader = new StringReader(strDecryptedText))
			{
				if (_mtEscNoWorkIDs == null)
				{
					_mtEscNoWorkIDs = new List<int>();
				}
				if (_mtNeedSkipMap == null)
				{
					_mtNeedSkipMap = new Dictionary<int, int[]>();
				}
				if (_mtSkipMobIDs == null)
				{
					_mtSkipMobIDs = new List<int>();
				}
				int num = 0;
				while (stringReader.Peek() != -1)
				{
					num++;
					try
					{
						string text2 = stringReader.ReadLine().Trim();
						if (!string.IsNullOrEmpty(text2))
						{
							if (text2.Equals("END", StringComparison.OrdinalIgnoreCase))
							{
								eSect = E_ReadSection.None;
							}
							else if (text2.Equals("ESCNOWORKID", StringComparison.OrdinalIgnoreCase))
							{
								eSect = E_ReadSection.EscNoWork;
							}
							else if (text2.Equals("NEEDSKIPQID", StringComparison.OrdinalIgnoreCase))
							{
								eSect = E_ReadSection.NeedSkip;
							}
							else if (text2.Equals("SKIPMOBID", StringComparison.OrdinalIgnoreCase))
							{
								eSect = E_ReadSection.SkipMob;
							}
							else
							{
								subProcOneLine(text2, eSect);
							}
						}
					}
					catch (Exception ex)
					{
						string text3 = text;
						text = text3 + "讀取略過任務文件 TutorialSkipQuestIds 第" + num + "行發生錯誤! " + ex.Message;
						Debug.LogError(text);
						text += "\r\n";
					}
				}
			}
			_mbCompleteRead = true;
			RemoteClickableButtonManager.EscNoWorkQuestIDs = _mtEscNoWorkIDs;
			return text;
		}
	}
}
