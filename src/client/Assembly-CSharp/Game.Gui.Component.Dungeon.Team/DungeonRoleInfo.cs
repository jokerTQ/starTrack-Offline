using Dungeon2;
using Game.Core.Common;
using Game.Gui.Component.Common.Bar;
using Game.Player.Role;
using Game.Res;
using Game.Res.Cutin;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Team
{
	public class DungeonRoleInfo : MonoBehaviour
	{
		private const int DEFAULT_MAX_VALUE = 1000;

		[SerializeField]
		private UISprite _portrait;

		[SerializeField]
		private UIBarCtrl _hpBar;

		[SerializeField]
		private UIBarCtrl _epBar;

		[SerializeField]
		private UIBarCtrl _cpBar;

		private UIWidget _widget;

		public UISprite Portrait => _portrait;

		public UIBarCtrl HpBar => _hpBar;

		public UIBarCtrl EpBar => _epBar;

		public UIBarCtrl CpBar => _cpBar;

		public RoleData Data { get; set; }

		public RoleData SubData { get; set; }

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

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void UpdateData()
		{
			if (Data == null)
			{
				ReturnToZero();
				base.gameObject.SetActive(value: false);
			}
			else
			{
				Refresh();
				base.gameObject.SetActive(value: true);
			}
		}

		private void Refresh()
		{
			HpBar.UpdateToValue(Data.Hp, Data.MaxHp);
			EpBar.UpdateToValue(Data.Ep, Data.MaxEp);
			CpBar.UpdateToValue(Data.Cp, Data.MaxCp);
			UpdatePortrait();
		}

		private void UpdatePortrait()
		{
			CutInRes resObject = SingletonBase<DungeonManager>.Instance.GetResObject<CutInRes>(ResType.CutIn, Data.BattleFacePortrait.ToString());
			if (!(resObject == null))
			{
				resObject.SpriteSetAtlas(_portrait, Data.BattleFacePortrait);
			}
		}

		private void ReturnToZero()
		{
			HpBar.UpdateToValue(0f, 1000f);
			EpBar.UpdateToValue(0f, 1000f);
			CpBar.UpdateToValue(0f, 1000f);
			_portrait.atlas = null;
		}
	}
}
