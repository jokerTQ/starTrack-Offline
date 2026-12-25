using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class BtnLocker : MonoBehaviour
	{
		[SerializeField]
		private bool _defalutLock;

		[SerializeField]
		private int _width;

		[SerializeField]
		private int _height;

		private BoxCollider _lockCollider;

		private UIWidget _widget;

		private void Awake()
		{
			_lockCollider = base.gameObject.GetOrAddComponent<BoxCollider>();
			_widget = base.gameObject.GetOrAddComponent<UIWidget>();
			_widget.width = _width;
			_widget.height = _height;
			_lockCollider.size = new Vector3(_width, _height, 0f);
			SetLock(_defalutLock);
		}

		public void SetLock(bool isLock)
		{
			base.gameObject.SetGoActive(isLock);
		}
	}
}
