using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Common.Role.Doll
{
	public class DollMoveArgs : DollBehaviourArgs
	{
		public DollBase doll;

		public List<Vector3> paths;

		public Action OnMoveFinish;

		public void AddTarget(params Vector3[] targets)
		{
			if (paths == null)
			{
				paths = new List<Vector3>();
			}
			paths.Add(targets[0]);
			for (int i = 0; i < targets.Length; i++)
			{
				paths.Add(targets[i]);
			}
		}
	}
}
