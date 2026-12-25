using System.Collections.Generic;
using Game.Core.Extension;
using TitanUtil;

namespace Game.Common
{
	public class NoRepeatRandomGenerator<T>
	{
		private IList<T> _elements;

		private List<T> _generatedElements;

		public int GeneratedCount => _generatedElements.Count;

		public NoRepeatRandomGenerator(IList<T> elements)
		{
			_elements = elements;
			Reset();
		}

		public void Reset()
		{
			_generatedElements = new List<T>();
		}

		public bool IsGeneratable()
		{
			return _generatedElements.Count < _elements.Count;
		}

		public T Generate()
		{
			if (!IsGeneratable())
			{
				Log.Warn("All elements are generated.");
				return default(T);
			}
			T val;
			do
			{
				val = _elements.RandomChoice();
			}
			while (_generatedElements.Contains(val));
			_generatedElements.Add(val);
			return val;
		}
	}
}
