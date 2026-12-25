namespace Dungeon2
{
	public class NodeDataParser : IStringValueParser<NodeData>
	{
		public NodeData Parse(string value)
		{
			NodeData nodeData = new NodeData();
			string[] array = value.Split(',');
			nodeData.Movable = array[0] == "1";
			if (!string.IsNullOrEmpty(array[1]))
			{
				IStringValueParser<InteractData> stringValueParser = new InteractDataParser();
				nodeData.Interact = stringValueParser.Parse(array[1]);
			}
			return nodeData;
		}
	}
}
