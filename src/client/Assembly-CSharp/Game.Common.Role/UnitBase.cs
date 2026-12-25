using System;
using Game.Common.Role.Doll;

namespace Game.Common.Role
{
	public abstract class UnitBase : IDisposable
	{
		public RoleDeployment Deployment { get; private set; }

		public DollBase Doll { get; set; }

		public UnitBase()
		{
		}

		public UnitBase(DollBase doll, RoleDeployment deployment)
		{
			Doll = doll;
			Deployment = deployment;
		}

		public virtual void Dispose()
		{
			Doll = null;
			Deployment = null;
		}
	}
}
