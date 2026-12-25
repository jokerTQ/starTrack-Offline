using Game.Core.Common;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Backpack
{
	public class BackpackQuantityPanel : MonoBehaviour
	{
		[SerializeField]
		private UILabel _quantityLabel;

		public int Quantity { get; set; }

		public int Capacity { get; set; }

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void AddAllListener()
		{
			if (!SingletonBase<PlayerBackpack>.Instance.Event.HasListener(2, OnUpdateQuantity))
			{
				SingletonBase<PlayerBackpack>.Instance.Event.AddListener(2, OnUpdateQuantity);
			}
		}

		public void RemoveAllListener()
		{
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveListener(2, OnUpdateQuantity);
		}

		private void OnUpdateQuantity(BackpackEvent obj)
		{
			UpdateQuantityPanel();
		}

		public void UpdateQuantityPanel()
		{
			Quantity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[1].quantity;
			Capacity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[1].capacity;
			_quantityLabel.text = $"{Quantity}/{Capacity}";
		}
	}
}
