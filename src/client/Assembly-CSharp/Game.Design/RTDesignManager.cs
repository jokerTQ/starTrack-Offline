using System;
using System.Collections.Generic;
using System.Text;
using Defines;
using Game.Core.Common;
using Game.Core.Design;
using Game.Utility;
using UnityEngine;

namespace Game.Design
{
	public class RTDesignManager : SingletonBase<RTDesignManager>
	{
		private struct RSpeederTemp
		{
			private int miMax;

			internal Type[] mAryTypes;

			internal IDesignRTForm[] mAryForms;

			internal RSpeederTemp(int iMax)
			{
				miMax = iMax;
				mAryTypes = new Type[miMax];
				mAryForms = new IDesignRTForm[miMax];
			}

			internal void Refresh(Type tp, IDesignRTForm tLast = null)
			{
				for (int num = miMax - 1; num > 0; num--)
				{
					mAryTypes[num] = mAryTypes[num - 1];
				}
				mAryTypes[0] = tp;
				if (tLast != null)
				{
					for (int num2 = miMax - 1; num2 > 0; num2--)
					{
						mAryForms[num2] = mAryForms[num2 - 1];
					}
					mAryForms[0] = tLast;
				}
			}

			internal IDesignRTForm TryGET(Type tpTar)
			{
				if (tpTar == null)
				{
					return null;
				}
				for (int i = 0; i < miMax; i++)
				{
					if (mAryTypes[i] != null && mAryTypes[i].Equals(tpTar))
					{
						return mAryForms[i];
					}
				}
				return null;
			}

			internal void Clear()
			{
				for (int i = 0; i < miMax; i++)
				{
					mAryTypes[i] = null;
					mAryForms[i] = null;
				}
			}
		}

		private const string c_local_path_head = "Assets/Game/";

		private const string c_path_uri_head = "design/dat";

		private const string c_local_path_design = "Assets/Game/design/dat";

		private RSpeederTemp mrGetSpeeder = new RSpeederTemp(6);

		public static IDesignRTRow GTempGet;

		private Dictionary<Type, IDesignRTForm> _forms;

		private Dictionary<Type, IDesignRTText> _texts;

		private List<Type> _hasFormList;

		private List<string> _needLoadList;

		private int _miDesignTotal;

		private int _parseRate;

		private DateTime _mdtStartLoad = DateTime.MinValue;

		private E_LoadState _eLoadState;

		private Dictionary<string, byte[]> _overWirteTextAssetList = new Dictionary<string, byte[]>();

		public bool IsLoading => _eLoadState == E_LoadState.Loading;

		public E_LoadState LoadingState => _eLoadState;

		public List<string> NeedLoadFormUri => _needLoadList;

		public float Progress
		{
			get
			{
				if (_miDesignTotal <= 0)
				{
					return 1f;
				}
				return (float)_hasFormList.Count / (float)_miDesignTotal;
			}
		}

		public DesignException Error { get; private set; }

		public int ParseRate
		{
			get
			{
				return _parseRate;
			}
			set
			{
				if (_parseRate != value)
				{
					Debug.Log($"Runtime DesignManager : ParseRate: changed ({_parseRate} -> {value})");
				}
				_parseRate = value;
			}
		}

		private void Awake()
		{
			List<Type> list = FileVsRTForm.OutputAllRTDesignTypes();
			_forms = new Dictionary<Type, IDesignRTForm>();
			_texts = new Dictionary<Type, IDesignRTText>();
			for (int i = 0; i < list.Count; i++)
			{
				switch (FileVsRTForm.GetDesignKind(list[i]))
				{
				case E_RTDesignKind.RTForm:
					_forms.Add(list[i], null);
					break;
				case E_RTDesignKind.Text:
					_texts.Add(list[i], null);
					break;
				}
			}
			_eLoadState = E_LoadState.NotStart;
			_miDesignTotal = list.Count;
			_hasFormList = new List<Type>();
			procMappingPath(list);
		}

		private void OnDestroy()
		{
			mrGetSpeeder.Clear();
			if (_forms != null && _forms.Count > 0)
			{
				_forms.Clear();
			}
			_forms = null;
			if (_texts != null && _texts.Count > 0)
			{
				_texts.Clear();
			}
			_texts = null;
			_hasFormList = null;
			_needLoadList = null;
			_eLoadState = E_LoadState.NotStart;
		}

		private static string FileNameToUriFmt(string strFileName)
		{
			return "design/dat/" + strFileName + ".bytes";
		}

