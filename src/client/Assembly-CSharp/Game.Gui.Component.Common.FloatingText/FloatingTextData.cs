using System;
using UnityEngine;

namespace Game.Gui.Component.Common.FloatingText
{
	[Serializable]
	public class FloatingTextData
	{
		[SerializeField]
		private int _id;

		[SerializeField]
		private string _name;

		[SerializeField]
		private UIFloatingText _floatingText;

		public int Id => _id;

		public string Name => _name;

		public UIFloatingText FloatingText => _floatingText;

		public GameObject Prefab => _floatingText.gameObject;
	}
}
