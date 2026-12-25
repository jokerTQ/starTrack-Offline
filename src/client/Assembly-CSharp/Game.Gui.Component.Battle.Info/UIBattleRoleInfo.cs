using System;
using Game.Battle.Role;
using Game.Gui.Component.Battle.Common;
using Game.Gui.Component.Common.Bar;
using UnityEngine;

namespace Game.Gui.Component.Battle.Info
{
	public class UIBattleRoleInfo : MonoBehaviour
	{
		private class SpriteName
		{
			public const string FaceNormal = "face_01";

			public const string FaceWounded = "face_02";

			public const string FaceFaint = "face_03";
		}

		[SerializeField]
		private UIBarCtrl _hpBar;

		[SerializeField]
		private UIBarCtrl _epBar;

		[SerializeField]
		private UIBarCtrl _cpBar;

		[SerializeField]
		private UISprite _face;

		[SerializeField]
		private GameObject _sbreakLight;

		[SerializeField]
		private UISbreakDot _sbreakDot;

		[SerializeField]
		private GameObject _sbreakLocker;

		[SerializeField]
		private GameObject _focusTag;

		[SerializeField]
		private UIHelperTag _helperTag;

		private UIWidget _widget;

		public bool Visible
		{
			get
			{
				return (Widget.alpha != 0f) ? true : false;
			}
			set
			{
				if (value)
				{
					if (Widget.alpha != 1f)
					{
						Widget.alpha = 1f;
					}
				}
				else if (Widget.alpha != 0f)
				{
					Widget.alpha = 0f;
				}
			}
		}

		public BattleUnit Unit { get; private set; }

		public UIBarCtrl HpBar => _hpBar;

		public UIBarCtrl EpBar => _epBar;

		public UIBarCtrl CpBar => _cpBar;

		public UIAtlas Atlas
		{
			get
			{
				return _face.atlas;
			}
			set
			{
				_face.atlas = value;
				UpdateFace();
			}
		}

		private UIWidget Widget
		{
			get
			{
				if (!_widget)
				{
					_widget = GetComponent<UIWidget>();
				}
				return _widget;
			}
		}

		private bool CanSBreak
		{
			get
			{
				if (Unit == null || Unit.Property == null)
				{
					return false;
				}
				return Unit.Property.Cp > 99f && Unit.Property.DefaultScraft != null;
			}
		}

		private bool FullSBreak
		{
			get
			{
				if (Unit == null || Unit.Property == null)
				{
					return false;
				}
				return Unit.Property.Cp == 200f && Unit.Property.DefaultScraft != null;
			}
		}

		public void Reset()
		{
			Unit = null;
			Visible = false;
		}

		public void Set(BattleUnit unit, Action cb)
		{
			Unit = unit;
			HpBar.SetValue(unit.Property.Hp + (float)unit.Property.Data.DummySupAddHp, unit.Property.MaxHp + (float)unit.Property.Data.DummySupAddHp);
			HpBar.OnFinish = cb;
			EpBar.SetValue(unit.Property.Ep + (float)unit.Property.Data.DummySupAddEp, unit.Property.MaxEp + (float)unit.Property.Data.DummySupAddEp);
			CpBar.SetValue(unit.Property.Cp, unit.Property.MaxCp);
			Atlas = unit.Atlas;
			Visible = true;
			UpdateSCraft();
			if ((bool)_helperTag)
			{
				if (unit.Property.Data.isSupporter || unit.Property.Data.IsHelper)
				{
					_helperTag.Show();
				}
				else
				{
					_helperTag.Hide();
				}
			}
		}

		public void UpDateAll()
		{
			if (Unit != null)
			{
				HpBar.UpdateToValue(Unit.Property.Hp, Unit.Property.MaxHp);
				float num = Unit.Property.Ep + (float)Unit.Property.Data.DummySupAddEp;
				if (!EpBar.IsAddSupValue && num == Unit.Property.MaxEp)
				{
					EpBar.UpdateToValue(num, Unit.Property.MaxEp);
				}
				else
				{
					EpBar.UpdateToValue(Unit.Property.Ep, Unit.Property.MaxEp);
					EpBar.IsAddSupValue = true;
				}
				CpBar.UpdateToValue(Unit.Property.Cp, Unit.Property.MaxCp);
				UpdateFace();
				UpdateSCraft();
			}
		}

		public void Focus(bool value)
		{
			if ((bool)_focusTag)
			{
				_focusTag.SetGoActive(value);
			}
		}

		private void Update()
		{
			if (Unit != null)
			{
				UpdateSCraft();
			}
		}

		private void UpdateFace()
		{
			float num = Percentage(Unit.Property.Hp, Unit.Property.MaxHp);
			if (num <= 0f)
			{
				_face.spriteName = "face_03";
			}
			else if (num <= 0.25f)
			{
				_face.spriteName = "face_02";
			}
			else
			{
				_face.spriteName = "face_01";
			}
		}

		private void UpdateSCraft()
		{
			HandleLight();
			HandleDot();
			HandleLocker();
			HandleSbreakType();
		}

		private void HandleDot()
		{
			if ((bool)_sbreakDot)
			{
				_sbreakDot.gameObject.SetGoActive(CanSBreak);
			}
		}

		private void HandleSbreakType()
		{
			if ((bool)_sbreakDot)
			{
				if (FullSBreak)
				{
					_sbreakDot.CP200();
				}
				else if (CanSBreak)
				{
					_sbreakDot.CP100();
				}
				else
				{
					_sbreakDot.NotEnough();
				}
			}
		}

		private void HandleLocker()
		{
			_sbreakLocker.SetGoActive(CanSBreak && Unit.LockSBreak);
		}

		private void HandleLight()
		{
			_sbreakLight.SetGoActive(FullSBreak);
		}

		private float Percentage(float numerator, float denominator)
		{
			if (numerator * denominator == 0f)
			{
				return 0f;
			}
			return numerator / denominator;
		}
	}
}
