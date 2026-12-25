using Game.Common;
using UnityEngine;

namespace Game.Notifier
{
	public class UINotifierFlashItem : MonoBehaviour
	{
		[SerializeField]
		private BoxCollider _bgBoxCollider;

		[SerializeField]
		private UILabel _mainDesc;

		[SerializeField]
		private UILabel _subDesc;

		public BoxCollider BGBoxCollider => _bgBoxCollider;

		public void SetMainDesc(int sysMsgID)
		{
			_mainDesc.gameObject.SetGoActive(bActive: true);
			_mainDesc.text = CommonUtil.GetText(sysMsgID);
		}

		public void SetSubDesc(int sysMsgID)
		{
			_subDesc.gameObject.SetGoActive(bActive: true);
			_subDesc.text = CommonUtil.GetText(sysMsgID);
		}
	}
}
