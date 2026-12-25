using System;
using System.Collections;
using Game.Common;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class ElementCtrl : MonoBehaviour
	{
		[SerializeField]
		private int _unitUid;

		private IElementUnit[] _units;

		public int UnitUid => _unitUid;

		public void Init(ElementCtrlHolder holder = null)
		{
			IList componentsInChildren = base.gameObject.GetComponentsInChildren(typeof(IElementUnit), includeInactive: true);
			_units = new IElementUnit[componentsInChildren.Count];
			componentsInChildren.CopyTo(_units, 0);
			Map(delegate(IElementUnit unit)
			{
				unit.Init(holder);
			});
		}

		public void Launch(UnitSetting setting)
		{
			Map(delegate(IElementUnit unit)
			{
				unit.Launch(setting);
			});
		}

		public void Close(UnitSetting setting)
		{
			Map(delegate(IElementUnit unit)
			{
				unit.Close(setting);
			});
		}

		public void Hide()
		{
			if (base.gameObject.activeInHierarchy)
			{
				base.gameObject.SetGoActive(bActive: false);
			}
		}

		public void Show()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				base.gameObject.SetGoActive(bActive: true);
			}
		}

		public virtual void Clear()
		{
			Hide();
		}

		private void Map(Action<IElementUnit> act)
		{
			_units.Map(act);
		}
	}
}
