using UnityEngine;

namespace Game.Gui.Component.Rank
{
	public class UIRankItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mPSN;

		[SerializeField]
		private UILabel mRank;

		[SerializeField]
		private UILabel mScore;

		public void SetInfo(int rank, string score, string name, string psnID)
		{
			mRank.text = rank.ToString();
			mName.text = name;
			mScore.text = score;
			if (mPSN != null)
			{
				mPSN.text = psnID;
			}
		}

		private void reset()
		{
			mName.text = string.Empty;
			mRank.text = string.Empty;
			mScore.text = string.Empty;
		}
	}
}
