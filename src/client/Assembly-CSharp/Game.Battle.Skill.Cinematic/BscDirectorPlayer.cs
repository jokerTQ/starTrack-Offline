using System;
using System.Collections.Generic;
using Game.Battle.Res;
using Game.Battle.Role.Doll;
using Game.Battle.Skill.Cinematic.Common;
using Game.Battle.Skill.Cinematic.Res.Anchor;
using Game.Battle.Skill.Cinematic.Runtime;
using Game.Battle.Skill.Cinematic.Snapshot;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Battle.Skill.Cinematic.Track;
using Game.Battle.Skill.Cinematic.Util;
using Game.Common.Role.Doll;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Util;
using Game.Res.Common;
using Game.Utility;
using MovementEffects;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscDirectorPlayer : IDisposable
	{
		private sealed class TakeHandle
		{
			public int takeNo;

			public BscDirector director;

			public BscLoadCmd loadCmd;

			public BscPlayCmd playCmd;

			public int delay;

			public bool isFirstTake;

			public bool isLastTake;

			public TakeHandle prevTake;

			public TakeHandle nextTake;

			public int chainGroup = -1;

			public UnityEngine.Object chainTarget;

			public bool chainOriginEnabled;

			public Vector3 chainOrigin;

			public bool chainCurrentEnabled;

			public Vector3 chainCurrent;

			public IList<BscDirectorMetaTrack> enabledTracks;

			public IList<BscDirectorMetaTrack> createdTracks;

			public Dictionary<object, BscTrackKind> prioritizedTracks;

			public Dictionary<string, IList<IBscSnapshoter>> anchorSnapshoters;

			public Dictionary<BscDirectorMetaTrack, object> oldTargets;

			public IList<BscPlayCmd.TrackOverrideTarget> nonOverridableTargets;

			public Action<BscRuntimeEvent> hitHandler;

			public Action<BscRuntimeEvent> knockbackHandler;

			public Action<BscRuntimeEvent> tagHandler;
		}

		private sealed class DuplicatedTrackCache : IDisposable
		{
			private Dictionary<string, BscTrack> _tracks = new Dictionary<string, BscTrack>();

			public void Dispose()
			{
				if (_tracks != null && _tracks.Count > 0)
				{
					_tracks.Clear();
				}
				_tracks = null;
			}

			public bool Has(int takeNo, int trNo, int index)
			{
				string key = ToId(takeNo, trNo, index);
				return _tracks.ContainsKey(key);
			}

			public BscTrack Get(int takeNo, int trNo, int index)
			{
				string key = ToId(takeNo, trNo, index);
				return _tracks[key];
			}

			public bool TryGet(int takeNo, int trNo, int index, out BscTrack tr)
			{
				string key = ToId(takeNo, trNo, index);
				return _tracks.TryGetValue(key, out tr);
			}

			public void Cache(int takeNo, int trNo, int index, BscTrack tr)
			{
				string key = ToId(takeNo, trNo, index);
				_tracks[key] = tr;
			}

			public void Uncache(int takeNo, int trNo, int index)
			{
				if (Has(takeNo, trNo, index))
				{
					string key = ToId(takeNo, trNo, index);
					_tracks.Remove(key);
				}
			}

			private string ToId(int takeNo, int trNo, int index)
			{
				return GlobalFunc.CombineStr(takeNo, "_", trNo, "_", index);
			}
		}

		private const int _ROOT_TAKE_NO = -1;

		private BscDirector _dir;

		private BscPlayCmd _cmd;

		private IList<TakeHandle>[] _takes;

		private DuplicatedTrackCache _trackCache;

		private static TagDetectedEventArgs _EndArgs;

		public bool IsPlaying => _cmd != null || _dir.Runtime.IsPlaying;

		private bool IsStopping { get; set; }

		private static TagDetectedEventArgs FEndSkillArgs
		{
			get
			{
				if (_EndArgs == null)
				{
					_EndArgs = new TagDetectedEventArgs();
					_EndArgs.Tag = BscTagKind.SkillEnd;
					_EndArgs.Data = new BscSkillEndTagData();
				}
				return _EndArgs;
			}
		}

		public BscDirectorPlayer(BscDirector dir)
		{
			_dir = dir;
			_cmd = null;
			_takes = null;
			_trackCache = new DuplicatedTrackCache();
			IsStopping = false;
		}

		public void Dispose()
		{
			_dir = null;
			_cmd = null;
			if (_takes != null && _takes.Length > 0)
			{
				for (int i = 0; i < _takes.Length; i++)
				{
					if (_takes[i] != null)
					{
						_takes[i].Clear();
						_takes[i] = null;
					}
				}
				_takes = null;
			}
			if (_trackCache != null)
			{
				_trackCache.Dispose();
			}
			_trackCache = null;
		}

		public void Play(BscPlayCmd cmd)
		{
			if (!IsPlaying)
			{
				_cmd = cmd;
				Timing.RunCoroutine(PlayCoroutine());
			}
		}

		public void Stop()
		{
			if (!IsPlaying || IsStopping)
			{
				return;
			}
			IsStopping = true;
			foreach (TakeHandle item in IterateTakes())
			{
				item.director.Runtime.Stop();
			}
		}

		private IEnumerator<float> PlayCoroutine()
		{
			do
			{
				SetUpTakes();
				IEnumerator<float> enumerator2 = LoadTakesCoroutine();
				while (enumerator2.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
				yield return Timing.WaitForOneFrame;
				enumerator2 = PlayTakesCoroutine();
				while (enumerator2.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
			while (!IsStopping && BitwiseFlagHelper.HasFlag((int)_cmd.Options, 1));
			OnPlayStopped();
		}

		private IEnumerator<float> PlayTakeCoroutine(TakeHandle take)
		{
			if (BR.GDeveLogBattle)
			{
				Debug.Log("Playing : " + take.director.SkillName);
			}
			float deadline = Time.time + BscUtil.FrameToTime(take.delay);
			while (Time.time < deadline)
			{
				if (IsStopping)
				{
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			InitProcedure(take);
			LinkTargetChain(take);
			ScanAndDisableConflictedTracks(take);
			int numFrames = ((take.playCmd.NumFrames <= 0) ? take.director.NumFrames : take.playCmd.NumFrames);
			take.director.Runtime.Play(take.playCmd.FirstFrame, numFrames);
			take.playCmd.OnTakeBegan.SafeInvoke(take.director, take.isFirstTake, take.isLastTake);
			while (take.director.Runtime.IsPlaying)
			{
				yield return Timing.WaitForOneFrame;
			}
			take.playCmd.OnTakeEnded.SafeInvoke(take.director, take.isFirstTake, take.isLastTake);
			DoShortenEndPlay(take);
			if (BR.GDeveLogBattle)
			{
				Debug.Log("End Frame : " + take.director.SkillName);
			}
		}

		private void DoShortenEndPlay(TakeHandle take)
		{
			if (!take.director.Runtime.IsShortenFrames)
			{
				return;
			}
			if (take.playCmd.BehaviourType == typeof(DeathBehaviour) || take.playCmd.BehaviourType == typeof(RunawayBehaviour))
			{
				take.director.Runtime.Event.Dispatch(18, new BscRuntimeEvent(FEndSkillArgs));
			}
			using (IEnumerator<BscTrack> enumerator = take.director.TrackMgr.IEnuTracks())
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.LeaveEnteredTimeLine();
				}
			}
		}

		private IEnumerator<float> PlayTakesCoroutine()
		{
			CoroutineAggregator aggregator = CoroutineAggregator.Create("BscDirectorPlayer.PlayTakesCoroutine");
			foreach (TakeHandle item in IterateTakes())
			{
				aggregator.AddCoroutine(PlayTakeCoroutine(item));
			}
			IEnumerator<float> enumerator = aggregator.ExecuteAll();
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			UnityEngine.Object.DestroyImmediate(aggregator);
			using (IEnumerator<TakeHandle> tEnu = IterateTakes().GetEnumerator())
			{
				while (tEnu.MoveNext())
				{
					if (tEnu.Current.director == _dir)
					{
						ResetProcedure(tEnu.Current);
					}
					else
					{
						BscUtil.TryDestroyGameObject(tEnu.Current.director);
					}
				}
			}
		}

		private IEnumerator<float> LoadTakesCoroutine()
		{
			using (IEnumerator<TakeHandle> tEnu = IterateTakes().GetEnumerator())
			{
				while (tEnu.MoveNext())
				{
					if (tEnu.Current.loadCmd != null)
					{
						tEnu.Current.director.Load(tEnu.Current.loadCmd);
						while (tEnu.Current.director.IsLoading)
						{
							yield return Timing.WaitForOneFrame;
						}
					}
				}
			}
		}

		private void OnPlayStopped()
		{
			BscPlayCmd cmd = _cmd;
			_cmd = null;
			IsStopping = false;
			cmd.OnStopped.SafeInvoke(_dir);
			if ((bool)SingletonBase<BattleResManager>.FInstanced)
			{
				SingletonBase<BattleResManager>.FInstanced.OnBscDirectorPlayStoped(_dir);
			}
		}

		private void SetUpTakes()
		{
			_takes = new IList<TakeHandle>[6];
			IList<TakeHandle> list = new List<TakeHandle>();
			TakeHandle takeHandle = new TakeHandle();
			takeHandle.takeNo = -1;
			takeHandle.director = _dir;
			takeHandle.playCmd = _cmd;
			takeHandle.isFirstTake = true;
			list.Add(takeHandle);
			_takes[0] = list;
			TakeHandle takeHandle2 = takeHandle;
			int num = 0;
			if (_dir != null && _dir.TakeMgr != null)
			{
				using (IEnumerator<KeyValuePair<int, BscDirector>> enumerator = _dir.TakeMgr.IterateTakeDirectors().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Value == null)
						{
							continue;
						}
						BscDirectorMetaTake metaTake = _dir.TakeMgr.Repo.GetMetaTake(enumerator.Current.Key);
						if (metaTake == null)
						{
							continue;
						}
						list = new List<TakeHandle>();
						if (metaTake.Multiplicity != 0)
						{
							using (IEnumerator<BscPlayCmd.TrackOverrideTarget> enumerator2 = _cmd.IEnuTrackTargetsToOverride(metaTake.Multiplicity))
							{
								if (enumerator2 != null)
								{
									while (enumerator2.MoveNext())
									{
										TakeHandle takeHandle3 = CreateSubTake(enumerator.Current.Key, enumerator.Current.Value, _cmd);
										takeHandle3.playCmd.SetTrackTargetsToOverride(metaTake.Multiplicity, enumerator2.Current);
										takeHandle3.prevTake = takeHandle2;
										takeHandle3.chainGroup = enumerator.Current.Key;
										takeHandle3.chainTarget = enumerator2.Current.Target;
										takeHandle2.nextTake = takeHandle3;
										takeHandle2 = takeHandle3;
										list.Add(takeHandle3);
									}
								}
							}
						}
						else
						{
							TakeHandle takeHandle4 = CreateSubTake(enumerator.Current.Key, enumerator.Current.Value, _cmd);
							takeHandle4.prevTake = takeHandle2;
							takeHandle2.nextTake = takeHandle4;
							takeHandle2 = takeHandle4;
							list.Add(takeHandle4);
						}
						for (int i = 0; i < list.Count; i++)
						{
							TakeHandle takeHandle5 = list[i];
							_dir.transform.AddChild(takeHandle5.director.transform, resetLocal: true);
							int num2 = 0;
							if (i == 0)
							{
								int num3 = Mathf.Clamp(metaTake.Overlapping, 0, Mathf.Min(takeHandle5.prevTake.director.NumFrames, takeHandle5.director.NumFrames));
								num2 = takeHandle5.prevTake.director.NumFrames - num3;
							}
							else
							{
								num2 = Mathf.Clamp(metaTake.IncrementalDelay, 0, takeHandle5.director.NumFrames);
							}
							num = (takeHandle5.delay = num + num2);
						}
						_takes[enumerator.Current.Key + 1] = list;
					}
				}
			}
			list[list.Count - 1].isLastTake = true;
		}

		private IEnumerable<TakeHandle> IterateTakes()
		{
			for (int i = 0; i < _takes.Length; i++)
			{
				if (_takes[i] != null)
				{
					for (int j = 0; j < _takes[i].Count; j++)
					{
						yield return _takes[i][j];
					}
				}
			}
		}

		private TakeHandle CreateSubTake(int takeNo, BscDirector dir, BscPlayCmd cmd)
		{
			TakeHandle takeHandle = new TakeHandle();
			takeHandle.takeNo = takeNo;
			takeHandle.director = BscDirectorCreater.Create();
			takeHandle.director.Initialize(dir.SkillData, dir.SkillName);
			takeHandle.loadCmd = new BscLoadCmd();
			takeHandle.loadCmd.Options = BscLoadOptions.DontLoadData;
			takeHandle.playCmd = new BscPlayCmd();
			takeHandle.playCmd.SkillAimpoint = cmd.SkillAimpoint;
			takeHandle.playCmd.Options = BscPlayOptions.KeepAnchorActive;
			takeHandle.playCmd.OnTakeBegan = cmd.OnTakeBegan;
			takeHandle.playCmd.OnTakeEnded = cmd.OnTakeEnded;
			takeHandle.playCmd.OnHit = cmd.OnHit;
			takeHandle.playCmd.OnKnockback = cmd.OnKnockback;
			takeHandle.playCmd.OnTag = cmd.OnTag;
			using (IEnumerator<KeyValuePair<BscTrackKind, IList<BscPlayCmd.TrackOverrideTarget>>> enumerator = IterateTrackTargetsToOverride(dir, cmd).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					takeHandle.playCmd.SetTrackTargetsToOverride(enumerator.Current.Key, enumerator.Current.Value);
				}
				return takeHandle;
			}
		}

		private void LinkTargetChain(TakeHandle take)
		{
			if (take.nextTake == null || take.nextTake.chainGroup != take.chainGroup)
			{
				return;
			}
			if (!take.chainOriginEnabled)
			{
				BscAnchorRes anchor = take.director.AnchorMgr.Anchor;
				take.chainOriginEnabled = anchor != null && anchor.HardpointCtrl.HpChainOrigin != null;
				if (take.chainOriginEnabled)
				{
					take.chainOrigin = anchor.HardpointCtrl.HpChainOrigin.Hp.position;
				}
			}
			take.nextTake.chainOriginEnabled = take.chainOriginEnabled;
			take.nextTake.chainOrigin = take.chainOrigin;
			take.nextTake.chainCurrentEnabled = BscUtil.TryGetPosition(take.chainTarget, out take.nextTake.chainCurrent);
		}

		private void ScanAndDisableConflictedTracks(TakeHandle take)
		{
			using (IEnumerator<BscTrack> enumerator = take.director.TrackMgr.IEnuTracks())
			{
				while (enumerator.MoveNext())
				{
					BscDirectorMetaTrack metaTrack = take.director.TrackMgr.GetMetaTrack(enumerator.Current);
					if (metaTrack == null)
					{
						continue;
					}
					UnityEngine.Object affectedTarget = enumerator.Current.GetAffectedTarget();
					if (!(affectedTarget == null))
					{
						BscTrackKind value = BscTrackKind.None;
						if (take.prioritizedTracks.TryGetValue(affectedTarget, out value) && metaTrack.Kind != value)
						{
							enumerator.Current.Enabled = false;
						}
					}
				}
			}
			using (IEnumerator<TakeHandle> enumerator2 = IterateTakes().GetEnumerator())
			{
				while (enumerator2.MoveNext() && enumerator2.Current != take)
				{
					if (!enumerator2.Current.director.Runtime.IsPlaying)
					{
						continue;
					}
					using (IEnumerator<KeyValuePair<BscTrackKind, IList<BscPlayCmd.TrackOverrideTarget>>> enumerator3 = IterateTrackTargetsToOverride(take.director, take.playCmd).GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							using (IEnumerator<BscTrack> enumerator4 = enumerator2.Current.director.TrackMgr.IterateTracks(enumerator3.Current.Key).GetEnumerator())
							{
								while (enumerator4.MoveNext())
								{
									UnityEngine.Object affectedTarget2 = enumerator4.Current.GetAffectedTarget();
									if (affectedTarget2 == null)
									{
										continue;
									}
									for (int i = 0; i < enumerator3.Current.Value.Count; i++)
									{
										if (affectedTarget2 == enumerator3.Current.Value[i].Target)
										{
											enumerator4.Current.Enabled = false;
											break;
										}
									}
								}
							}
						}
					}
				}
			}
		}

		private void InitProcedure(TakeHandle take)
		{
			InitTracks(take);
			InitAnchor(take);
			InitOverridableTrackTargets(take);
			InitNonOverridableTrackTargets(take);
			InitHitEventHandler(take);
			InitKnockbackEventHandler(take);
			InitTagEventHandler(take);
		}

		private void InitTracks(TakeHandle take)
		{
			List<BscDirectorMetaTrack> list = new List<BscDirectorMetaTrack>();
			List<BscDirectorMetaTrack> list2 = new List<BscDirectorMetaTrack>();
			Dictionary<object, BscTrackKind> prioritizedTracks = new Dictionary<object, BscTrackKind>();
			using (IEnumerator<BscTrack> enumerator = take.director.TrackMgr.IEnuTracks())
			{
				while (enumerator.MoveNext())
				{
					BscDirectorMetaTrack metaTrack = take.director.TrackMgr.GetMetaTrack(enumerator.Current);
					if (metaTrack != null && enumerator.Current.Enabled)
					{
						list.Add(metaTrack);
					}
				}
			}
			HashSet<BscTrackKind> hashSet = new HashSet<BscTrackKind>();
			using (IEnumerator<KeyValuePair<BscTrackKind, IList<BscPlayCmd.TrackOverrideTarget>>> enumerator2 = IterateTrackTargetsToOverride(take.director, take.playCmd).GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					int count = enumerator2.Current.Value.Count;
					if (count == 0)
					{
						hashSet.Add(enumerator2.Current.Key);
						continue;
					}
					count -= take.director.TrackMgr.Repo.CountMetaTrack(enumerator2.Current.Key);
					if (count > 0)
					{
						BscDirectorMetaTrack lastMetaTrack = take.director.TrackMgr.Repo.GetLastMetaTrack(enumerator2.Current.Key);
						list2.AddRange(DuplicateMetaTracks(take, lastMetaTrack, count, withTarget: false));
					}
				}
			}
			using (IEnumerator<BscDirectorMetaTrack> enumerator3 = ScanMetaTracksWithMultiplicity(take.director).GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					BscDirectorMetaTrack current = enumerator3.Current;
					if (hashSet.Contains(enumerator3.Current.Multiplicity))
					{
						BscTrack track = take.director.TrackMgr.GetTrack(current);
						if (track != null)
						{
							track.Enabled = false;
						}
						continue;
					}
					int num = take.director.TrackMgr.Repo.CountMetaTrack(current.Multiplicity);
					int trackMultiplicityLimit = BscDefine.GetTrackMultiplicityLimit(current.Kind);
					num = ((trackMultiplicityLimit <= 0) ? num : Mathf.Min(num, trackMultiplicityLimit)) - 1;
					if (num > 0)
					{
						list2.AddRange(DuplicateMetaTracks(take, current, num, withTarget: true, current.Multiplicity));
					}
				}
			}
			MapOverridableTrackTargets(take.director, take.playCmd, delegate(BscDirectorMetaTrack meta, BscPlayCmd.TrackOverrideTarget target)
			{
				if (!(target.Target == null))
				{
					BscTrackKind value = BscTrackKind.None;
					if (!prioritizedTracks.TryGetValue(target.Target, out value) || BscDefine.GetTrackPriority(meta.Kind) < BscDefine.GetTrackPriority(value))
					{
						prioritizedTracks[target.Target] = meta.Kind;
					}
				}
			});
			take.enabledTracks = list;
			take.createdTracks = list2;
			take.prioritizedTracks = prioritizedTracks;
		}

		private void InitAnchor(TakeHandle take)
		{
			Dictionary<string, IList<IBscSnapshoter>> snapshoters = new Dictionary<string, IList<IBscSnapshoter>>();
			if (take.director.AnchorMgr.Anchor != null)
			{
				string hpName;
				if (ShouldAnchorBeOverridden(take.director, take.playCmd))
				{
					MapOverridableTrackTargets(take.director, take.playCmd, delegate(BscDirectorMetaTrack meta, BscPlayCmd.TrackOverrideTarget target)
					{
						Transform transform = BscUtil.TryGetComponent<Transform>(target.Target);
						if (transform != null)
						{
							hpName = meta.AffectedTargetName;
							snapshoters[hpName] = new List<IBscSnapshoter>
							{
								SetHardpointPosition(take.director, hpName, transform.position),
								SetHardpointRotation(take.director, hpName, transform.rotation)
							};
						}
					});
				}
				hpName = take.director.AnchorMgr.Anchor.HardpointCtrl.Conf.HpAimpointName;
				snapshoters[hpName] = new List<IBscSnapshoter> { SetHardpointPosition(take.director, hpName, take.playCmd.SkillAimpoint) };
				if (take.chainCurrentEnabled)
				{
					hpName = take.director.AnchorMgr.Anchor.HardpointCtrl.Conf.HpChainCurrentName;
					snapshoters[hpName] = new List<IBscSnapshoter> { SetHardpointPosition(take.director, hpName, take.chainCurrent) };
				}
				if (take.chainOriginEnabled)
				{
					hpName = take.director.AnchorMgr.Anchor.HardpointCtrl.Conf.HpChainOriginName;
					snapshoters[hpName] = new List<IBscSnapshoter> { SetHardpointPosition(take.director, hpName, take.chainOrigin) };
				}
				take.director.AnchorMgr.Anchor.gameObject.SetGoActive(bActive: true);
			}
			take.anchorSnapshoters = snapshoters;
		}

		private void InitOverridableTrackTargets(TakeHandle take)
		{
			Dictionary<BscDirectorMetaTrack, object> oldTargets = new Dictionary<BscDirectorMetaTrack, object>();
			MapOverridableTrackTargets(take.director, take.playCmd, delegate(BscDirectorMetaTrack meta, BscPlayCmd.TrackOverrideTarget target)
			{
				object obj = BscDirectorUtil.UnsetAndDetachTrackTargetFromAnchor(take.director, meta);
				if (obj != null)
				{
					BscUtil.TryActiveGameObject(obj, active: false);
					oldTargets.Add(meta, obj);
				}
				if (target.Target != null)
				{
					take.director.TrackMgr.SetTrackTarget(meta, target.Target);
					BscTrackKind value = BscTrackKind.None;
					if (take.prioritizedTracks.TryGetValue(target.Target, out value) && meta.Kind == value)
					{
						take.director.AnchorMgr.AttachAnchorTarget(meta.AffectedTargetName, target.Target, take.director.transform);
					}
					BscUtil.TryActiveGameObject(target.Target, active: true);
				}
			});
			take.oldTargets = oldTargets;
		}

		private void InitNonOverridableTrackTargets(TakeHandle take)
		{
			List<BscPlayCmd.TrackOverrideTarget> nonOverridableTargets = new List<BscPlayCmd.TrackOverrideTarget>();
			MapNonOverridableTrackTargets(take.director, take.playCmd, delegate(BscPlayCmd.TrackOverrideTarget target)
			{
				BscUtil.TryActiveGameObject(target.Target, active: false);
				nonOverridableTargets.Add(target);
			});
			take.nonOverridableTargets = nonOverridableTargets;
		}

		private void InitHitEventHandler(TakeHandle take)
		{
			take.hitHandler = delegate(BscRuntimeEvent e)
			{
				if (take.playCmd != null)
				{
					HitDetectedEventArgs hitDetectedEventArgs = (HitDetectedEventArgs)e.EventArgs;
					take.playCmd.OnHit.SafeInvoke(take.director, hitDetectedEventArgs.Hitter, hitDetectedEventArgs.Hittee);
				}
			};
			take.director.Runtime.Event.AddNotExistListener(16, take.hitHandler);
		}

		private void InitKnockbackEventHandler(TakeHandle take)
		{
			take.knockbackHandler = delegate(BscRuntimeEvent e)
			{
				if (take.playCmd != null)
				{
					KnockbackDetectedEventArgs knockbackDetectedEventArgs = (KnockbackDetectedEventArgs)e.EventArgs;
					take.playCmd.OnKnockback.SafeInvoke(take.director, knockbackDetectedEventArgs.Duration, knockbackDetectedEventArgs.Target);
				}
			};
			take.director.Runtime.Event.AddNotExistListener(17, take.knockbackHandler);
		}

		private void InitTagEventHandler(TakeHandle take)
		{
			take.tagHandler = delegate(BscRuntimeEvent e)
			{
				if (take.playCmd != null)
				{
					TagDetectedEventArgs tagDetectedEventArgs = (TagDetectedEventArgs)e.EventArgs;
					if (tagDetectedEventArgs.Tag != BscTagKind.SkillEnd || take.isLastTake)
					{
						take.playCmd.OnTag.SafeInvoke(take.director, tagDetectedEventArgs.Tag, tagDetectedEventArgs.Data);
					}
				}
			};
			take.director.Runtime.Event.AddNotExistListener(18, take.tagHandler);
		}

		private void ResetProcedure(TakeHandle take)
		{
			take.director.Runtime.Reset();
			ResetTagEventHandler(take);
			ResetKnockbackEventHandler(take);
			ResetHitEventHandler(take);
			ResetOverridableTrackTargets(take);
			ResetNonOverridableTrackTargets(take);
			ResetAnchor(take);
			ResetTracks(take);
		}

		private void ResetTracks(TakeHandle take)
		{
			for (int i = 0; i < take.createdTracks.Count; i++)
			{
				BscDirectorMetaTrack meta = take.createdTracks[i];
				object obj = BscDirectorUtil.UnsetAndDetachTrackTargetFromAnchor(take.director, meta);
				BscUtil.TryDestroyGameObject(obj);
				BscTrack track = take.director.TrackMgr.GetTrack(meta);
				if (track != null)
				{
					take.director.TrackMgr.RemoveTrackForcibly(track);
				}
			}
			for (int j = 0; j < take.enabledTracks.Count; j++)
			{
				BscDirectorMetaTrack meta2 = take.enabledTracks[j];
				BscTrack track2 = take.director.TrackMgr.GetTrack(meta2);
				if (track2 != null)
				{
					track2.Enabled = true;
				}
			}
		}

		private void ResetAnchor(TakeHandle take)
		{
			if (!(take.director.AnchorMgr.Anchor != null))
			{
				return;
			}
			using (Dictionary<string, IList<IBscSnapshoter>>.Enumerator enumerator = take.anchorSnapshoters.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Hardpoint hardpoint = BscUtil.TryGetHardpoint(take.director.AnchorMgr.Anchor, enumerator.Current.Key);
					if (hardpoint != null)
					{
						for (int i = 0; i < enumerator.Current.Value.Count; i++)
						{
							enumerator.Current.Value[i].Apply(hardpoint.Hp);
						}
					}
				}
			}
			bool bActive = BitwiseFlagHelper.HasFlag((int)take.playCmd.Options, 4);
			take.director.AnchorMgr.Anchor.gameObject.SetGoActive(bActive);
		}

		private void ResetOverridableTrackTargets(TakeHandle take)
		{
			MapOverridableTrackTargets(take.director, take.playCmd, delegate(BscDirectorMetaTrack meta, BscPlayCmd.TrackOverrideTarget target)
			{
				BscDirectorUtil.UnsetAndDetachTrackTargetFromAnchor(take.director, meta);
				Transform transform = BscUtil.TryGetComponent<Transform>(target.Target);
				if (transform != null)
				{
					transform.gameObject.SetGoActive(target.OriginalActiveSelf);
					transform.parent = target.OriginalParent;
					if (ShouldTrackTargetTransformBeRestored(take.director, take.playCmd))
					{
						transform.position = target.OriginalPosition;
						transform.rotation = target.OriginalRotation;
						transform.localScale = target.OriginalScale;
					}
				}
			});
			using (Dictionary<BscDirectorMetaTrack, object>.Enumerator enumerator = take.oldTargets.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					BscDirectorUtil.SetAndAttachTrackTargetToAnchor(take.director, enumerator.Current.Key, enumerator.Current.Value);
					BscUtil.TryActiveGameObject(enumerator.Current.Value, active: true);
				}
			}
		}

		private void ResetNonOverridableTrackTargets(TakeHandle take)
		{
			for (int i = 0; i < take.nonOverridableTargets.Count; i++)
			{
				BscPlayCmd.TrackOverrideTarget trackOverrideTarget = take.nonOverridableTargets[i];
				Transform transform = BscUtil.TryGetComponent<Transform>(trackOverrideTarget.Target);
				if (transform != null)
				{
					transform.gameObject.SetGoActive(trackOverrideTarget.OriginalActiveSelf);
					transform.parent = trackOverrideTarget.OriginalParent;
					transform.position = trackOverrideTarget.OriginalPosition;
					transform.rotation = trackOverrideTarget.OriginalRotation;
					transform.localScale = trackOverrideTarget.OriginalScale;
				}
			}
		}

		private void ResetHitEventHandler(TakeHandle take)
		{
			take.director.Runtime.Event.RemoveExistListener(16, take.hitHandler);
		}

		private void ResetKnockbackEventHandler(TakeHandle take)
		{
			take.director.Runtime.Event.RemoveExistListener(17, take.knockbackHandler);
		}

		private void ResetTagEventHandler(TakeHandle take)
		{
			take.director.Runtime.Event.RemoveExistListener(18, take.tagHandler);
		}

		private IList<BscDirectorMetaTrack> DuplicateMetaTracks(TakeHandle take, BscDirectorMetaTrack meta, int count, bool withTarget, BscTrackKind kindMultiplicity = BscTrackKind.None)
		{
			List<BscDirectorMetaTrack> list = new List<BscDirectorMetaTrack>();
			BscDirector director = take.director;
			int takeNo = take.takeNo;
			BscTrack track = director.TrackMgr.GetTrack(meta);
			int trNo = director.TrackMgr.IndexOfTrack(track);
			UnityEngine.Object @object = ((!withTarget) ? null : track.GetAffectedTarget());
			BscDirectorMetaTrack temp = null;
			for (int i = 1; i <= count; i++)
			{
				BscTrack tr = null;
				if (!_trackCache.TryGet(takeNo, trNo, i, out tr))
				{
					BscTrackData bscTrackData = track.Serialize();
					IList<BscTransformTargetData> source = ScanTransformTargets(bscTrackData);
					temp = director.TrackMgr.Repo.CreateMetaTrackToAddNext(meta.Kind);
					source.Map(delegate(BscTransformTargetData tt)
					{
						string affectedTargetName = meta.AffectedTargetName;
						string affectedTargetName2 = temp.AffectedTargetName;
						tt.TargetUid = ReplaceUid(tt.TargetUid, affectedTargetName, affectedTargetName2);
					});
					if (kindMultiplicity != 0)
					{
						string oldName = director.TrackMgr.Repo.GetMetaTrack(kindMultiplicity, 0).AffectedTargetName;
						string newName = director.TrackMgr.Repo.GetMetaTrack(kindMultiplicity, i).AffectedTargetName;
						source.Map(delegate(BscTransformTargetData tt)
						{
							tt.TargetUid = ReplaceUid(tt.TargetUid, oldName, newName);
						});
					}
					tr = bscTrackData.Deserialize();
					if (meta.IncrementalDelay > 0)
					{
						using (IEnumerator<BscTimeline> enumerator = tr.IEnuTimelines())
						{
							while (enumerator.MoveNext())
							{
								enumerator.Current.FirstFrame += Mathf.Min(meta.IncrementalDelay * i, director.Runtime.LastFrame - enumerator.Current.LastFrame);
							}
						}
					}
					if (!BitwiseFlagHelper.HasFlag((int)_cmd.Options, 16))
					{
						_trackCache.Cache(takeNo, trNo, i, tr);
					}
				}
				director.TrackMgr.AddTrackForcibly(meta.Kind, tr);
				temp = director.TrackMgr.GetMetaTrack(tr);
				list.Add(temp);
				if (@object != null)
				{
					BscDirectorUtil.SetAndAttachTrackTargetToAnchor(director, temp, UnityEngine.Object.Instantiate(@object));
				}
			}
			return list;
		}

		private string ReplaceUid(string uid, string oldName, string newName)
		{
			return uid.Replace(oldName, newName);
		}

		private IList<BscDirectorMetaTrack> ScanMetaTracksWithMultiplicity(BscDirector dir)
		{
			List<BscDirectorMetaTrack> list = new List<BscDirectorMetaTrack>();
			using (IEnumerator<BscDirectorMetaTrack> enumerator = dir.TrackMgr.Repo.IEnuMetaTracks())
			{
				while (enumerator.MoveNext())
				{
					BscDirectorMetaTrack current = enumerator.Current;
					if (current.Multiplicity != 0)
					{
						IList<BscTrackKind> trackMultiplicities = BscDefine.GetTrackMultiplicities(current.Kind);
						if (trackMultiplicities.Contains(current.Multiplicity) && dir.TrackMgr.Repo.CountMetaTrack(current.Multiplicity) != 0)
						{
							list.Add(current);
						}
					}
				}
				return list;
			}
		}

		private IList<BscTransformTargetData> ScanTransformTargets(BscTrackData data)
		{
			List<BscTransformTargetData> list = new List<BscTransformTargetData>();
			for (int i = 0; i < data.Timelines.Length; i++)
			{
				list.AddRange(data.Timelines[i].GetTransformTargets());
			}
			return list;
		}

		private IEnumerable<KeyValuePair<BscTrackKind, IList<BscPlayCmd.TrackOverrideTarget>>> IterateTrackTargetsToOverride(BscDirector dir, BscPlayCmd cmd)
		{
			using (Dictionary<BscTrackKind, IList<BscPlayCmd.TrackOverrideTarget>>.Enumerator tEnu = cmd.IEnuTrackTargetsToOverride())
			{
				while (tEnu.MoveNext())
				{
					if (dir.TrackMgr.Repo.HasMetaTrack(tEnu.Current.Key))
					{
						yield return tEnu.Current;
					}
				}
			}
		}

		private void MapOverridableTrackTargets(BscDirector dir, BscPlayCmd cmd, Action<BscDirectorMetaTrack, BscPlayCmd.TrackOverrideTarget> func)
		{
			using (IEnumerator<KeyValuePair<BscTrackKind, IList<BscPlayCmd.TrackOverrideTarget>>> enumerator = IterateTrackTargetsToOverride(dir, cmd).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!BscDefine.ShouldTrackTargetBeOverridden(dir.CinemaKind, enumerator.Current.Key))
					{
						continue;
					}
					foreach (BscDirectorMetaTrack item in dir.TrackMgr.Repo.IterateMetaTracks(enumerator.Current.Key))
					{
						if (item.Index < enumerator.Current.Value.Count)
						{
							func?.SafeInvoke(item, enumerator.Current.Value[item.Index]);
						}
					}
				}
			}
		}

		private void MapNonOverridableTrackTargets(BscDirector dir, BscPlayCmd cmd, Action<BscPlayCmd.TrackOverrideTarget> func)
		{
			using (IEnumerator<KeyValuePair<BscTrackKind, IList<BscPlayCmd.TrackOverrideTarget>>> enumerator = IterateTrackTargetsToOverride(dir, cmd).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!BscDefine.ShouldTrackTargetBeOverridden(dir.CinemaKind, enumerator.Current.Key))
					{
						for (int i = 0; i < enumerator.Current.Value.Count; i++)
						{
							func.SafeInvoke(enumerator.Current.Value[i]);
						}
					}
				}
			}
		}

		private bool ShouldTrackTargetTransformBeRestored(BscDirector dir, BscPlayCmd cmd)
		{
			if (BitwiseFlagHelper.HasFlag((int)cmd.Options, 8))
			{
				return true;
			}
			return BscDefine.ShouldTrackTargetTransformBeRestored(dir.CinemaKind);
		}

		private bool ShouldAnchorBeOverridden(BscDirector dir, BscPlayCmd cmd)
		{
			if (BitwiseFlagHelper.HasFlag((int)cmd.Options, 2))
			{
				return false;
			}
			return BscDefine.ShouldAnchorBeOverridden(dir.CinemaKind);
		}

		private IBscSnapshoter SetHardpointPosition(BscDirector dir, string hpName, Vector3 pos)
		{
			if (!dir.AnchorMgr.Anchor.HardpointCtrl.HasHp(hpName))
			{
				return new BscEmptySnapshoter();
			}
			Hardpoint hp = dir.AnchorMgr.Anchor.HardpointCtrl.GetHp(hpName);
			BscPositionSnapshoter bscPositionSnapshoter = new BscPositionSnapshoter();
			bscPositionSnapshoter.Snapshot(hp.Hp);
			hp.Hp.position = pos;
			return bscPositionSnapshoter;
		}

		private IBscSnapshoter SetHardpointRotation(BscDirector dir, string hpName, Quaternion rot)
		{
			if (!dir.AnchorMgr.Anchor.HardpointCtrl.HasHp(hpName))
			{
				return new BscEmptySnapshoter();
			}
			Hardpoint hp = dir.AnchorMgr.Anchor.HardpointCtrl.GetHp(hpName);
			BscRotationSnapshoter bscRotationSnapshoter = new BscRotationSnapshoter();
			bscRotationSnapshoter.Snapshot(hp.Hp);
			hp.Hp.rotation = rot;
			return bscRotationSnapshoter;
		}
	}
}
