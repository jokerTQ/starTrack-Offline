using System.Collections.Generic;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	public class UIChallengeRankItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mPSN;

		[SerializeField]
		private UILabel mRank;

		[SerializeField]
		private UILabel mScore;

		public List<List<RoleData>> Team { get; set; }

		public int Lv { get; set; }

		public void SetInfo(int rank, string score, string name, string psnID)
		{
			mRank.text = (rank + 1).ToString();
			mName.text = name;
			mScore.text = score;
			mPSN.text = psnID;
		}

		private void reset()
		{
			mName.text = string.Empty;
			mRank.text = string.Empty;
			mScore.text = string.Empty;
		}
	}
}
