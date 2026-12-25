using System.Collections.Generic;
using Game.Core.Extension;
using Game.Gui.Component.Orbment.Common;
using Game.Player.Orbment;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Enigma
{
	public sealed class UIEnigma : UIOrbment
	{
		[SerializeField]
		private UIEnigmaLink[] _linksM2S = new UIEnigmaLink[0];

		[SerializeField]
		private UIEnigmaLink[] _linksS2S = new UIEnigmaLink[0];

		public override Game.Player.Orbment.Orbment Orbment
		{
			get
			{
				return base.Orbment;
			}
			set
			{
				base.Orbment = value;
				if (Orbment != null)
				{
					UpdateLinks();
				}
			}
		}

		private void UpdateLinks()
		{
			HashSet<UIEnigmaLink> seen = new HashSet<UIEnigmaLink>();
			int num = 0;
			foreach (int[] item in Orbment.IterateLinks())
			{
				for (int i = 1; i < item.Length; i++)
				{
					UIEnigmaLink link2 = GetLink(item[i - 1], item[i]);
					link2.Index = num;
					seen.Add(link2);
				}
				num++;
			}
			_linksM2S.Map(delegate(UIEnigmaLink link)
			{
				link.gameObject.SetGoActive(seen.Contains(link));
			});
			_linksS2S.Map(delegate(UIEnigmaLink link)
			{
				link.gameObject.SetGoActive(seen.Contains(link));
			});
		}

		private UIEnigmaLink GetLink(int slot1, int slot2)
		{
			UIEnigmaLink[] array;
			int num;
			if (slot1 == 0 || slot2 == 0)
			{
				array = _linksM2S;
				num = Mathf.Max(slot1, slot2);
			}
			else
			{
				array = _linksS2S;
				num = ((Mathf.Abs(slot1 - slot2) != 1) ? Mathf.Max(slot1, slot2) : Mathf.Min(slot1, slot2));
			}
			return array[num - 1];
		}
	}
}
