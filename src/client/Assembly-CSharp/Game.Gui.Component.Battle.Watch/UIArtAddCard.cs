using System.Collections.Generic;
using Game.Player.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UIArtAddCard : UICardBase
	{
		[SerializeField]
		private List<ArtAddBar> _bars = new List<ArtAddBar>();

		private Dictionary<int, int> _addPool = new Dictionary<int, int>();

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnDataUpdate()
		{
			InitAddPool();
			for (int i = 0; i < _bars.Count; i++)
			{
				_bars[i].Bar.Value = GetArtAddValue(_bars[i].Type);
				_bars[i].Bar.Max = 200f;
				_bars[i].Label.text = GetArtAddString(_bars[i].Type);
			}
		}

		private int GetArtAddValue(ElementType type)
		{
			if (base.Visible)
			{
				return _addPool[(int)type];
			}
			return 0;
		}

		private string GetArtAddString(ElementType type)
		{
			if (base.Visible)
			{
				return _addPool[(int)type].ToString();
			}
			return base.UnknownString;
		}

		private void InitAddPool()
		{
			_addPool[1] = base.Role.EarthAdd;
			_addPool[2] = base.Role.WaterAdd;
			_addPool[3] = base.Role.FireAdd;
			_addPool[4] = base.Role.WindAdd;
			_addPool[5] = base.Role.TimeAdd;
			_addPool[6] = base.Role.SpaceAdd;
			_addPool[7] = base.Role.MirageAdd;
		}
	}
}
