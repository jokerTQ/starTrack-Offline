namespace Game.Download
{
	internal static class scPathExt
	{
		internal static string checkAddSplitDir(this string strOrig)
		{
			if (string.IsNullOrEmpty(strOrig))
			{
				return strOrig;
			}
			int length = strOrig.Length;
			char c = strOrig[length - 1];
			if (c == '/')
			{
				return strOrig;
			}
			return strOrig + '/';
		}
	}
}
