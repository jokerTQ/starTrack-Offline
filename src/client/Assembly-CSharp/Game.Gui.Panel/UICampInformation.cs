using Game.Core.Common;
using Game.Player.Camping;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class UICampInformation : MonoBehaviour
	{
		[SerializeField]
		private UILabel mApInfo;

		public void Init()
		{
			mApInfo.text = SingletonBase<PlayerCamping>.Instance.CampingUsedData["AP"].ToString();
		}
	}
}
