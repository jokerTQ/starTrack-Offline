using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleSelectNew : UIRoleBase
	{
		[SerializeField]
		private UISprite _check;

		[SerializeField]
		private UILabel _order;

		public override int Flag => 262144;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		protected override void OnSetData()
		{
			if (base.Data != null && base.Data.Role != null && (bool)_check && (bool)_order)
			{
				_order.gameObject.SetActive(value: true);
				_order.text = base.Data.SelectOrder.ToString();
			}
		}
	}
}
