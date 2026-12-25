using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Enigma
{
	public sealed class UIEnigmaLink : MonoBehaviour
	{
		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private int[] _backgroundSprites = new int[0];

		private int _index;

		public int Index
		{
			get
			{
				return _index;
			}
			set
			{
				_index = value;
				AtlasUtil.LoadAtlas(_backgroundSprites[_index], _background, LoadAtlasOptions.MakePixelPerfect);
			}
		}
	}
}
