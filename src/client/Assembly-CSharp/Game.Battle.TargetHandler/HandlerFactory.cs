using System;
using System.Collections.Generic;
using Game.Battle.TargetHandler.Handler;
using Game.Core.Common;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler
{
	public class HandlerFactory : IDisposable
	{
		private Dictionary<EnHandler, HandlerBase> _cache = new Dictionary<EnHandler, HandlerBase>(EnHandlerComparer.CommInst);

		private StateUserData UserData { get; set; }

		public HandlerFactory(StateUserData userData)
		{
			UserData = userData;
		}

		public void Dispose()
		{
			if (GameRuntime.IsShuttingDown)
			{
				return;
			}
			UserData = null;
			if (_cache == null || _cache.Count <= 0)
			{
				return;
			}
			foreach (HandlerBase value in _cache.Values)
			{
				value.Dispose();
			}
			_cache.Clear();
		}

		public HandlerBase GetHandler(HandlerSpec spec)
		{
			HandlerBase value = null;
			if (!_cache.TryGetValue(spec.EnHandler, out value))
			{
				value = CreateHandler(spec.EnHandler);
				_cache.Add(spec.EnHandler, value);
			}
			if (spec.Conditions.Length > 0)
			{
				value.ResetConditions(spec.Conditions);
			}
			return value;
		}

		private HandlerBase CreateHandler(EnHandler enHandler)
		{
			switch (enHandler)
			{
			case EnHandler.AreaFollowTileHandler:
				return new AreaFollowTileHandler(UserData);
			case EnHandler.AreaFollowUnitHandler:
				return new AreaFollowUnitHandler(UserData);
			case EnHandler.CameraViewHandler:
				return new CameraViewHandler(UserData);
			case EnHandler.CancelResetHandler:
				return new CancelResetHandler(UserData);
			case EnHandler.ConfirmResetHandler:
				return new ConfirmResetHandler(UserData);
			case EnHandler.SpellConfirmHandler:
				return new SpellConfirmHandler(UserData);
			case EnHandler.ArtCastConfirmHandler:
				return new ArtCastConfirmHandler(UserData);
			case EnHandler.CreateAreaHandler:
				return new CreateAreaHandler(UserData);
			case EnHandler.CursorHandler:
				return new CursorHandler(UserData);
			case EnHandler.MapShowHandler:
				return new MapShowHandler(UserData);
			case EnHandler.MapMoveRangeHandler:
				return new MapMoveRangeHandler(UserData);
			case EnHandler.UnitSelectHpBarHandler:
				return new UnitSelectHpBarHandler(UserData);
			case EnHandler.MoveConfirmHandler:
				return new MoveConfirmHandler(UserData);
			case EnHandler.MoveCancelHandler:
				return new MoveCancelHandler(UserData);
			case EnHandler.RngHandler:
				return new RngHandler(UserData);
			case EnHandler.RPCHandler:
				return new RPCHandler(UserData);
			case EnHandler.SkillPreviewHandler:
				return new SkillPreviewHandler(UserData);
			case EnHandler.CraftPreviewHandler:
				return new CraftPreviewHandler(UserData);
			case EnHandler.ItemPreviewHandler:
				return new ItemPreviewHandler(UserData);
			case EnHandler.AttackPreviewHandler:
				return new AttackPreviewHandler(UserData);
			case EnHandler.MovePreviewHandler:
				return new MovePreviewHandler(UserData);
			case EnHandler.FleePreviewHandler:
				return new FleePreviewHandler(UserData);
			case EnHandler.TileDragSelectHandler:
				return new TileDragSelectHandler(UserData);
			case EnHandler.AddGrayMaskHandler:
				return new AddGrayMaskHandler(UserData);
			case EnHandler.WatchHandler:
				return new WatchHandler(UserData);
			case EnHandler.UnitNameHandler:
				return new UnitNameHandler(UserData);
			case EnHandler.PerformDataHandler:
				return new PerformDataHandler(null, UserData);
			case EnHandler.TargetCancelHandler:
				return new TargetCancelHandler(UserData);
			case EnHandler.SbreakErrorHandler:
				return new SbreakErrorHandler(UserData);
			default:
				return null;
			}
		}
	}
}
