using System.Collections.Generic;
using Game.Avg;
using Game.Avg.Assets;
using Game.Avg.Event;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Res;
using Game.Gui.Component.Common.Remote;
using Game.Res;
using Game.Res.Audio;
using Game.Res.AvgRes;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Panel
{
	public sealed class PanelAvgWindow : AvgPanelBase
	{
		private const int _TYPE_WIRTER_SFX_KEY = 99999;

		private const int _NEXT_CLICK_SFX_KEY = 88888;

		[SerializeField]
		private AvgUIOptions _avgOptions;

		[SerializeField]
		private AvgUIDialogue _avgDialogue;

		[SerializeField]
		private AvgUIDialogue _avgDialogueFace;

		[SerializeField]
		private AvgUICharPoss _avgCharPoss;

		[SerializeField]
		private UIWidget _touch;

		[SerializeField]
		private UIButton _avgNext;

		[SerializeField]
		private UIButton _btnSkip;

		[SerializeField]
		private UIButton _btnAuto;

		[SerializeField]
		private float _fasterSpeed;

		[SerializeField]
		private GameObject _dialogueObj;

		private EventDispatcher<AvgEvent> _event;

		public int StartFrameIndex;

		private List<AssetsLoadManager> _assetsMgrs;

		private AvgPlayData _avgPlayData;

		private int _curFrameIdx;

		private bool _initDone;

		private bool _playAssetLoaded;

		private bool _inFaster;

		private UIEventListener _touchEvent;

		private AudioRes _typingPlayer;

		private AudioRes _nextClickPlayer;

		private AudioRes _bgmPlayer;

		private AudioRes _sfxPlayer;

		private AudioRes _voicePlayer;

		private int _triggerID;

		private ResAgent _resAgent;

		private float _fasterTimer;

		public EventDispatcher<AvgEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<AvgEvent>();
				}
				return _event;
			}
		}

		public override AvgTemplate TemplateType => AvgTemplate.Template2;

		private bool _isEditorPreview => false;

		private AssetsLoadManager _currAssetsLoadManager
		{
			get
			{
				if (_assetsMgrs == null || _assetsMgrs.Count == 0)
				{
					return null;
				}
				return _assetsMgrs[_assetsMgrs.Count - 1];
			}
			set
			{
				if (value == null)
				{
					if (_assetsMgrs != null)
					{
						for (int i = 0; i < _assetsMgrs.Count; i++)
						{
							DoClearLoadMgr(_assetsMgrs[i]);
						}
						_assetsMgrs.Clear();
						_assetsMgrs = null;
					}
				}
				else
				{
					if (_assetsMgrs == null)
					{
						_assetsMgrs = new List<AssetsLoadManager>();
					}
					value.Event.AddNotExistListener(1, OnAssetMgrComplete);
					_assetsMgrs.Add(value);
				}
			}
		}

		private void DoClearLoadMgr(AssetsLoadManager _assetsMgr)
		{
			_assetsMgr.Event.RemoveExistListener(1, OnAssetMgrComplete);
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
			_resAgent = base.gameObject.AddComponent<ResAgent>();
			UIEventListener.Get(_btnSkip.gameObject).onClick = OnSkipClick;
			UIEventListener.Get(_btnAuto.gameObject).onClick = OnAutoClick;
		}

		private void Update()
		{
			if (PlatformDefine.Type == PlatformsType.Web)
			{
				InputeChecker();
			}
			if (_inFaster)
			{
				if (_fasterTimer > _fasterSpeed)
				{
					_fasterTimer = 0f;
					if (_touchEvent.onClick != null && _curFrameIdx <= _avgPlayData.dialogueFrames.Count - 2)
					{
						_touchEvent.onClick(null);
					}
					else
					{
						DoPlayEndingOptions(null);
					}
				}
				else
				{
					_fasterTimer += Time.deltaTime;
				}
				_avgDialogue.FinishTyping();
				_avgDialogueFace.FinishTyping();
			}
			if (_avgDialogueFace.gameObject.activeSelf && _avgDialogueFace.IsTyping)
			{
				if (_typingPlayer != null)
				{
					_typingPlayer.PlayCtrl.Play();
				}
				_avgNext.gameObject.SetGoActive(bActive: false);
			}
			else if (_avgDialogue.gameObject.activeSelf && _avgDialogue.IsTyping)
			{
				if (_typingPlayer != null)
				{
					_typingPlayer.PlayCtrl.Play();
				}
				_avgNext.gameObject.SetGoActive(bActive: false);
			}
			else if (_avgPlayData != null && _curFrameIdx == _avgPlayData.FrameCount - 1 && _avgPlayData.ending.type == EndingType.Options && _avgPlayData.EndingOptions.Count != 0)
			{
				_touchEvent.onClick = DoPlayEndingOptions;
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if (!_initDone)
			{
				Init();
			}
			if (_touchEvent.onClick == null)
			{
				_touchEvent.onClick = DoPlayNextFrame;
			}
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.RefreshReturnBtn();
			}
		}

		protected override void OnPanelDisable()
		{
			ResetAudioPlayer();
			UnInit();
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.RefreshReturnBtn();
			}
		}

		protected override void OnPanelDestroy()
		{
			_resAgent = null;
		}

		private void InputeChecker()
		{
			if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space) || RemoteInput.GetKeyDown(RemoteKey.Key1))
			{
				if (_avgPlayData.ending.type == EndingType.Options && _avgPlayData.EndingOptions.Count != 0 && _curFrameIdx == _avgPlayData.FrameCount - 1)
				{
					DoPlayEndingOptions(null);
				}
				else if (_curFrameIdx <= _avgPlayData.FrameCount - 1)
				{
					DoPlayNextFrame(base.gameObject);
				}
			}
		}

		private void ResetFaster()
		{
			UIToggle component = _btnAuto.gameObject.GetComponent<UIToggle>();
			component.Set(state: false);
			_inFaster = false;
			_fasterTimer = 0f;
		}

		private void OnAutoClick(GameObject go)
		{
			_inFaster = !_inFaster;
			UIToggle component = _btnAuto.gameObject.GetComponent<UIToggle>();
			component.Set(_inFaster);
		}

		private void OnSkipClick(GameObject go)
		{
			if (_playAssetLoaded)
			{
				DoPlayEnding();
				ResetFaster();
			}
		}

		private bool InitSingleton()
		{
			if (GameRuntime.IsShuttingDown)
			{
				return false;
			}
			return true;
		}

		private void Init()
		{
			if (!_initDone)
			{
				_initDone = true;
				_btnSkip.isEnabled = false;
				_btnAuto.isEnabled = false;
				_currAssetsLoadManager = new AssetsLoadManager();
				int depth = _touch.depth + 1;
				_touchEvent = _touch.gameObject.GetComponent<UIEventListener>();
				_touchEvent.onClick = DoPlayNextFrame;
				_avgOptions.Active = false;
				_avgOptions.Depth = depth;
				_avgOptions.Event.AddNotExistListener(1, OnAvgOptionsSelected);
				_avgDialogue.TypingFinishCallBack = OnTypeFinish;
				_avgDialogueFace.TypingFinishCallBack = OnTypeFinish;
				_btnSkip.gameObject.SetGoActive(bActive: true);
				ResetFaster();
			}
		}

		private void UnInit()
		{
			if (_initDone)
			{
				_touchEvent.onClick = null;
				_touchEvent = null;
				_avgPlayData = null;
				_curFrameIdx = 0;
				_playAssetLoaded = false;
				_initDone = false;
				_bgmPlayer = null;
				_voicePlayer = null;
				_sfxPlayer = null;
			}
			_avgOptions.Event.RemoveExistListener(1, OnAvgOptionsSelected);
			_avgCharPoss.ClearModel();
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_currAssetsLoadManager.Dispose();
			_currAssetsLoadManager = null;
			ResetFaster();
		}

		private void OnAssetMgrComplete(AssetsLoadManagerEvent evt)
		{
			_playAssetLoaded = true;
			BR.GPanelMgr.UnRegPureNeedShow("LoadAvg");
			_btnSkip.isEnabled = true;
			_btnAuto.isEnabled = true;
			_typingPlayer = _currAssetsLoadManager.GetCommonAudioAssets(99999);
			_typingPlayer.gameObject.SetGoActive(bActive: true);
			_nextClickPlayer = _currAssetsLoadManager.GetCommonAudioAssets(88888);
			_nextClickPlayer.gameObject.SetGoActive(bActive: true);
			Event.Dispatch(6, new AvgEvent());
			DoPlayNextFrame(null);
		}

		private void Clear()
		{
			_playAssetLoaded = false;
			_curFrameIdx = -1;
			_avgOptions.Active = false;
			_touchEvent.onClick = DoPlayNextFrame;
			PlayPause(pause: false);
		}

		public void ClearPlayData()
		{
			SetAndPlay(null);
		}

		public void SetAndPlay(int avgID, bool resetUI)
		{
			string folder = $"data/avg/data/{avgID.ToString()}";
			string file = avgID.ToString();
			BR.GPanelMgr.RegPureNeedShow("LoadAvg");
			ResAgentCmd<ScriptableObject> resAgentCmd = new ResAgentCmd<ScriptableObject>();
			AvgResSpec avgResSpec = new AvgResSpec();
			avgResSpec.SetDataToLoad(folder, file);
			resAgentCmd.Spec = avgResSpec;
			_resAgent.AddCommand(Game.Res.ResType.AvgData, file, resAgentCmd);
			_resAgent.CallBack = delegate
			{
				AvgPlayData avgPlayData = _resAgent.GetObject<ScriptableObject>(Game.Res.ResType.AvgData, file) as AvgPlayData;
				SetAndPlay(avgPlayData, resetUI);
				IsPlayDone = false;
				BR.GPanelMgr.UnRegPureNeedShow("LoadAvg");
			};
			_resAgent.ExecuteAllCmd(0f);
		}

		public void SetAndPlay(AvgPlayData avgPlayData, bool resetUI = true)
		{
			_avgPlayData = avgPlayData;
			BR.GPanelMgr.RegPureNeedShow("LoadAvg");
			_avgDialogueFace.RestDialogue();
			_avgDialogue.RestDialogue();
			_triggerID = avgPlayData.TriggerID;
			Clear();
			ResetAudioPlayer();
			if (avgPlayData != null)
			{
				Event.Dispatch(5, new AvgEvent());
				_currAssetsLoadManager.SetPlayData(avgPlayData);
				_currAssetsLoadManager.PreloadAndPlay();
			}
		}

		private void OnAvgOptionsSelected(AvgUIOptionsEvent evt)
		{
			List<Option> endingOptions = _avgPlayData.EndingOptions;
			int selectedIndex = _avgOptions.SelectedIndex;
			int triggerAvgID = 0;
			int triggerEventID = 0;
			if (selectedIndex >= 0 && selectedIndex < endingOptions.Count)
			{
				if (endingOptions[selectedIndex].eventID > 0)
				{
					triggerEventID = endingOptions[selectedIndex].eventID;
				}
				if (endingOptions[selectedIndex].avgID > 0)
				{
					triggerAvgID = endingOptions[selectedIndex].avgID;
				}
			}
			_avgOptions.Active = false;
			DoPlayEndingContinue(triggerAvgID, triggerEventID, selectedIndex);
		}

		private void DoPlayNextFrame(GameObject go)
		{
			if (!_playAssetLoaded)
			{
				return;
			}
			if ((_avgDialogue.IsTyping && go != null) || (_avgDialogueFace.IsTyping && go != null))
			{
				_avgDialogue.FinishTyping();
				_avgDialogueFace.FinishTyping();
				return;
			}
			if (StartFrameIndex != 0)
			{
				_curFrameIdx = StartFrameIndex - 2;
				StartFrameIndex = 0;
			}
			_nextClickPlayer.PlayCtrl.Play();
			int num = _curFrameIdx + 1;
			DialogueFrame dialogueFrame = _avgPlayData.GetDialogueFrame(num);
			if (dialogueFrame == null)
			{
				PlayEnding();
				ResetFaster();
				return;
			}
			_curFrameIdx = num;
			UpdateTextAndModel(dialogueFrame);
			UpdateAudio(_avgPlayData.GetBgm(_curFrameIdx), _currAssetsLoadManager.Bgm, ref _bgmPlayer, loop: true, Game.Res.Audio.AudioType.Bgm);
			UpdateAudio(dialogueFrame.voice.id, _currAssetsLoadManager.Voice, ref _voicePlayer, loop: false, Game.Res.Audio.AudioType.Voice);
			UpdateAudio(dialogueFrame.sfx.id, _currAssetsLoadManager.Sfx, ref _sfxPlayer, loop: false, Game.Res.Audio.AudioType.Sfx);
		}

		private void PlayPause(bool pause)
		{
			SetTouchEnable(!pause);
		}

		private void SetTouchEnable(bool enable)
		{
			_touch.gameObject.GetComponent<BoxCollider>().enabled = enable;
		}

		private void DoPlayEnding()
		{
			UpdateAudio(_avgPlayData.GetBgm(_avgPlayData.FrameCount - 2), _currAssetsLoadManager.Bgm, ref _bgmPlayer, loop: true, Game.Res.Audio.AudioType.Bgm);
			if (_avgPlayData.ending.type == EndingType.Options && _avgPlayData.EndingOptions.Count != 0)
			{
				for (int i = _curFrameIdx; i < _avgPlayData.FrameCount - 1; i++)
				{
					DoPlayNextFrame(null);
				}
				DoPlayEndingOptions(null);
			}
			else
			{
				PlayEnding();
			}
		}

		private IEnumerator<float> Release()
		{
			while (BR.GResMgr.IsUnloading)
			{
				yield return Timing.WaitForOneFrame;
			}
			_dialogueObj.SetGoActive(bActive: false);
			_touchEvent.onClick = null;
			Event.Dispatch(2, new AvgEvent(0, _triggerID, _avgPlayData.bgmStatus.type));
		}

		private void PlayEnding()
		{
			IsPlayDone = true;
			_currAssetsLoadManager.ReleaseAssets(isUnloadUnuseRes: false);
			if (_resAgent != null)
			{
				_resAgent.ReleaseAllRes();
			}
			Timing.RunCoroutine(Release());
		}

		private void DoPlayEndingContinue(int triggerAvgID, int triggerEventID, int editorPrivewEventAvgsIdx)
		{
			if (triggerAvgID > 0 || triggerEventID > 0)
			{
				if (triggerAvgID != 0)
				{
					SetAndPlay(triggerAvgID, resetUI: false);
					if (triggerEventID != 0)
					{
						Event.Dispatch(3, new AvgEvent(triggerAvgID, triggerEventID, _avgPlayData.bgmStatus.type));
					}
				}
				else
				{
					Event.Dispatch(3, new AvgEvent(triggerAvgID, triggerEventID, _avgPlayData.bgmStatus.type));
					Event.Dispatch(2, new AvgEvent(triggerAvgID, _triggerID, _avgPlayData.bgmStatus.type));
				}
			}
			else
			{
				Event.Dispatch(2, new AvgEvent(triggerAvgID, _triggerID, _avgPlayData.bgmStatus.type));
			}
		}

		private void UpdateTextAndModel(DialogueFrame df)
		{
			int charID = 0;
			_dialogueObj.SetGoActive(bActive: true);
			if (df.character.charID != 0)
			{
				_avgCharPoss.SetModel(_currAssetsLoadManager.Char, df);
			}
			if (df.character.displayName)
			{
				charID = df.character.speaker;
			}
			if (df.charPos == AvgCharPos.Center)
			{
				_avgDialogueFace.gameObject.SetGoActive(bActive: true);
				_avgDialogue.gameObject.SetGoActive(bActive: false);
				_avgDialogueFace.SetNameTextFontSize(df.nameSize);
				_avgDialogueFace.SetContentFontSize(df.contentSize);
				if (df.itemID > 0)
				{
					_avgDialogueFace.SetItemAndDialogue(df);
					_avgDialogueFace.SetActiveLefttName(active: true);
				}
				else
				{
					_avgDialogueFace.SetCharAndDialogue(charID, df.strID, df, base.SwitchTWVersion);
				}
			}
			else
			{
				_avgDialogueFace.gameObject.SetGoActive(bActive: false);
				_avgDialogue.gameObject.SetGoActive(bActive: true);
				_avgDialogue.SetNameTextFontSize(df.nameSize);
				_avgDialogue.SetContentFontSize(df.contentSize);
				if (df.itemID > 0)
				{
					_avgDialogue.SetItemAndDialogue(df);
					_avgDialogue.SetActiveLefttName(active: true);
				}
				else
				{
					_avgDialogue.SetCharAndDialogue(charID, df.strID, df, base.SwitchTWVersion);
				}
			}
		}

		private void OnTypeFinish()
		{
			if (_avgDialogue.gameObject.activeSelf || _avgDialogueFace.gameObject.activeSelf)
			{
				_avgNext.gameObject.SetGoActive(bActive: true);
			}
		}

		private void DoPlayEndingOptions(GameObject go)
		{
			_avgOptions.DataBind(_avgPlayData.EndingOptions);
			if (_avgPlayData.EndingOptions.Count > 0)
			{
				_avgOptions.Active = true;
			}
			_btnSkip.gameObject.SetGoActive(bActive: false);
			if (_inFaster)
			{
				_inFaster = false;
			}
		}

		private void UpdateAudio(int id, AssetsLoadAudio assetsAudio, ref AudioRes res, bool loop, Game.Res.Audio.AudioType type)
		{
			if (assetsAudio == null)
			{
				return;
			}
			string clipName = assetsAudio.GetClipName(id);
			if (clipName == null)
			{
				if (res != null)
				{
					BR.GAudioMgr.Stop(type, 0f);
				}
				return;
			}
			AudioChannel channel = BR.GAudioMgr.GetChannel(Game.Res.Audio.AudioType.Bgm, 0);
			if (type == Game.Res.Audio.AudioType.Bgm && channel.PlayingCmd != null)
			{
				if (!channel.PlayingCmd.Clip.name.Equals(clipName))
				{
					res = assetsAudio.GetAsset(id) as AudioRes;
					res.gameObject.SetGoActive(bActive: true);
					res.PlayCtrl.Loop = loop;
					res.PlayCtrl.Play();
				}
			}
			else
			{
				res = assetsAudio.GetAsset(id) as AudioRes;
				res.gameObject.SetGoActive(bActive: true);
				res.PlayCtrl.Loop = loop;
				res.PlayCtrl.Play();
			}
		}

		private void ResetAudioPlayer()
		{
			if (_bgmPlayer != null)
			{
				_bgmPlayer = null;
			}
			if (_sfxPlayer != null)
			{
				_sfxPlayer = null;
			}
			if (_voicePlayer != null)
			{
				_voicePlayer = null;
			}
		}

		public void EditorPreview(AvgPlayData avgPlayData, int[] eventAvgs)
		{
			SetAndPlay(avgPlayData);
			ResetFaster();
		}
	}
}
