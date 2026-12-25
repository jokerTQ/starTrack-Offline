using System.Collections.Generic;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignStarPlateRow : IDesignRTRow
	{
		private int _slotName;

		private int _skillname;

		private int _skillNote;

		private int _roleGroup;

		private int _slotSkillGroup;

		private int _openSlotCostId;

		private BytesString _slotElement;

		private BytesString _activeSlot;

		private BytesString _activeSlotNoLine;

		private int _skillGroup;

		private int _level;

		private BytesString _switch_column1;

		private int _switch_method1;

		private int _switch_add1;

		private BytesString _switch_column2;

		private int _switch_method2;

		private int _switch_add2;

		private BytesString _switch_column3;

		private int _switch_method3;

		private int _switch_add3;

		private BytesString _switch_column4;

		private int _switch_method4;

		private int _switch_add4;

		private BytesString _switch_column5;

		private int _switch_method5;

		private int _switch_add5;

		private BytesString _switch_column6;

		private int _switch_method6;

		private int _switch_add6;

		private int _element1Need;

		private int _element2Need;

		private int _element3Need;

		private int _element4Need;

		private int _element5Need;

		private int _element6Need;

		private int _element7Need;

		private int _id;

		private Dictionary<int, SwitchData> _switchDataList;

		private List<int> _elementNeed;

		private bool _mbIsAvailable;

		public int SlotName => _slotName;

		public int SkillNote => _skillNote;

		public int RoleGroup => _roleGroup;

		public int SlotSkillGroup => _slotSkillGroup;

		public int OpenSlotCostId => _openSlotCostId;

		public string SlotElement => _slotElement.ToString();

		public string ActiveSlot => _activeSlot.ToString();

		public string ActiveSlotNoLine => _activeSlotNoLine.ToString();

		public int SkillGroup => _skillGroup;

		public int Level => _level;

		public int Id => _id;

		public int SkillName => _skillname;

		public Dictionary<int, SwitchData> SwitchDataList => _switchDataList;

		public List<int> ElementNeed => _elementNeed;

		public R_DesignStarPlateRow(byte[] aryBys, ref int iPos)
		{
			_slotName = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skillname = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skillNote = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_roleGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_slotSkillGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_openSlotCostId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_slotElement = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_activeSlot = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_activeSlotNoLine = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_skillGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_level = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_column1 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_switch_method1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_add1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_column2 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_switch_method2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_add2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_column3 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_switch_method3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_add3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_column4 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_switch_method4 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_add4 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_column5 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_switch_method5 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_add5 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_column6 = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_switch_method6 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switch_add6 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element1Need = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element2Need = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element3Need = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element4Need = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element5Need = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element6Need = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_element7Need = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_switchDataList = null;
			_elementNeed = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			_elementNeed = new List<int> { _element1Need, _element2Need, _element3Need, _element4Need, _element5Need, _element6Need, _element7Need };
			SwitchData switchData = new SwitchData();
			switchData.column = _switch_column1.ToString();
			switchData.method = _switch_method1;
			switchData.add = _switch_add1;
			SwitchData switchData2 = new SwitchData();
			switchData2.column = _switch_column2.ToString();
			switchData2.method = _switch_method2;
			switchData2.add = _switch_add2;
			SwitchData switchData3 = new SwitchData();
			switchData3.column = _switch_column3.ToString();
			switchData3.method = _switch_method3;
			switchData3.add = _switch_add3;
			SwitchData switchData4 = new SwitchData();
			switchData4.column = _switch_column4.ToString();
			switchData4.method = _switch_method4;
			switchData4.add = _switch_add4;
			SwitchData switchData5 = new SwitchData();
			switchData5.column = _switch_column5.ToString();
			switchData5.method = _switch_method5;
			switchData5.add = _switch_add5;
			SwitchData switchData6 = new SwitchData();
			switchData6.column = _switch_column6.ToString();
			switchData6.method = _switch_method6;
			switchData6.add = _switch_add6;
			_switchDataList = new Dictionary<int, SwitchData>();
			_switchDataList.Add(1, switchData);
			_switchDataList.Add(2, switchData2);
			_switchDataList.Add(3, switchData3);
			_switchDataList.Add(4, switchData4);
			_switchDataList.Add(5, switchData5);
			_switchDataList.Add(6, switchData6);
		}

		public void Dispose()
		{
		}
	}
}
