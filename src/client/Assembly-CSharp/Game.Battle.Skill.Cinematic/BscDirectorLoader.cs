using System;
using System.Collections.Generic;
using Game.Battle.Res;
using Game.Battle.Skill.Cinematic.Res;
using Game.Battle.Skill.Cinematic.Res.Anchor;
using Game.Battle.Skill.Cinematic.Res.Data;
using Game.Battle.Skill.Cinematic.Track;
using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Util;
using MovementEffects;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic
{
	public sealed class BscDirectorLoader : IDisposable
	{
		private BscDirector _dir;

		private BscLoadCmd _cmd;

		public bool IsLoading => _cmd != null;

		public BscDirectorLoader(BscDirector dir)
		{
			_dir = dir;
			_cmd = null;
		}

		public void Dispose()
		{
			_dir = null;
			_cmd = null;
		}

		public void Load(BscLoadCmd cmd)
		{
			if (IsLoading)
			{
				return;
			}
			_cmd = cmd;
			if (TestDirector())
			{
				if (BitwiseFlagHelper.HasFlag((int)cmd.Options, 1))
				{
					cmd.SkillName = _dir.SkillName;
					LoadAnchorRes();
				}
				else
				{
					LoadDataRes();
				}
			}
		}

		private bool TestDirector()
		{
			if (_dir == null)
			{
				OnLoadFinished(new BscException(1, _cmd.SkillName));
				return false;
			}
			return true;
		}

		private void LoadDataRes()
		{
			BscLoadCmd cmd = _cmd;
			BscResUtil.AcquireData(cmd.SkillName, delegate(UnityEngine.Object resObj)
			{
				if (TestDirector())
				{
					if (resObj == null)
					{
						OnLoadFinished(new BscException(3, cmd.SkillName));
					}
					else
					{
						try
						{
							_dir.Initialize((BscDataRes)resObj, string.Empty);
						}
						catch (Exception ex)
						{
							OnLoadFinished(new BscException(2, ex.ToString()));
							return;
						}
						LoadAnchorRes();
					}
				}
			});
		}

		private void LoadAnchorRes()
		{
			BscLoadCmd cmd = _cmd;
			BscDirectorMetaAnchor meta = _dir.AnchorMgr.GetMetaAnchor();
			BscResUtil.AcquireAnchor(meta.ResPath, delegate(UnityEngine.Object resObj)
			{
				if (TestDirector())
				{
					if (!string.IsNullOrEmpty(meta.ResPath) && resObj == null && !BitwiseFlagHelper.HasFlag((int)cmd.Options, 4))
					{
						OnLoadFinished(new BscException(4, meta.ResPath));
					}
					else
					{
						if (_dir.AnchorMgr.Anchor != null)
						{
							_dir.AnchorMgr.UnsetAllAnchorHardpoints();
							BscDirectorUtil.DetachAllTrackTargetsFromAnchor(_dir);
							BscUtil.TryDestroyGameObject(_dir.AnchorMgr.Anchor);
						}
						_dir.AnchorMgr.Anchor = (BscAnchorRes)resObj;
						if (_dir.AnchorMgr.Anchor != null)
						{
							bool bActive = BitwiseFlagHelper.HasFlag((int)cmd.Options, 2);
							_dir.AnchorMgr.Anchor.gameObject.SetGoActive(bActive);
							_dir.transform.AddChild(_dir.AnchorMgr.Anchor.transform);
							_dir.AnchorMgr.KeepAnchorPrototype();
							_dir.AnchorMgr.SetAllAnchorHardpoints();
							BscDirectorUtil.AttachAllTrackTargetsToAnchor(_dir);
						}
						LoadAllTrackRes();
					}
				}
			});
		}

		private void LoadTrackRes(TaskHandle handle, params object[] args)
		{
			BscDirectorMetaTrack meta = (BscDirectorMetaTrack)args[0];
			Action<UnityEngine.Object> cb = delegate(UnityEngine.Object resObj)
			{
				if (TestDirector())
				{
					BscUtil.TryDestroyGameObject(BscDirectorUtil.UnsetAndDetachTrackTargetFromAnchor(_dir, meta));
					if (resObj != null)
					{
						BscDirectorUtil.SetAndAttachTrackTargetToAnchor(_dir, meta, resObj);
					}
					BscTrack track = _dir.TrackMgr.GetTrack(meta);
					track.Reset(clearSnapshoters: true);
					handle.Done();
				}
			};
			BscResUtil.Acquire(meta.Kind, meta.ResPaths, cb);
		}

		private void LoadAllTrackRes()
		{
			BscLoadCmd cmd = _cmd;
			TaskAggregator taskAggregator = new TaskAggregator();
			int num = 0;
			using (IEnumerator<BscDirectorMetaTrack> enumerator = _dir.TrackMgr.Repo.IEnuMetaTracks())
			{
				while (enumerator.MoveNext())
				{
					if (ShouldTrackResBeLoaded(cmd, enumerator.Current))
					{
						taskAggregator.AddTask(LoadTrackRes, num, enumerator.Current);
						if (cmd.Interval > 0f)
						{
							num++;
							taskAggregator.AddTask(WaitForTrackRes, num++, cmd.Interval);
						}
					}
				}
			}
			taskAggregator.ExecuteAll(delegate
			{
				LoadAllTakeRes();
			});
		}

		private void WaitForTrackRes(TaskHandle handle, params object[] args)
		{
			float interval = (float)args[0];
			Timing.RunCoroutine(WaitForTrackResCoroutine(handle, interval));
		}

		private IEnumerator<float> WaitForTrackResCoroutine(TaskHandle handle, float interval)
		{
			yield return Timing.WaitForSeconds(interval);
			handle.Done();
		}

		private void LoadTakeRes(TaskHandle handle, params object[] args)
		{
			int i = (int)args[0];
			BscDirectorMetaTake bscDirectorMetaTake = (BscDirectorMetaTake)args[1];
			BscDirector dir = null;
			Action onDone = delegate
			{
				if (TestDirector())
				{
					if (_dir.TakeMgr.GetTakeDirector(i) != null)
					{
						BscUtil.TryDestroyGameObject(_dir.TakeMgr.GetTakeDirector(i));
					}
					_dir.TakeMgr.SetTakeDirector(i, dir);
					if (dir != null)
					{
						_dir.transform.AddChild(dir.transform, resetLocal: true);
					}
					handle.Done();
				}
			};
			if (string.IsNullOrEmpty(bscDirectorMetaTake.ResPath))
			{
				onDone();
				return;
			}
			dir = BscDirectorCreater.Create();
			dir.Load(new BscLoadCmd
			{
				SkillName = bscDirectorMetaTake.ResPath,
				OnLoaded = onDone,
				OnLoadFailed = delegate
				{
					BscUtil.TryDestroyGameObject(dir);
					dir = null;
					onDone();
				}
			});
		}

		private void LoadAllTakeRes()
		{
			TaskAggregator taskAggregator = new TaskAggregator();
			using (IEnumerator<KeyValuePair<int, BscDirectorMetaTake>> enumerator = _dir.TakeMgr.Repo.IterateMetaTakes().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					taskAggregator.AddTask(LoadTakeRes, 0, enumerator.Current.Key, enumerator.Current.Value);
				}
			}
			taskAggregator.ExecuteAll(delegate
			{
				OnLoadFinished();
			});
		}

		private void OnLoadFinished(BscException exception = null)
		{
			string skillName = _cmd.SkillName;
			Action onLoaded = _cmd.OnLoaded;
			Action<BscException> onLoadFailed = _cmd.OnLoadFailed;
			_cmd.Dispose();
			_cmd = null;
			if (exception == null)
			{
				if (_dir != null)
				{
					_dir.SkillName = skillName;
				}
				onLoaded.SafeInvoke();
			}
			else
			{
				onLoadFailed.SafeInvoke(exception);
			}
			if ((bool)SingletonBase<BattleResManager>.FInstanced)
			{
				SingletonBase<BattleResManager>.FInstanced.OnBscDirectorLoadFinish(_dir);
			}
		}

		private bool ShouldTrackResBeLoaded(BscLoadCmd cmd, BscDirectorMetaTrack meta)
		{
			if (meta.ResPaths.Length == 0)
			{
				return false;
			}
			if (BitwiseFlagHelper.HasFlag((int)cmd.Options, 8))
			{
				return true;
			}
			return BscDefine.ShouldTrackResBeLoaded(_dir.CinemaKind, meta.Kind);
		}
	}
}
