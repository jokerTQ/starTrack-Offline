namespace Game.Player.Battle
{
	public class CameraInClipDefine
	{
		public const string Normal = "normal";

		public const string Boss = "boss";

		public static string GetDefine(int id)
		{
			switch (id)
			{
			case 0:
				return "normal";
			case 1:
				return "boss";
			default:
				return "normal";
			}
		}
	}
}
