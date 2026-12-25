using System.IO;
using Game.Core.Common;
using Game.Core.Res;
using Game.Design;
using TitanUtil;
using UnityEngine;

namespace Game.Res.Audio
{
	public class AudioUtil
	{
		public delegate void CbNotifyFinish(AudioPlayCtrl playCtrl);

		public static AudioClip ResumeAudioClipBgm;

		public static void LoadBgm(int bgmRowID, bool autoPlay = true, CbNotifyFinish cbNotifyFinish = null)
		{
			R_DesignBgmRow row = RTDesignUtil.BgmForm.GetRow(bgmRowID);
			if (!row.IsAvailable())
			{
				Log.Warn("bgmRow == null in LoadBgm " + row);
			}
			else
			{
				LoadBgm(row.BgmName, autoPlay, cbNotifyFinish);
			}
		}

		public static void LoadBgm(string bgmName, bool autoPlay = true, CbNotifyFinish cbNotifyFinish = null)
		{
			string clipPath = string.Format("{0}/{1}", "bgm", bgmName);
			LoadAudio(AudioType.Bgm, clipPath, autoPlay, cbNotifyFinish);
		}

		public static void LoadVoice(int voiceRowID, bool autoPlay = true, CbNotifyFinish cbNotifyFinish = null)
		{
			R_DesignVoiceRow row = RTDesignUtil.VoiceForm.GetRow(voiceRowID);
			if (!row.IsAvailable())
			{
				Log.Warn("voiceRow == null in LoadBgm " + row);
				return;
			}
			string clipPath = string.Format("{0}/{1}", "voice", row.VoiceName);
			LoadAudio(AudioType.Voice, clipPath, autoPlay, cbNotifyFinish);
		}

		public static void LoadSfx(int sfxRowID, bool autoPlay = true, CbNotifyFinish cbNotifyFinish = null)
		{
			R_DesignSfxRow row = RTDesignUtil.SfxForm.GetRow(sfxRowID);
			if (!row.IsAvailable())
			{
				Log.Warn("voiceRow == null in LoadBgm " + row);
				return;
			}
			string clipPath = string.Format("{0}/{1}", "sfx", row.SfxName);
			LoadAudio(AudioType.Sfx, clipPath, autoPlay, cbNotifyFinish);
		}

		public static void LoadAudio(AudioType type, string clipPath, bool autoPlay, CbNotifyFinish cbNotifyFinish = null)
		{
			string extension = Path.GetExtension(clipPath);
			clipPath = clipPath.Substring(clipPath.IndexOf("/") + 1);
			AudioResSpec audioResSpec = new AudioResSpec(type);
			audioResSpec.DefaultUri = DefaultUris.Audio;
			audioResSpec.AddClipToLoad(clipPath, extension);
			BR.GResMgr.Acquire<AudioRes>(audioResSpec, ResAcquireOptions.ActivateGameObject, CbAcquireFinished, new object[2] { cbNotifyFinish, autoPlay });
		}

		public static void SetResumeBgm()
		{
			if (BR.GAudioMgr.HasChannel(AudioType.Bgm, 0))
			{
				AudioChannel channel = BR.GAudioMgr.GetChannel(AudioType.Bgm, 0);
				if (channel.PlayingCmd != null)
				{
					ResumeAudioClipBgm = channel.PlayingCmd.Clip;
				}
			}
		}

		public static void ResumeBgm()
		{
			if (ResumeAudioClipBgm != null)
			{
				string bgmName = string.Format("{0}{1}", ResumeAudioClipBgm.name, ".ogg");
				LoadBgm(bgmName);
			}
		}

		private static void CbAcquireFinished<Object>(Object resObj, ExceptionBase resException, params object[] args)
		{
			if (resException != null)
			{
				Log.Warn(resException.Message + " in AtlasLoader");
				return;
			}
			AudioRes audioRes = resObj as AudioRes;
			if (audioRes == null)
			{
				if (resObj == null)
				{
					Log.Warn("resObj == null in AudioLoader");
				}
				else
				{
					Log.Warn("audioObj == null in AudioLoader");
				}
				return;
			}
			AudioPlayCtrl playCtrl = audioRes.PlayCtrl;
			if (playCtrl == null)
			{
				Log.Warn("playCtrl == null in AudioLoader " + audioRes.name);
				return;
			}
			CbNotifyFinish cbNotifyFinish = args[0] as CbNotifyFinish;
			bool flag = (bool)args[1];
			cbNotifyFinish?.Invoke(playCtrl);
			if (flag)
			{
				playCtrl.Play();
			}
			UnityEngine.Object.Destroy(audioRes.gameObject);
		}
	}
}
