using Game.AirshipSimulation;
using UnityEngine;

namespace Game.Gui.Component.Cabin
{
	public class UICabinTabContent : MonoBehaviour
	{
		[SerializeField]
		protected GameObject parentGameObj;

		public bool IsShowing => parentGameObj.activeSelf;

		public void InitBase()
		{
			parentGameObj.SetGoActive(bActive: false);
		}

		public virtual void Show()
		{
			parentGameObj.SetGoActive(bActive: true);
		}

		public virtual bool Hide()
		{
			parentGameObj.SetGoActive(bActive: false);
			return true;
		}

		public virtual void ForceHide()
		{
			parentGameObj.SetGoActive(bActive: false);
		}

		public virtual void SetContent(CabinDataInfo cabinDataInfo)
		{
		}

		public virtual void Refresh()
		{
		}
	}
}
