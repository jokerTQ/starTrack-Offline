using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Game.Common;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Conf;
using Game.Core.Event;
using Game.Core.Util;
using Game.Gui.Panel;
using Game.Gui.Panel.Pandora;
using Game.Mall;
using Game.Player.Currency;
using Game.Player.General;
using Game.Player.Mail;
using Game.Player.Mall;
using Game.Scene;
using Game.Utility;
using LitJson;
using MovementEffects;
using Newtonsoft.Json;
using TitanUtil;
using UnityEngine;

namespace Game.Pandora
{
	public sealed class PandoraManager : SingletonBase<PandoraManager>
	{
		private const int MAX_DOWNLOAD_COUNT = 20;

		private readonly string PIC_PATH = "pic/";

		private readonly string PIC_VERSION_KEY = "pic_version_key";

		private int _serverTime;

		private List<PandoraActionData> _actionList;

		private List<PandoraBoardData> _boardList;

		private List<GoodsData> _giftPackageList;

		private List<PandoraIncentiveData> _incentiveList;

		private Dictionary<int, GoodsData> _giftPackageDic;

		private Dictionary<string, List<TableIncentive>> _incentiveTable;

		private Dictionary<string, int> _incentiveRecord;

		private Dictionary<int, List<Mail>> _incentiveMailsData;

		private PandoraNotifiers _pandoraNotifiers;

		private bool _mainNotifier;

		private bool[] _pagesNotifiers = new bool[4];

		private bool _downloadBoardDataDone;

		private bool _downloadActionDataDone;

		private bool _downloadGiftPackageDataDone;

		private bool _downloadIncentiveDone;

		private bool _loadNotifierDone;

		private bool _isNewBoardData;

		private bool _isNewActionData;

		private bool _isNewGiftPackageData;

		private bool _isNewIncentive;

		private bool _isInit;

		private EventDispatcher<PanelMenuBtnEvent> _event;

		private int _retryDownloadCount;

		public string[] VER_KEYWORD_DEFINE = new string[5]
		{
			"_CNAN",
			"_CNIOS",
			string.Empty,
			"_JAPAN",
			"_CNCH"
		};

		private int MAX_RETRY_DOWNLOAD_COUNT
		{
			get
			{
				if (!BR.GPatchConfig)
				{
					return 20;
				}
				return BR.GPatchConfig.ToMaxReTryCount(20);
			}
		}

		public int GetServerTime => _serverTime;

		public Dictionary<string, int> GetIncentiveRecord => _incentiveRecord;

		public List<PandoraActionData> ActionList
		{
			get
			{
				if (_actionList == null)
				{
					ReadActionData();
				}
				return _actionList;
			}
		}

		public List<PandoraBoardData> BoardList
		{
			get
			{
				if (_boardList == null)
				{
					ReadBoardData();
				}
				return _boardList;
			}
		}

		public List<GoodsData> GiftPackageList
		{
			get
			{
				if (_giftPackageList == null)
				{
					ReadGiftPackageData();
				}
				return _giftPackageList;
			}
		}

		public Dictionary<int, GoodsData> GiftPackageDic
		{
			get
			{
				if (_giftPackageDic == null)
				{
					ReadGiftPackageData();
				}
				return _giftPackageDic;
			}
		}

		public List<PandoraIncentiveData> IncentiveList
		{
			get
			{
				if (_incentiveList == null)
				{
					ReadIncentiveData();
				}
				return _incentiveList;
			}
		}

		public Dictionary<int, List<Mail>> IncentiveMailsData
		{
			get
			{
				if (_incentiveMailsData == null)
				{
					_incentiveMailsData = new Dictionary<int, List<Mail>>();
				}
				return _incentiveMailsData;
			}
		}

		public PandoraNotifiers Notifiers => _pandoraNotifiers;

