using System;
using Game.Battle.Role;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.Change
{
	public class UIRoleBtn : UIClickBase
	{
		private const string FaceNormal = "face_01";

		private const string FaceWounded = "face_02";

		private const string FaceFaint = "face_03";

		[SerializeField]
		private UISprite _face;

		[SerializeField]
		private Vector3 _foucs;

		private float _finalY;

		private UIButton _btn;

		private Action<BattleUnit> OnClickCb;

		public BattleUnit Unit { get; private set; }

		public UIButton RoleBtn
		{
			get
			{
				if (!_btn)
				{
					_btn = GetComponent<UIButton>();
				}
				return _btn;
			}
		}

		private Vector3 PosTo
		{
			get
			{
				Vector3 localPosition = base.transform.localPosition;
				localPosition.y = _finalY;
				return localPosition;
			}
		}

		private bool IsActive
		{
			get
			{
				if (!_btn)
				{
					_btn = GetComponent<UIButton>();
				}
				return _btn.isEnabled;
			}
			set
			{
				if (!_btn)
				{
					_btn = GetComponent<UIButton>();
				}
				_btn.isEnabled = value;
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

		private float Percentage(float numerator, float denominator)
		{
			if (numerator * denominator == 0f)
			{
				return 0f;
			}
			return numerator / denominator;
		}

		public void SetRole(BattleUnit unit, Action<BattleUnit> onclick)
		{
			Unit = unit;
			_face.atlas = unit.Atlas;
			UpdateFace();
			OnClickCb = onclick;
		}

		public void Foucs(bool value)
		{
			IsActive = Unit == null || !Unit.IsDeath;
		}

		protected override void OnDestroy()
		{
			Unit = null;
			_btn = null;
			OnClickCb = null;
			base.OnDestroy();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			if (Unit != null)
			{
				OnClickCb.SafeInvoke(Unit);
			}
		}
	}
}