		private void procMappingPath(List<Type> tFormTypes)
		{
			if (_needLoadList == null)
			{
				_needLoadList = new List<string>(tFormTypes.Count);
			}
			else
			{
				_needLoadList.Clear();
			}
			for (int i = 0; i < tFormTypes.Count; i++)
			{
				Type type = tFormTypes[i];
				string text = FileVsRTForm.TypeToFileName(type);
				if (string.IsNullOrEmpty(text))
				{
					throw new Exception(type.Name + " 無法取得對應design檔名!");
				}
				string path = FileNameToUriFmt(text);
				path = AssetIntUtil.ReplaceAssetPath(path);
				if (!_needLoadList.Contains(path))
				{
					_needLoadList.Add(path);
				}
			}
		}

		private bool LoadOverWriteTxtAndReplace()
		{
			using (Dictionary<string, byte[]>.Enumerator enumerator = _overWirteTextAssetList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					RRTDesignFileNameInfo rRTDesignFileNameInfo = new RRTDesignFileNameInfo(enumerator.Current.Key);
					byte[] value = enumerator.Current.Value;
					Type type = FileVsRTForm.FileNameToRTType(rRTDesignFileNameInfo.PureName);
					string text = null;
					text = ((type == null) ? ("檔案覆蓋錯誤, 找不到 " + enumerator.Current.Key + "(" + rRTDesignFileNameInfo.PureName + ")的基礎類") : ((_forms.ContainsKey(type) && _forms[type] != null) ? _forms[type].ReadFileBytes(value, isIosAryBys: true) : ((!_texts.ContainsKey(type) || _texts[type] == null) ? ("檔案覆蓋錯誤, " + enumerator.Current.Key + "(" + type.Name + "類)沒有可覆蓋的內容") : _texts[type].HandleReadTextBody(RTDesignUtil.DecryptTextDesignBytes(value)))));
					if (!string.IsNullOrEmpty(text))
					{
						Debug.LogError(text);
					}
				}
			}
			return true;
		}

		public void PrepareLoadInit(bool bIsEditorEditor = false)
		{
			if (_eLoadState != 0 && _needLoadList.Count < _miDesignTotal)
			{
				procMappingPath(FileVsRTForm.OutputAllRTDesignTypes());
			}
			_eLoadState = E_LoadState.Loading;
			_overWirteTextAssetList.Clear();
			Error = null;
			_mdtStartLoad = DateTime.Now;
			if (bIsEditorEditor)
			{
				LoadLocalAll();
			}
		}

		public void LoadLocalAll(string strReplacePathDir = null)
		{
			Debug.LogError("初始化、載入資料流程以前 發生異常!", this);
		}

