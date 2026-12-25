using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public sealed class UIRankBar : MonoBehaviour
	{
		[SerializeField]
		private UISprite[] _ranks = new UISprite[0];

		[SerializeField]
		private int _onSprite;

		[SerializeField]
		private int _offSprite;

		private bool _maxRankInited;

		private int _maxRank;

		private int _rank;

		public int MaxRank
		{
			get
			{
				if (!_maxRankInited)
				{
					MaxRank = _ranks.Length;
				}
				return _maxRank;
			}
			set
			{
				_maxRankInited = true;
				_maxRank = value;
				Rank = Mathf.Min(Rank, _maxRank);
			}
		}

		public int Rank
		{
			get
			{
				return _rank;
			}
			set
			{
				_rank = Mathf.Min(value, MaxRank);
				for (int i = 0; i < _ranks.Length; i++)
				{
					if (i < MaxRank)
					{
						int spriteRowID = ((i >= Rank) ? _offSprite : _onSprite);
						AtlasUtil.LoadAtlas(spriteRowID, _ranks[i], LoadAtlasOptions.MakePixelPerfect);
						_ranks[i].gameObject.SetGoActive(bActive: true);
					}
					else
					{
						_ranks[i].gameObject.SetGoActive(bActive: false);
					}
				}
			}
		}
	}
}
