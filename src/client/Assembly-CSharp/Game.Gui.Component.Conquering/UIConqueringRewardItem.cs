using System;
using Game.Core.Extension;
using Game.Player.Conquering;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Conquering
{
	public class UIConqueringRewardItem : MonoBehaviour
	{
		[SerializeField]
		private BoxCollider _boxCollider;

		[SerializeField]
		private UISprite _spBox;

		private bool _rewardReceived;

		public int RewardID { get; set; }

		public bool Received
		{
			set
			{
				_rewardReceived = value;
				SetReceived();
			}
		}

		public Action<UIConqueringRewardItem> OnClick { get; set; }

		private void Awake()
		{
			_boxCollider.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonOnclickAction;
		}

		private void ButtonOnclickAction(GameObject go)
		{
			if (OnClick != null)
			{
				OnClick(this);
			}
		}

		private void SetReceived()
		{
			if (!(_spBox == null))
			{
				int spriteRowID = ((!_rewardReceived) ? ConqueringUtil.GetRewardBoxCloseIconID(RewardID) : ConqueringUtil.GetRewardBoxOpenIconID(RewardID));
				AtlasUtil.LoadAtlas(spriteRowID, _spBox);
			}
		}
	}
}
