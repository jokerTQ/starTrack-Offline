using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Util;
using Game.Design;
using UnityEngine;

namespace Game.Res.Atlas
{
	public class AtlasArgsHandler : ScriptableObject
	{
		private AtlasArgs atlasArgs;

		private string[] atlasSearchPathes;

		private UIAtlas loadedUIAtlas;

		private int curAtlasPathIndex;

		private AtlasResSpecV2 spec;

		public AtlasArgs Args => atlasArgs;

		public string[] SearchPathes
		{
			get
			{
				return atlasSearchPathes;
			}
			set
			{
				atlasSearchPathes = value;
			}
		}

		public UIAtlas LoadedUIAtlas
		{
			get
			{
				return loadedUIAtlas;
			}
			set
			{
				loadedUIAtlas = value;
			}
		}

		public AtlasResSpecV2 Spec
		{
			get
			{
				if (spec == null)
				{
					spec = new AtlasResSpecV2();
					spec.DefaultUri = DefaultUris.Atlas;
				}
				return spec;
			}
		}

		public static AtlasArgsHandler Create(AtlasArgs atlasArgs)
		{
			AtlasArgsHandler atlasArgsHandler = ScriptableObject.CreateInstance<AtlasArgsHandler>();
			atlasArgsHandler.atlasArgs = atlasArgs;
			if (BitwiseFlagHelper.HasFlag((int)atlasArgs.loadOption, 2) && atlasArgs.uiSprite != null && atlasArgs.uiSprite.spriteName != null)
			{
				atlasArgs.uiSprite.spriteName = null;
			}
			return atlasArgsHandler;
		}

		public void OnDestroy()
		{
			atlasSearchPathes = null;
			loadedUIAtlas = null;
			if (spec != null)
			{
				spec.Dispose();
			}
			spec = null;
		}

		public static void SetPixelPerfect(LoadAtlasOptions loadAtlasOptions, int maxHeight, UISprite uiSprite)
		{
			if (!(uiSprite == null))
			{
				if (maxHeight > 0)
				{
					uiSprite.keepAspectRatio = UIWidget.AspectRatioSource.Free;
					uiSprite.MakePixelPerfect();
					uiSprite.aspectRatio = (float)uiSprite.width / (float)uiSprite.height;
					uiSprite.keepAspectRatio = UIWidget.AspectRatioSource.BasedOnHeight;
					uiSprite.height = maxHeight;
				}
				else if (BitwiseFlagHelper.HasFlag((int)loadAtlasOptions, 1))
				{
					uiSprite.MakePixelPerfect();
				}
			}
		}

		public string GetNextAtlasSearchPath()
		{
			string result = string.Empty;
			if (curAtlasPathIndex < atlasSearchPathes.Length)
			{
				result = atlasSearchPathes[curAtlasPathIndex];
			}
			curAtlasPathIndex++;
			return result;
		}

		public void SetSearchPathBySpriteRowID()
		{
			curAtlasPathIndex = 0;
			List<string> list = new List<string>();
			int num = atlasArgs.spriteRowID;
			for (int i = 0; i < atlasArgs.searchTimes; i++)
			{
				if (RTDesignUtil.SpriteForm.HasRow(num))
				{
					R_DesignSpriteRow row = RTDesignUtil.SpriteForm.GetRow(num);
					if (string.IsNullOrEmpty(atlasArgs.spriteName))
					{
						atlasArgs.spriteName = row.Sprite;
					}
					list.Add(row.Atlas);
					num++;
				}
			}
			atlasSearchPathes = list.ToArray();
		}

		public bool CheckAtlas()
		{
			if (loadedUIAtlas != null)
			{
				string spriteName = atlasArgs.spriteName;
				for (int i = 0; i < loadedUIAtlas.spriteList.Count; i++)
				{
					if (string.IsNullOrEmpty(spriteName) || !(loadedUIAtlas.spriteList[i].name == spriteName))
					{
						continue;
					}
					UISprite uiSprite = atlasArgs.uiSprite;
					if (uiSprite != null)
					{
						uiSprite.spriteName = spriteName;
						if (BR.GAtlasMainText != null && BR.GAtlasMainText.GetSprite(spriteName) != null)
						{
							uiSprite.atlas = BR.GAtlasMainText;
						}
						else
						{
							uiSprite.atlas = loadedUIAtlas;
							if ((bool)SingletonBase<AtlasLoader>.FInstanced)
							{
								SingletonBase<AtlasLoader>.FInstanced.RecAtlasSprite(uiSprite.atlas, uiSprite);
							}
						}
					}
					atlasArgs.cbNotifyFinish?.Invoke(uiSprite);
					if (uiSprite != null)
					{
						SetPixelPerfect(atlasArgs.loadOption, atlasArgs.maxHeight, uiSprite);
					}
					return true;
				}
			}
			return false;
		}
	}
}
