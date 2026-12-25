using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.MessageLog
{
	public class UIMessageLogItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _message;

		[SerializeField]
		private UISprite _itemIcon;

		private Vector3 _oriLabelPos;

		public int LabelHeight => _message.height;

		private void Awake()
		{
			_oriLabelPos = _message.transform.localPosition;
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void SetMessage(string msg)
		{
			if (_message != null)
			{
				_message.text = msg;
			}
		}

		public void SetItemIcon(int iconId)
		{
			if (!(_itemIcon == null))
			{
				if (iconId != 0)
				{
					AtlasUtil.LoadAtlas(iconId, _itemIcon);
					_itemIcon.alpha = 1f;
					_message.transform.localPosition = _oriLabelPos;
				}
				else
				{
					_itemIcon.alpha = 0f;
					_message.transform.localPosition = new Vector3(0f, _oriLabelPos.y, _oriLabelPos.z);
				}
			}
		}
	}
}
