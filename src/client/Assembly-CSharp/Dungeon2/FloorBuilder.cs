using System;
using System.Collections.Generic;
using System.Reflection;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Core.Util;
using MovementEffects;
using UnityEngine;

namespace Dungeon2
{
	public class FloorBuilder
	{
		private float _progress;

		private GameObject _resHost;

		public Action OnBuildFinish;

		public Action<float> OnProgressUpdate;

		public float Progress
		{
			get
			{
				return _progress;
			}
			private set
			{
				_progress = value;
				OnProgressUpdate.SafeInvoke(_progress);
			}
		}

		public FloorBuilder(GameObject resHost)
		{
			_resHost = resHost;
		}

		~FloorBuilder()
		{
			OnProgressUpdate = null;
			OnBuildFinish = null;
		}

		public void Build()
		{
			DebugTool.Log("***Start Build Floor");
			Progress = 0f;
			SingletonBase<DungeonManager>.Instance.InitMap();
			BaseBuildModel[] array = CreateBuildModels();
			CoroutineAggregator coroutineAggregator = CoroutineAggregator.Create("BuildFloorAggregator");
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				coroutineAggregator.AddCoroutine(BuildModel(array[i]), i);
			}
			coroutineAggregator.AddCoroutine(LaunchPanel(), num);
			Timing.RunCoroutine(_BuildFloor(coroutineAggregator), "BuildFloor");
		}

		private BaseBuildModel[] CreateBuildModels()
		{
			BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
			List<FieldAttributeInfo> fieldAttributes = ReflectionUtil.GetFieldAttributes<StageBuildModelAttribute>(typeof(DungeonResourceType), flags);
			BaseBuildModel[] array = new BaseBuildModel[fieldAttributes.Count];
			for (int i = 0; i < fieldAttributes.Count; i++)
			{
				FieldAttributeInfo fieldAttributeInfo = fieldAttributes[i];
				StageBuildModelAttribute stageBuildModelAttribute = (StageBuildModelAttribute)fieldAttributeInfo.Attr;
				if (stageBuildModelAttribute != null)
				{
					Type builderType = stageBuildModelAttribute.BuilderType;
					BaseBuildModel baseBuildModel = (BaseBuildModel)Activator.CreateInstance(builderType);
					string name = (string)fieldAttributeInfo.Field.GetValue(null);
					baseBuildModel.SetName(name);
					array[i] = baseBuildModel;
				}
			}
			return array;
		}

		private IEnumerator<float> BuildModel(BaseBuildModel buildModel)
		{
			buildModel.InitHost(_resHost);
			IEnumerator<float> enumerator = buildModel.Execute();
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForSeconds(0.3f);
			}
		}

		private IEnumerator<float> LaunchPanel()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_dungeon_collection", PanelAnchor.Center, PanelControlOption.ActivePanel);
			BR.GCorePanelMgr.LaunchPanel("panel_dungeon", PanelAnchor.Center, PanelControlOption.ActivePanel);
			while (!BR.GCorePanelMgr.HasPanel("panel_dungeon"))
			{
				yield return Timing.WaitForSeconds(0.3f);
			}
		}

		private IEnumerator<float> _BuildFloor(CoroutineAggregator aggerator)
		{
			IEnumerator<float> enumerator = aggerator.ExecuteAll();
			while (enumerator.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			OnStageBuildFinish();
		}

		private void OnStageBuildFinish()
		{
			DebugTool.Log("***End Build Stage");
			Progress = 1f;
			OnBuildFinish.SafeInvoke();
		}
	}
}
