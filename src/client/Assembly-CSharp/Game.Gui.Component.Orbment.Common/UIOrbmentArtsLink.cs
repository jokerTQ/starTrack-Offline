using System.Collections.Generic;
using System.Linq;
using Game.Battle.Skill;
using Game.Player.Orbment;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public class UIOrbmentArtsLink : MonoBehaviour
	{
		private sealed class MostSuitableLink
		{
			public int Index { get; private set; }

			public Dictionary<int, int> Elements { get; private set; }

			public int NumSufficientElements { get; private set; }

			public int TotalElementDiff { get; private set; }

			public MostSuitableLink(int index, Dictionary<int, int> linkElements, SkillInfo info)
			{
				Index = index;
				Elements = linkElements;
				NumSufficientElements = 0;
				TotalElementDiff = 0;
				using (Dictionary<int, int>.Enumerator enumerator = info.ElementsNeed2.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						int num = (Elements.ContainsKey(enumerator.Current.Key) ? Elements[enumerator.Current.Key] : 0);
						int num2 = enumerator.Current.Value - num;
						if (num2 >= 0)
						{
							NumSufficientElements++;
						}
						TotalElementDiff += num2;
					}
				}
			}
		}

		[SerializeField]
		private UISprite _link;

		[SerializeField]
		private int[] _linkSprites = new int[0];

		[SerializeField]
		private UIElement[] _elements;

		private Dictionary<int, UIElement> _elementLookup;

		public Game.Player.Orbment.Orbment Orbment { get; set; }

		private Dictionary<int, UIElement> ElementLookup
		{
			get
			{
				if (_elementLookup == null)
				{
					_elementLookup = _elements.ToDictionary((UIElement item) => (int)item.Type);
				}
				return _elementLookup;
			}
		}

		public void UpdateMostSuitableLink(SkillInfo info)
		{
			if (Orbment == null)
			{
				return;
			}
			MostSuitableLink mostSuitableLink = PickMostSuitableLink(info);
			if (mostSuitableLink == null)
			{
				return;
			}
			if (_link != null && _linkSprites.Length > mostSuitableLink.Index)
			{
				AtlasUtil.LoadAtlas(_linkSprites[mostSuitableLink.Index], _link, LoadAtlasOptions.MakePixelPerfect);
			}
			using (Dictionary<int, UIElement>.Enumerator enumerator = ElementLookup.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!(enumerator.Current.Value.Label == null))
					{
						int num = (mostSuitableLink.Elements.ContainsKey(enumerator.Current.Key) ? mostSuitableLink.Elements[enumerator.Current.Key] : 0);
						enumerator.Current.Value.Label.text = num.ToString();
						Color color = ((!info.ElementsNeed2.ContainsKey(enumerator.Current.Key) || num < info.ElementsNeed2[enumerator.Current.Key]) ? Color.red : Color.white);
						enumerator.Current.Value.Label.color = color;
					}
				}
			}
		}

		private MostSuitableLink PickMostSuitableLink(SkillInfo info)
		{
			List<MostSuitableLink> list = new List<MostSuitableLink>();
			for (int i = 0; i < 4; i++)
			{
				MostSuitableLink item2 = new MostSuitableLink(i, Orbment.GetElements(i), info);
				list.Add(item2);
			}
			return (from item in list
				orderby item.NumSufficientElements, item.TotalElementDiff
				select item).FirstOrDefault();
		}
	}
}
