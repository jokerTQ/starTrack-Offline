using System;
using Game.Player.Status;

namespace Game.Design
{
	public sealed class StatusGroupCriterion : IDisposable
	{
		public int GroupSubset { get; private set; }

		public int Context { get; private set; }

		public StatusCase Case { get; private set; }

		public int Id { get; private set; }

		private int[] Params { get; set; }

		public StatusGroupCriterion()
			: this(0, 0, StatusCase.None, 0)
		{
		}

		public StatusGroupCriterion(int groupSubset, int context, StatusCase @case, int id, params int[] @params)
		{
			GroupSubset = groupSubset;
			Context = context;
			Case = @case;
			Id = id;
			Params = @params;
		}

		public void Dispose()
		{
			Params = null;
		}

		public bool HasGroupSubset()
		{
			return GroupSubset > 0;
		}

		public bool HasContext()
		{
			return Context > 0;
		}

		public bool HasCase()
		{
			return Case != StatusCase.None;
		}

		public bool HasId()
		{
			return Id > 0;
		}

		public int GetParamCount()
		{
			return Params.Length;
		}

		public int GetParam(int i)
		{
			return Params[i];
		}
	}
}
