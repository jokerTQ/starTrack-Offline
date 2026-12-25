namespace Game.Core.Design
{
	public static class DesignExceptionNo
	{
		public const int FORM_LOAD_ERROR = 1;

		public const int FORM_PARSE_ERROR = 2;

		public const int FORM_POPULATE_ERROR = 3;

		public const int FORM_POSTPROCESS_ERROR = 4;

		public const int FORM_NOT_DEFINED = 5;

		public const int FORM_NOT_FOUND = 6;

		public const int FORM_IS_READ_ONLY = 7;

		public const int ROW_PARSE_ERROR = 16;

		public const int ROW_POPULATE_ERROR = 17;

		public const int ROW_NOT_FOUND = 18;

		public const int ROW_IS_READ_ONLY = 19;

		public const int ROW_FIELD_CONVERT_ERROR = 32;

		public const int ROW_FIELD_VALIDATE_ERROR = 33;

		public const int ROW_FIELD_IS_MISSING = 34;

		public const int GENERATE_ROW_BIN_ERROR = 48;

		public const int FORM_LOAD_BINARY_ERROR = 49;

		public const int FORM_LOAD_BINARY_LOCAL_ERROR = 50;
	}
}
