namespace Game.Gui.Panel
{
	internal static class _GameSettingExtension
	{
		public static void SetVal(this UISlider cSlider, float fVal)
		{
			if ((bool)cSlider && cSlider.value != fVal)
			{
				cSlider.value = fVal;
			}
		}

		public static void SetVal(this UIToggle cToggle, bool bVal)
		{
			if ((bool)cToggle && cToggle.value != bVal)
			{
				cToggle.value = bVal;
			}
		}

		public static bool CheckVal(this UISlider cSlider, ref float fCheck)
		{
			if (!cSlider)
			{
				return false;
			}
			bool flag = cSlider.value != fCheck;
			if (flag)
			{
				fCheck = cSlider.value;
			}
			return flag;
		}

		public static bool CheckVal(this UIToggle cToggle, ref bool bCheck)
		{
			if (!cToggle)
			{
				return false;
			}
			bool flag = cToggle.value != bCheck;
			if (flag)
			{
				bCheck = cToggle.value;
			}
			return flag;
		}
	}
}
