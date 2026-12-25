using Game.Core.Common;
using Game.Player.Status;
using UnityEngine;

namespace Game.Gui.Component.Common.UIStatus
{
	public class UIStatusIcon : MonoBehaviour
	{
		[SerializeField]
		private UILabel _label;

		[SerializeField]
		private int _maxNum = 99;

		private string _stringNum = string.Empty;

		private UISprite _iconSprite;

		private PooledGameObject _poolObject;

		private Status _status;

		private string StringNum
		{
			get
			{
				if (_stringNum == string.Empty)
				{
					_stringNum = _maxNum.ToString();
				}
				return _stringNum;
			}
		}

		public UISprite Icon
		{
			get
			{
				if (!_iconSprite)
				{
					_iconSprite = GetComponent<UISprite>();
				}
				return _iconSprite;
			}
		}

		private PooledGameObject PoolObject
		{
			get
			{
				if (_poolObject == null)
				{
					_poolObject = GetComponent<PooledGameObject>();
				}
				return _poolObject;
			}
		}

		public Status Status
		{
			get
			{
				return _status;
			}
			private set
			{
				_status = value;
			}
		}

		public int IconId => Status.Icon.Id;

		public int Depth
		{
			get
			{
				return Icon.depth;
			}
			set
			{
				Icon.depth = value;
				_label.depth = value + 1;
			}
		}

		public void SetStatus(Status status)
		{
			Status = status;
			SetSprite();
			SetText();
		}

		public void Recycle()
		{
			PoolObject.Recycle();
		}

		private void SetSprite()
		{
			if (Status == null)
			{
				Icon.alpha = 0f;
			}
			else
			{
				Icon.spriteName = Status.Icon.Sprite;
			}
		}

		private void SetText()
		{
			string text = string.Empty;
			if (Status == null)
			{
				_label.text = text;
				return;
			}
			if (Status.HasEvent() && Status.EventCounterVisible)
			{
				if (Status.EventCounterCap != 0)
				{
					text = ((Status.EventCountdown > _maxNum) ? StringNum : Status.EventCountdown.ToString());
				}
			}
			else if (Status.TickCounterCap != 0)
			{
				text = ((Status.TickCountdown > _maxNum) ? StringNum : Status.TickCountdown.ToString());
			}
			_label.text = text;
		}
	}
}
