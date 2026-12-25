namespace Game.Battle.Skill
{
	public class SkillAreaData
	{
		public EnShape EnShape { get; private set; }

		public float Size { get; private set; }

		public SkillAreaData(EnArea area)
		{
			switch (area)
			{
			case EnArea.None:
				Size = 0f;
				EnShape = EnShape.Circle;
				break;
			case EnArea.FullMap:
				Size = float.MaxValue;
				EnShape = EnShape.Circle;
				break;
			case EnArea.Single:
				Size = 0.5f;
				EnShape = EnShape.Circle;
				break;
			case EnArea.Circle0:
				Size = 2f;
				EnShape = EnShape.Circle;
				break;
			case EnArea.Circle1:
				Size = 3f;
				EnShape = EnShape.Circle;
				break;
			case EnArea.Circle2:
				Size = 4f;
				EnShape = EnShape.Circle;
				break;
			case EnArea.Circle3:
				Size = 5f;
				EnShape = EnShape.Circle;
				break;
			case EnArea.Circle4:
				Size = 6f;
				EnShape = EnShape.Circle;
				break;
			case EnArea.Circle5:
				Size = 7f;
				EnShape = EnShape.Circle;
				break;
			case EnArea.Circle6:
				Size = 8f;
				EnShape = EnShape.Circle;
				break;
			case EnArea.Rectangle1:
				Size = 1f;
				EnShape = EnShape.Rectangle;
				break;
			case EnArea.Rectangle2:
				Size = 2f;
				EnShape = EnShape.Rectangle;
				break;
			case EnArea.Rectangle3:
				Size = 3f;
				EnShape = EnShape.Rectangle;
				break;
			case EnArea.Rectangle4:
				Size = 4f;
				EnShape = EnShape.Rectangle;
				break;
			case EnArea.Rectangle5:
				Size = 5f;
				EnShape = EnShape.Rectangle;
				break;
			case EnArea.Rectangle6:
				Size = 6f;
				EnShape = EnShape.Rectangle;
				break;
			case EnArea.Rectangle7:
				Size = 12f;
				EnShape = EnShape.Rectangle;
				break;
			case EnArea.Rectangle8:
				Size = 17f;
				EnShape = EnShape.Rectangle;
				break;
			default:
				Size = 0f;
				EnShape = EnShape.Circle;
				break;
			}
		}
	}
}
