using UnityEngine;

namespace Game.Gui.Panel.Tutor.Reward
{
	public class UIRewardBtn : MonoBehaviour
	{
		[SerializeField]
		private RewardType _type;

		[SerializeField]
		private UIRewardBulletinBoard _board;

		private void OnClick()
		{
			_board.Show(_type);
		}
	}
}
