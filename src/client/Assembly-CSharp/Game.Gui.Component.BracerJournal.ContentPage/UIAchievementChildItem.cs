using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Achievement;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UIAchievementChildItem : MonoBehaviour
	{
		[SerializeField]
		private PanelJournalAchievement _panelJournalAchievement;

		[SerializeField]
		private GameObject _tabClear;

		[SerializeField]
		private UILabel _pointLb;

		[SerializeField]
		private UILabel _mainDescLb;

		[SerializeField]
		private UILabel _subDescLb;

		[SerializeField]
		private UISprite _rewardIconSp;

		[SerializeField]
		private UILabel _rewardNameLb;

		[SerializeField]
		private UILabel _rewardAmountLb;

		[SerializeField]
		private UIButton _rewardBtn;

		[SerializeField]
		private UILabel _rewardLabel;

		[SerializeField]
		private UIButton _toolTipBtn;

		[SerializeField]
		private UILabel _toolTipTitleLb;

		[SerializeField]
		private UILabel _toolTipContentLb;

		[SerializeField]
		private UILabel _percentageLb;

		[SerializeField]
		private UISlider _percentageSlider;

		[SerializeField]
		private UIAchievementShare _uiAchievementShare;

		private Achievement _achv;

		public int AchvID => (_achv != null) ? _achv.ID : 0;

		public int NotificationID => (_achv != null) ? _achv.Design.AchvNotification : 0;

		private void Awake()
		{
		}

		private void OnEnable()
		{
			Init();
		}

		private void OnDestroy()
		{
			if (IsInvoking("ChangeBtnState"))
			{
				CancelInvoke("ChangeBtnState");
			}
			CleanCache();
		}

		public void SetAchievement(Achievement achv)
		{
			_achv = achv;
			SetInfo();
		}

		public void Refresh()
		{
			SetInfo();
		}

		public void ChangeBtnState()
		{
			if (SingletonBase<PlayerAchievement>.Instance.CheckShareCoolTime())
			{
				if (!_rewardBtn.isEnabled)
				{
					_rewardBtn.isEnabled = true;
				}
			}
			else if (_rewardBtn.isEnabled)
			{
				_rewardBtn.isEnabled = false;
			}
		}

		private void RewardButtonOnClick(GameObject go)
		{
			if (_panelJournalAchievement == null)
			{
				Log.Warn("Get null PanelJournalAchievement component");
			}
			else
			{
				_panelJournalAchievement.SendRewardRquest(this);
			}
		}

		private void OpenSharePanel(GameObject go)
		{
			_uiAchievementShare.OpenPanel(_achv);
		}

		private void SetInfo()
		{
			if (_achv != null)
			{
				SetTagClear();
				SetPoint();
				SetName();
				SetDescription();
				SetRewardInfo();
				SetToolTipButton();
				SetPercentage();
			}
		}

		private void SetTagClear()
		{
			_tabClear.SetGoActive(_achv.IsAchieved);
		}

		private void SetPoint()
		{
			_pointLb.gameObject.SetGoActive(!HasExpiration());
			_pointLb.text = $"{_achv.Design.RewardPoint}";
		}

		private void SetName()
		{
			_mainDescLb.text = _achv.Name;
		}

		private void SetDescription()
		{
			_subDescLb.text = _achv.Description;
		}

		private void SetRewardInfo()
		{
			bool flag = ((_achv.Design.RewardType != 0) ? true : false);
			_rewardNameLb.text = _achv.RewardName;
			_rewardAmountLb.text = $"x{_achv.Design.RewardAmount}";
			int rewardSpriteID = _achv.RewardSpriteID;
			if (rewardSpriteID != 0)
			{
				_rewardIconSp.gameObject.SetGoActive(bActive: true);
				AtlasUtil.LoadAtlas(rewardSpriteID, _rewardIconSp, LoadAtlasOptions.MakePixelPerfect, null, 24);
			}
			else
			{
				_rewardIconSp.gameObject.SetGoActive(bActive: false);
			}
			if (flag && _achv.IsAchieved && _achv.IsUnrewarded)
			{
				_rewardLabel.text = CommonUtil.GetText(74);
				_rewardBtn.gameObject.SetGoActive(bActive: true);
				CommonUtil.SetNGUIListinerClick(_rewardBtn, RewardButtonOnClick);
			}
			else if (_achv.IsAchieved && !_achv.IsUnrewarded && _achv.Shareable)
			{
				_rewardLabel.text = CommonUtil.GetText(73);
				_rewardBtn.gameObject.SetGoActive(bActive: true);
				CommonUtil.SetNGUIListinerClick(_rewardBtn, OpenSharePanel);
				ChangeBtnState();
				InvokeRepeating("ChangeBtnState", 1f, 1f);
			}
			else
			{
				_rewardBtn.gameObject.SetGoActive(bActive: false);
			}
		}

		private void SetToolTipButton()
		{
			_toolTipBtn.gameObject.SetGoActive(bActive: false);
		}

		private void SetPercentage()
		{
			if (_achv.IsAchieved)
			{
				_percentageLb.gameObject.SetGoActive(bActive: false);
				_percentageSlider.value = 0f;
				return;
			}
			int percentage = _achv.Percentage;
			_percentageLb.gameObject.SetGoActive(bActive: true);
			_percentageLb.text = string.Format(RTDesignUtil.TextForm.GetText(99992), percentage);
			_percentageSlider.value = 1f - (float)percentage / 100f;
		}

		private void Init()
		{
		}

		private void CleanCache()
		{
			_achv = null;
		}

		private bool HasExpiration()
		{
			if (_achv == null)
			{
				return false;
			}
			return SingletonBase<PlayerAchievement>.Instance.HasExpiration(_achv.Design.AchvExpire);
		}
	}
}
