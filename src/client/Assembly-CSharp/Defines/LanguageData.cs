namespace Defines
{
	public class LanguageData
	{
		public static readonly LanguageData Default = new LanguageData(8, "zh-TW");

		public static readonly LanguageData Cn = new LanguageData(8, "zh-CN");

		public static readonly LanguageData Zh = new LanguageData(8, "zh-TW");

		public static readonly LanguageData Jp = new LanguageData(9, "ja-JP");

		public int timeZone;

		public string code;

		public LanguageData(int timeZone, string code)
		{
			this.timeZone = timeZone;
			this.code = code;
		}

		public static LanguageData Get(E_Lang lang)
		{
			switch (lang)
			{
			case E_Lang.Cn:
				return Cn;
			case E_Lang.Zh:
				return Zh;
			case E_Lang.Jp:
				return Jp;
			default:
				return Default;
			}
		}

		public static int GetTimeZone(E_Lang lang)
		{
			LanguageData languageData = Get(lang);
			return languageData.timeZone;
		}

		public static string GetCode(E_Lang lang)
		{
			LanguageData languageData = Get(lang);
			return languageData.code;
		}
	}
}
