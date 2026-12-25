using System.Collections.Generic;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UIMobIcons : MonoBehaviour
	{
		[SerializeField]
		private UIGrid _iconGrid;

		[SerializeField]
		private List<UISprite> _icons;

		private List<UISprite> Icons => _icons;

		public BattleConsoleData BCData { get; set; }

		public void Enable(List<int> ids)
		{
			int num = 0;
			for (int i = 0; i < Icons.Count; i++)
			{
				if (num < ids.Count)
				{
					AtlasUtil.LoadAtlas(BCData.GetMobIconIdById(ids[num]), Icons[i]);
				}
				else
				{
					Icons[i].atlas = null;
				}
				num++;
			}
		}
	}
}
