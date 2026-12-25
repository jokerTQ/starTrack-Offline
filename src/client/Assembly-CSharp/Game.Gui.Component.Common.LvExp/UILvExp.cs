using System;
using Game.Gui.Component.Common.Bar;
using UnityEngine;

namespace Game.Gui.Component.Common.LvExp
{
	public class UILvExp : MonoBehaviour
	{
		[SerializeField]
		private UIBarCtrl _bar;

		[SerializeField]
		private UIPlayTween _playTween;

		[SerializeField]
		private UILabel _labelLV;

		[SerializeField]
		private UILvSound _soundLV;

		[SerializeField]
		private UILabel _addExpLabel;

		private bool IsAutoLvUp => Data.IsAutoLvUp;

		private UILvExpData Data { get; set; }

		private int TotalExp { get; set; }

		private bool IsCalculate { get; set; }

		private bool IsSkip { get; set; }

		private UILvState UILvState { get; set; }

		public Action<UILvState> OnFinish { get; set; }

		public void SetData(UILvExpData data)
		{
			TotalExp = 0;
			IsCalculate = false;
			Data = data;
			SetView();
		}

		public void Play(int exp)
		{
			if ((bool)_addExpLabel)
			{
				_addExpLabel.alpha = 1f;
				_addExpLabel.text = $"+{((!Data.IsExpFull) ? exp : 0)}";
			}
			TotalExp += exp;
			Calculate();
		}

		public void OnUIPlayEnd()
		{
			IsCalculate = false;
			Calculate();
		}

		public void Skip()
		{
			IsSkip = true;
			_bar.Skip();
			if (UILvState == UILvState.None)
			{
				UILvState = Data.CalculateUpLv(TotalExp);
			}
			else
			{
				Data.CalculateUpLv(TotalExp);
			}
			TotalExp = 0;
			SetView();
			OnPlayEnd();
		}

		private void Awake()
		{
			IsCalculate = false;
			IsSkip = false;
			if ((bool)_bar)
			{
				_bar.OnFinish = OnBarFinish;
			}
			if ((bool)_addExpLabel)
			{
				_addExpLabel.alpha = 0f;
			}
		}

		private void OnDestroy()
		{
			Data = null;
		}

		private void Calculate()
		{
			if (IsCalculate || IsSkip)
			{
				return;
			}
			IsCalculate = true;
			if (Data.MaxExp > 0 && TotalExp > 0)
			{
				if (Data.IsLvFull && Data.IsExpFull)
				{
					TotalExp = 0;
					OnPlayEnd();
				}
				else
				{
					_soundLV.Play();
					TotalExp = Data.CalculateExp(TotalExp);
					_bar.UpdateToValue(Data.Exp, Data.MaxExp);
				}
			}
			else
			{
				OnPlayEnd();
			}
		}

		private void OnBarFinish()
		{
			if (IsSkip)
			{
				return;
			}
			if (Data.IsExpFull && !Data.IsLvFull && IsAutoLvUp)
			{
				Data.LevelUp();
				UILvState = UILvState.LvUp;
				SetView();
				_playTween.Play(forward: true);
				return;
			}
			if (Data.IsExpFull && !Data.IsLvFull && !IsAutoLvUp)
			{
				UILvState = UILvState.ExpFull;
			}
			TotalExp = 0;
			OnPlayEnd();
		}

		private void OnPlayEnd()
		{
			_soundLV.Stop();
			IsCalculate = false;
			IsSkip = false;
			if (OnFinish != null)
			{
				OnFinish(UILvState);
			}
			UILvState = UILvState.None;
		}

		private void SetView()
		{
			SetLV();
			SetExp();
		}

		private void SetLV()
		{
			if ((bool)_labelLV)
			{
				_labelLV.text = Data.Lv.ToString();
			}
		}

		private void SetExp()
		{
			if ((bool)_bar)
			{
				_bar.SetValue(Data.Exp, Data.MaxExp);
			}
		}
	}
}
