using System;
using System.Collections.Generic;
using Game.Core.Design;
using Game.Design;
using Game.Res.Audio;
using TitanUtil;

namespace Game.Avg.Assets
{
	public class AssetsLoadAudio : AssetsLoadBase
	{
		private struct AssetAudioInfo
		{
			private static char[] chSpl = new char[1] { '.' };

			private AudioResCmd _mCmd;

			private string _mstrClipName;

			internal bool FAvailable;

			internal AudioResCmd AudioCmd => _mCmd;

			internal string ClipName => _mstrClipName;

			internal AssetAudioInfo(string strAssetName, AudioType eAudioType)
			{
				_mCmd = new AudioResCmd(strAssetName, eAudioType);
				_mstrClipName = strAssetName.Split(chSpl)[0];
				FAvailable = true;
			}
		}

		private Dictionary<string, AssetAudioInfo> _pool = new Dictionary<string, AssetAudioInfo>();

		public AssetsLoadAudio(int[] ids, IDesignRTForm tbl, string nameProperty, params object[] args)
			: base(ids, tbl, nameProperty, args)
		{
		}

		public override void Dispose()
		{
			if (_pool != null && _pool.Count > 0)
			{
				_pool.Clear();
			}
			_pool = null;
			base.Dispose();
		}

		protected override bool OnInit(string rowKey, int id, IDesignRTForm tbl, string nameProperty)
		{
			if (id == 0 || id == -1)
			{
				return false;
			}
			if (string.IsNullOrEmpty(nameProperty))
			{
				return false;
			}
			IDesignRTRow designRTRow = null;
			if (nameProperty.Equals("BgmName", StringComparison.Ordinal))
			{
				R_DesignBgmForm r_DesignBgmForm = (R_DesignBgmForm)tbl;
				if (!r_DesignBgmForm.HasRow(id))
				{
					Log.Error("Bgm id {0} doesn't exist in BgmForm", id);
					return false;
				}
				designRTRow = r_DesignBgmForm.GetRow(id);
			}
			else if (nameProperty.Equals("SfxName", StringComparison.Ordinal))
			{
				R_DesignSfxForm r_DesignSfxForm = (R_DesignSfxForm)tbl;
				if (!r_DesignSfxForm.HasRow(id))
				{
					Log.Error("Sfx id {0} doesn't exist in SfxForm", id);
					return false;
				}
				designRTRow = r_DesignSfxForm.GetRow(id);
			}
			else if (nameProperty.Equals("VoiceName", StringComparison.Ordinal))
			{
				R_DesignVoiceForm r_DesignVoiceForm = (R_DesignVoiceForm)tbl;
				if (!r_DesignVoiceForm.HasRow(id))
				{
					Log.Error("Voice id {0} doesn't exist in SfxForm", id);
					return false;
				}
				designRTRow = r_DesignVoiceForm.GetRow(id);
			}
			if (designRTRow == null)
			{
				return false;
			}
			string designDataProperty = GetDesignDataProperty(designRTRow, nameProperty);
			if (string.IsNullOrEmpty(designDataProperty))
			{
				return false;
			}
			if (_initParams.Length < 2)
			{
				Log.Error("Expect get args: [AudioType], but get {0}", _initParams.Length);
				return false;
			}
			AssetAudioInfo value = new AssetAudioInfo(designDataProperty, (AudioType)(int)_initParams[0]);
			_pool.Add(rowKey, value);
			return true;
		}

		private AssetAudioInfo GetInfo(string strKey)
		{
			_pool.TryGetValue(strKey, out var value);
			return value;
		}

		protected override void OnLoad(string rowKey)
		{
			AssetAudioInfo info = GetInfo(rowKey);
			if (info.FAvailable && !_resAgent.HasObject(info.AudioCmd.Spec))
			{
				_resAgent.AddCommand(info.AudioCmd);
			}
		}

		protected override object OnGetAsset(string rowKey)
		{
			AssetAudioInfo info = GetInfo(rowKey);
			if (!info.FAvailable)
			{
				return null;
			}
			AudioRes @object = _resAgent.GetObject<AudioRes>(info.AudioCmd.Spec);
			if (@object != null)
			{
				return @object;
			}
			return null;
		}

		public string GetClipName(int id)
		{
			string rowKey = GetRowKey(id);
			AssetAudioInfo info = GetInfo(rowKey);
			if (!info.FAvailable)
			{
				return null;
			}
			return info.ClipName;
		}
	}
}
