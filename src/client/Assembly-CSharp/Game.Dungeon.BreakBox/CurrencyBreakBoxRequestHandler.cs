using System.Collections.Generic;
using Dungeon2;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common.FloatingText;
using Game.Player.Dungeon;
using MovementEffects;
using UnityEngine;

namespace Game.Dungeon.BreakBox
{
	public class CurrencyBreakBoxRequestHandler : BaseGiftBoxRequestHandler
	{
		private int _fxId;

		public CurrencyBreakBoxRequestHandler(int fxId)
		{
			_fxId = fxId;
		}

		public override void OnExecuteRequest(R_DesignGiftboxRow row, Transform target, BreakBoxRequest request)
		{
			Timing.RunCoroutine(IntervalShowFloatingText(row, target, request));
		}

		private IEnumerator<float> IntervalShowFloatingText(R_DesignGiftboxRow row, Transform target, BreakBoxRequest request)
		{
			using (Dictionary<Game.Player.Currency.CurrencyType, int>.Enumerator tEnu = row.Currency.GetEnumerator())
			{
				while (tEnu.MoveNext())
				{
					int bonusResultvalue = tEnu.Current.Value;
					string msg = $"{CommonUtil.GetCurrencyTextString(tEnu.Current.Key)}x{bonusResultvalue.ToString()}";
					FTData ft = new FTData
					{
						id = 0,
						target = target,
						text = msg
					};
					SingletonBase<DungeonManager>.Instance.ShowFTMessage(ft);
					yield return Timing.WaitForSeconds(0.3f);
				}
			}
		}

		public override int GetFxId()
		{
			return _fxId;
		}
	}
}
