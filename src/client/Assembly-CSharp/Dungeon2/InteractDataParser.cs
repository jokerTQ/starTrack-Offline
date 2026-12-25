namespace Dungeon2
{
	public class InteractDataParser : IStringValueParser<InteractData>
	{
		public InteractData Parse(string value)
		{
			InteractData interactData = new InteractData();
			string[] values = value.Split(':');
			interactData.AssignValue(values);
			return interactData;
		}
	}
}
