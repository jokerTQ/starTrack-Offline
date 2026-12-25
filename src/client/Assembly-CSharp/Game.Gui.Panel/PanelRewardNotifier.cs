using System;
using System.Collections.Generic;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Gui.Panel.Notifier;
using TitanUtil;

namespace Game.Gui.Panel
{
	public class PanelRewardNotifier : PanelBase
	{
		private Dictionary<int, NotifierCtrl> _ctrls;

		public Action OnFinish { get; set; }

		public bool IsWork { get; set; }

		public void Reset()
		{
			PanelTool.ForcedClosePanel("panel_rewardnotifier");
			OnFinish.SafeInvoke();
			OnFinish = null;
		}

		public void Launch(int typeId, object[] args)
		{
			if (_ctrls == null)
			{
				Init();
			}
			ShowNotifier(typeId, args);
		}

		private void OnInitNotifierMappingDo(NotifierCtrl ctrl)
		{
			if (_ctrls == null)
			{
				_ctrls = new Dictionary<int, NotifierCtrl>();
			}
			if (!_ctrls.ContainsKey(ctrl.TypeId))
			{
				_ctrls.Add(ctrl.TypeId, ctrl);
			}
			ctrl.Parent = this;
		}

		private void Init()
		{
			NotifierCtrl[] componentsInChildren = GetComponentsInChildren<NotifierCtrl>(includeInactive: true);
			componentsInChildren.Map(OnInitNotifierMappingDo);
		}

		private void ShowNotifier(int typeId, object[] args)
		{
			NotifierCtrl ctrl = GetCtrl(typeId);
			if (ctrl == null)
			{
				Log.Warn("There has no notifier ctrl, type id:{0}", typeId);
				Reset();
			}
			else
			{
				IsWork = true;
				ctrl.UpdateInfo(args);
				ctrl.gameObject.SetGoActive(bActive: true);
			}
		}

		private NotifierCtrl GetCtrl(int typeId)
		{
			NotifierCtrl value = null;
			if (_ctrls == null)
			{
				return null;
			}
			_ctrls.TryGetValue(typeId, out value);
			return value;
		}

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			int typeId = (int)customParameters[0];
			Launch(typeId, customParameters);
		}

		protected override void OnPanelDisable()
		{
			IsWork = false;
		}

		protected override void OnPanelDestroy()
		{
		}
	}
}
