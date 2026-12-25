using UnityEngine;

namespace Game.Res.Common
{
	public abstract class BaseGameConfHandler : MonoBehaviour
	{
		public void Apply()
		{
			BaseGameConf[] components = base.gameObject.GetComponents<BaseGameConf>();
			int num = components.Length;
			for (int i = 0; i < num; i++)
			{
				components[i].SendUpdate();
			}
		}

		public void UpdateSetting(IConfConverter converter)
		{
			BaseGameConf baseGameConf = (BaseGameConf)base.gameObject.GetComponent(converter.GetSettingType());
			converter.Convert(baseGameConf);
			baseGameConf.SendUpdate();
		}
	}
}
