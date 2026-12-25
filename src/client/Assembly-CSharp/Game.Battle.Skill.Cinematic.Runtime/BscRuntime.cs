using System.Collections.Generic;
using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Battle.Skill.Cinematic.Track;
using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Event;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Runtime
{
	public sealed class BscRuntime : MonoBehaviour, IBscDataSerializable<BscRuntimeData>
	{
		private int _numFrames;

		private List<BscTrack> _tracks;

		private bool _mbIsShortenFrame;

		private BscRuntimeCore _core = new BscRuntimeCore();

		public EventDispatcher<BscRuntimeEvent> Event { get; private set; }

		public BscRuntimeObjectPool ObjectPool { get; private set; }

		public int FirstFrame => 0;

		public int LastFrame => Mathf.Max(0, NumFrames - 1);

		public int NumFrames
		{
			get
			{
				return _numFrames;
			}
			set
			{
				int num = Mathf.Clamp(value, 1, 3600);
				if (num < _numFrames)
				{
					for (int i = 0; i < _tracks.Count; i++)
					{
						BscTrack bscTrack = _tracks[i];
						List<BscTimeline> list = new List<BscTimeline>();
						using (IEnumerator<BscTimeline> enumerator = bscTrack.IEnuTimelines())
						{
							while (enumerator.MoveNext())
							{
								BscTimeline current = enumerator.Current;
								if (current.FirstFrame >= num)
								{
									list.Add(current);
								}
								else if (current.LastFrame >= num)
								{
									current.NumFrames = num - current.FirstFrame;
								}
							}
						}
						for (int j = 0; j < list.Count; j++)
						{
							bscTrack.RemoveTimeline(list[j]);
						}
					}
					int num2 = num;
					num = HackShortenPlayFrame(num);
					_mbIsShortenFrame = num < num2;
				}
				_numFrames = num;
			}
		}

		public bool IsShortenFrames => _mbIsShortenFrame;

		public int NumTracks => _tracks.Count;

		internal BscDirector ParentDirector { get; set; }

		public bool IsPlaying => _core.IsPlaying;

		public int CurrFrame => BscUtil.TimeToFrame(_core.CurrTime);

		public static BscRuntime Instantiate()
		{
			GameObject gameObject = new GameObject();
			gameObject.name = typeof(BscRuntime).Name;
			return gameObject.AddComponent<BscRuntime>();
		}

		public List<GameObject> GetAllPooledGameObjects()
		{
			List<GameObject> list = new List<GameObject>();
			using (IEnumerator<string> enumerator = ObjectPool.IEnuUids())
			{
				while (enumerator.MoveNext())
				{
					object obj = ObjectPool.Get(enumerator.Current);
					GameObject gameObject = BscUtil.TryGetGameObject(obj);
					if (gameObject != null)
					{
						list.Add(gameObject);
					}
				}
				return list;
			}
		}

		public void AddTrack(BscTrack tr)
		{
			_tracks.Add(tr);
			tr.ParentRuntime = this;
		}

		public void RemoveTrack(BscTrack tr)
		{
			if (!(tr.ParentRuntime != this) && _tracks.Contains(tr))
			{
				_tracks.Remove(tr);
				tr.ParentRuntime = null;
			}
		}

		public void ReorderTrack(int from, int to)
		{
			BscTrack item = _tracks[from];
			_tracks.RemoveAt(from);
			_tracks.Insert(to, item);
		}

		public int IndexOfTrack(BscTrack tr)
		{
			return _tracks.IndexOf(tr);
		}

		public BscTrack GetTrack(int i)
		{
			return _tracks[i];
		}

		public IEnumerator<BscTrack> IEnuTracks()
		{
			return _tracks.GetEnumerator();
		}

		private void Awake()
		{
			_tracks = new List<BscTrack>();
			Event = new EventDispatcher<BscRuntimeEvent>();
			ObjectPool = new BscRuntimeObjectPool();
			NumFrames = 300;
		}

		private void OnDestroy()
		{
			if (_tracks != null && _tracks.Count > 0)
			{
				for (int i = 0; i < _tracks.Count; i++)
				{
					if (_tracks[i] != null)
					{
						_tracks[i].Dispose();
					}
					_tracks[i] = null;
				}
				_tracks.Clear();
			}
			_tracks = null;
			ObjectPool = null;
			if (_core != null)
			{
				_core = null;
			}
		}

		public void Reset()
		{
			_core.Stop();
			_core.Reset();
		}

		private int HackShortenPlayFrame(int value)
		{
			if (!BR.GShortenBsc)
			{
				return value;
			}
			if (ParentDirector == null || ParentDirector.CinemaKind == BscCinemaKind.SpaceSkill)
			{
				return value;
			}
			float num = 0f;
			num = ((!ParentDirector.SkillName.Contains("battle_dth") && !ParentDirector.SkillName.Contains("battle_at") && !ParentDirector.SkillName.Contains("_dth")) ? ((!ParentDirector.SkillName.Contains("battle_ost") && !ParentDirector.SkillName.Contains("battle_dwn")) ? ((!ParentDirector.SkillName.Contains("_atk") && !ParentDirector.SkillName.Contains("_ctk")) ? ((float)BR.GShortenBscElse) : ((float)BR.GShortenBscAttack)) : ((float)BR.GShortenBscNoAct)) : ((float)BR.GShortenBscDeath));
			value = Mathf.Clamp(value - Mathf.FloorToInt((float)value * num / 100f), 1, value);
			return value;
		}

		public void Play(int firstFrame, int numFrames)
		{
			if (IsPlaying || firstFrame >= NumFrames)
			{
				return;
			}
			numFrames = Mathf.Clamp(numFrames, 0, NumFrames - firstFrame);
			if (numFrames > 0)
			{
				int num = numFrames;
				numFrames = HackShortenPlayFrame(numFrames);
				if (!_mbIsShortenFrame && numFrames < num)
				{
					_mbIsShortenFrame = true;
				}
				float startTime = BscUtil.FrameToTime(firstFrame);
				float stopTime = BscUtil.FrameToTime(firstFrame + numFrames);
				_core = new BscRuntimeCore();
				_core.Init(_tracks, startTime, stopTime);
				_core.Play();
			}
		}

		public void Stop()
		{
			_core.Stop();
		}

		private void LateUpdate()
		{
			_core.Tick();
		}

		public BscRuntimeData Serialize()
		{
			BscRuntimeData bscRuntimeData = ScriptableObject.CreateInstance<BscRuntimeData>();
			bscRuntimeData.NumFrames = NumFrames;
			bscRuntimeData.Tracks = new BscTrackData[_tracks.Count];
			for (int i = 0; i < _tracks.Count; i++)
			{
				bscRuntimeData.Tracks[i] = _tracks[i].Serialize();
			}
			return bscRuntimeData;
		}
	}
}