		public bool LoadMultiDesignBytesFromBundle(WWW dnlObj)
		{
			if (dnlObj == null || dnlObj.assetBundle == null)
			{
				return false;
			}
			UnityEngine.Object[] array = dnlObj.assetBundle.LoadAll();
			if (array != null && array.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].name;
					TextAsset textAsset = array[i] as TextAsset;
					if (!textAsset)
					{
						Debug.LogError(text + " not available tranform to TextAsset!");
						continue;
					}
					string value = LoadOneDesignBytes(text, textAsset.bytes, bIsLocal: false);
					if (!string.IsNullOrEmpty(value))
					{
						stringBuilder.Append(text).Append(" 檔案錯誤 : ").Append(value)
							.Append("\r\n");
					}
				}
				if (stringBuilder.Length > 0)
				{
					Error = new DesignException(49, dnlObj.url, stringBuilder);
					return false;
				}
			}
			return true;
		}

		public string LoadOneDesignBytes(string strFileName, byte[] aryBys, bool bIsLocal)
		{
			RRTDesignFileNameInfo rRTDesignFileNameInfo = new RRTDesignFileNameInfo(strFileName);
			if (rRTDesignFileNameInfo.TailKind == E_RTDesignFileTailKind.IsEdition)
			{
				if (rRTDesignFileNameInfo.Edition == BR.Edition)
				{
					_overWirteTextAssetList.Add(strFileName, aryBys);
				}
				return null;
			}
			Type type = FileVsRTForm.FileNameToRTType(rRTDesignFileNameInfo.PureName);
			if (type != null && aryBys == null)
			{
				return strFileName + " bytes 內容為空!";
			}
			E_RTDesignKind designKind = FileVsRTForm.GetDesignKind(type);
			if (type != null)
			{
				if (designKind == E_RTDesignKind.RTForm && !_forms.ContainsKey(type))
				{
					return null;
				}
				if (designKind == E_RTDesignKind.Text && !_texts.ContainsKey(type))
				{
					return null;
				}
			}
			if (type == null || designKind == E_RTDesignKind.Unknow)
			{
				if (bIsLocal)
				{
					return "檔名無對應類";
				}
				return null;
			}
			string item = FileNameToUriFmt(strFileName);
			if (!_needLoadList.Contains(item))
			{
				return null;
			}
			switch (designKind)
			{
			case E_RTDesignKind.RTForm:
			{
				DateTime now = DateTime.Now;
				IDesignRTForm designRTForm = Activator.CreateInstance(type) as IDesignRTForm;
				string text = designRTForm.ReadFileBytes(aryBys);
				if (!string.IsNullOrEmpty(text))
				{
					if (BR.GDeveLog)
					{
						text += " 須注意可能是design內容與程式碼腳本不符引發!";
					}
					Debug.LogError(text);
					return text;
				}
				_forms[type] = designRTForm;
				RTDesignUtil.RecInstancedForm(designRTForm);
				if (BR.GDeveLog)
				{
					Debug.Log("讀取" + designRTForm.GetType().Name + " 的Binary檔 " + strFileName + " 完畢. 總Row數=" + designRTForm.RowCount + " 耗時=" + (DateTime.Now - now).Milliseconds);
				}
				break;
			}
			case E_RTDesignKind.Text:
			{
				IDesignRTText designRTText = Activator.CreateInstance(type) as IDesignRTText;
				string strDecryptedText = RTDesignUtil.DecryptTextDesignBytes(aryBys);
				designRTText.HandleReadTextBody(strDecryptedText);
				_texts[type] = designRTText;
				RTDesignUtil.RecInstancedForm(designRTText);
				break;
			}
			}
			if (type != null && !_hasFormList.Contains(type))
			{
				_hasFormList.Add(type);
			}
			_needLoadList.Remove(item);
			return null;
		}

		public string OutputWaitingFormsName()
		{
			if (_needLoadList == null || _needLoadList.Count <= 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" ");
			for (int i = 0; i < _needLoadList.Count; i++)
			{
				stringBuilder.Append(_needLoadList[i]);
				if (i < _needLoadList.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
			return stringBuilder.ToString();
		}

		public bool CheckCompleteLoadToParseAll(bool bIsDownload)
		{
			if (_hasFormList.Count < _miDesignTotal)
			{
				return false;
			}
			if (!LoadOverWriteTxtAndReplace())
			{
				Debug.LogError("LoadOverWriteTxtAndReplace fail!! ");
			}
			_needLoadList.Clear();
			if (_eLoadState != E_LoadState.Finish)
			{
				_eLoadState = E_LoadState.Finish;
			}
			StringBuilder stringBuilder = null;
			if (BR.GDeveLog)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.Append("DESIGN_ID_POS_MAP").Append("\r\n");
			}
			using (Dictionary<Type, IDesignRTForm>.ValueCollection.Enumerator enumerator = _forms.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DateTime now = DateTime.Now;
					try
					{
						enumerator.Current.DoParseAll();
					}
					catch (Exception ex)
					{
						Debug.LogError("DoParseAll " + enumerator.Current.GetType().Name + " ERROR! " + ex.Message + ex.StackTrace, this);
					}
					finally
					{
						if (BR.GDeveLog)
						{
							stringBuilder.Append(enumerator.Current.GetType().Name).Append(" parse time = ").Append((DateTime.Now - now).Milliseconds)
								.Append("\r\n");
						}
					}
				}
			}
			if (BR.GDeveLog)
			{
				Debug.Log(stringBuilder);
			}
			Debug.Log("執行期 Design " + ((!bIsDownload) ? "(本地)" : "(下載)") + " 全部載入完畢 (共耗時:" + (DateTime.Now - _mdtStartLoad).TotalSeconds.ToString("F2") + "秒)");
			return true;
		}

		public bool CheckFormTimeStamp(string strFormName, int iTimeStamp)
		{
			return true;
		}

		public bool HasForm<T>() where T : IDesignRTForm
		{
			return _hasFormList.Contains(typeof(T));
		}

		public bool HasForm(Type tpForm)
		{
			return _hasFormList.Contains(tpForm);
		}

		public T GetBinForm<T>() where T : IDesignRTForm
		{
			Type typeFromHandle = typeof(T);
			IDesignRTForm value = mrGetSpeeder.TryGET(typeFromHandle);
			if (value != null)
			{
				return (T)value;
			}
			if (!_forms.TryGetValue(typeFromHandle, out value))
			{
				throw new Exception("Can't get design form : " + typeFromHandle.Name);
			}
			mrGetSpeeder.Refresh(typeFromHandle, value);
			return (T)value;
		}
	}
}
