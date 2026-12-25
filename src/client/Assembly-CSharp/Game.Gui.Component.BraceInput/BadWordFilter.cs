using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.BraceInput
{
	[RequireComponent(typeof(BRInput))]
	public class BadWordFilter : MonoBehaviour
	{
		[SerializePrivateVariables]
		public bool noBadWord;

		[SerializePrivateVariables]
		public bool noEmptyMessage;

		[SerializePrivateVariables]
		public bool noUseSymbol;

		[SerializePrivateVariables]
		public string filterID;

		[SerializePrivateVariables]
		public int wordErrCodeID;

		[SerializePrivateVariables]
		public int spaceErrCodeID;

		[SerializePrivateVariables]
		public int symbolErrCodeID;

		private int mErrorCode;

		private string mMessage = string.Empty;

		private string mResidue = string.Empty;

		private bool mHasResidue;

		private bool chkEmpty()
		{
			bool result = false;
			string text = mMessage.Trim('\ufeff', '\u200b').Trim();
			if (text.Length == 0)
			{
				mErrorCode = spaceErrCodeID;
				result = true;
			}
			return result;
		}

		private bool chkSymbol()
		{
			bool result = false;
			string pattern = "\\s*\\p{Sc}?[+-]?\\.*";
			Regex regex = new Regex(pattern);
			string text = regex.Replace(mMessage, string.Empty);
			if (mMessage.Length > text.Length)
			{
				mErrorCode = symbolErrCodeID;
				result = true;
			}
			return result;
		}

		private bool chkDirty()
		{
			bool result = false;
			List<string> dirtyList = RTDesignUtil.WordFilterForm.GetDirtyList("common");
			int num;
			if (dirtyList != null)
			{
				num = 0;
				while (num < dirtyList.Count)
				{
					if (mMessage.IndexOf(dirtyList[num], StringComparison.OrdinalIgnoreCase) < 0)
					{
						num++;
						continue;
					}
					goto IL_0038;
				}
			}
			dirtyList = RTDesignUtil.WordFilterForm.GetDirtyList(filterID);
			if (dirtyList != null)
			{
				for (int i = 0; i < dirtyList.Count; i++)
				{
					if (mMessage.IndexOf(dirtyList[i], StringComparison.OrdinalIgnoreCase) >= 0)
					{
						mErrorCode = wordErrCodeID;
						result = true;
						mResidue = dirtyList[i];
						break;
					}
				}
			}
			goto IL_00cf;
			IL_00cf:
			return result;
			IL_0038:
			mErrorCode = wordErrCodeID;
			result = true;
			mResidue = dirtyList[num];
			goto IL_00cf;
		}

		public bool DirtyFilter(string msg)
		{
			mMessage = msg;
			mHasResidue = false;
			if (noEmptyMessage)
			{
				mHasResidue = chkEmpty();
				if (mHasResidue)
				{
					goto IL_005c;
				}
			}
			if (noBadWord)
			{
				mHasResidue = chkDirty();
				if (!mHasResidue)
				{
				}
			}
			goto IL_005c;
			IL_005c:
			return mHasResidue;
		}

		public int GetErroCode()
		{
			return mErrorCode;
		}

		public string GetResdiue()
		{
			return mResidue;
		}
	}
}
