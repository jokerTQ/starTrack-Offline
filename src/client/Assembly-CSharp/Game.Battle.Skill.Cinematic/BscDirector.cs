using System;
using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Res.Data;
using Game.Battle.Skill.Cinematic.Runtime;
using Game.Battle.Skill.Cinematic.Track;
using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Extension;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscDirector : MonoBehaviour, IBscDataSerializable<BscDataRes>, IBscEditorAttachable<object>
	{
		private string _skillName;

		private BscRuntime _rt;

		private BscDirectorLoader _loader;

		private BscDirectorPlayer _player;

		private bool mbDidLoad;

		private string mstrLoadSkName;

		private float mfLoadInterval;

		private BscLoadOptions meLoadOpt;

		private Action mActLoad;

		private Action<BscException> mActLoadFail;

		public bool Loaded => mbDidLoad;

		public BscCinemaKind CinemaKind { get; private set; }

		public string SkillName
		{
			get
			{
				return _skillName;
			}
			set
			{
				_skillName = value;
				if (base.gameObject != null)
				{
					base.gameObject.name = $"{typeof(BscDirector).Name}({_skillName})";
				}
			}
		}

		public BscDataRes SkillData { get; private set; }

		public bool IsInitialized { get; private set; }

		public bool IsLoading => _loader != null && _loader.IsLoading;

		public bool IsPlaying => (_player != null && _player.IsPlaying) || Runtime.IsPlaying;

		public int FirstFrame => Runtime.FirstFrame;

		public int LastFrame => Runtime.LastFrame;

		public int CurrFrame => Runtime.CurrFrame;

		public int NumFrames
		{
			get
			{
				return Runtime.NumFrames;
			}
			set
			{
				Runtime.NumFrames = value;
			}
		}

		public int NumTracks => Runtime.NumTracks;

		public int NumTimelines
		{
			get
			{
				int num = 0;
				if (Runtime != null)
				{
					using (IEnumerator<BscTrack> enumerator = Runtime.IEnuTracks())
					{
						while (enumerator.MoveNext())
						{
							num += enumerator.Current.NumTimelines;
						}
					}
				}
				return num;
			}
		}

		public int NumHits
		{
			get
			{
				int num = NumHitsInCurrentTake;
				if (TakeMgr != null)
				{
					using (IEnumerator<KeyValuePair<int, BscDirector>> enumerator = TakeMgr.IterateTakeDirectors().GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.Value != null)
							{
								num += enumerator.Current.Value.NumHitsInCurrentTake;
							}
						}
					}
				}
				return num;
			}
		}

		public int NumHitsInCurrentTake { get; set; }

		public BscRuntime Runtime
		{
			get
			{
				if (_rt == null)
				{
					_rt = BscRuntime.Instantiate();
					_rt.ParentDirector = this;
				}
				return _rt;
			}
			private set
			{
				if (_rt != null)
				{
					BscUtil.TryDestroyGameObject(_rt);
				}
				if (value != null)
				{
					base.transform.AddChild(value.transform, resetLocal: true);
				}
				_rt = value;
				_rt.ParentDirector = this;
			}
		}

		public BscDirectorAnchorManager AnchorMgr { get; private set; }

		public BscDirectorTrackManager TrackMgr { get; private set; }

		public BscDirectorTakeManager TakeMgr { get; private set; }

		private bool IsBusy => IsLoading || IsPlaying;

		public object AttachedEditor { get; set; }

		private void OnDestroy()
		{
			DoDisposeLoader();
			DoDisposePlayer();
			mstrLoadSkName = null;
			mActLoad = null;
			mActLoadFail = null;
			ReleaseRuntimeRes();
			SkillData = null;
			_skillName = null;
		}

		public void Initialize(BscCinemaKind kind, string preferedName = "")
		{
			Initialize(kind, preferedName, null);
		}

		public void Initialize(BscDataRes data, string preferedName = "")
		{
			Initialize(data.CinemaKind, preferedName, data);
		}

		public void Load(BscLoadCmd cmd)
		{
			if (!IsBusy)
			{
				_loader = new BscDirectorLoader(this);
				_loader.Load(cmd);
				mbDidLoad = true;
			}
		}

		internal void RecLoadInfo(string strSkName, float fInterval, BscLoadOptions options, Action OnLoaded, Action<BscException> onLoadFailed)
		{
			mstrLoadSkName = strSkName;
			mfLoadInterval = fInterval;
			meLoadOpt = options;
			mActLoad = OnLoaded;
			mActLoadFail = onLoadFailed;
		}

		public void RunTimeLoad()
		{
			if (!mbDidLoad)
			{
				Load(new BscLoadCmd
				{
					SkillName = mstrLoadSkName,
					Interval = mfLoadInterval,
					Options = meLoadOpt,
					OnLoaded = mActLoad,
					OnLoadFailed = mActLoadFail
				});
			}
		}

		public void DoDisposeLoader()
		{
			if (_loader != null)
			{
				_loader.Dispose();
			}
			_loader = null;
		}

		public void DoDisposePlayer()
		{
			if (_player != null)
			{
				_player.Dispose();
			}
			_player = null;
		}

		public void Play(BscPlayCmd cmd)
		{
			if (IsBusy)
			{
				return;
			}
			if (!IsInitialized)
			{
				Log.Error("Trying to play un-initialized skill");
				return;
			}
			if (_player == null)
			{
				_player = new BscDirectorPlayer(this);
			}
			_player.Play(cmd);
		}

		public void Stop()
		{
			if (_player != null && _player.IsPlaying)
			{
				_player.Stop();
			}
		}

		public BscDirector Clone()
		{
			return BscDirectorCreater.Create(this);
		}

		private static bool IsValidCinemaKind(BscCinemaKind kind)
		{
			return BscDefine.GetValidCinemaKinds().Contains(kind);
		}

		private void Initialize(BscCinemaKind kind, string name, BscDataRes data = null)
		{
			if (!IsValidCinemaKind(kind))
			{
				throw new Exception($"Invalid cinema kind '{kind}'");
			}
			if (IsInitialized)
			{
				throw new Exception("Already initialized");
			}
			if (BR.GDeveLogBattle)
			{
				Debug.Log("BscDirector Init kind=" + kind.ToString() + " name=" + name);
			}
			CinemaKind = kind;
			SkillName = name;
			SkillData = data;
			InitializeRuntime(data);
			InitializeAnchorMgr(data);
			InitializeTrackMgr(data);
			InitializeTakeMgr(data);
			InitializaNumHitsInCurrentTake(data);
			IsInitialized = true;
		}

		private void InitializeRuntime(BscDataRes data)
		{
			if (data != null)
			{
				Runtime = data.Runtime.Deserialize();
			}
		}

		private void InitializeAnchorMgr(BscDataRes data)
		{
			AnchorMgr = new BscDirectorAnchorManager(Runtime, (!(data != null)) ? null : data.MetaAnchor);
		}

		private void InitializeTrackMgr(BscDataRes data)
		{
			TrackMgr = new BscDirectorTrackManager(Runtime, (!(data != null)) ? null : data.MetaTracks);
		}

		private void InitializeTakeMgr(BscDataRes data)
		{
			TakeMgr = new BscDirectorTakeManager(Runtime, (!(data != null)) ? null : data.MetaTakes);
		}

		private void InitializaNumHitsInCurrentTake(BscDataRes data)
		{
			NumHitsInCurrentTake = ((!(data != null)) ? 1 : data.NumHitsInCurrentTake);
		}

		private void ReleaseRuntimeRes()
		{
			if (_rt != null)
			{
				if ((bool)_rt.gameObject)
				{
					UnityEngine.Object.Destroy(_rt.gameObject);
				}
				else
				{
					UnityEngine.Object.Destroy(_rt);
				}
				_rt = null;
			}
			if (AnchorMgr != null)
			{
				AnchorMgr.Dispose();
			}
			AnchorMgr = null;
			if (TrackMgr != null)
			{
				TrackMgr.Dispose();
			}
			TrackMgr = null;
			if (TakeMgr != null)
			{
				TakeMgr.Dispose();
			}
			TakeMgr = null;
			mbDidLoad = false;
		}

		public BscDataRes Serialize()
		{
			BscDataRes bscDataRes = ScriptableObject.CreateInstance<BscDataRes>();
			bscDataRes.CinemaKind = CinemaKind;
			bscDataRes.Runtime = Runtime.Serialize();
			bscDataRes.MetaAnchor = AnchorMgr.GetMetaAnchor().Serialize();
			List<BscDirectorMetaTrackData> list = new List<BscDirectorMetaTrackData>();
			using (IEnumerator<BscDirectorMetaTrack> enumerator = TrackMgr.Repo.IEnuMetaTracks())
			{
				while (enumerator.MoveNext())
				{
					list.Add(enumerator.Current.Serialize());
				}
			}
			bscDataRes.MetaTracks = list.ToArray();
			List<BscDirectorMetaTakeData> list2 = new List<BscDirectorMetaTakeData>();
			foreach (KeyValuePair<int, BscDirectorMetaTake> item in TakeMgr.Repo.IterateMetaTakes())
			{
				list2.Add(item.Value.Serialize());
			}
			bscDataRes.MetaTakes = list2.ToArray();
			bscDataRes.NumHitsInCurrentTake = NumHitsInCurrentTake;
			return bscDataRes;
		}
	}
}
