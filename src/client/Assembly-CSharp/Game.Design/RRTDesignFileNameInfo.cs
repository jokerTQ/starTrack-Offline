using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Defines;
using UnityEngine;

namespace Game.Design
{
	public struct RRTDesignFileNameInfo
	{
		private const int c_lang_diff_num = 2;

		private static E_Lang[] _CHK_LANG = new E_Lang[2]
		{
			E_Lang.Zh,
			E_Lang.Jp
		};

		private static E_Edition[] _chk_edtns = null;

		private static object[] _chk_enms = null;

		public E_Lang Lang;

		public E_Edition Edition;

		public string PureName;

		public E_RTDesignFileTailKind TailKind;

		private static E_Edition[] _CHK_EDITION
		{
			get
			{
				if (_chk_edtns == null)
				{
					IEnumerable<E_Edition> source = Enum.GetValues(typeof(E_Edition)).Cast<E_Edition>();
					_chk_edtns = source.ToArray();
				}
				return _chk_edtns;
			}
		}

		private static object[] _CHK_ENUM
		{
			get
			{
				if (_chk_enms == null)
				{
					List<object> list = new List<object>(2 + _CHK_EDITION.Length);
					for (int i = 0; i < _CHK_LANG.Length; i++)
					{
						list.Add(_CHK_LANG[i]);
					}
					for (int j = 0; j < _CHK_EDITION.Length; j++)
					{
						list.Add(_CHK_EDITION[j]);
					}
					_chk_enms = list.ToArray();
				}
				return _chk_enms;
			}
		}

		public RRTDesignFileNameInfo(string strInputName)
		{
			string strOutKind = null;
			TryEnumTail(strInputName, out PureName, out strOutKind);
			TailKind = E_RTDesignFileTailKind.IsOrig;
			if (ToLang(strOutKind, out Lang))
			{
				TailKind = E_RTDesignFileTailKind.IsLang;
			}
			if (ToEdition(strOutKind, out Edition))
			{
				TailKind = E_RTDesignFileTailKind.IsEdition;
			}
		}

		private static bool TryEnumTail(string strInput, out string strPureName, out string strOutKind)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(strInput);
			for (int i = 0; i < _CHK_ENUM.Length; i++)
			{
				string text = "_" + _CHK_ENUM[i].ToString();
				int num = fileNameWithoutExtension.Length - text.Length;
				if (num > 0)
				{
					string text2 = fileNameWithoutExtension.Substring(num);
					if (text2.Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						strPureName = fileNameWithoutExtension.Substring(0, num);
						strOutKind = _CHK_ENUM[i].ToString();
						return true;
					}
				}
			}
			strPureName = fileNameWithoutExtension;
			strOutKind = string.Empty;
			return false;
		}

		private static bool ToLang(string strKind, out E_Lang eOut)
		{
			if (!string.IsNullOrEmpty(strKind))
			{
				for (int i = 0; i < _CHK_LANG.Length; i++)
				{
					if (strKind.Equals(_CHK_LANG[i].ToString(), StringComparison.Ordinal))
					{
						eOut = _CHK_LANG[i];
						return true;
					}
				}
			}
			eOut = E_Lang.Cn;
			return false;
		}

		private static bool ToEdition(string strKind, out E_Edition eOut)
		{
			if (!string.IsNullOrEmpty(strKind))
			{
				for (int i = 0; i < _CHK_EDITION.Length; i++)
				{
					if (strKind.Equals(_CHK_EDITION[i].ToString(), StringComparison.Ordinal))
					{
						eOut = _CHK_EDITION[i];
						return true;
					}
				}
			}
			if (BR.ClientPlatForm == RuntimePlatform.Android)
			{
				eOut = E_Edition.CNAN;
			}
			else
			{
				eOut = E_Edition.CNIOS;
			}
			return false;
		}

		public override string ToString()
		{
			return "PureName=" + PureName + " Lang=" + Lang.ToString() + " Edition=" + Edition;
		}
	}
}