		public EventDispatcher<PanelMenuBtnEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelMenuBtnEvent>();
				}
				return _event;
			}
		}

		public bool MainNotifier => _mainNotifier;

		public bool[] PageNotifiers => _pagesNotifiers;

		private void Awake()
		{
			GetPandoraData();
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(4, UpdateIncentiveRecord);
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(7, UpdateServerTime);
				SingletonBase<PlayerMail>.Instance.Event.RemoveExistListener(7, OnVipMailkChanged);
				SingletonBase<PlayerMail>.Instance.Event.RemoveExistListener(3, OnVipMailkChanged);
				SingletonBase<PlayerMail>.Instance.Event.RemoveExistListener(4, OnVipMailkChanged);
				SingletonBase<PlayerMail>.Instance.Event.RemoveExistListener(1, OnReceiveMailList);
				SingletonBase<PlayerMall>.Instance.Event.RemoveExistListener(1, OnGiftPackageChanged);
				if ((bool)SceneExploration.Instance)
				{
					Event.RemoveExistListener(2, SceneExploration.Instance.ChangeToAirship);
				}
				if (_event != null)
				{
					_event.Dispose();
				}
				_event = null;
				_boardList = null;
				_giftPackageList = null;
				_incentiveList = null;
				_giftPackageDic = null;
				_incentiveTable = null;
				_incentiveRecord = null;
				_incentiveMailsData = null;
				_pandoraNotifiers = null;
				_pagesNotifiers = null;
			}
		}

		public void Init()
		{
			if (!_isInit)
			{
				SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(4, UpdateIncentiveRecord);
				SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(7, UpdateServerTime);
				SingletonBase<PlayerMail>.Instance.Event.AddNotExistListener(7, OnVipMailkChanged);
				SingletonBase<PlayerMail>.Instance.Event.AddNotExistListener(3, OnVipMailkChanged);
				SingletonBase<PlayerMail>.Instance.Event.AddNotExistListener(4, OnVipMailkChanged);
				SingletonBase<PlayerMail>.Instance.Event.AddNotExistListener(1, OnReceiveMailList);
				SingletonBase<PlayerMall>.Instance.Event.AddNotExistListener(1, OnGiftPackageChanged);
				if ((bool)SceneExploration.Instance)
				{
					Event.AddNotExistListener(2, SceneExploration.Instance.ChangeToAirship);
				}
				_loadNotifierDone = false;
				Timing.RunCoroutine(LoadNotifierData());
				SingletonBase<PlayerCurrency>.Instance.SendSyncIncentiveRecordCmd();
				SingletonBase<PlayerMail>.Instance.SendMailListReq();
				_isInit = true;
			}
		}

		private string GetVerPath(string dataType)
		{
			return string.Format(dataType, VER_KEYWORD_DEFINE[(int)BR.Edition]);
		}

		public void GetPandoraData()
		{
			_downloadBoardDataDone = false;
			_downloadActionDataDone = false;
			_downloadGiftPackageDataDone = false;
			_downloadIncentiveDone = false;
			_isNewBoardData = false;
			_isNewActionData = false;
			_isNewGiftPackageData = false;
			_isNewIncentive = false;
			Timing.RunCoroutine(DownloadData(DownloadPandoraStep.DownloadBoardData));
			Timing.RunCoroutine(DownloadData(DownloadPandoraStep.DownloadActionData));
			Timing.RunCoroutine(DownloadData(DownloadPandoraStep.DownloadGiftPackageData));
			Timing.RunCoroutine(DownloadData(DownloadPandoraStep.DownloadIncentiveData));
		}

		public void LoadPandoraLocalData()
		{
			_loadNotifierDone = false;
			Timing.RunCoroutine(LoadNotifierData());
		}

		public IEnumerator<float> DownloadPic(string pic, int picVersion, Action<Texture2D> downloadCB)
		{
			string versionKey = $"{PIC_VERSION_KEY}_{pic}_{picVersion}";
			int oldPicVersion = PlayerPrefs.GetInt(versionKey, -1);
			if (picVersion == oldPicVersion)
			{
				Texture2D localPic = GetPic(pic);
				if (localPic != null)
				{
					downloadCB(localPic);
					yield break;
				}
			}
			string downloadPicPath = GetDownloadPicPath(pic, picVersion);
			WWW www2 = new WWW(downloadPicPath);
			yield return Timing.WaitForOneFrame;
			string error3 = string.Empty;
			string errStr2 = string.Empty;
			while (!www2.isDone && string.IsNullOrEmpty(www2.error))
			{
				if (BR.GIsInternetNotReachable)
				{
					error3 = "Internet not reachable";
					break;
				}
				yield return Timing.WaitForOneFrame;
			}
			error3 = ((!string.IsNullOrEmpty(error3)) ? error3 : www2.error);
			error3 = ((!string.IsNullOrEmpty(error3) || !string.IsNullOrEmpty(www2.text)) ? error3 : "download pandora actopm pic is empty");
			if (!string.IsNullOrEmpty(error3))
			{
				errStr2 = $"www get pandora pic error: {error3}, {downloadPicPath}";
				Log.Error(errStr2);
				downloadCB?.Invoke(null);
				yield break;
			}
			string savePicPath = GetSavePicPath(pic);
			if (!Directory.Exists(Path.GetDirectoryName(savePicPath)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(savePicPath));
			}
			byte[] downloadPic = www2.bytes;
			File.WriteAllBytes(savePicPath, downloadPic);
			Texture2D downloadPicFile = GetPic(pic);
			downloadCB?.Invoke(downloadPicFile);
			PlayerPrefs.SetInt(versionKey, picVersion);
			PlayerPrefs.Save();
			www2.Dispose();
			www2 = null;
		}

		public IEnumerator<float> UpdateNotifierData(bool updateBtn = true)
		{
			yield return Timing.WaitForOneFrame;
			while (!IsLoadNotifiersDataDone() && !BR.GIsInternetNotReachable)
			{
				yield return Timing.WaitForOneFrame;
			}
			_pagesNotifiers[0] = Notifiers.actionDic.ContainsValue(value: true);
			_pagesNotifiers[1] = Notifiers.boardDic.ContainsValue(value: true);
			if (GiftPackageList != null)
			{
				List<GoodsData> DailyGiftPackage = SingletonBase<PlayerMall>.Instance.MallData.GetPageData(2);
				_pagesNotifiers[2] = false;
				for (int i = 0; i < DailyGiftPackage.Count; i++)
				{
					_pagesNotifiers[2] = DailyGiftPackage[i].BuyTimes == 0;
				}
			}
			IncentiveMailsData.Clear();
			if (IncentiveList != null)
			{
				for (int j = 0; j < IncentiveList.Count; j++)
				{
					List<Mail> IncentiveMails = CommonUtil.UnreadTargetMails(IncentiveList[j].mailID);
					if (IncentiveMails.Count > 0)
					{
						IncentiveMailsData.Add(j, IncentiveMails);
					}
				}
			}
			_pagesNotifiers[3] = IncentiveMailsData.Count > 0;
			_mainNotifier = _pagesNotifiers[0] || _pagesNotifiers[1] || _pagesNotifiers[3];
			PanelQuickBar panelQuickBar = BR.GCorePanelMgr.GetPanel<PanelQuickBar>("panel_main_quickbar");
			if ((bool)panelQuickBar)
			{
				panelQuickBar.UpdatePandoraNotice(_mainNotifier);
			}
			PanelPandora panelPandora = BR.GCorePanelMgr.GetPanel<PanelPandora>("panel_pandora");
			if ((bool)panelPandora)
			{
				panelPandora.UpdateNotifierUI();
				if (panelPandora.PageType == PageType.ACCRECHARGE)
				{
					panelPandora.UpdateDifference(updateBtn);
				}
			}
			SaveNotifierData();
		}

		public bool IsDownloadBoardDataDone()
		{
			return _downloadBoardDataDone;
		}

		public bool IsDownloadActionDataDone()
		{
			return _downloadActionDataDone;
		}

		public bool IsDownloadGiftPackageDataDone()
		{
			return _downloadGiftPackageDataDone;
		}

		public bool IsDownloadIncentiveDataDone()
		{
			return _downloadIncentiveDone;
		}

		public bool IsLoadNotifiersDataDone()
		{
			return _loadNotifierDone;
		}

		public bool IsNewData(DownloadPandoraStep step)
		{
			switch (step)
			{
			case DownloadPandoraStep.DownloadBoardData:
				return _isNewBoardData;
			case DownloadPandoraStep.DownloadActionData:
				return _isNewActionData;
			case DownloadPandoraStep.DownloadGiftPackageData:
				return _isNewGiftPackageData;
			case DownloadPandoraStep.DownloadIncentiveData:
				return _isNewIncentive;
			default:
				return false;
			}
		}

		private void SetNewDataFL(DownloadPandoraStep step)
		{
			switch (step)
			{
			case DownloadPandoraStep.DownloadBoardData:
				_isNewBoardData = true;
				break;
			case DownloadPandoraStep.DownloadActionData:
				_isNewActionData = true;
				break;
			case DownloadPandoraStep.DownloadGiftPackageData:
				_isNewGiftPackageData = true;
				break;
			case DownloadPandoraStep.DownloadIncentiveData:
				_isNewIncentive = true;
				break;
			}
		}

		public IEnumerator<float> DownloadData(DownloadPandoraStep step)
		{
			string webPath = GetPandoraPath();
			if (string.IsNullOrEmpty(webPath))
			{
				ReadData(step);
				yield break;
			}
			string versionPath = GetDownloadVersionPath(webPath, step);
			WWW www2 = new WWW(versionPath);
			yield return Timing.WaitForOneFrame;
			string error = string.Empty;
			while (!www2.isDone && string.IsNullOrEmpty(www2.error))
			{
				if (BR.GIsInternetNotReachable)
				{
					error = "Internet not reachable";
					break;
				}
				yield return Timing.WaitForOneFrame;
			}
			error = ((!string.IsNullOrEmpty(error)) ? error : www2.error);
			error = ((!string.IsNullOrEmpty(error) || !string.IsNullOrEmpty(www2.text)) ? error : "pandora version is empty");
			if (!string.IsNullOrEmpty(error))
			{
				string errStr = $"www get pandora {step} version err:{error}, {versionPath}";
				Log.Error(errStr);
				www2.Dispose();
				www2 = null;
				Log.Info("try download pandora[" + step.ToString() + "]:" + _retryDownloadCount);
				if (_retryDownloadCount < MAX_RETRY_DOWNLOAD_COUNT)
				{
					_retryDownloadCount++;
					if (MAX_RETRY_DOWNLOAD_COUNT != 20 && _retryDownloadCount % 20 == 0)
					{
						BR.GPatchConfig.TrySwitchPatchLine();
					}
					IEnumerator<float> enumerator = DownloadData(step);
					while (enumerator.MoveNext())
					{
						yield return Timing.WaitForOneFrame;
					}
				}
				else
				{
					ReadData(step);
				}
				yield break;
			}
			string saveVersionPath = GetSaveVersionPath(step);
			if (!Directory.Exists(Path.GetDirectoryName(saveVersionPath)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(saveVersionPath));
			}
			byte[] pandoraVersion = www2.bytes;
			string version = Encoding.Default.GetString(pandoraVersion);
			if (File.Exists(saveVersionPath))
			{
				byte[] versionLocal = File.ReadAllBytes(saveVersionPath);
				string strVersionLocal = Encoding.Default.GetString(versionLocal);
				if (strVersionLocal.Length > 0 && version.Equals(strVersionLocal))
				{
					ReadData(step);
					yield break;
				}
			}
			SetNewDataFL(step);
			File.WriteAllBytes(saveVersionPath, pandoraVersion);
			www2.Dispose();
			www2 = null;
			string filePath = GetDownloadDataPath(webPath, step);
			www2 = new WWW(filePath);
			yield return Timing.WaitForOneFrame;
			while (!www2.isDone && string.IsNullOrEmpty(www2.error))
			{
				if (BR.GIsInternetNotReachable)
				{
					error = "Internet not reachable";
					break;
				}
				yield return Timing.WaitForOneFrame;
			}
			error = ((!string.IsNullOrEmpty(error)) ? error : www2.error);
			error = ((!string.IsNullOrEmpty(error) || !string.IsNullOrEmpty(www2.text)) ? error : "pandora data is empty");
			if (!string.IsNullOrEmpty(error))
			{
				string errStr = $"www get pandora {step} data err:{error}, {filePath}";
				Log.Error(errStr);
				yield break;
			}
			byte[] pandoraData = www2.bytes;
			string savePath = GetSaveDataPath(step);
			if (!Directory.Exists(Path.GetDirectoryName(savePath)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(savePath));
			}
			File.WriteAllBytes(savePath, pandoraData);
			www2.Dispose();
			www2 = null;
			ReadData(step);
			Log.Info("pandora[" + step.ToString() + "]:finish");
		}

		private string GetDownloadVersionPath(string webPath, DownloadPandoraStep step)
		{
			string empty = string.Empty;
			switch (step)
			{
			case DownloadPandoraStep.DownloadBoardData:
				empty = GetVerPath("board/pandora_board{0}_version.txt");
				break;
			case DownloadPandoraStep.DownloadActionData:
				empty = GetVerPath("action/pandora_action{0}_version.txt");
				break;
			case DownloadPandoraStep.DownloadGiftPackageData:
				empty = GetVerPath("gift_package/pandora_gift_package{0}_version.txt");
				break;
			case DownloadPandoraStep.DownloadIncentiveData:
				empty = GetVerPath("incentive/incentive_table{0}_version.txt");
				break;
			default:
				empty = GetVerPath("board/pandora_board{0}_version.txt");
				break;
			}
			return $"{webPath}{empty}?v={(int)EpochTime.Current}";
		}

		private string GetSaveVersionPath(DownloadPandoraStep step)
		{
			string empty = string.Empty;
			switch (step)
			{
			case DownloadPandoraStep.DownloadBoardData:
				empty = GetVerPath("board/pandora_board{0}_version.txt");
				break;
			case DownloadPandoraStep.DownloadActionData:
				empty = GetVerPath("action/pandora_action{0}_version.txt");
				break;
			case DownloadPandoraStep.DownloadGiftPackageData:
				empty = GetVerPath("gift_package/pandora_gift_package{0}_version.txt");
				break;
			case DownloadPandoraStep.DownloadIncentiveData:
				empty = GetVerPath("incentive/incentive_table{0}_version.txt");
				break;
			default:
				empty = GetVerPath("board/pandora_board{0}_version.txt");
				break;
			}
			return GlobalFunc.CombineStr(Application.persistentDataPath, "/", empty);
		}

		private string GetDownloadDataPath(string webPath, DownloadPandoraStep step)
		{
			string empty = string.Empty;
			switch (step)
			{
			case DownloadPandoraStep.DownloadBoardData:
				empty = GetVerPath("board/pandora_board{0}.json");
				break;
			case DownloadPandoraStep.DownloadActionData:
				empty = GetVerPath("action/pandora_action{0}.json");
				break;
			case DownloadPandoraStep.DownloadGiftPackageData:
				empty = GetVerPath("gift_package/pandora_gift_package{0}.json");
				break;
			case DownloadPandoraStep.DownloadIncentiveData:
				empty = GetVerPath("incentive/incentive_table{0}.json");
				break;
			default:
				empty = GetVerPath("board/pandora_board{0}.json");
				break;
			}
			return $"{webPath}{empty}?v={(int)EpochTime.Current}";
		}

		private string GetSaveDataPath(DownloadPandoraStep step)
		{
			string empty = string.Empty;
			switch (step)
			{
			case DownloadPandoraStep.DownloadBoardData:
				empty = GetVerPath("board/pandora_board{0}.json");
				break;
			case DownloadPandoraStep.DownloadActionData:
				empty = GetVerPath("action/pandora_action{0}.json");
				break;
			case DownloadPandoraStep.DownloadGiftPackageData:
				empty = GetVerPath("gift_package/pandora_gift_package{0}.json");
				break;
			case DownloadPandoraStep.DownloadIncentiveData:
				empty = GetVerPath("incentive/incentive_table{0}.json");
				break;
			default:
				empty = GetVerPath("board/pandora_board{0}.json");
				break;
			}
			return GlobalFunc.CombineStr(Application.persistentDataPath, "/", empty);
		}

		private void ReadData(DownloadPandoraStep step)
		{
			switch (step)
			{
			case DownloadPandoraStep.DownloadBoardData:
				ReadBoardData();
				break;
			case DownloadPandoraStep.DownloadActionData:
				ReadActionData();
				break;
			case DownloadPandoraStep.DownloadGiftPackageData:
				ReadGiftPackageData();
				break;
			case DownloadPandoraStep.DownloadIncentiveData:
				ReadIncentiveData();
				break;
			}
		}

		private void ReadActionData()
		{
			_downloadActionDataDone = true;
			string path = GlobalFunc.CombineStr(Application.persistentDataPath, "/", GetVerPath("action/pandora_action{0}.json"));
			if (!File.Exists(path))
			{
				Debug.LogWarning("no action data");
				return;
			}
			string[] array = File.ReadAllLines(path);
			if (array.Length == 0)
			{
				Debug.LogError("empty action data");
				return;
			}
			PandoraActionDic pandoraActionDic = DeserializeActionData(array[0]);
			_actionList = pandoraActionDic.pandoraActionData.Values.ToList();
			_actionList.Sort();
		}

		private void ReadBoardData()
		{
			_downloadBoardDataDone = true;
			string path = GlobalFunc.CombineStr(Application.persistentDataPath, "/", GetVerPath("board/pandora_board{0}.json"));
			if (!File.Exists(path))
			{
				Debug.LogWarning("no board data");
				return;
			}
			string[] array = File.ReadAllLines(path);
			if (array.Length == 0)
			{
				Debug.LogError("empty board data");
				return;
			}
			PandoraBoardDic pandoraBoardDic = DeserializetBoardData(array[0]);
			_boardList = pandoraBoardDic.pandoraBoardDatas.Values.ToList();
			_boardList.Sort();
		}

		private void ReadGiftPackageData()
		{
			_downloadGiftPackageDataDone = true;
			_giftPackageList = SingletonBase<PlayerMall>.Instance.MallData.GetPageData(2);
		}

		private void ReadIncentiveData()
		{
			_downloadIncentiveDone = true;
			string path = GlobalFunc.CombineStr(Application.persistentDataPath, "/", GetVerPath("incentive/incentive_table{0}.json"));
			if (!File.Exists(path))
			{
				Debug.LogWarning("no incentive data");
				return;
			}
			string[] array = File.ReadAllLines(path);
			if (array.Length == 0)
			{
				Debug.LogError("empty incentive data");
				return;
			}
			PandoraIncentiveDic pandoraIncentiveDic = DeserializeIncentiveData(array[0]);
			List<PandoraIncentiveData> list = pandoraIncentiveDic.pandoraIncentiveData.Values.ToList();
			DateTime dateTime = ((_serverTime != 0) ? new DateTime(1970, 1, 1).AddSeconds(Convert.ToInt32(_serverTime)) : DateTime.Now);
			_incentiveList = new List<PandoraIncentiveData>();
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].type != 99)
				{
					DateTime dateTime2 = DateTime.ParseExact(list[i].startTime, "yyyyMMddHHmm", null, DateTimeStyles.AllowWhiteSpaces);
					DateTime dateTime3 = DateTime.ParseExact(list[i].endTime, "yyyyMMddHHmm", null, DateTimeStyles.AllowWhiteSpaces);
					if (dateTime >= dateTime2 && dateTime <= dateTime3)
					{
						_incentiveList.Add(list[i]);
					}
				}
				else
				{
					_incentiveList.Add(list[i]);
				}
			}
			_incentiveList.Sort();
		}

		private PandoraActionDic DeserializeActionData(string jsonParam)
		{
			JsonData jsonData = JsonMapper.ToObject(jsonParam);
			PandoraActionDic obj = null;
			JsonSerializationUtil.DeserializeObject(jsonData.ToJson(), ref obj);
			return obj;
		}

		private PandoraBoardDic DeserializetBoardData(string jsonParam)
		{
			JsonData jsonData = JsonMapper.ToObject(jsonParam);
			PandoraBoardDic obj = null;
			JsonSerializationUtil.DeserializeObject(jsonData.ToJson(), ref obj);
			return obj;
		}

		private PandoraGiftPackageDic DeserializeGiftPackageData(string jsonParam)
		{
			JsonData jsonData = JsonMapper.ToObject(jsonParam);
			PandoraGiftPackageDic obj = null;
			JsonSerializationUtil.DeserializeObject(jsonData.ToJson(), ref obj);
			return obj;
		}

		private PandoraIncentiveDic DeserializeIncentiveData(string jsonParam)
		{
			JsonData jsonData = JsonMapper.ToObject(jsonParam);
			PandoraIncentiveDic obj = null;
			JsonSerializationUtil.DeserializeObject(jsonData.ToJson(), ref obj);
			return obj;
		}

		public IEnumerator<float> LoadNotifierData()
		{
			PandoraNotifiers localNotifers = new PandoraNotifiers();
			if (PlayerPrefs.HasKey("PANDORA_NOTIFIER"))
			{
				PandoraLocalData localPandora = new PandoraLocalData();
				string pandoraUrl = PlayerPrefs.GetString("PANDORA_NOTIFIER");
				string pandorajson = WWW.UnEscapeURL(pandoraUrl);
				localPandora = JsonMapper.ToObject<PandoraLocalData>(pandorajson);
				if (localPandora.pandoraLocalData.ContainsKey(SingletonBase<PlayerGeneral>.Instance.Uid))
				{
					localNotifers = localPandora.pandoraLocalData[SingletonBase<PlayerGeneral>.Instance.Uid];
				}
			}
			yield return Timing.WaitForOneFrame;
			while (!IsDownloadBoardDataDone() && !IsDownloadActionDataDone() && !IsDownloadGiftPackageDataDone() && !IsDownloadIncentiveDataDone() && !BR.GIsInternetNotReachable)
			{
				yield return Timing.WaitForOneFrame;
			}
			SingletonBase<PlayerCurrency>.Instance.SendSyncServerTimeCmd();
			if (ActionList != null)
			{
				for (int l = 0; l < ActionList.Count; l++)
				{
					if (!localNotifers.actionDic.ContainsKey(ActionList[l].title))
					{
						localNotifers.actionDic.Add(ActionList[l].title, value: true);
					}
				}
				for (int k = 0; k < localNotifers.actionDic.Count; k++)
				{
					string oldNotifyKey2 = localNotifers.actionDic.ElementAt(k).Key;
					for (int n = 0; n < ActionList.Count && !(oldNotifyKey2 == ActionList[n].title); n++)
					{
						if (n == ActionList.Count - 1)
						{
							localNotifers.actionDic.Remove(oldNotifyKey2);
						}
					}
				}
			}
			if (BoardList != null)
			{
				for (int j = 0; j < BoardList.Count; j++)
				{
					if (!localNotifers.boardDic.ContainsKey(BoardList[j].title))
					{
						localNotifers.boardDic.Add(BoardList[j].title, value: true);
					}
				}
				for (int i = 0; i < localNotifers.boardDic.Count; i++)
				{
					string oldNotifyKey = localNotifers.boardDic.ElementAt(i).Key;
					for (int m = 0; m < BoardList.Count && !(oldNotifyKey == BoardList[m].title); m++)
					{
						if (m == BoardList.Count - 1)
						{
							localNotifers.boardDic.Remove(oldNotifyKey);
						}
					}
				}
			}
			_pandoraNotifiers = localNotifers;
			SaveNotifierData();
			_loadNotifierDone = true;
			Timing.RunCoroutine(UpdateNotifierData());
		}

		private void SaveNotifierData()
		{
			string @string = PlayerPrefs.GetString("PANDORA_NOTIFIER");
			string json = WWW.UnEscapeURL(@string);
			PandoraLocalData pandoraLocalData = JsonMapper.ToObject<PandoraLocalData>(json);
			if (pandoraLocalData == null)
			{
				pandoraLocalData = new PandoraLocalData();
			}
			if (pandoraLocalData.pandoraLocalData == null)
			{
				pandoraLocalData.pandoraLocalData = new Dictionary<string, PandoraNotifiers>();
			}
			if (pandoraLocalData.pandoraLocalData.ContainsKey(SingletonBase<PlayerGeneral>.Instance.Uid))
			{
				pandoraLocalData.pandoraLocalData[SingletonBase<PlayerGeneral>.Instance.Uid] = Notifiers;
			}
			else
			{
				pandoraLocalData.pandoraLocalData.Add(SingletonBase<PlayerGeneral>.Instance.Uid, Notifiers);
			}
			string s = JsonConvert.SerializeObject(pandoraLocalData);
			string value = WWW.EscapeURL(s);
			PlayerPrefs.SetString("PANDORA_NOTIFIER", value);
		}

		private static DateTime ToUtcDate(string rawDate)
		{
			DateTime value = DateTime.ParseExact(rawDate, "yyyyMMddHHmm", CultureInfo.InvariantCulture);
			value -= new TimeSpan(8, 0, 0);
			return DateTime.SpecifyKind(value, DateTimeKind.Utc);
		}

		private string GetPandoraPath()
		{
			ConfigPatch config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigPatch>();
			if (string.IsNullOrEmpty(config.PatchServerDefault))
			{
				return null;
			}
			PatchServer defaultPatchServer = config.GetDefaultPatchServer();
			return defaultPatchServer.PandoraPathUri;
		}

		private string GetDownloadPicPath(string pic, int picVersion)
		{
			string pandoraPath = GetPandoraPath();
			return $"{pandoraPath}{PIC_PATH}{pic}?v={picVersion}";
		}

		private string GetSavePicPath(string pic)
		{
			return $"{Application.persistentDataPath}/{PIC_PATH}{pic}";
		}

		private Texture2D GetPic(string pic)
		{
			string savePicPath = GetSavePicPath(pic);
			if (!File.Exists(savePicPath))
			{
				return null;
			}
			byte[] data = File.ReadAllBytes(savePicPath);
			Texture2D texture2D = new Texture2D(16, 16, TextureFormat.ARGB32, mipmap: false);
			texture2D.LoadImage(data);
			return texture2D;
		}

		private void UpdateIncentiveRecord(CurrencyEvent evt)
		{
			CurrencyRpcIncentiveRecord currencyRpcIncentiveRecord = (CurrencyRpcIncentiveRecord)evt.EventArgs;
			_incentiveRecord = currencyRpcIncentiveRecord.RecordDic;
			Timing.RunCoroutine(UpdateNotifierData(updateBtn: false));
		}

		private void UpdateServerTime(CurrencyEvent evt)
		{
			CurrencyRpcServerTimeEventArgs currencyRpcServerTimeEventArgs = (CurrencyRpcServerTimeEventArgs)evt.EventArgs;
			_serverTime = currencyRpcServerTimeEventArgs.ServerTime;
			ReadIncentiveData();
			Timing.RunCoroutine(UpdateNotifierData());
		}

		private void OnVipMailkChanged(MailEvent evt)
		{
			SingletonBase<PlayerMail>.Instance.SendMailListReq();
		}

		private void OnReceiveMailList(MailEvent evt)
		{
			IncentiveMailsData.Clear();
			if (IncentiveList != null)
			{
				for (int i = 0; i < IncentiveList.Count; i++)
				{
					List<Mail> list = CommonUtil.UnreadTargetMails(IncentiveList[i].mailID);
					if (list.Count > 0)
					{
						IncentiveMailsData.Add(i, list);
					}
				}
			}
			Timing.RunCoroutine(UpdateNotifierData());
		}

		private void OnGiftPackageChanged(MallEvent evt)
		{
			Timing.RunCoroutine(UpdateNotifierData());
		}
	}
}
