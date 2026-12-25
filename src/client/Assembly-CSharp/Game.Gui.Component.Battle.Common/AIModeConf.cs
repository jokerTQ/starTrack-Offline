using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.Common
{
	public class AIModeConf : MonoBehaviour
	{
		[SerializeField]
		private BattleAiMode _aiMode;

		public BattleAiMode AIMode => _aiMode;
	}
}
