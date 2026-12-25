using Game.Core.Common;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.ContinueMenu.Checker
{
	public class ContinueChecker : MonoBehaviour
	{
		public virtual bool CheckContinue()
		{
			return SingletonBase<PlayerBattle>.Instance.BattlePacket.IsContinue;
		}
	}
}
