using Game.Design;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component
{
	[ExecuteInEditMode]
	[AddComponentMenu("UJComponent/interaction/UILabelString")]
	[RequireComponent(typeof(UILabel))]
	public class UILabelString : MonoBehaviour
	{
		private const string _SYSMSG_PATH = "Assets/Game/design2/pack/sysmsg.asset";

		[SerializeField]
		private int _stringID;

		private object[] _strArgs;

		private UILabel _label;

		private static R_DesignTextForm __stringTable;

		public UILabel Label
		{
			get
			{
				if (_label == null)
				{
					_label = base.gameObject.GetComponent<UILabel>();
					if (_label == null)
					{
						Log.Error("UILabel is null, uilabel string need UILabel.");
					}
				}
				return _label;
			}
		}

		public int StringID => _stringID;

		public static void ClearStaticRef()
		{
			__stringTable = null;
		}

		public void SetText(int id, params object[] args)
		{
			if (_stringID != id)
			{
				_stringID = id;
				_strArgs = ((args != null) ? args : new object[0]);
				if (!Application.isPlaying)
				{
					SetTextNotInPlaying();
				}
				else
				{
					SetTextInPlaying();
				}
			}
		}

		private void Awake()
		{
			_strArgs = new object[0];
			if (__stringTable == null && (bool)BR.GRTDesignMgr)
			{
				__stringTable = RTDesignUtil.TextForm;
			}
		}

		private void OnDestroy()
		{
			_strArgs = null;
		}

		private void SetTextNotInPlaying()
		{
			if (_label != null && __stringTable != null)
			{
				R_DesignTextRow row = __stringTable.GetRow(_stringID);
				_label.text = ((!row.IsAvailable()) ? string.Empty : string.Format(row.Text, _strArgs));
			}
		}

		private void SetTextInPlaying()
		{
			R_DesignTextRow row = __stringTable.GetRow(_stringID);
			Label.text = ((!row.IsAvailable()) ? string.Empty : string.Format(row.Text, _strArgs));
		}
	}
}
