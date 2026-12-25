using System;
using System.IO;
using Game.Battle.Skill.Cinematic.Res.Anchor;
using Game.Battle.Skill.Cinematic.Res.Data;
using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Common;
using Game.Core.Res;
using Game.Res;
using Game.Res.Audio;
using Game.Res.Camera;
using Game.Res.Character;
using Game.Res.Cutin;
using Game.Res.Fx;
using Game.Res.Scene;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Res
{
	public static class BscResUtil
	{
		public static void Acquire(BscTrackKind kind, string[] resPaths, Action<UnityEngine.Object> cb)
		{
			switch (kind)
			{
			case BscTrackKind.Audio:
				AcquireAudio(resPaths[0], cb);
				break;
			case BscTrackKind.Camera:
				AcquireCamera(resPaths[0], resPaths[1], cb);
				break;
			case BscTrackKind.Caster:
			case BscTrackKind.Char:
			case BscTrackKind.Opponent:
				AcquireChar(resPaths[0], resPaths[1], cb);
				break;
			case BscTrackKind.Cutin:
				AcquireCutin(resPaths[0], cb);
				break;
			case BscTrackKind.Fx:
				AcquireFx(resPaths[0], cb);
				break;
			default:
				cb(null);
				break;
			}
		}

		public static void AcquireAnchor(string prefabPath, Action<UnityEngine.Object> cb)
		{
			if (string.IsNullOrEmpty(prefabPath))
			{
				cb(null);
				return;
			}
			BscAnchorResSpec bscAnchorResSpec = new BscAnchorResSpec();
			bscAnchorResSpec.SetPrefabToLoad(prefabPath);
			AcquireRes<BscAnchorRes>(bscAnchorResSpec, cb);
		}

		public static void AcquireAudio(string clipPath, Action<UnityEngine.Object> cb)
		{
			if (string.IsNullOrEmpty(clipPath))
			{
				cb(null);
				return;
			}
			Game.Res.Audio.AudioType audioType;
			if (clipPath.StartsWith("ambient/", StringComparison.Ordinal))
			{
				audioType = Game.Res.Audio.AudioType.Ambient;
			}
			else if (clipPath.StartsWith("bgm/", StringComparison.Ordinal))
			{
				audioType = Game.Res.Audio.AudioType.Bgm;
			}
			else if (clipPath.StartsWith("sfx/", StringComparison.Ordinal))
			{
				audioType = Game.Res.Audio.AudioType.Sfx;
			}
			else
			{
				if (!clipPath.StartsWith("voice/", StringComparison.Ordinal))
				{
					return;
				}
				audioType = Game.Res.Audio.AudioType.Voice;
			}
			string extension = Path.GetExtension(clipPath);
			clipPath = clipPath.Substring(clipPath.IndexOf("/") + 1);
			AudioResSpec audioResSpec = new AudioResSpec(audioType);
			audioResSpec.DefaultUri = DefaultUris.Audio;
			audioResSpec.AddClipToLoad(clipPath, extension);
			AcquireRes<AudioRes>(audioResSpec, cb);
		}

		public static void AcquireCamera(string prefabPath, string animCtrlPath, Action<UnityEngine.Object> cb)
		{
			if (string.IsNullOrEmpty(prefabPath))
			{
				cb(null);
				return;
			}
			CameraResSpec cameraResSpec = new CameraResSpec();
			cameraResSpec.DefaultPrefabUri = DefaultUris.BscCameraPrefab;
			cameraResSpec.SetPrefabToLoad(prefabPath);
			if (!string.IsNullOrEmpty(animCtrlPath))
			{
				cameraResSpec.DefaultAnimCtrlUri = DefaultUris.BscCameraAnimCtrl;
				cameraResSpec.SetAnimCtrlToLoad(animCtrlPath);
			}
			AcquireRes<CameraRes>(cameraResSpec, cb);
		}

		public static void AcquireChar(string prefabPath, string animCtrlPath, Action<UnityEngine.Object> cb)
		{
			if (string.IsNullOrEmpty(prefabPath))
			{
				cb(null);
				return;
			}
			CharResSpec charResSpec = new CharResSpec();
			charResSpec.SetPrefabToLoad(prefabPath);
			if (!string.IsNullOrEmpty(animCtrlPath))
			{
				charResSpec.SetAnimCtrlToLoad(animCtrlPath);
			}
			AcquireRes<CharRes>(charResSpec, cb);
		}

		public static void AcquireCutin(string prefabPath, Action<UnityEngine.Object> cb)
		{
			if (string.IsNullOrEmpty(prefabPath))
			{
				cb(null);
				return;
			}
			CutInResSpec cutInResSpec = new CutInResSpec(prefabPath);
			cutInResSpec.DefaultUri = DefaultUris.CutIn;
			AcquireRes<CutInRes>(cutInResSpec, delegate(UnityEngine.Object resObj)
			{
				GameObject gameObject = null;
				if (resObj != null)
				{
					gameObject = ((CutInRes)resObj).BscCutIn;
					if (gameObject != null)
					{
						gameObject.transform.parent = null;
					}
					BscUtil.TryDestroyGameObject(resObj);
				}
				cb(gameObject);
			});
		}

		public static void AcquireData(string dataPath, Action<UnityEngine.Object> cb)
		{
			if (string.IsNullOrEmpty(dataPath))
			{
				cb(null);
				return;
			}
			BscDataResSpec bscDataResSpec = new BscDataResSpec();
			bscDataResSpec.SetDataToLoad(dataPath);
			AcquireRes<BscDataRes>(bscDataResSpec, cb);
		}

		public static void AcquireFx(string prefabPath, Action<UnityEngine.Object> cb)
		{
			if (string.IsNullOrEmpty(prefabPath))
			{
				cb(null);
				return;
			}
			FxResSpec fxResSpec = new FxResSpec();
			fxResSpec.DefaultUri = DefaultUris.BscFx;
			fxResSpec.SetPrefabToLoad(prefabPath);
			AcquireRes<FxRes>(fxResSpec, cb);
		}

		public static void AcquireScene(string prefabPath, Action<UnityEngine.Object> cb)
		{
			if (string.IsNullOrEmpty(prefabPath))
			{
				cb(null);
				return;
			}
			SceneResSpec sceneResSpec = new SceneResSpec();
			sceneResSpec.SetPrefabToLoad(prefabPath);
			AcquireRes<SceneRes>(sceneResSpec, cb);
		}

		private static void AcquireRes<T>(IResSpec spec, Action<UnityEngine.Object> cb) where T : UnityEngine.Object
		{
			ResAcquireOptions options = ResAcquireOptions.ActivateGameObject;
			BR.GResMgr.Acquire(spec, options, delegate(T resObj, ExceptionBase resException, object[] args)
			{
				cb(resObj);
			});
		}
	}
}
