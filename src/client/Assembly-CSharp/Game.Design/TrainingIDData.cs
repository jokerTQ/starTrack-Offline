using System.Collections.Generic;

namespace Game.Design
{
	public class TrainingIDData
	{
		private Dictionary<int, List<int>> _trainingIDList = new Dictionary<int, List<int>>();

		private int _previousDesignID = -1;

		public void AddTrainingID(int book, int trainingDesignID)
		{
			if (_trainingIDList.ContainsKey(book))
			{
				List<int> list = _trainingIDList[book];
				if (!list.Contains(trainingDesignID) && CheckSlotShow(trainingDesignID))
				{
					list.Add(trainingDesignID);
				}
			}
			else
			{
				_previousDesignID = trainingDesignID;
				List<int> list2 = new List<int>();
				list2.Add(trainingDesignID);
				_trainingIDList.Add(book, list2);
			}
		}

		private bool CheckSlotShow(int checkDesignID)
		{
			if (_previousDesignID == -1)
			{
				_previousDesignID = checkDesignID;
				return true;
			}
			R_DesignTrainingEventRow row = RTDesignUtil.TrainingEventForm.GetRow(_previousDesignID);
			R_DesignTrainingEventRow row2 = RTDesignUtil.TrainingEventForm.GetRow(checkDesignID);
			if (row2.Book != row.Book)
			{
				return true;
			}
			if (row2.Book == 0 || row2.Book == 1)
			{
				if (row2.Chapter == row.Chapter && row2.Difficulty == row.Difficulty)
				{
					return false;
				}
			}
			else if ((row2.Book == 2 || row2.Book == 3) && row2.Chapter == row.Chapter)
			{
				return false;
			}
			_previousDesignID = checkDesignID;
			return true;
		}

		public Dictionary<int, List<int>> GetTrainingIDList()
		{
			return _trainingIDList;
		}
	}
}
