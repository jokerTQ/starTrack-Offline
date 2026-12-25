using System;
using Defines;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Player.General;
using Game.Player.Mall;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelAgeWarning : PanelBase
	{
		[Header("Age Warning")]
		[SerializeField]
		private UIButton _ageWarningBtn;

		[SerializeField]
		private UITweener _ageWarningTween;

		[SerializeField]
		private UIButton[] _ageChooseBtns;

		[SerializeField]
		private UITweener _ageChooseTween;

		private Action _checkAgeCallback;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel, this);
			if (BR.Edition == E_Edition.JAPAN)
			{
				_ageChooseTween.PlayReverse();
				_ageWarningTween.PlayReverse();
				if (_ageChooseBtns.Length == 3)
				{
					EventDelegate.Add(_ageChooseBtns[0].onClick, OnAge1Click);
					EventDelegate.Add(_ageChooseBtns[1].onClick, OnAge2Click);
					EventDelegate.Add(_ageChooseBtns[2].onClick, OnAge3Click);
				}
				EventDelegate.Add(_ageWarningBtn.onClick, OnAgeWarningClose);
			}
			else
			{
				_ageChooseTween.gameObject.SetGoActive(bActive: false);
				_ageWarningTween.gameObject.SetGoActive(bActive: false);
			}
		}

		protected override void OnPanelDisable()
		{
			if (!GameRuntime.IsShuttingDown && BR.Edition == E_Edition.JAPAN)
			{
				if (_ageChooseBtns.Length == 3)
				{
					EventDelegate.Remove(_ageChooseBtns[0].onClick, OnAge1Click);
					EventDelegate.Remove(_ageChooseBtns[1].onClick, OnAge2Click);
					EventDelegate.Remove(_ageChooseBtns[2].onClick, OnAge3Click);
				}
				EventDelegate.Remove(_ageWarningBtn.onClick, OnAgeWarningClose);
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		public void CheckAge(Action cb)
		{
			if (BR.Edition != E_Edition.JAPAN)
			{
				cb.SafeInvoke();
				ClosePanel();
				return;
			}
			AgeRange @int = (AgeRange)PlayerPrefs.GetInt(GetAgePrefKey(), 0);
			if (BR.GDeveLog)
			{
				Debug.Log(string.Concat("Age : ", @int, ", Charge Amount : ", SingletonBase<PlayerMall>.Instance.MonthlyCharge));
			}
			if (@int == AgeRange.NotSet)
			{
				_checkAgeCallback = cb;
				_ageChooseTween.PlayForward();
			}
			else if ((@int == AgeRange.Under15 && SingletonBase<PlayerMall>.Instance.MonthlyCharge >= 500000) || (@int == AgeRange.Between16And19 && SingletonBase<PlayerMall>.Instance.MonthlyCharge >= 2000000))
			{
				_checkAgeCallback = null;
				_ageWarningTween.PlayForward();
			}
			else
			{
				_checkAgeCallback = null;
				cb.SafeInvoke();
				ClosePanel();
			}
		}

		private void OnAge1Click()
		{
			OnBaseAgeClick(AgeRange.Under15);
		}

		private void OnAge2Click()
		{
			OnBaseAgeClick(AgeRange.Between16And19);
		}

		private void OnAge3Click()
		{
			OnBaseAgeClick(AgeRange.Over20);
		}

		private void OnBaseAgeClick(AgeRange ageRange)
		{
			PlayerPrefs.SetInt(GetAgePrefKey(), (int)ageRange);
			PlayerPrefs.Save();
			_ageChooseTween.PlayReverse();
			CheckAge(_checkAgeCallback);
		}

		private void OnAgeWarningClose()
		{
			_ageWarningTween.PlayReverse();
			EventDelegate.Add(_ageWarningTween.onFinished, ClosePanel, oneShot: true);
		}

		private string GetAgePrefKey()
		{
			return $"AGE_RANGE_{SingletonBase<PlayerGeneral>.Instance.Uid}";
		}

		private void ClosePanel()
		{
			SingletonBase<PanelManager>.Instance.ClosePanel("panel_age_warning");
		}
	}
}
