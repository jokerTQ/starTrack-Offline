using System.Collections.Generic;
using Game.Battle;
using Game.Gui.Component.Common;
using Game.Player.Currency;
using TitanUtil;

namespace Game.Gui.Component.Battle.Result
{
	public class UISepithMenu : UISwitch
	{
		private bool _isFirst = true;

		private Dictionary<CurrencyType, UISepith> UISepiths { get; set; }

		protected override void OnDestroy()
		{
			if (UISepiths != null)
			{
				UISepiths.Clear();
			}
			UISepiths = null;
			base.OnDestroy();
		}

		public void Init()
		{
			UISepiths = new Dictionary<CurrencyType, UISepith>(CurrencyTypeComparer.CommInst);
			UISepith[] componentsInChildren = GetComponentsInChildren<UISepith>();
			foreach (UISepith uISepith in componentsInChildren)
			{
				if (!UISepiths.ContainsKey(uISepith.SepithType))
				{
					UISepiths.Add(uISepith.SepithType, uISepith);
					uISepith.Init();
				}
				else
				{
					Log.Error("{0} is already exist! ", uISepith.SepithType);
				}
			}
		}

		public void SetData(ResultData data)
		{
			using (Dictionary<CurrencyType, UISepith>.Enumerator enumerator = UISepiths.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.SetValue(data.GetSepith(enumerator.Current.Key));
				}
			}
			base.NeedShow = true;
		}

		protected override void OnEnter()
		{
			if (_isFirst)
			{
				InFinished();
				_isFirst = false;
			}
		}
	}
}
