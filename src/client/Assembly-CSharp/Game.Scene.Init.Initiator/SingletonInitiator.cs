using System.Collections.Generic;
using Game.Core.Asset;
using Game.Core.Async;
using Game.Core.Common;
using Game.Core.Res;
using Game.Core.Scene;
using Game.Design;
using Game.Player.Gm;
using Game.Res.Audio;
using MovementEffects;

namespace Game.Scene.Init.Initiator
{
	public sealed class SingletonInitiator : InitiatorBase
	{
		public override E_InitErrLv ErrorLevel
		{
			get
			{
				if (base.Error != null)
				{
					return E_InitErrLv.RETRY;
				}
				return E_InitErrLv.PASS;
			}
		}

		protected override IEnumerator<float> OnExecute()
		{
			InitGameRuntime();
			InitSceneManger();
			InitPlayer();
			yield return Timing.WaitForOneFrame;
		}

		private void InitGameRuntime()
		{
			GameRuntime.IsDevelopmentMode = false;
			SingletonBase<GameRuntime>.Touch();
			SingletonBase<AsyncOpManager>.Touch();
			SingletonBase<AssetManager>.Touch();
			SingletonBase<ResManager>.Touch();
			SingletonBase<AudioManager>.Touch();
			SingletonBase<RTDesignManager>.Touch();
			BR.GGameRuntime.AddGameGlobalComponents();
		}

		private void InitSceneManger()
		{
			BR.GSceneMgr.SetCurScene(base.gameObject.GetComponent<MainSceneBase>());
		}

		private void InitPlayer()
		{
			SingletonBase<PlayerGm>.Touch();
		}
	}
}
