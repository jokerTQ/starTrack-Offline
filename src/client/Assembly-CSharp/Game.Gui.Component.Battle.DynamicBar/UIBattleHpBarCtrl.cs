using System;
using System.Collections.Generic;
using Game.Battle.Role;
using Game.Core.Extension;
using Game.Gui.Component.Battle.Common;
using Game.Gui.Component.Common.Bar;
using UnityEngine;

namespace Game.Gui.Component.Battle.DynamicBar
{
	public class UIBattleHpBarCtrl : MonoBehaviour
	{
		private class BarPool
		{
			private UIBarCtrl Original;

			private Transform PoolParent;

			private Dictionary<BattleUnit, UIBarCtrl> _pool;

			public BarPool(Transform parent, UIBarCtrl original)
			{
				PoolParent = parent;
				Original = original;
				Original.gameObject.SetGoActive(bActive: false);
				_pool = new Dictionary<BattleUnit, UIBarCtrl>();
			}

			public UIBarCtrl Add(BattleUnit unit)
			{
				if (unit == null || _pool.ContainsKey(unit))
				{
					return null;
				}
				UIBarCtrl component = PoolParent.CloneAndAddChild(Original.transform, resetLocal: true).GetComponent<UIBarCtrl>();
				component.gameObject.SetGoActive(bActive: true);
				_pool.Add(unit, component);
				return component;
			}

			public UIBarCtrl Get(BattleUnit unit)
			{
				if (unit == null || !_pool.ContainsKey(unit))
				{
					return null;
				}
				return _pool[unit];
			}

			public void Remove(BattleUnit unit)
			{
				if (unit != null && _pool.ContainsKey(unit))
				{
					UnityEngine.Object.Destroy(_pool[unit].gameObject);
					_pool.Remove(unit);
				}
			}

			public void Clear()
			{
				foreach (KeyValuePair<BattleUnit, UIBarCtrl> item in _pool)
				{
					UnityEngine.Object.Destroy(item.Value.gameObject);
				}
				_pool.Clear();
			}
		}

		[SerializeField]
		private UIBarCtrl _uiBar;

		public Camera MainCamera { get; set; }

		public Action OnFinish { get; set; }

		private BarPool Pool { get; set; }

		public void CreateHpBar(BattleUnit unit)
		{
			UIBarCtrl uIBarCtrl = Pool.Add(unit);
			if (!uIBarCtrl)
			{
				return;
			}
			uIBarCtrl.SetValue(unit.Property.Hp, unit.Property.MaxHp);
			uIBarCtrl.OnFinish = uIBarCtrl.Hide;
			uIBarCtrl.Hide();
			if (unit.Property.Data.isSupporter)
			{
				UIHelperTag componentInChildren = uIBarCtrl.GetComponentInChildren<UIHelperTag>();
				if ((bool)componentInChildren)
				{
					componentInChildren.Show();
				}
			}
		}

		public void RemoveHpBar(BattleUnit unit)
		{
			Pool.Remove(unit);
		}

		public void ResetHpBar(BattleUnit unit)
		{
			UIBarCtrl uIBarCtrl = Pool.Get(unit);
			if ((bool)uIBarCtrl)
			{
				uIBarCtrl.SetValue(unit.Property.Hp, unit.Property.MaxHp);
			}
		}

		public void Clear()
		{
			Pool.Clear();
		}

		public void PlayHpBar(BattleUnit unit)
		{
			UIBarCtrl uIBarCtrl = Pool.Get(unit);
			if ((bool)uIBarCtrl)
			{
				uIBarCtrl.SetFollow(unit.Doll.BottomHP, MainCamera);
				uIBarCtrl.UpdateToValue(unit.Property.Hp, unit.Property.MaxHp);
				uIBarCtrl.Show();
			}
		}

		public void ShowHpBar(BattleUnit unit)
		{
			UIBarCtrl uIBarCtrl = Pool.Get(unit);
			if ((bool)uIBarCtrl)
			{
				uIBarCtrl.SetFollow(unit.Doll.BottomHP, MainCamera);
				uIBarCtrl.Show();
			}
		}

		public void HideHpBar(BattleUnit unit)
		{
			UIBarCtrl uIBarCtrl = Pool.Get(unit);
			if ((bool)uIBarCtrl)
			{
				uIBarCtrl.Hide();
			}
		}

		private void Awake()
		{
			Pool = new BarPool(base.transform, _uiBar);
		}
	}
}
