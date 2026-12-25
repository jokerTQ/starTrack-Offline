using Game.Core.Common;

namespace Game.Core.Asset
{
	public sealed class AssetException : ExceptionBase
	{
		public AssetException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return "Absent bundle host";
			case 2:
				return $"Failed to download bundle '{args[0]}': {args[1]}";
			case 3:
				return $"Asset '{args[0]}' not in bundle '{args[1]}'";
			case 4:
				return $"Asset '{args[0]}' not in resources";
			case 6:
				return $"Asset '{args[0]}' references has error";
			default:
				return string.Empty;
			}
		}
	}
}
