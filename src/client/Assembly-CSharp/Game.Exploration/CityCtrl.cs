#define LOG_DEBUG
using Game.Avg;
using TitanUtil;
using UnityEngine;

namespace Game.Exploration
{
	public class CityCtrl : MonoBehaviour
	{
		private AvgPlayerCtrl _avgCtrl;

		private void Start()
		{
			_avgCtrl = new GameObject("AvgPlayerCtrl").AddComponent<AvgPlayerCtrl>();
			_avgCtrl.CBAvgFinish = CBplayComplete;
		}

		private void CBplayComplete()
		{
			Log.Debug("Avg Play is complete!!");
		}
	}
}
