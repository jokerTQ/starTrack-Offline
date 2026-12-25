using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleIconList : MonoBehaviour
	{
		[SerializeField]
		private UIRoleIcon _perfab;

		[SerializeField]
		private List<UIRoleIcon> _preIcons;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private bool _showIconBG;

		[SerializeField]
		private int _column = 5;

		[SerializeField]
		private int _row = 3;

		[SerializeField]
		private GameObject _tweenObject;

		[SerializeField]
		private bool _topRoleIcon;

		private List<UIRoleIcon> _icons;

		public bool ShowIconBG => _showIconBG;

		public List<UIRoleIcon> Icons
		{
			get
			{
				if (_preIcons.Count > 0)
				{
					return _preIcons;
				}
				if (_icons == null)
				{
					Init();
				}
				return _icons;
			}
		}

		public int Count => Icons.Count;

		private void Start()
		{
			Init();
		}

		private void Init()
		{
			if (_preIcons.Count > 0 || _icons != null)
			{
				return;
			}
			_icons = new List<UIRoleIcon>();
			int num = _row * _column;
			for (int i = 0; i < num; i++)
			{
				UIRoleIcon uIRoleIcon = (UIRoleIcon)Object.Instantiate(_perfab);
				uIRoleIcon.gameObject.name = i.ToString();
				uIRoleIcon.transform.SetParent(_grid.transform, worldPositionStays: false);
				_icons.Add(uIRoleIcon);
				if (_topRoleIcon)
				{
					UIPlayTween uIPlayTween = uIRoleIcon.gameObject.AddComponent<UIPlayTween>();
					uIPlayTween.tweenTarget = base.gameObject;
					uIPlayTween.tweenGroup = 61;
					uIPlayTween.playDirection = Direction.Reverse;
					UIPlayTween uIPlayTween2 = uIRoleIcon.gameObject.AddComponent<UIPlayTween>();
					uIPlayTween2.tweenTarget = _tweenObject;
					uIPlayTween2.tweenGroup = 911;
					uIPlayTween2.playDirection = Direction.Reverse;
				}
			}
			_grid.maxPerLine = _column;
			_grid.sorting = UIGrid.Sorting.Custom;
			_grid.repositionNow = true;
			_grid.Reposition();
		}
	}
}
