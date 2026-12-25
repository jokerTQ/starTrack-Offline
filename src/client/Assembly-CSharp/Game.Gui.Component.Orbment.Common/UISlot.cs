using System;
using System.Collections.Generic;
using Game.Player.Common;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public class UISlot : UISlotBase
	{
		[Serializable]
		public sealed class SlotFrameSprite
		{
			[SerializeField]
			public ElementType elementType;

			[SerializeField]
			public int sprite;
		}

		[SerializeField]
		private GameObject _lock;

		[SerializeField]
		private UISprite _frame;

		[SerializeField]
		private SlotFrameSprite[] _frameSprites = new SlotFrameSprite[0];

		[SerializeField]
		private UIRankBar _rank;

		private bool _locked;

		private Dictionary<int, int> _frameSpriteLookup;

		private ElementType _elementType;

		public virtual int Link { get; set; }

		public virtual bool Locked
		{
			get
			{
				return _locked;
			}
			set
			{
				_locked = value;
				_lock.SetGoActive(value);
			}
		}

		public virtual ElementType ElementType
		{
			get
			{
				return _elementType;
			}
			set
			{
				_elementType = value;
				if (FrameSpriteLookup.ContainsKey((int)ElementType))
				{
					AtlasUtil.LoadAtlas(FrameSpriteLookup[(int)ElementType], _frame);
					_frame.gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_frame.gameObject.SetGoActive(bActive: false);
				}
			}
		}

		public virtual int MaxRank
		{
			get
			{
				return _rank.MaxRank;
			}
			set
			{
				_rank.MaxRank = value;
			}
		}

		public virtual int Rank
		{
			get
			{
				return _rank.Rank;
			}
			set
			{
				_rank.Rank = value;
			}
		}

		private Dictionary<int, int> FrameSpriteLookup
		{
			get
			{
				if (_frameSpriteLookup == null)
				{
					_frameSpriteLookup = new Dictionary<int, int>();
					for (int i = 0; i < _frameSprites.Length; i++)
					{
						SlotFrameSprite slotFrameSprite = _frameSprites[i];
						_frameSpriteLookup[(int)slotFrameSprite.elementType] = slotFrameSprite.sprite;
					}
				}
				return _frameSpriteLookup;
			}
		}
	}
}
