#define LOG_DEBUG
using System.Collections.Generic;
using TitanUtil;

namespace Game.Design
{
	public class DropInformationData
	{
		private Dictionary<int, TrainingIDData> _itemInfoList = new Dictionary<int, TrainingIDData>();

		public void AddItemInfo(int itemID, int trainingDesignID)
		{
			R_DesignTrainingEventRow row = RTDesignUtil.TrainingEventForm.GetRow(trainingDesignID);
			if (_itemInfoList.ContainsKey(itemID))
			{
				TrainingIDData trainingIDData = _itemInfoList[itemID];
				trainingIDData.AddTrainingID(row.Book, trainingDesignID);
			}
			else
			{
				TrainingIDData trainingIDData = new TrainingIDData();
				trainingIDData.AddTrainingID(row.Book, trainingDesignID);
				_itemInfoList.Add(itemID, trainingIDData);
			}
		}

		public Dictionary<int, TrainingIDData> GetItemInfoList()
		{
			return _itemInfoList;
		}

		public void ShowAllItemInfo(int dropInformation)
		{
			using (Dictionary<int, TrainingIDData>.Enumerator enumerator = _itemInfoList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					TrainingIDData value = enumerator.Current.Value;
					Dictionary<int, List<int>> trainingIDList = value.GetTrainingIDList();
					using (Dictionary<int, List<int>>.Enumerator enumerator2 = trainingIDList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							int key2 = enumerator2.Current.Key;
							List<int> value2 = enumerator2.Current.Value;
							for (int i = 0; i < value2.Count; i++)
							{
								int num = value2[i];
								Log.Debug("dropInformation = {0}, itemID = {1}, book = {2}, trainID = {3}", dropInformation, key, key2, num);
							}
						}
					}
				}
			}
		}
	}
}
