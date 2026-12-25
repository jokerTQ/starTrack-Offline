using Game.Core.Common;
using Game.Player.Achievement;
using UnityEngine;

namespace Game.Gui.Panel.EndlessTower
{
	public class TowerUtil : MonoBehaviour
	{
		public static bool IsAchieved(int achvID)
		{
			return (achvID != 0 && SingletonBase<PlayerAchievement>.Instance.IsAchieved(achvID)) ? true : false;
		}
	}
}
