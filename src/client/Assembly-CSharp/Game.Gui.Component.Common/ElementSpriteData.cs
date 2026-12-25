using System;
using Game.Design;
using Game.Player.Common;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	[Serializable]
	public class ElementSpriteData
	{
		[SerializeField]
		private ElementType _type;

		[SerializeField]
		private int _id;

		private string _spriteName;

		public ElementType Type => _type;

		public string SpriteName
		{
			get
			{
				if (_spriteName == null)
				{
					if (RTDesignUtil.SpriteForm.HasRow(_id))
					{
						_spriteName = RTDesignUtil.SpriteForm.GetRow(_id).Sprite;
					}
					else
					{
						_spriteName = "None";
					}
				}
				return _spriteName;
			}
		}
	}
}
