using Game.Core.Extension;
using UnityEngine;

namespace Game.Res.Item
{
	public class ItemRes : MonoBehaviour
	{
		public ItemHardpointCtrl HardpointCtrl { get; private set; }

		public ItemMaterialCtrl MaterialCtrl { get; private set; }

		private void Awake()
		{
			HardpointCtrl = base.gameObject.GetOrAddComponent<ItemHardpointCtrl>();
			MaterialCtrl = base.gameObject.GetOrAddComponent<ItemMaterialCtrl>();
		}
	}
}
