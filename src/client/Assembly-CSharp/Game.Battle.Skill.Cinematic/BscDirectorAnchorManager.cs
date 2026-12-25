using System;
using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Res.Anchor;
using Game.Battle.Skill.Cinematic.Runtime;
using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Extension;
using Game.Res.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscDirectorAnchorManager : IDisposable
	{
		private BscRuntime _rt;

		private BscAnchorRes _anchor;

		private BscDirectorMetaAnchor _metaAnchor;

		public BscAnchorRes Anchor
		{
			get
			{
				return _anchor;
			}
			set
			{
				_anchor = value;
				if (_anchor != null)
				{
					_anchor.gameObject.hideFlags = HideFlags.None;
				}
			}
		}

		public BscAnchorRes AnchorPrototype { get; private set; }

		public BscDirectorAnchorManager(BscRuntime rt, BscDirectorMetaAnchorData data = null)
		{
			_rt = rt;
			_metaAnchor = ((data == null) ? new BscDirectorMetaAnchor() : data.Deserialize());
			Anchor = null;
			AnchorPrototype = null;
		}

		public void Dispose()
		{
			_rt = null;
			_anchor = null;
			_metaAnchor = null;
			if (AnchorPrototype != null)
			{
				UnityEngine.Object.Destroy(AnchorPrototype);
			}
		}

		public BscDirectorMetaAnchor GetMetaAnchor()
		{
			return _metaAnchor;
		}

		public void KeepAnchorPrototype()
		{
			if (!(Anchor == null))
			{
				AnchorPrototype = (BscAnchorRes)UnityEngine.Object.Instantiate(Anchor);
				AnchorPrototype.gameObject.hideFlags = HideFlags.HideInHierarchy;
				if (Anchor.transform.parent != null)
				{
					Anchor.transform.parent.transform.AddChild(AnchorPrototype.transform);
				}
				AnchorPrototype.gameObject.SetGoActive(bActive: false);
			}
		}

		public void SetAllAnchorHardpoints()
		{
			MapAllAnchorHardpoints(OnSetAnchorHP);
		}

		public void UnsetAllAnchorHardpoints()
		{
			MapAllAnchorHardpoints(OnUnsetAnchorHP);
		}

		public void AttachAnchorTarget(string hpName, object target, Transform defaultParent = null)
		{
			AttachOrDetachAnchorTarget(hpName, target, defaultParent, attach: true);
		}

		public void DetachAnchorTarget(string hpName, object target)
		{
			AttachOrDetachAnchorTarget(hpName, target, null, attach: false);
		}

		private void OnSetAnchorHP(string uid, Hardpoint hp)
		{
			_rt.ObjectPool.Set(uid, hp.Hp);
		}

		private void OnUnsetAnchorHP(string uid, Hardpoint hp)
		{
			_rt.ObjectPool.Unset(uid);
		}

		private void MapAllAnchorHardpoints(Action<string, Hardpoint> func)
		{
			if (Anchor == null)
			{
				return;
			}
			using (Dictionary<string, Hardpoint>.Enumerator enumerator = Anchor.HardpointCtrl.Conf.IEnuHps())
			{
				while (enumerator.MoveNext())
				{
					string arg = string.Format("{0}/{1}", "Anchor", enumerator.Current.Key);
					func?.Invoke(arg, enumerator.Current.Value);
				}
			}
		}

		private void AttachOrDetachAnchorTarget(string hpName, object target, Transform defaultParent, bool attach)
		{
			if (target == null)
			{
				return;
			}
			GameObject gameObject = BscUtil.TryGetGameObject(target);
			if (gameObject == null)
			{
				return;
			}
			bool flag = false;
			if (Anchor != null)
			{
				Hardpoint anchorHardpoint = GetAnchorHardpoint(hpName);
				HardpointCtrlBase component = gameObject.GetComponent<HardpointCtrlBase>();
				if (anchorHardpoint != null && component != null)
				{
					bool activeSelf = gameObject.activeSelf;
					gameObject.SetGoActive(bActive: true);
					if (attach)
					{
						component.AttachToHp(anchorHardpoint);
						flag = true;
					}
					else
					{
						component.DetachFromHp(anchorHardpoint);
					}
					gameObject.SetGoActive(activeSelf);
				}
			}
			if (attach && !flag)
			{
				gameObject.transform.parent = defaultParent;
			}
		}

		private Hardpoint GetAnchorHardpoint(string hpName)
		{
			Hardpoint result = null;
			if (Anchor != null)
			{
				result = ((!Anchor.HardpointCtrl.HasHp(hpName)) ? Anchor.HardpointCtrl.HpRoot : Anchor.HardpointCtrl.GetHp(hpName));
			}
			return result;
		}
	}
}
