using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public abstract class BaseBuildModel
	{
		protected string name;

		protected GameObject host;

		public void InitHost(GameObject root)
		{
			GameObject gameObject = new GameObject(name);
			gameObject.transform.position = Vector3.zero;
			gameObject.transform.rotation = Quaternion.Euler(Vector3.zero);
			gameObject.transform.parent = root.transform;
			host = gameObject;
		}

		public void SetName(string name)
		{
			this.name = name;
		}

		public abstract IEnumerator<float> Execute();
	}
}
