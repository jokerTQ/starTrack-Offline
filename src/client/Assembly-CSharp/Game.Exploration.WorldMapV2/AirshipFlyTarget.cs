using System;
using UnityEngine;

namespace Game.Exploration.WorldMapV2
{
	public class AirshipFlyTarget : MonoBehaviour
	{
		public delegate void OnAirshipArrivedCB(int cityID);

		private OnAirshipArrivedCB onAirshipArrivedCB;

		private int curCityID = -1;

		private Transform myTransf;

		public int CurCityID
		{
			get
			{
				return curCityID;
			}
			set
			{
				curCityID = value;
			}
		}

		public Transform MyTransf
		{
			get
			{
				if (myTransf == null)
				{
					myTransf = base.transform;
				}
				return myTransf;
			}
		}

		public void AddOnAirshipArrivedCB(OnAirshipArrivedCB callback)
		{
			onAirshipArrivedCB = (OnAirshipArrivedCB)Delegate.Combine(onAirshipArrivedCB, callback);
		}

		public void ClearOnAirshipArrivedCB()
		{
			onAirshipArrivedCB = null;
		}
	}
}
