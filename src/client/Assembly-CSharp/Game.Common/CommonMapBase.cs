using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

namespace Game.Common
{
	public abstract class CommonMapBase : MapBase, IMovableMap
	{
		public MapComponent[,] NodeSettings { get; set; }

		public bool this[int x, int y]
		{
			get
			{
				if (IsOverflow(x, y))
				{
					return false;
				}
				return ((CommonNodeBase)base.NodeMap[x, y]).Movable;
			}
		}

		public CommonMapBase(int width, int height)
			: base(width, height)
		{
		}

		public CommonMapBase(int width, int height, MapComponent[,] nodeSettings)
			: base(width, height)
		{
			InitNodes(nodeSettings);
		}

		public void InitNodes(MapComponent[,] nodeSettings)
		{
			for (int i = 0; i < base.Width; i++)
			{
				for (int j = 0; j < base.Height; j++)
				{
					InitNode(i, j, nodeSettings[i, j]);
				}
			}
		}

		public void InitNode(int x, int y, MapComponent nodeSetting)
		{
			GetNode(x, y).Init(nodeSetting);
		}

		public IEnumerator<float> AddAsyncInit(ExecuteCounter counter)
		{
			if (NodeSettings == null)
			{
				yield break;
			}
			for (int i = 0; i < base.Width; i++)
			{
				IEnumerator<float> enumerator = AsyncInitRow(i, counter);
				while (enumerator.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				if (counter.CountAndCheck())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
		}

		private IEnumerator<float> AsyncInitRow(int row, ExecuteCounter counter)
		{
			for (int i = 0; i < base.Height; i++)
			{
				InitNode(row, i, NodeSettings[row, i]);
				if (counter.CountAndCheck())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
		}

		public void ShowNowMovable()
		{
			string text = "\n";
			for (int i = 0; i < base.Height; i++)
			{
				for (int j = 0; j < base.Width; j++)
				{
					text = ((!((CommonNodeBase)base.NodeMap[i, j]).Movable) ? (text + "x") : (text + "o"));
				}
				text += "\n";
			}
			Debug.Log(text);
		}
	}
}
