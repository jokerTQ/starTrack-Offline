using System;
using Game.Common;
using UnityEngine;

namespace Dungeon2.Edit
{
	public class RoomSourceHolder
	{
		private RoomSourceDataHolder _sourceDataHolder;

		private RoomModuleGenerator _moduleCacher;

		public RoomSourceHolder()
		{
			_sourceDataHolder = new RoomSourceDataHolder(new RoomDataConverter());
			_moduleCacher = new RoomModuleGenerator();
		}

		public void LoadRoomData(string path, string name, Action<string> onLoaded)
		{
			ValidationUtil.StringNotNullOrEmpty(path, "path");
			ValidationUtil.StringNotNullOrEmpty(name, "name");
			_sourceDataHolder.LoadRoomData(path, name, onLoaded);
		}

		public void LoadDefaultSource(string path, string name, Action<string, object[]> cb, params object[] args)
		{
			LoadSource(path, name, RotateDegree.None, cb, args);
		}

		public void LoadSource(string path, string name, RotateDegree degree, Action<string, object[]> cb, params object[] args)
		{
			LoadRoomData(path, name, delegate(string dataName)
			{
				_moduleCacher.GetMaterial(_sourceDataHolder.GetData(dataName), degree);
				if (cb != null)
				{
					cb(dataName, args);
				}
			});
		}

		public RoomSourceData GetSourceData(string moduleName)
		{
			return _sourceDataHolder.GetData(moduleName);
		}

		public bool HasSource(string moduleName)
		{
			return _sourceDataHolder.HasData(moduleName);
		}

		public GameObject GetModule(string designName, RotateDegree degree)
		{
			RoomSourceData data = _sourceDataHolder.GetData(designName);
			return GetModule(data, degree);
		}

		public GameObject GetModule(RoomSourceData rm, RotateDegree degree)
		{
			return _moduleCacher.GetModule(rm, degree);
		}

		public Material GetMaterial(string designName, RotateDegree degree)
		{
			RoomSourceData data = _sourceDataHolder.GetData(designName);
			return GetMaterial(data, degree);
		}

		public Material GetMaterial(RoomSourceData rm, RotateDegree degree)
		{
			return _moduleCacher.GetMaterial(rm, degree);
		}
	}
}
