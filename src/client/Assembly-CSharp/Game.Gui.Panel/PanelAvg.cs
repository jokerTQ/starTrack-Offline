#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Avg;
using Game.Avg.Assets;
using Game.Avg.Event;
using Game.Avg.Fx;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Res;
using Game.Res;
using Game.Res.Atlas;
using Game.Res.Audio;
using Game.Res.AvgRes;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public sealed class PanelAvg : AvgPanelBase
	{
		[Serializable]
		private class Fx
		{
			public FxCameraShake CamreaShake;

			public FxFade Fade;

			public FxZoomIn ZoomIn;

			public void Clear()
			{
				Fade.FadeStop();
				ZoomIn.ZoomRevertAll();
			}
		}

		private const int _TYPE_WIRTER_SFX_KEY = 99999;

		private const int _NEXT_CLICK_SFX_KEY = 88888;

		[SerializeField]
		private AvgUIButton _avgAuto;

		[SerializeField]
		private AvgUIButton _avgSkip;

		[SerializeField]
		private AvgUIButton _avgNext;

		[SerializeField]
		private AvgUIOptions _avgOptions;

		[SerializeField]
		private AvgUILog _avgLog;

		[SerializeField]
		private UISprite _backgroundSpr;

		[SerializeField]
		private Fx _fx;

		[SerializeField]
		private float _fasterSpeed;

		[SerializeField]
		private AvgUIDialogue _avgDialogue;

		[SerializeField]
		private UIWidget _touch;

		[SerializeField]
		private GameObject _bgMemory;

		[SerializeField]
		private AvgUICharPoss _avgCharPoss;

		[SerializeField]
		private UISprite _avgImage;

		[SerializeField]
		private UIPlayTween _tweenCtrl;

		[SerializeField]
		private UITweener _bloodFx;

		private EventDispatcher<AvgEvent> _event;

		private UIEventListener _touchEvent;

		private List<AssetsLoadManager> _assetsMgrs;

		private AvgPlayData _avgPlayData;

		private FxFade _fxFadeBlackSpr;

		private int _curFrameIdx;

		private float _fasterTimer;

		private bool _initDone;

		private bool _playAssetLoaded;

		private bool _inFaster;

		private bool _isSameBg;

		private int _triggerID;

		private AudioRes _bgmPlayer;

		private AudioRes _sfxPlayer;

		private AudioRes _voicePlayer;

		private AudioRes _typingPlayer;

		private AudioRes _nextClickPlayer;

		private AudioChannel _bgm;

		private AudioChannel _typeing;

		private bool _charFadeOutFlag;

		private ResAgent _resAgent;

		public int StartFrameIndex;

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
			private set
			{
				_event = value;
			}
		}

		public override AvgTemplate TemplateType => AvgTemplate.Template1;

		public bool IsInitDone => _initDone;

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
							DoClearAssetsLoadManager(_assetsMgrs[i]);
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

		private void DoClearAssetsLoadManager(AssetsLoadManager _assetsMgr)
		{
			_assetsMgr?.Event.RemoveExistListener(1, OnAssetMgrComplete);
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
			_resAgent = base.gameObject.AddComponent<ResAgent>();
		}

		private void Update()
		{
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
						CtrlCallNextStep();
					}
				}
				else
				{
					_fasterTimer += Time.deltaTime;
				}
				_avgDialogue.FinishTyping();
			}
			if (_avgDialogue.IsTyping)
			{
				if (_typingPlayer != null)
				{
					_typingPlayer.PlayCtrl.Play();
				}
				_avgNext.gameObject.SetGoActive(bActive: false);
				return;
			}
			if (_avgPlayData != null && _curFrameIdx == _avgPlayData.FrameCount - 1)
			{
				if (_avgPlayData.ending.type == EndingType.Options && _avgPlayData.EndingOptions.Count != 0)
				{
					_touchEvent.onClick = DoPlayEndingOptions;
				}
				_avgAuto.Active = false;
				_avgSkip.Active = false;
			}
			if (!(_avgPlayData != null) || _curFrameIdx == -1 || _avgDialogue.IsTyping)
			{
				return;
			}
			DialogueFrame dialogueFrame = _avgPlayData.GetDialogueFrame(_curFrameIdx);
			if (!_charFadeOutFlag && dialogueFrame.CharFadeOut)
			{
				if (dialogueFrame.charPos == AvgCharPos.Right)
				{
					_tweenCtrl.tweenGroup = 199;
					_tweenCtrl.Play(forward: true);
				}
				else if (dialogueFrame.charPos == AvgCharPos.Left)
				{
					_tweenCtrl.tweenGroup = 299;
					_tweenCtrl.Play(forward: true);
				}
				_charFadeOutFlag = true;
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
			// 协会报道等 AVG 播完回到地区地图时，藏在底下的 panel_delegation 的任务详情
			// 返回事件还留在栈顶（它的 TweenClose 在 AVG 顶上来时没跑完，onFinished 不会来），
			// 导致第一次点「返回」只关掉那张看不见的 Paper。AVG 收起时把它摘掉。
			if ((bool)BR.GCorePanelMgr)
			{
				PanelDelegation gamePanelDelegation = BR.GCorePanelMgr.GetPanel("panel_delegation") as PanelDelegation;
				if (gamePanelDelegation != null)
				{
					gamePanelDelegation.DropReturnEvent();
				}
			}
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
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void Clear()
		{
			_playAssetLoaded = false;
			_curFrameIdx = -1;
			_avgOptions.Active = false;
			if (_touchEvent != null)
			{
				_touchEvent.onClick = DoPlayNextFrame;
			}
			if (_fx != null)
			{
				_fx.Clear();
			}
		}

		public void ClearPlayData()
		{
			SetAndPlay(null);
		}

		public void SetAndPlay(int avgID, bool resetUI)
		{
			string folder = $"data/avg/data/{avgID.ToString()}";
			string file = avgID.ToString();
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.RegPureNeedShow("LoadAvg");
			}
			ResAgentCmd<ScriptableObject> resAgentCmd = new ResAgentCmd<ScriptableObject>();
			AvgResSpec avgResSpec = new AvgResSpec();
			avgResSpec.SetDataToLoad(folder, file);
			resAgentCmd.Spec = avgResSpec;
			_resAgent.AddCommand(Game.Res.ResType.AvgData, file, resAgentCmd);
			_resAgent.CallBack = delegate
			{
				AvgPlayData avgPlayData = _resAgent.GetObject<ScriptableObject>(Game.Res.ResType.AvgData, file) as AvgPlayData;
				SetAndPlay(avgPlayData, resetUI);
				if ((bool)BR.GPanelMgr)
				{
					BR.GPanelMgr.UnRegPureNeedShow("LoadAvg");
				}
			};
			_resAgent.ExecuteAllCmd(0f);
		}

		public void SetAndPlay(AvgPlayData avgPlayData, bool resetUI = true)
		{
			_avgPlayData = avgPlayData;
			_triggerID = avgPlayData.TriggerID;
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.RegPureNeedShow("LoadAvg");
			}
			ResetAudioPlayer();
			Clear();
			if (resetUI)
			{
				_avgCharPoss.ClearModel();
				_avgLog.Reset();
				_avgDialogue.RestDialogue();
			}
			if (avgPlayData != null)
			{
				Event.Dispatch(5, new AvgEvent());
				ResetPosition();
				_currAssetsLoadManager.SetPlayData(avgPlayData);
				_currAssetsLoadManager.PreloadAndPlay();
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
				_currAssetsLoadManager = new AssetsLoadManager();
				int depth = _touch.depth + 1;
				_touchEvent = _touch.gameObject.GetComponent<UIEventListener>();
				_touchEvent.onClick = DoPlayNextFrame;
				_avgOptions.Active = false;
				_avgOptions.Depth = depth;
				_avgOptions.Event.AddNotExistListener(1, OnAvgOptionsSelected);
				_avgAuto.Active = false;
				_avgSkip.Active = false;
				_avgSkip.Event.AddNotExistListener(1, OnAvgSkipEvent);
				_avgAuto.Event.AddNotExistListener(1, OnAvgAutoEvent);
				_avgLog.Event.AddNotExistListener(1, OnAvgLogEvent);
				_avgLog.Event.AddNotExistListener(2, OnAvgLogEvent);
				GameObject gameObject = _fx.CamreaShake.transform.parent.gameObject.AddChild(_fx.Fade.gameObject);
				_fxFadeBlackSpr = gameObject.GetComponent<FxFade>();
				_fxFadeBlackSpr.Event.AddNotExistListener(1, OnFxFadeBlackSprEvent);
				_fxFadeBlackSpr.Event.AddNotExistListener(2, OnFxFadeBlackSprEvent);
				_fx.Fade.Event.AddNotExistListener(1, OnFxFadeSprEvent);
				_fx.Fade.Event.AddNotExistListener(2, OnFxFadeSprEvent);
				_avgDialogue.TypingFinishCallBack = OnTypeFinish;
				Transform transform = base.transform.Find("fx");
				if (transform != null)
				{
					transform.gameObject.SetGoActive(bActive: true);
				}
				ResetFaster();
			}
		}

		private void UnInit()
		{
			if (_initDone)
			{
				_touchEvent.onClick = null;
				_touchEvent = null;
				_bgmPlayer = null;
				_voicePlayer = null;
				_sfxPlayer = null;
				_avgPlayData = null;
				_curFrameIdx = 0;
				_playAssetLoaded = false;
				ResetFaster();
				_avgOptions.Event.RemoveExistListener(1, OnAvgOptionsSelected);
				_avgAuto.Event.RemoveExistListener(1, OnAvgAutoEvent);
				_avgSkip.Event.RemoveExistListener(1, OnAvgSkipEvent);
				_avgLog.Event.RemoveExistListener(1, OnAvgLogEvent);
				_avgLog.Event.RemoveExistListener(2, OnAvgLogEvent);
				_fx.Fade.Event.RemoveExistListener(1, OnFxFadeSprEvent);
				_fx.Fade.Event.RemoveExistListener(2, OnFxFadeSprEvent);
				_fxFadeBlackSpr.Event.RemoveExistListener(1, OnFxFadeBlackSprEvent);
				_fxFadeBlackSpr.Event.RemoveExistListener(2, OnFxFadeBlackSprEvent);
				UnityEngine.Object.Destroy(_fxFadeBlackSpr.gameObject);
				_fxFadeBlackSpr = null;
				_initDone = false;
				IsPlayDone = false;
			}
			_avgCharPoss.ClearModel();
			Event = null;
			_currAssetsLoadManager.Dispose();
			_currAssetsLoadManager = null;
		}

		private void CtrlCallNextStep()
		{
			if (!(_avgPlayData == null))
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

		private void DoPlayNextFrame(GameObject go)
		{
			if (_fx.Fade.IsFading || _fxFadeBlackSpr.IsFading || !_playAssetLoaded)
			{
				return;
			}
			if (_avgDialogue.IsTyping && go != null)
			{
				_avgDialogue.FinishTyping();
				return;
			}
			_nextClickPlayer.PlayCtrl.Play();
			if (StartFrameIndex != 0)
			{
				_curFrameIdx = StartFrameIndex - 2;
				StartFrameIndex = 0;
			}
			int num = _curFrameIdx + 1;
			DialogueFrame dialogueFrame = _avgPlayData.GetDialogueFrame(num);
			if (dialogueFrame == null)
			{
				ResetFaster();
				PlayEnding();
				return;
			}
			_curFrameIdx = num;
			if (!UpdateBg(_avgPlayData.GetBackground(_curFrameIdx)))
			{
				OnFxFadeSprEvent(null);
			}
		}

		[MonoScriptCheckerWhiteList]
		private bool UpdateBg(int id)
		{
			if (id == 0)
			{
				_backgroundSpr.atlas = null;
				return false;
			}
			if (_backgroundSpr.atlas != null && _currAssetsLoadManager.Bg.IsSameBgName(id, _backgroundSpr.atlas.name))
			{
				_isSameBg = true;
				if (!_backgroundSpr.gameObject.activeInHierarchy)
				{
					_backgroundSpr.gameObject.SetGoActive(bActive: true);
				}
				return false;
			}
			_isSameBg = false;
			_fx.Fade.FadeIn();
			return true;
		}

		private void UpdateAudio(int id, AssetsLoadAudio assetsAudio, ref AudioRes res, bool loop, Game.Res.Audio.AudioType type)
		{
			if (assetsAudio == null || id == -1)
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
					if (res != null)
					{
						res.gameObject.SetGoActive(bActive: true);
						res.PlayCtrl.Loop = loop;
						res.PlayCtrl.Play();
					}
				}
			}
			else
			{
				res = assetsAudio.GetAsset(id) as AudioRes;
				if (res != null)
				{
					res.gameObject.SetGoActive(bActive: true);
					res.PlayCtrl.Loop = loop;
					res.PlayCtrl.Play();
				}
			}
		}

		private void UpdateMemory(bool val)
		{
			_bgMemory.SetGoActive(val);
		}

		private void UpdateItemIcon(int id)
		{
		}

		[MonoScriptCheckerWhiteList]
		private void UpdateFx(FxType fxType, AvgCharPos charPos)
		{
			_tweenCtrl.tweenGroup = -1;
			_tweenCtrl.Play(forward: true);
			if (fxType != 0)
			{
				_tweenCtrl.tweenGroup = (int)fxType;
				_tweenCtrl.Play(forward: true);
			}
		}

		private void DoPlayEnding()
		{
			_curFrameIdx = _avgPlayData.FrameCount - 2;
			UpdateAudio(_avgPlayData.GetBgm(_curFrameIdx), _currAssetsLoadManager.Bgm, ref _bgmPlayer, loop: true, Game.Res.Audio.AudioType.Bgm);
			if (_avgPlayData.ending.type == EndingType.Options && _avgPlayData.EndingOptions.Count != 0)
			{
				DoPlayNextFrame(null);
			}
			else
			{
				PlayEnding();
			}
		}

		private void DoPlayEndingOptions(GameObject go)
		{
			if (_inFaster)
			{
				_inFaster = false;
			}
			_avgOptions.DataBind(_avgPlayData.EndingOptions);
			_avgOptions.Active = true;
		}

		private IEnumerator<float> Release()
		{
			while (BR.GResMgr.IsUnloading)
			{
				yield return Timing.WaitForOneFrame;
			}
			_backgroundSpr.atlas = null;
			EnableDialogue(enable: false);
			_avgNext.gameObject.SetGoActive(bActive: false);
			_avgCharPoss.ClearModel();
			UpdateMemory(val: false);
			if (_touchEvent != null)
			{
				_touchEvent.onClick = null;
			}
			try
			{
				Event.Dispatch(2, new AvgEvent(0, _triggerID, _avgPlayData.bgmStatus.type));
			}
			catch (Exception E)
			{
				Debug.LogError(E.Message + E.StackTrace, this);
			}
		}

		private void PlayEnding()
		{
			_currAssetsLoadManager.ReleaseAssets(isUnloadUnuseRes: true);
			if (_resAgent != null)
			{
				_resAgent.ReleaseAllRes();
			}
			IsPlayDone = true;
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

		private void UpdateEventAction()
		{
		}

		private void ClearEventAction()
		{
		}

		private void EnableDialogue(bool enable)
		{
			_avgDialogue.gameObject.SetGoActive(enable);
			_avgAuto.gameObject.SetGoActive(enable);
			_avgSkip.gameObject.SetGoActive(enable);
			_avgLog._avgLogBtn.gameObject.SetGoActive(enable);
		}

		private void LoadBg(int id)
		{
			_currAssetsLoadManager.Bg.Load(id);
			object asset = _currAssetsLoadManager.Bg.GetAsset(id);
			if (asset != null)
			{
				_backgroundSpr.atlas = asset as UIAtlas;
				_backgroundSpr.spriteName = _backgroundSpr.atlas.spriteList[0].name;
			}
			_avgCharPoss.ClearModel();
			if (!_isSameBg)
			{
				_fx.Fade.FadeOut();
			}
		}

		private void UpdateTextAndModel(DialogueFrame df)
		{
			int charID = 0;
			if (df.isClearModle)
			{
				_avgCharPoss.ClearModel();
			}
			if (df.character.charID != 0)
			{
				if (df.character.displayName)
				{
					charID = df.character.speaker;
				}
				_avgCharPoss.SetModel(_currAssetsLoadManager.Char, df);
				if (df.CharFadeIn)
				{
					if (df.charPos == AvgCharPos.Right)
					{
						_tweenCtrl.tweenGroup = 101;
						_tweenCtrl.Play(forward: true);
					}
					else if (df.charPos == AvgCharPos.Left)
					{
						_tweenCtrl.tweenGroup = 201;
						_tweenCtrl.Play(forward: true);
					}
				}
			}
			EnableDialogue(enable: true);
			if (df.character.displayName && df.character.charID == 0)
			{
				charID = df.character.speaker;
				_avgCharPoss.RestCharPos(df.charPos, 0, isNoImage: true);
			}
			else if (!df.character.displayName && df.character.charID == 0)
			{
				_avgCharPoss.ClearModel();
			}
			if (df.charPos == AvgCharPos.Right)
			{
				_avgDialogue.SetActiveRightName(active: true);
			}
			_avgDialogue.SetNameTextFontSize(df.nameSize);
			_avgDialogue.SetContentFontSize(df.contentSize);
			if (df.itemID > 0)
			{
				_avgDialogue.SetItemAndDialogue(df);
			}
			else if (df.charPos == AvgCharPos.None)
			{
				_avgDialogue.SetCharAndDialogue(charID, df.strID, df, base.SwitchTWVersion, _avgLog);
				_avgDialogue.SetActiveLefttName(active: false);
				_avgDialogue.SetActiveRightName(active: false);
			}
			else
			{
				_avgDialogue.SetCharAndDialogue(charID, df.strID, df, base.SwitchTWVersion, _avgLog);
			}
			if (df.avgImageID > 0)
			{
				AtlasUtil.LoadAtlas(df.avgImageID, _avgImage, LoadAtlasOptions.MakePixelPerfect);
			}
			else if (_avgImage.atlas != null)
			{
				_avgImage.atlas = null;
			}
		}

		private void ResetFaster()
		{
			UIToggle component = _avgAuto.gameObject.GetComponent<UIToggle>();
			component.Set(state: false);
			_inFaster = false;
			_fasterTimer = 0f;
		}

		private bool IsAvgFasterActive()
		{
			return _avgPlayData != null && _avgPlayData.FrameCount > 1 && _curFrameIdx + 1 < _avgPlayData.FrameCount;
		}

		private void PlayPause(bool pause)
		{
			_avgAuto.Active = IsAvgFasterActive() && !pause;
			_avgSkip.Active = IsAvgFasterActive() && !pause;
			SetTouchEnable(!pause);
		}

		private void SetTouchEnable(bool enable)
		{
			_touch.gameObject.GetComponent<BoxCollider>().enabled = enable;
		}

		public void EditorPreview(AvgPlayData avgPlayData, int[] eventAvgs)
		{
			_backgroundSpr.atlas = null;
			_avgLog.Reset();
			ResetFaster();
			SetAndPlay(avgPlayData);
		}

		private void OnAssetMgrComplete(AssetsLoadManagerEvent evt)
		{
			IsPlayDone = false;
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.UnRegPureNeedShow("LoadAvg");
			}
			_playAssetLoaded = true;
			_typingPlayer = _currAssetsLoadManager.GetCommonAudioAssets(99999);
			if (_typingPlayer != null)
			{
				_typingPlayer.gameObject.SetGoActive(bActive: true);
			}
			_nextClickPlayer = _currAssetsLoadManager.GetCommonAudioAssets(88888);
			if (_nextClickPlayer != null)
			{
				_nextClickPlayer.gameObject.SetGoActive(bActive: true);
			}
			Event.Dispatch(6, new AvgEvent());
			DoPlayNextFrame(null);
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
			_avgLog.AddLog(null, _avgOptions.SelectedText);
			_avgOptions.Active = false;
			DoPlayEndingContinue(triggerAvgID, triggerEventID, selectedIndex);
		}

		private void ResetPosition()
		{
			_tweenCtrl.tweenGroup = 188;
			_tweenCtrl.Play(forward: true);
			_tweenCtrl.tweenGroup = 288;
			_tweenCtrl.Play(forward: true);
		}

		private void OnAvgSkipEvent(AvgUIButtonEvent evt)
		{
			_avgDialogue.FinishTyping();
			ResetFaster();
			DoPlayEnding();
			_avgSkip.gameObject.SetGoActive(bActive: false);
		}

		private void OnAvgAutoEvent(AvgUIButtonEvent evt)
		{
			_inFaster = !_inFaster;
			UIToggle component = _avgAuto.gameObject.GetComponent<UIToggle>();
			component.Set(_inFaster);
		}

		private void OnAvgLogEvent(AvgUILogEvent evt)
		{
			if (_inFaster && evt.EventType == 1)
			{
				ResetFaster();
			}
		}

		private void OnFxFadeSprEvent(FxFadeEvent evt)
		{
			if (_avgPlayData == null || _currAssetsLoadManager == null || IsPlayDone)
			{
				return;
			}
			DialogueFrame dialogueFrame = _avgPlayData.GetDialogueFrame(_curFrameIdx);
			if (dialogueFrame == null)
			{
				return;
			}
			if (dialogueFrame.isClearModle)
			{
				_fxFadeBlackSpr.FadeIn();
			}
			if (evt != null && evt.EventType == 1)
			{
				LoadBg(_avgPlayData.GetBackground(_curFrameIdx));
			}
			if (evt == null || evt.EventType == 1)
			{
				UpdateMemory(_avgPlayData.GetMemory(_curFrameIdx));
				if (!dialogueFrame.isClearModle)
				{
					if (_curFrameIdx > 0 && _charFadeOutFlag)
					{
						if (dialogueFrame.charPos == AvgCharPos.Right)
						{
							Log.Debug("fade in right");
							_tweenCtrl.tweenGroup = 188;
							_tweenCtrl.Play(forward: true);
						}
						else if (dialogueFrame.charPos == AvgCharPos.Left)
						{
							Log.Debug("fade in left");
							_tweenCtrl.tweenGroup = 288;
							_tweenCtrl.Play(forward: true);
						}
						_charFadeOutFlag = false;
					}
					UpdateTextAndModel(dialogueFrame);
				}
			}
			if (evt == null || evt.EventType == 2)
			{
				UpdateAudio(_avgPlayData.GetBgm(_curFrameIdx), _currAssetsLoadManager.Bgm, ref _bgmPlayer, loop: true, Game.Res.Audio.AudioType.Bgm);
				UpdateAudio(dialogueFrame.voice.id, _currAssetsLoadManager.Voice, ref _voicePlayer, loop: false, Game.Res.Audio.AudioType.Voice);
				UpdateAudio(dialogueFrame.sfx.id, _currAssetsLoadManager.Sfx, ref _sfxPlayer, loop: false, Game.Res.Audio.AudioType.Sfx);
				UpdateItemIcon(dialogueFrame.itemID);
				UpdateFx(dialogueFrame.effect, dialogueFrame.charPos);
				UpdateEventAction();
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

		private void OnTypeFinish()
		{
			if (_avgDialogue.gameObject.activeSelf)
			{
				_avgNext.gameObject.SetGoActive(bActive: true);
			}
		}

		private void OnFxFadeBlackSprEvent(FxFadeEvent evt)
		{
			if (evt.EventType == 1)
			{
				_fxFadeBlackSpr.FadeOut();
				DialogueFrame dialogueFrame = _avgPlayData.GetDialogueFrame(_curFrameIdx);
				UpdateTextAndModel(dialogueFrame);
			}
			else if (evt.EventType != 2)
			{
			}
		}
	}
}
