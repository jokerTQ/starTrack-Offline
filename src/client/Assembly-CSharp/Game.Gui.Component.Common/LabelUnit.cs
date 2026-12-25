using System;
using Game.Common;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Design;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class LabelUnit : MonoBehaviour, IElementUnit
	{
		[SerializeField]
		private int _sysMsgId;

		protected UILabel label;

		public virtual void Init(ElementCtrlHolder holder)
		{
			label = GetComponent<UILabel>();
		}

		public virtual void Launch(UnitSetting setting)
		{
			int num = -1;
			try
			{
				UnitSettingOption unitSettingOption = UnitSettingOption.FindOption(setting.args, "format_param");
				string[] args = ((unitSettingOption != null) ? ((ParamUnitSettingOption<string>)unitSettingOption).paramLists : new string[1]);
				num = setting.msgId;
				if (setting.text == string.Empty)
				{
					if (num == 0)
					{
						num = _sysMsgId;
					}
					R_DesignTextForm textForm = RTDesignUtil.TextForm;
					R_DesignTextRow row = textForm.GetRow(num);
					label.text = ((!row.IsAvailable()) ? string.Empty : string.Format(row.Text, args));
				}
				else
				{
					label.text = string.Format(setting.text, args);
				}
				if (label.text == string.Empty)
				{
					throw new Exception("'label text is null or empty'");
				}
			}
			catch (Exception ex)
			{
				string defaultSystemMsg = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigGeneral>().DefaultSystemMsg;
				Log.Warn("LabelUnit error {0}, msg ID:{1}", ex.Message, num);
				label.text = $"{defaultSystemMsg}({num})";
			}
		}

		public virtual void Close(UnitSetting setting)
		{
		}
	}
}
