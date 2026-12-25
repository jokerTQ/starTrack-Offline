using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Bridge.SubUI
{
	public class UICabinLabelItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel[] uiLabels;

		private GameObject myGameObj;

		private Transform myTransf;

		public GameObject MyGameObj
		{
			get
			{
				if (myGameObj == null)
				{
					myGameObj = base.gameObject;
				}
				return myGameObj;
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

		public void Hide()
		{
			MyGameObj.SetGoActive(bActive: false);
		}

		public void Show()
		{
			MyGameObj.SetGoActive(bActive: true);
		}

		public void SetLebel(int index, string text)
		{
			if (index < 0 || index >= uiLabels.Length)
			{
				Log.Warn($"index out of range. index : {index.ToString()}, length : {uiLabels.Length.ToString()}");
				return;
			}
			uiLabels[index].text = text;
			Show();
		}
	}
}
