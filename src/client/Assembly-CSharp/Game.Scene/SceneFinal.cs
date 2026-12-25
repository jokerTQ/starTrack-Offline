using System.Collections.Generic;
using System.Linq;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Scene;
using Game.Core.Util;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Scene
{
	public sealed class SceneFinal : MainSceneBase
	{
		private Timing mec;

		protected override void OnSceneAwake()
		{
		}

		protected override void OnSceneStart()
		{
			mec = base.gameObject.AddComponent<Timing>();
			mec.RunCoroutineOnInstance(FinalizeProcedure());
		}

		protected override void OnSceneUpdate()
		{
		}

		protected override void OnSceneEnabled()
		{
		}

		protected override void OnSceneDisabled()
		{
		}

		protected override void OnSceneDestroy()
		{
		}

		protected override void OnScenePreload()
		{
		}

		protected override void OnSceneSwitched()
		{
		}

		private IEnumerator<float> FinalizeProcedure()
		{
			Log.Info("Game finalizing...");
			IEnumerator<float> enumerator = DestroyGameObjects();
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			OnFinalizeProcedureFinished();
		}

		private IEnumerator<float> DestroyGameObjects()
		{
			GameObject[] dontDestroyGos = new GameObject[1] { base.gameObject };
			while (true)
			{
				GameObject[] gos2 = GameObjectUtil.FindRootGameObjects();
				gos2 = gos2.Except(dontDestroyGos).ToArray();
				if (gos2.Length == 0)
				{
					break;
				}
				gos2.OrderByDescending(delegate(GameObject go)
				{
					SingletonTracker component = go.GetComponent<SingletonTracker>();
					return (!(component != null)) ? (-1f) : component.CreateTime;
				}).Map(delegate(GameObject go)
				{
					Object.Destroy(go);
				});
				yield return Timing.WaitForOneFrame;
			}
		}

		private void OnFinalizeProcedureFinished()
		{
			string text = "init";
			Log.Info("Game finalized, switch to '{0}' scene", text);
			Application.LoadLevel(text);
		}
	}
}
