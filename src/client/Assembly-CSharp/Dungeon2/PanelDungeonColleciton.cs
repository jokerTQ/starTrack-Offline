using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Utility;
using UnityEngine;

namespace Dungeon2
{
	public class PanelDungeonColleciton : PanelBase
	{
		[SerializeField]
		private CollectionPart _partAsset;

		private Dictionary<string, CollectionPart> _collections;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			if (_collections != null)
			{
				using (Dictionary<string, CollectionPart>.Enumerator enumerator = _collections.GetEnumerator())
				{
					GlobalFunc.DestroyAndGC(enumerator.Current.Value.gameObject);
				}
				_collections.Clear();
				_collections = null;
			}
		}

		public void EnableCollection(string uid)
		{
			SetCollection(uid, enable: true);
		}

		public void DisableCollection(string uid)
		{
			SetCollection(uid, enable: false);
		}

		public void AddCollection(IDungeonInteract followTarget)
		{
			string uId = followTarget.GetUId();
			DebugTool.Log(" ================= Add Collection :{0}", uId);
			if (_collections == null)
			{
				_collections = new Dictionary<string, CollectionPart>();
			}
			if (!_collections.ContainsKey(uId))
			{
				CollectionPart collectionPart = (CollectionPart)Object.Instantiate(_partAsset);
				string sprite = "ui_dungeon_event_loot";
				collectionPart.name = followTarget.GetName();
				collectionPart.transform.parent = base.transform;
				collectionPart.SetFollowTarget(followTarget.GetTransform());
				collectionPart.ChangeCollectionSprite(sprite);
				_collections.Add(uId, collectionPart);
			}
		}

		public void Release()
		{
			if (_collections == null)
			{
				return;
			}
			foreach (KeyValuePair<string, CollectionPart> collection in _collections)
			{
				GlobalFunc.DestroyAndGC(collection.Value.gameObject);
			}
			_collections.Clear();
			_collections = null;
		}

		public void ActiveAllCollection(bool active)
		{
			SetActive(active);
		}

		private void SetCollection(string uid, bool enable)
		{
			if (_collections != null && _collections.ContainsKey(uid))
			{
				CollectionPart collectionPart = _collections[uid];
				collectionPart.gameObject.SetGoActive(enable);
			}
		}
	}
}
