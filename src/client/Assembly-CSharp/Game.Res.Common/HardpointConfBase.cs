using System.Collections.Generic;
using Game.Core.Common;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Common
{
	public abstract class HardpointConfBase : BaseGameConf
	{
		[SerializeField]
		private Hardpoint[] _hps = new Hardpoint[0];

		private Dictionary<string, Hardpoint> _hpLookup;

		private Dictionary<string, Hardpoint> HpLookup
		{
			get
			{
				if (_hpLookup == null)
				{
					_hpLookup = new Dictionary<string, Hardpoint>();
					for (int i = 0; i < _hps.Length; i++)
					{
						Hardpoint hardpoint = _hps[i];
						if (hardpoint != null)
						{
							if (_hpLookup.ContainsKey(hardpoint.Hp.name))
							{
								Log.Warn("Duplicate hardpoint '{0}' detected", hardpoint.Hp.name);
							}
							_hpLookup[hardpoint.Hp.name] = hardpoint;
						}
					}
				}
				return _hpLookup;
			}
			set
			{
				_hpLookup = value;
			}
		}

		public bool HasHp(string hpName)
		{
			return HpLookup.ContainsKey(hpName);
		}

		public Hardpoint GetHp(string hpName)
		{
			return HpLookup[hpName];
		}

		public Dictionary<string, Hardpoint>.Enumerator IEnuHps()
		{
			return HpLookup.GetEnumerator();
		}

		protected override void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				if (_hpLookup != null)
				{
					_hpLookup.Clear();
				}
				_hpLookup = null;
			}
			base.OnDestroy();
		}

		public override void CloneProperties(BaseGameConf setting)
		{
		}
	}
}
