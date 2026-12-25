using System.Collections.Generic;
using Defines;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Battle;
using Game.Player.Dungeon;
using Game.Player.Level;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelLoading : PanelLoadingBase, IProgresser
	{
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
		private UILabel _uiTitleLabel;

		[SerializeField]
		private UILabel _uiContentLabel;

		[SerializeField]
		private UISprite[] _uiBgSprites;

		[SerializeField]
		private GameObject _tipObj;

		[SerializeField]
		private GameObject _loadObj;

		private int lastBGSpriteID;

		private UIAtlas defaultBGAtlas;

		private string defaultBGSpriteName;

		private int curUsingBGSpriteIndex = 1;

		private bool isBGSpriteSettingFinished = true;

		protected override bool NeedShrinkSizeOnScreenSet => true;

		public float ForceProgress
		{
			get
			{
				return _progress;
			}
			set
			{
				_progress = value;
				_factor = value;
				UpdateProgressLabel();
			}
		}

		private void UpdateProgressLabel()
		{
			_uiSlider.value = _factor;
			_uiProgressLabel.text = (_factor * 100f).ToString("F0") + "%";
		}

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
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.SwitchUIMask(bActive: true);
			}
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
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.SwitchUIMask(!SingletonBase<PlayerBattle>.Instance.IsLoadBattle && !SingletonBase<PlayerDungeon>.Instance.IsInGame);
			}
			if (SingletonBase<PlayerBattle>.Instance.IsLoadBattle)
			{
				SingletonBase<PlayerBattle>.Instance.SetIsLoadBattle(isLoadBattle: false);
			}
		}

		public override void Reset()
		{
			_startOf = _factor;
			_remainProgress = 1f - _factor;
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
		}

		protected override void OnPanelStart()
		{
			defaultBGAtlas = _uiBgSprites[0].atlas;
			defaultBGSpriteName = _uiBgSprites[0].spriteName;
			CbOnChangeLoadingBG(null);
		}

		public void Update()
		{
			if (!isWaitingFly)
			{
				float num = CalculateProgress();
				if (_factor < num)
				{
					_factor = Mathf.Clamp(_factor + 0.01f, 0f, 1f);
					UpdateProgressLabel();
				}
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			Init();
			_loadObj.SetGoActive(bActive: true);
			if (customParameters != null && customParameters.Length != 0)
			{
				_loadObj.SetGoActive((bool)customParameters[0]);
			}
			if (BR.EfficacyPolicy == E_LvHighLow.Low)
			{
				BR.DoHeavyReleaseOnce(bForceDo: true);
			}
		}

		protected override void OnPanelDisable()
		{
			CbOnChangeLoadingBG(null);
		}

		protected override void OnPanelDestroy()
		{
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

		private void SetDefaultBG(UISprite bgSprite)
		{
			bgSprite.atlas = defaultBGAtlas;
			bgSprite.spriteName = defaultBGSpriteName;
		}

		private void CbOnChangeLoadingBG(object eventArgs)
		{
			if (RTDesignUtil.LoadingForm == null)
			{
				_tipObj.SetGoActive(bActive: false);
				return;
			}
			_tipObj.SetGoActive(bActive: true);
			if (isBGSpriteSettingFinished)
			{
				curUsingBGSpriteIndex = ((curUsingBGSpriteIndex != 1) ? (curUsingBGSpriteIndex = 1) : (curUsingBGSpriteIndex = 0));
			}
			ShowCurUsingBGSprite();
			List<R_DesignLoadingRow> list = new List<R_DesignLoadingRow>();
			R_DesignLoadingRow r_DesignLoadingRow = default(R_DesignLoadingRow);
			Level level = null;
			Level level2 = null;
			if (SingletonBase<PlayerLevel>.Instance.HasUniqueLevel(LevelType.Player) && SingletonBase<PlayerLevel>.Instance.HasUniqueLevel(LevelType.Bracer))
			{
				level = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
				level2 = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Bracer);
			}
			foreach (R_DesignLoadingRow value in RTDesignUtil.LoadingForm.Rows.Values)
			{
				if (level != null && level2 != null)
				{
					if (level.Lv >= value.MinPlayerLevel && level.Lv < value.MaxPlayerLevel && level2.Lv >= value.MinBracerLevel && level2.Lv < value.MaxBracerLevel)
					{
						list.Add(value);
					}
				}
				else
				{
					list.Add(value);
				}
			}
			if (list.Count > 0)
			{
				r_DesignLoadingRow = list[Random.Range(0, list.Count)];
			}
			if (r_DesignLoadingRow.IsAvailable())
			{
				UISprite nextUISprite = GetNextUISprite();
				if (r_DesignLoadingRow.SpriteRowID == 30000)
				{
					SetDefaultBG(nextUISprite);
				}
				else if (isBGSpriteSettingFinished && lastBGSpriteID != r_DesignLoadingRow.SpriteRowID)
				{
					lastBGSpriteID = r_DesignLoadingRow.SpriteRowID;
					isBGSpriteSettingFinished = false;
					AtlasUtil.LoadAtlas(r_DesignLoadingRow.SpriteRowID, nextUISprite, LoadAtlasOptions.None, CbIsBGSettingFinished);
				}
				_uiTitleLabel.text = RTDesignUtil.TextForm.GetText(r_DesignLoadingRow.TitleID);
				_uiContentLabel.text = RTDesignUtil.TextForm.GetText(r_DesignLoadingRow.ContentID);
			}
		}

		private void CbIsBGSettingFinished(UISprite uiSprite)
		{
			isBGSpriteSettingFinished = true;
		}

		private void DoCurrBGSprite(int iEnable, ref int iAnother)
		{
			for (int i = 0; i < _uiBgSprites.Length; i++)
			{
				if (i == iEnable)
				{
					_uiBgSprites[i].enabled = true;
					continue;
				}
				_uiBgSprites[i].enabled = false;
				iAnother = i;
			}
		}

		private void ShowCurUsingBGSprite()
		{
			int num = curUsingBGSpriteIndex;
			int iAnother = curUsingBGSpriteIndex;
			DoCurrBGSprite(num, ref iAnother);
			if (_uiBgSprites[num].atlas == null && _uiBgSprites[iAnother] != null)
			{
				int iAnother2 = num;
				num = iAnother;
				iAnother = iAnother2;
				curUsingBGSpriteIndex = num;
				DoCurrBGSprite(num, ref iAnother2);
			}
		}

		private UISprite GetNextUISprite()
		{
			if (curUsingBGSpriteIndex == 0)
			{
				return _uiBgSprites[1];
			}
			return _uiBgSprites[0];
		}

		public void SetLoadingObjActive(bool active)
		{
			_loadObj.SetGoActive(active);
		}
	}
}
