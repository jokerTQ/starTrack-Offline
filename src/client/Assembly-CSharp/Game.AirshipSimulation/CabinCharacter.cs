using Game.Player.Role;
using UnityEngine;

namespace Game.AirshipSimulation
{
	public class CabinCharacter
	{
		private RoleData curRoleData;

		private GameObject gameObj;

		private Animator animator;

		private int controllerIndex;

		public RoleData CurRoleData
		{
			get
			{
				return curRoleData;
			}
			set
			{
				curRoleData = value;
			}
		}

		public GameObject CurGameObj
		{
			get
			{
				return gameObj;
			}
			set
			{
				gameObj = value;
			}
		}

		public Animator CurAnimator
		{
			get
			{
				return animator;
			}
			set
			{
				animator = value;
			}
		}

		public int ControllerIndex
		{
			get
			{
				return controllerIndex;
			}
			set
			{
				controllerIndex = value;
			}
		}
	}
}
