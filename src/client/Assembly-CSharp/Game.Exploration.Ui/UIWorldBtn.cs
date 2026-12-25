using UnityEngine;

namespace Game.Exploration.Ui
{
	public class UIWorldBtn : MonoBehaviour
	{
		[SerializeField]
		private int _mapId;

		[SerializeField]
		private GameObject _nowLocationLabel;

		public int MapId
		{
			get
			{
				return _mapId;
			}
			private set
			{
			}
		}

		public void CloseNowLoactionLabel()
		{
			_nowLocationLabel.gameObject.SetGoActive(bActive: false);
		}

		public void OpenNowLoactionLabel()
		{
			_nowLocationLabel.gameObject.SetGoActive(bActive: true);
		}
	}
}
