using Game.Common;

namespace Game.Gui.Component.Common
{
	public interface IElementUnit
	{
		void Launch(UnitSetting setting);

		void Init(ElementCtrlHolder holder);

		void Close(UnitSetting setting);
	}
}
