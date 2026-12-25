using UnityEngine;

namespace Game.Core.Util
{
	public static class GameInputHelper
	{
		public static int GetTouchCount()
		{
			return Input.touchCount;
		}

		public static bool IsTouchDown(int num)
		{
			if (Input.touchCount > num && Input.GetTouch(num).phase == TouchPhase.Began)
			{
				return true;
			}
			return false;
		}

		public static bool IsKeepingTouch(int num)
		{
			if (Input.touchCount > num && (Input.GetTouch(num).phase == TouchPhase.Stationary || Input.GetTouch(num).phase == TouchPhase.Moved))
			{
				return true;
			}
			return false;
		}

		public static bool IsTouchUp(int num)
		{
			if (Input.touchCount > num && Input.GetTouch(num).phase == TouchPhase.Ended)
			{
				return true;
			}
			return false;
		}

		public static Vector3 GetScreenPosition(int num)
		{
			return Input.GetTouch(num).position;
		}
	}
}
