using System;
using UnityEngine;

namespace BRM.Widget
{
	[Serializable]
	public class QuickAction : ScriptableObject
	{
		[SerializeField]
		private string _type;

		[SerializeField]
		private string _title;

		[SerializeField]
		private string _subTitle;

		[SerializeField]
		private ShortIconType _iconType;

		[SerializeField]
		private int _triggerID;

		public Texture2D IconFile;

		public string Type
		{
			get
			{
				return _type;
			}
			set
			{
				_type = value;
			}
		}

		public string Title
		{
			get
			{
				return _title;
			}
			set
			{
				_title = value;
			}
		}

		public string SubTitle
		{
			get
			{
				return _subTitle;
			}
			set
			{
				_subTitle = value;
			}
		}

		public ShortIconType IconType
		{
			get
			{
				return _iconType;
			}
			set
			{
				_iconType = value;
			}
		}

		public int TriggerID
		{
			get
			{
				return _triggerID;
			}
			set
			{
				_triggerID = value;
			}
		}

		public QuickAction()
		{
			_title = "Quick Action";
			_iconType = ShortIconType.UIApplicationShortcutIconTypeCompose;
			_triggerID = 0;
		}

		public void CopyFrom(QuickAction quickAction)
		{
			base.name = quickAction.name;
			_type = quickAction.Type;
			_title = quickAction.Title;
			_subTitle = quickAction.SubTitle;
			_iconType = quickAction.IconType;
			IconFile = quickAction.IconFile;
			_triggerID = quickAction._triggerID;
		}
	}
}
