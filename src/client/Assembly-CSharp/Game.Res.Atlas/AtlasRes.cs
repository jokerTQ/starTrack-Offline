using System;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Atlas
{
	public class AtlasRes : MonoBehaviour
	{
		public UISprite Sprite;

		public UIAtlas Atlas { get; private set; }

		public void UpdateSpriteAtlas()
		{
			try
			{
				if (!(Sprite == null))
				{
					Sprite.atlas = Atlas;
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex, $"Exception: this.Sprite = {Sprite}");
			}
		}

		public void InitAtlas()
		{
			Atlas = base.gameObject.GetComponent<UIAtlas>();
			UpdateSpriteAtlas();
		}

		private void Start()
		{
			if (!(Sprite == null))
			{
				base.transform.parent = Sprite.transform;
			}
		}
	}
}
