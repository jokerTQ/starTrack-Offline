using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class BRSprite : MonoBehaviour
	{
		public UISprite uiSprite;

		public int spriteID;

		private void Start()
		{
			if (spriteID != 0)
			{
				UISprite obj = uiSprite ?? GetComponent<UISprite>();
				UISprite uISprite = obj;
				uiSprite = obj;
				if ((bool)uISprite)
				{
					AtlasUtil.LoadAtlas(spriteID, uiSprite, LoadAtlasOptions.None, null, -1, OnLoadAltasFailed);
				}
			}
		}

		private void OnLoadAltasFailed(UISprite sprite)
		{
			Debug.LogWarning("Load ID " + spriteID + " Atlas failed");
		}
	}
}
