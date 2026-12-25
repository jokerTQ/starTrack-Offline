using UnityEngine;

namespace Game.Gui.Component.Orbment.Dashboard
{
	public sealed class UIDashboardSlotUpgrade : MonoBehaviour
	{
		[SerializeField]
		private UILabel _rank;

		public int Rank
		{
			get
			{
				if (int.TryParse(_rank.text, out var result))
				{
					return result;
				}
				return 0;
			}
			set
			{
				_rank.text = value.ToString();
			}
		}
	}
}
