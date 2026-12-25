using Game.Common;
using UnityEngine;

namespace Game.Battle.Skill
{
	public interface IArea
	{
		Transform AreaTransform { get; }

		Point AreaPoint { get; }
	}
}
