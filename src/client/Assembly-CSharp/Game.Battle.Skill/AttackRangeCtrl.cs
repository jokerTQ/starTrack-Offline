using System.Collections.Generic;
using Game.Battle.Role;
using UnityEngine;

namespace Game.Battle.Skill
{
	public class AttackRangeCtrl
	{
		private Transform Parent { get; set; }

		private GameObject AreaRngPrf { get; set; }

		private List<GameObject> Rngs { get; set; }

		public AttackRangeCtrl(GameObject parent, GameObject areaRngPrf)
		{
			Parent = parent.transform;
			AreaRngPrf = areaRngPrf;
			Rngs = new List<GameObject>();
		}

		public void AddRngToUnit(BattleUnit unit, float size)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(AreaRngPrf);
			gameObject.transform.parent = Parent;
			gameObject.transform.position = unit.DollPos;
			gameObject.transform.localScale = new Vector3(size * 2.4f, 0.2f, size * 2.4f);
			Rngs.Add(gameObject);
		}

		public void RemoveRng()
		{
			for (int i = 0; i < Rngs.Count; i++)
			{
				Object.Destroy(Rngs[i]);
			}
			Rngs.Clear();
		}
	}
}
