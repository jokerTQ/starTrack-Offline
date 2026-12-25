using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Design
{
	public sealed class StatusGroup : IDisposable
	{
		private HashSet<int> _groupSubsets = new HashSet<int>();

		public int Group { get; private set; }

		private HashSet<StatusGroupCriterion> Criteria { get; set; }

		public StatusGroup(int group)
		{
			Group = group;
			Criteria = new HashSet<StatusGroupCriterion>();
		}

		public void Dispose()
		{
			if (Criteria != null && Criteria.Count > 0)
			{
				Criteria.Clear();
			}
			Criteria = null;
		}

		public bool HasGroupSubset(int group)
		{
			return Group == group || _groupSubsets.Contains(group);
		}

		public void AddGroupSubset(int group)
		{
			_groupSubsets.Add(group);
		}

		public void AddCriterion(StatusGroupCriterion criterion)
		{
			Criteria.Add(criterion);
		}

		public void RemoveCriterion(StatusGroupCriterion criterion)
		{
			Criteria.Remove(criterion);
		}

		public IEnumerable<StatusGroupCriterion> IterateCriterion()
		{
			return Criteria.AsEnumerable();
		}
	}
}
