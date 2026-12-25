using System;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public abstract class Indexer : MonoBehaviour
	{
		[SerializeField]
		private bool _loop;

		protected int _index;

		private int _lastIndex;

		protected int LastIndex
		{
			get
			{
				return _lastIndex;
			}
			set
			{
				_lastIndex = value;
			}
		}

		public virtual bool Enable => MaxIndex >= MinIndex;

		public int Index
		{
			get
			{
				return _index;
			}
			set
			{
				value = RestrictIndex(value);
				if (_index != value)
				{
					LastIndex = _index;
					_index = value;
					OnIndexChange();
					if (OnIndexChangeCb != null)
					{
						OnIndexChangeCb();
					}
				}
			}
		}

		public virtual int MinIndex => 0;

		public abstract int MaxIndex { get; protected set; }

		public bool IsLoop
		{
			get
			{
				return _loop;
			}
			set
			{
				_loop = value;
			}
		}

		public bool IsFirstIndex => Index == MinIndex;

		public bool IsLastIndex => Index == MaxIndex;

		public Action OnIndexChangeCb { get; set; }

		protected int RestrictIndex(int index)
		{
			if (index < MinIndex)
			{
				return (!IsLoop) ? MinIndex : MaxIndex;
			}
			if (index > MaxIndex)
			{
				return (!IsLoop) ? MaxIndex : MinIndex;
			}
			return index;
		}

		public void Next()
		{
			Index++;
		}

		public void Previous()
		{
			Index--;
		}

		protected abstract void OnIndexChange();
	}
}
