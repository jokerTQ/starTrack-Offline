using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.Production.Detail
{
	public class UIReciprStackHandler : MonoBehaviour
	{
		[SerializeField]
		private UILabel valueLabel;

		[SerializeField]
		private UIButton addButton;

		[SerializeField]
		private UIButton decreaseButton;

		[SerializeField]
		private UILabel apRequireLabel;

		private R_DesignCabinRecipeRow designCabinRecipeRow;

		private int curRecipeNum;

		private int curStackNum;

		private int perStackRecipeNum;

		public int CurRecipeNum => curRecipeNum;

		public int CurStackNum => curStackNum;

		public void Init()
		{
			AddAddStackCB(CbOnClickAddBtn);
			AddDecreaseStackCB(CbObClickDecreaseBtn);
		}

		public void SetValue(R_DesignCabinRecipeRow designCabinRecipeRow)
		{
			this.designCabinRecipeRow = designCabinRecipeRow;
			curRecipeNum = (perStackRecipeNum = designCabinRecipeRow.RecipeStack);
			curStackNum = 1;
			valueLabel.text = $"{curStackNum} x{perStackRecipeNum}";
			bool bActive = designCabinRecipeRow.RecipeStackMax > 1;
			addButton.gameObject.SetGoActive(bActive);
			decreaseButton.gameObject.SetGoActive(bActive);
		}

		public void AddAddStackCB(EventDelegate.Callback callback)
		{
			EventDelegate.Add(addButton.onClick, callback);
		}

		public void AddDecreaseStackCB(EventDelegate.Callback callback)
		{
			EventDelegate.Add(decreaseButton.onClick, callback);
		}

		private void CbOnClickAddBtn()
		{
			if (curRecipeNum < designCabinRecipeRow.RecipeStackMax * perStackRecipeNum)
			{
				curRecipeNum += perStackRecipeNum;
				curStackNum++;
				valueLabel.text = $"{curStackNum} x{perStackRecipeNum}";
			}
		}

		private void CbObClickDecreaseBtn()
		{
			if (curRecipeNum > perStackRecipeNum)
			{
				curRecipeNum -= perStackRecipeNum;
				curStackNum--;
				valueLabel.text = $"{curStackNum} x{perStackRecipeNum}";
			}
		}
	}
}
