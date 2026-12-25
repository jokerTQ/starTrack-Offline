using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Energy
{
	[JsonObject(MemberSerialization.OptIn)]
	public class Energy
	{
		[JsonProperty("type")]
		private int _type;

		[JsonProperty("energy")]
		private int _energy;

		[JsonProperty("energy_cap")]
		private int _energyCap;

		[JsonProperty("refresh_time_bias")]
		private int _refreshTimeBias;

		[JsonProperty("autofill_enabled")]
		private bool _autofillEnabled;

		private int _refreshTimeBase = (int)Time.realtimeSinceStartup;

		public int Type => _type;

		public int GetEnergy()
		{
			Refresh();
			return _energy;
		}

		public int GetEnergyCap()
		{
			return _energyCap;
		}

		public int GetCountdown()
		{
			Refresh();
			if (_energy < _energyCap)
			{
				if (EnergyDefine.GetEnergyAutofillType(Type) == 0)
				{
					int energyAutofillFirstParam = EnergyDefine.GetEnergyAutofillFirstParam(Type);
					int value = energyAutofillFirstParam - _refreshTimeBias;
					return Mathf.Clamp(value, 0, energyAutofillFirstParam);
				}
				return 0;
			}
			return 0;
		}

		[OnError]
		private void OnJsonError(StreamingContext context, ErrorContext errorContext)
		{
			Log.Error("{0}", errorContext.Error.ToString());
		}

		private void SetEnergy(int v)
		{
			int energyCapMax = EnergyDefine.GetEnergyCapMax(Type);
			energyCapMax = ((!EnergyDefine.GetEnergyCapExceedable(Type)) ? _energyCap : energyCapMax);
			_energy = Mathf.Clamp(v, 0, energyCapMax);
		}

		private void Refresh()
		{
			int num = (int)Time.realtimeSinceStartup;
			if (num == _refreshTimeBase || !_autofillEnabled || EnergyDefine.GetEnergyAutofillType(Type) != 0)
			{
				return;
			}
			int num2 = _energy;
			int refreshTimeBase = num;
			int refreshTimeBias = 0;
			int energyAutofillFirstParam = EnergyDefine.GetEnergyAutofillFirstParam(Type);
			if (num2 < _energyCap && energyAutofillFirstParam > 0)
			{
				int num3 = num - _refreshTimeBase + _refreshTimeBias;
				num2 += num3 / energyAutofillFirstParam;
				if (num2 >= _energyCap)
				{
					num2 = _energyCap;
				}
				else
				{
					refreshTimeBias = num3 % energyAutofillFirstParam;
				}
			}
			SetEnergy(num2);
			_refreshTimeBase = refreshTimeBase;
			_refreshTimeBias = refreshTimeBias;
		}

		public override string ToString()
		{
			return $"[Energy: Type={Type} Energy={_energy}  EnergyCap={_energyCap}]";
		}
	}
}
