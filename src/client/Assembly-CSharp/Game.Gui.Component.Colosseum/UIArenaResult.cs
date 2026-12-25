using Game.Core.Common;
using Game.Player.Arena;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIArenaResult : MonoBehaviour
	{
		[SerializeField]
		private UILabel mScore;

		[SerializeField]
		private UILabel mScoreDiff;

		public void SettingResult(int add)
		{
			if (add < 0)
			{
				mScoreDiff.text = $"{add}";
			}
			else
			{
				mScoreDiff.text = $"+{add}";
			}
			int num = SingletonBase<PlayerArena>.Instance.IndividualGeneral.honorScore + add;
			mScore.text = num.ToString();
		}
	}
}
