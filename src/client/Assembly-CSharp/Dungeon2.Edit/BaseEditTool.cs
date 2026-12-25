using UnityEngine;

namespace Dungeon2.Edit
{
	public abstract class BaseEditTool
	{
		public abstract void Start();

		public abstract void Update(NodeData data, GameObject go, params object[] args);

		public virtual void InitGridAction(NodeData setting, GameObject go)
		{
		}

		public virtual void Destroy()
		{
		}
	}
}
