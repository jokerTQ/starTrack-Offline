using System.Collections.Generic;
using UnityEngine;

namespace Game.Exploration.WorldMapV2
{
	public class CityInfo : MonoBehaviour
	{
		[SerializeField]
		private int storyPointID;

		[SerializeField]
		private string modelName;

		[SerializeField]
		private LocationType locatType = LocationType.City;

		private GameObject cityModelObj;

		private List<int> worldEventIDs = new List<int>();

		public int ID => storyPointID;

		public string ModelName => modelName;

		public LocationType LocatType => locatType;

		public GameObject CityModelObj
		{
			get
			{
				return cityModelObj;
			}
			set
			{
				cityModelObj = value;
			}
		}

		public List<int> WorldEventIDs
		{
			get
			{
				return worldEventIDs;
			}
			set
			{
				worldEventIDs = value;
			}
		}
	}
}
