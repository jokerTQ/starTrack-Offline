using System;
using Game.Core.Extension;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Console.Item
{
	public class UIItemTypeTab : MonoBehaviour
	{
		[SerializeField]
		private ItemType _type;

		public Action<ItemType> Cb { get; set; }

		public void OnClickCb()
		{
			Cb.SafeInvoke(_type);
		}
	}
}
