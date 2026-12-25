using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Res.Common
{
	public abstract class HardpointCtrlBase : MonoBehaviour
	{
		private HardpointConfBase _conf;

		public HardpointConfBase Conf
		{
			get
			{
				if (_conf == null)
				{
					_conf = (HardpointConfBase)base.gameObject.GetOrAddComponent(GetRequiredConfType());
				}
				return _conf;
			}
		}

		public HardpointCtrlBase()
		{
			_conf = null;
		}

		public bool HasHp(string hpName)
		{
			return Conf.HasHp(hpName);
		}

		public Hardpoint GetHp(string hpName)
		{
			return Conf.GetHp(hpName);
		}

		public void AttachToHp(Hardpoint hp)
		{
			if (hp != null)
			{
				base.transform.parent = hp.Hp;
				base.transform.localPosition = Vector3.zero;
				base.transform.localRotation = Quaternion.identity;
				base.transform.Rotate(hp.AngleToCalibrate);
			}
		}

		public void DetachFromHp(Hardpoint hp)
		{
			if (hp != null && !(base.transform.parent == null) && base.transform.parent.GetInstanceID() == hp.Hp.GetInstanceID())
			{
				base.transform.parent = null;
			}
		}

		public void DetachFromAnyHp()
		{
			if (!(base.transform.parent == null))
			{
				base.transform.parent = null;
			}
		}

		protected abstract Type GetRequiredConfType();
	}
}
