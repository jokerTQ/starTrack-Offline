using System.Collections.Generic;
using Game.AirshipSimulation;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin
{
	public class UICabinSubUIBase : MonoBehaviour
	{
		[SerializeField]
		protected GameObject parentObj;

		[SerializeField]
		protected UIWidget uiWidget;

		protected CabinDataInfo cabinDataInfo;

		protected List<string> oriCrewList = new List<string>();

		public bool IsShowing
		{
			get
			{
				if (uiWidget == null)
				{
					Log.Warn("uiWidget == null");
					return false;
				}
				return uiWidget.alpha > 0f && parentObj.activeInHierarchy;
			}
		}

		public void InitBase()
		{
			uiWidget.alpha = 0f;
		}

		public virtual void Show()
		{
			uiWidget.alpha = 1f;
			if (!parentObj.activeSelf)
			{
				parentObj.SetGoActive(bActive: true);
			}
			if (cabinDataInfo != null)
			{
				SetContent(cabinDataInfo);
			}
		}

		public virtual void Hide()
		{
			uiWidget.alpha = 0f;
		}

		public virtual void SetContent(CabinDataInfo cabinDataInfo)
		{
			this.cabinDataInfo = cabinDataInfo;
		}

		public virtual void Refresh()
		{
			if (cabinDataInfo != null && IsShowing)
			{
				SetContent(cabinDataInfo);
			}
		}

		protected void StoreOriCrewListInCabin()
		{
			if (cabinDataInfo == null)
			{
				return;
			}
			oriCrewList.Clear();
			using (Dictionary<string, bool>.KeyCollection.Enumerator enumerator = cabinDataInfo.CrewList.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					oriCrewList.Add(enumerator.Current);
				}
			}
		}

		protected void SetCrewListInCabin(List<string> newCrewUIDs)
		{
			if (cabinDataInfo == null)
			{
				return;
			}
			cabinDataInfo.CrewList.Clear();
			for (int i = 0; i < newCrewUIDs.Count; i++)
			{
				if (!cabinDataInfo.CrewList.ContainsKey(newCrewUIDs[i]))
				{
					cabinDataInfo.CrewList.Add(newCrewUIDs[i], value: false);
				}
				else
				{
					Log.Warn("cabinDataInfo.CrewList.ContainsKey(newCrewUIDs[i]) = true");
				}
			}
		}
	}
}
