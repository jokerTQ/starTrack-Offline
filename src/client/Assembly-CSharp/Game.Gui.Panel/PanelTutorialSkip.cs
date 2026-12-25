using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Player.Battle;

namespace Game.Gui.Panel
{
	public class PanelTutorialSkip : PanelBase
	{
		private const int c_battle_hacked_pos_move = 130;

		private bool _mbInited;

		private UIWidget _mcWidget;

		private int _miTopOrig;

		private int _miTopBattle;

		private int _miBottomOrig;

		private int _miBottomBattle;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			if (!_mbInited && !_mcWidget)
			{
				_mcWidget = GetComponentInChildren<UIWidget>();
				if ((bool)_mcWidget && _mcWidget.isAnchored)
				{
					_miTopOrig = _mcWidget.topAnchor.absolute;
					_miBottomOrig = _mcWidget.bottomAnchor.absolute;
					_miTopBattle = _miTopOrig + 130;
					_miBottomBattle = _miBottomOrig + 130;
					_mbInited = true;
				}
			}
			if (_mbInited)
			{
				if ((bool)SingletonBase<PlayerBattle>.FInstanced && SingletonBase<PlayerBattle>.FInstanced.IsInBattle)
				{
					_mcWidget.topAnchor.absolute = _miTopBattle;
					_mcWidget.bottomAnchor.absolute = _miBottomBattle;
				}
				else
				{
					_mcWidget.topAnchor.absolute = _miTopOrig;
					_mcWidget.bottomAnchor.absolute = _miBottomOrig;
				}
			}
		}

		protected override void OnPanelDisable()
		{
		}
	}
}
