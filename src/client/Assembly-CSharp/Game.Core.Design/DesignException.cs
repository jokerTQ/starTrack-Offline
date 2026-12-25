using Game.Core.Common;

namespace Game.Core.Design
{
	public sealed class DesignException : ExceptionBase
	{
		public const string DESIGN_BINARY_TOO_SMALL = "資料過少";

		public DesignException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return string.Format("Failed to load design form '{0}': {1}", args);
			case 2:
				return string.Format("Failed to parse design form '{0}': {1}", args);
			case 3:
				return string.Format("Failed to populate design form '{0}': {1}", args);
			case 4:
				return string.Format("Failed to post-process design form '{0}': {1}", args);
			case 5:
				return string.Format("Undefined form '{0}' detected", args);
			case 6:
				return string.Format("Design form '{0}' not found", args);
			case 7:
				return "Cannot modify the read-only design form";
			case 16:
				return string.Format("Failed to parse design row ID {0}: {1}", args);
			case 17:
				return string.Format("Failed to populate design row ID {0}: {1}", args);
			case 18:
				return string.Format("Design row ID {0} not found", args);
			case 19:
				return "Cannot modify the read-only design row";
			case 32:
				return string.Format("Unable to convert the value of field '{0}' to type '{1}': {2}", args);
			case 33:
				return string.Format("Invalid value of field '{0}' detected: {1}", args);
			case 34:
				return string.Format("Field '{0}' not found", args);
			case 48:
				return string.Format("生成 {0} bytes[]時的 {1} 欄位取值發生異常:[{2}] Trace: {3}", args);
			case 49:
				return string.Format("讀取遠端 {0} 檔案時發生錯誤! 主因: {1}", args);
			case 50:
				return string.Format("讀取本地 {0} 檔案時發生錯誤! 主因: {1}", args);
			default:
				return string.Empty;
			}
		}
	}
}
