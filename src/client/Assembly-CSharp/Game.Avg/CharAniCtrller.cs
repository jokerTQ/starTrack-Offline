using System;
using UnityEngine;

namespace Game.Avg
{
	[Serializable]
	public class CharAniCtrller
	{
		public int charID;

		public RuntimeAnimatorController aniCtrller;

		public string[] aniClips;
	}
}
