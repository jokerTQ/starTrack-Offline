using Game.Common;
using Game.Core.Gui;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelDownload : PanelLoadingBase
	{
		private const int TOTAL_PIC_NUMBER = 4;

		private const float CHANGE_PIC_SEC = 20f;

		private const int TP_ENTER = 1;

		private const int TP_EXIT = 99;

		private float _progress;

		private float _factor;

		private float _startOf;

		private float _remainProgress = 1f;

		[SerializeField]
		private UISlider _uiSlider;

		[SerializeField]
		private UILabel _uiProgressLabel;

		[SerializeField]
		private UILabel _uiSysMsgLabel;

		[SerializeField]
		private UILabel _sysMsgLabel;

		[SerializeField]
		private UILabel[] _uiTitleLabel;

		[SerializeField]
		private UILabel[] _uiContentLabel;

		[SerializeField]
		private UILabel _nowLoading;

		[SerializeField]
		private UISprite[] _uiBgSprites;

		[SerializeField]
		private GameObject _tipObj;

		[SerializeField]
		private GameObject[] _uiCharInfo;

		[SerializeField]
		private UIButton _nextBtn;

		[SerializeField]
		private UIButton _lastBtn;

		private int lastBGSpriteID;

		private UIAtlas defaultBGAtlas;

		private string defaultBGSpriteName;

		private int curUsingBGSpriteIndex = 1;

		private bool isBGSpriteSettingFinished = true;

		private float _lastChangePicTime;

		private int _nowShowPic;

		private UIPlayTween[][] _charInfoPT;

		public override bool RunDone()
		{
			return _uiSlider.value >= 1f && _factor == 1f;
		}

		public override void UpdateProgressBar(float progress)
		{
			_progress = progress;
		}

		public override void DoFlyIn()
		{
			if (!base.IsActive)
			{
				SetActive(active: true);
			}
			isFlyedIn = true;
			isWaitingFly = false;
		}

		public override void DoFlyOut()
		{
			isFlyedOut = true;
			isWaitingFly = false;
		}

		public override void Reset()
		{
			ResetProgress();
			_startOf = _factor;
			_remainProgress = 1f - _factor;
		}

		public void SetLoadingInfo(string info)
		{
			_nowLoading.text = info;
		}

		public void SetLoadingFile(string file, int count, int total)
		{
			_uiSysMsgLabel.text = $"Downloading {file}({count}/{total})";
		}

		protected override void OnPanelAwake()
		{
			if (_uiBgSprites.Length == 2)
			{
				_uiBgSprites[1].enabled = false;
			}
			else
			{
				Log.Error("_uiBgSprites.Length != 2");
			}
			_nowShowPic = 0;
			SetPicChangeTime();
			InitPlayTweens();
			_sysMsgLabel.text = SysMsgString.ConnectTip;
			_uiTitleLabel[0].text = SysMsgString.CharName01;
			_uiTitleLabel[1].text = SysMsgString.CharName02;
			_uiTitleLabel[2].text = SysMsgString.CharName03;
			_uiTitleLabel[3].text = SysMsgString.CharName04;
			_uiContentLabel[0].text = SysMsgString.CharContent01;
			_uiContentLabel[1].text = SysMsgString.CharContent02;
			_uiContentLabel[2].text = SysMsgString.CharContent03;
			_uiContentLabel[3].text = SysMsgString.CharContent04;
		}

		protected override void OnPanelStart()
		{
			defaultBGAtlas = _uiBgSprites[0].atlas;
			defaultBGSpriteName = _uiBgSprites[0].spriteName;
			if (_nextBtn != null)
			{
				EventDelegate.Add(_nextBtn.onClick, NextPic);
			}
			if (_lastBtn != null)
			{
				EventDelegate.Add(_lastBtn.onClick, LastPic);
			}
		}

		private void Update()
		{
			if (!isWaitingFly)
			{
				float num = CalculateProgress();
				if (_factor < num)
				{
					_factor = Mathf.Clamp(_factor + 0.01f, 0f, 1f);
					_uiSlider.value = _factor;
					_uiProgressLabel.text = $"{_factor * 100f:0}%";
				}
				CheckChangePic();
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			Init();
			ShowPic(_nowShowPic);
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Right, NextPic);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Left, LastPic);
		}

		protected override void OnPanelDisable()
		{
			BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
		}

		protected override void OnPanelDestroy()
		{
		}

		private void InitPlayTweens()
		{
			_charInfoPT = new UIPlayTween[4][];
			for (int i = 0; i < _uiCharInfo.Length; i++)
			{
				_charInfoPT[i] = new UIPlayTween[2];
				UIPlayTween[] componentsInChildren = _uiCharInfo[i].GetComponentsInChildren<UIPlayTween>();
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					if (componentsInChildren[j].tweenGroup == 1)
					{
						_charInfoPT[i][0] = componentsInChildren[j];
					}
					else if (componentsInChildren[j].tweenGroup == 99)
					{
						_charInfoPT[i][1] = componentsInChildren[j];
					}
				}
				_uiCharInfo[i].SetGoActive(bActive: false);
			}
		}

		private float CalculateProgress()
		{
			if (_progress >= 1f)
			{
				return 1f;
			}
			return _startOf + _progress * _remainProgress;
		}

		private void ResetProgress()
		{
			_progress = 0f;
			_factor = 0f;
			_uiSlider.value = 0f;
			_remainProgress = 1f;
			_startOf = 0f;
			_uiProgressLabel.text = "0%";
		}

		private void Init()
		{
			isFlyedOut = false;
			isFlyedIn = false;
			isWaitingFly = false;
			ResetProgress();
		}

		private void SetPicChangeTime()
		{
			_lastChangePicTime = Time.time;
		}

		private void CheckChangePic()
		{
			float time = Time.time;
			if (time - _lastChangePicTime > 20f)
			{
				NextPic();
			}
		}

		private void ShowPic(int pic)
		{
			if (_uiCharInfo.Length != 0 && _charInfoPT.Length != 0 && !(_uiCharInfo[pic] == null) && _charInfoPT[pic] != null && _charInfoPT[_nowShowPic] != null)
			{
				_uiCharInfo[pic].SetGoActive(bActive: true);
				_charInfoPT[_nowShowPic][1].Play(forward: true);
				_charInfoPT[pic][0].Play(forward: true);
				_nowShowPic = pic;
				SetPicChangeTime();
			}
		}

		private void NextPic()
		{
			int num = _nowShowPic + 1;
			if (num >= 4)
			{
				num %= 4;
			}
			ShowPic(num);
		}

		private void LastPic()
		{
			int num = _nowShowPic - 1;
			if (num < 0)
			{
				num += 4;
			}
			ShowPic(num);
		}
	}
}
