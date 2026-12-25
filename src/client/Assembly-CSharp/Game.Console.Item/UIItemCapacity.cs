using Game.Core.Common;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Console.Item
{
	public class UIItemCapacity : MonoBehaviour
	{
		[SerializeField]
		private UISprite _backpackIcon;

		[SerializeField]
		private UISprite _storageIcon;

		[SerializeField]
		private UILabel _labelCapacity;

		[SerializeField]
		private BackpackType _type;

		public BackpackType Type
		{
			get
			{
				return _type;
			}
			set
			{
				_type = ((value != BackpackType.Storage) ? BackpackType.Dungeon : BackpackType.Storage);
				_backpackIcon.alpha = ((_type == BackpackType.Dungeon) ? 1 : 0);
				_storageIcon.alpha = ((_type == BackpackType.Storage) ? 1 : 0);
			}
		}

		public void OnBuyClickCb()
		{
			if (Type == BackpackType.Storage)
			{
				SingletonBase<PlayerBackpack>.Instance.BuyStorageCapacity();
			}
			else
			{
				SingletonBase<PlayerBackpack>.Instance.BuyBackpackCapacity();
			}
		}

		private void Start()
		{
			Type = _type;
			InvokeRepeating("tick", 0.3f, 0.5f);
		}

		private void OnDestroy()
		{
			CancelInvoke();
		}

		private void tick()
		{
			int type = (int)Type;
			if (SingletonBase<PlayerBackpack>.Instance.BackpackInfo.ContainsKey(type))
			{
				int quantity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[type].quantity;
				int capacity = SingletonBase<PlayerBackpack>.Instance.BackpackInfo[type].capacity;
				_labelCapacity.text = $"{quantity}/{capacity}";
			}
		}
	}
}
