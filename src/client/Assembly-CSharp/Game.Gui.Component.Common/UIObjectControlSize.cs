using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIObjectControlSize : MonoBehaviour
	{
		[SerializeField]
		public UIWidget _myWidget;

		[SerializeField]
		private Vector2 _size;

		[SerializeField]
		private bool _affectX;

		[SerializeField]
		private bool _affectY;

		[SerializeField]
		private Vector2 _addSize;

		public List<UIWidget> objectAddSize;

		public Vector2 DatumSize
		{
			get
			{
				return _size;
			}
			set
			{
				_size = value;
				ChangeSize();
			}
		}

		public bool AffectX
		{
			get
			{
				return _affectX;
			}
			set
			{
				_affectX = value;
				ChangeSize();
			}
		}

		public bool AffectY
		{
			get
			{
				return _affectY;
			}
			set
			{
				_affectY = value;
				ChangeSize();
			}
		}

		public Vector2 AddSize
		{
			get
			{
				return _addSize;
			}
			set
			{
				_addSize = value;
				ChangeSize();
			}
		}

		public void UpdateSize()
		{
			ChangeSize();
		}

		private void ChangeSize()
		{
			if (_affectX)
			{
				int num = 0;
				for (int i = 0; i < objectAddSize.Count; i++)
				{
					if (objectAddSize[i] != null)
					{
						num += objectAddSize[i].width;
					}
				}
				_myWidget.width = (int)((float)num + _size.x + _addSize.x);
			}
			if (!_affectY)
			{
				return;
			}
			int num2 = 0;
			for (int j = 0; j < objectAddSize.Count; j++)
			{
				if (objectAddSize[j] != null)
				{
					num2 += objectAddSize[j].height;
				}
			}
			_myWidget.height = (int)((float)num2 + _size.y + _addSize.y);
		}

		private void Awake()
		{
			if (_myWidget == null)
			{
				_myWidget = GetComponent<UIWidget>();
				if (_myWidget != null)
				{
					DatumSize = new Vector2(_myWidget.width, _myWidget.height);
				}
			}
		}

		private void OnDestroy()
		{
			if (_myWidget != null)
			{
				_myWidget.width = (int)DatumSize.x;
				_myWidget.height = (int)DatumSize.y;
			}
		}
	}
}
