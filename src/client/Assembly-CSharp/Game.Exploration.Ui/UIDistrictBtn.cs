using System.Collections.Generic;
using UnityEngine;

namespace Game.Exploration.Ui
{
	public class UIDistrictBtn : MonoBehaviour
	{
		[SerializeField]
		private List<int> _shopEventID;

		public int NowCityShopEventID;

		public List<int> ShopEventList
		{
			get
			{
				return _shopEventID;
			}
			private set
			{
			}
		}
	}
}
