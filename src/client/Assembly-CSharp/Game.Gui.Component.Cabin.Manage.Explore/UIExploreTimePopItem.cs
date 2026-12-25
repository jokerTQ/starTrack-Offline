using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class UIExploreTimePopItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel m_TimeTxt;

		public string Value => m_TimeTxt.text;

		public bool Enabled
		{
			set
			{
				base.gameObject.GetComponent<UIButton>().enabled = value;
			}
		}

		public UIEventListener.VoidDelegate OnClick
		{
			set
			{
				UIEventListener.Get(base.gameObject).onClick = value;
			}
		}

		public void SetActive(bool active)
		{
			base.gameObject.SetGoActive(active);
		}

		public void AddTime(string time)
		{
			m_TimeTxt.text = time;
			base.gameObject.SetGoActive(bActive: true);
		}
	}
}
