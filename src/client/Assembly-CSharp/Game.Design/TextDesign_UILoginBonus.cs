using System;
using System.Collections.Generic;
using System.IO;
using Game.Gui.Component.LoginBonus;
using UnityEngine;

namespace Game.Design
{
	public class TextDesign_UILoginBonus : IDesignRTText
	{
		public const string C_LOGIN_BONUS_UI_DISPLAY = "LoginBonusGroupDisplay";

		private const string c_mean_yes = "Y";

		private const int c_pos_group = 0;

		private const int c_pos_sprite_id = 1;

		private const int c_pos_show_dur = 2;

		private const int c_pos_is_vis = 3;

		private const int c_min_col_num = 2;

		private static string[] c_split_key = new string[1] { " " };

		private UILoginBonus.GroupDisplay[] _displayMethods;

		public UILoginBonus.GroupDisplay[] DisplayMethods => _displayMethods;

		public string HandleReadTextBody(string strDecryptedText)
		{
			string text = string.Empty;
			List<UILoginBonus.GroupDisplay> list = new List<UILoginBonus.GroupDisplay>();
			using (StringReader stringReader = new StringReader(strDecryptedText))
			{
				int num = -1;
				while (stringReader.Peek() != -1)
				{
					num++;
					string text2 = null;
					try
					{
						string text3 = stringReader.ReadLine().Trim();
						string[] array = text3.Split(c_split_key, StringSplitOptions.RemoveEmptyEntries);
						if (array.Length < 2)
						{
							text2 = "內讀取到的欄位數量不足，略過讀取!";
							continue;
						}
						int result = 0;
						if (!int.TryParse(array[0], out result))
						{
							text2 = "預期為群組(Group)的數字欄位，卻讀取不到數字!";
							continue;
						}
						int result2 = 0;
						if (!int.TryParse(array[1], out result2))
						{
							text2 = "預期為圖號(SpriteID)的數字欄位，卻讀取不到數字!";
							continue;
						}
						bool showDuration = true;
						if (array.Length < 3 || !string.Equals(array[2], "Y", StringComparison.OrdinalIgnoreCase))
						{
							showDuration = false;
						}
						bool visible = true;
						if (array.Length < 4 || !string.Equals(array[3], "Y", StringComparison.OrdinalIgnoreCase))
						{
							visible = false;
						}
						UILoginBonus.GroupDisplay groupDisplay = new UILoginBonus.GroupDisplay();
						groupDisplay.Group = result;
						groupDisplay.TitleSpriteID = result2;
						groupDisplay.ShowDuration = showDuration;
						groupDisplay.Visible = visible;
						list.Add(groupDisplay);
					}
					catch (Exception ex)
					{
						text2 = ex.Message + ex.StackTrace;
					}
					finally
					{
						if (!string.IsNullOrEmpty(text2))
						{
							text = text + text2 + "\r\n";
							Debug.LogWarning("文件 LoginBonusGroupDisplay 第 " + num + "錯誤! 原因:" + text2);
						}
					}
				}
				_displayMethods = list.ToArray();
				return text;
			}
		}
	}
}
