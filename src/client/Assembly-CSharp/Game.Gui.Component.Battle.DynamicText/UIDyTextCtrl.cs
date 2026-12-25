using Game.Core.Common;
using Game.Gui.Component.Common.DynamicText;
using UnityEngine;

namespace Game.Gui.Component.Battle.DynamicText
{
	public class UIDyTextCtrl : MonoBehaviour
	{
		[SerializeField]
		private UIDynamicText _dyText;

		private GameObjectPool _dynamicTextPool;

		public Camera MainCamera { get; set; }

		public void ShowText(Transform target, object obj)
		{
			ShowText(target, obj.ToString());
		}

		public void ShowText(Transform target, string str)
		{
			if (!(this == null) && _dynamicTextPool != null)
			{
				UIDynamicText uIDynamicText = _dynamicTextPool.Get<UIDynamicText>(base.transform);
				if ((bool)uIDynamicText)
				{
					uIDynamicText.Play(target, MainCamera, str);
				}
			}
		}

		private void Awake()
		{
			_dynamicTextPool = new GameObjectPool(base.transform, _dyText);
		}
	}
}
