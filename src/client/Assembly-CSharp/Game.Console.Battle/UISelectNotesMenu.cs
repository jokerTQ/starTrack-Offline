using System;
using System.Collections.Generic;
using Game.Core.Extension;
using MovementEffects;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UISelectNotesMenu : MonoBehaviour
	{
		private abstract class NotesBase
		{
			public UINoteInfo NoteInfo { get; set; }

			public UIChooseBox ChooseBox { get; set; }

			public BattleConsoleData BCData { get; set; }

			public Action<Mode> OnModeSelect { get; set; }

			public abstract void Update();

			public abstract void NoteBtnClick(UINoteBtn btn);

			public abstract void NoteBtnHover(UINoteBtn btn, bool isOver);

			public abstract void OkClick();

			public void CancelClick()
			{
				OnModeSelect.SafeInvoke(Mode.Cancel);
			}
		}

		private class NoteSaver : NotesBase
		{
			public override void Update()
			{
				base.NoteInfo.UpdateInfo(base.BCData);
			}

			public override void NoteBtnClick(UINoteBtn btn)
			{
				if (base.BCData.Name == string.Empty)
				{
					base.NoteInfo.PlayNameNotify();
					return;
				}
				ChooseData chooseData = new ChooseData();
				chooseData.Text = ((!base.BCData.HasMementos(btn.Id)) ? UIStringDefine.Save : UIStringDefine.Override);
				chooseData.OnChoose = delegate
				{
					base.BCData.Save(btn.Id);
					btn.Refresh();
					OnSaveFinish();
				};
				ChooseData chooseData2 = new ChooseData();
				chooseData2.Text = UIStringDefine.Cancel;
				chooseData2.IsMask = true;
				chooseData2.OnChoose = base.ChooseBox.Hide;
				base.ChooseBox.Show(chooseData, chooseData2);
				Vector3 position = btn.transform.position;
				position.x = base.ChooseBox.StartPosition.x;
				base.ChooseBox.transform.position = position;
			}

			private void OnSaveFinish()
			{
				ChooseData chooseData = new ChooseData();
				chooseData.Text = UIStringDefine.Success;
				chooseData.IsMask = true;
				chooseData.OnChoose = DoOnChoosedSave;
				base.ChooseBox.Show(chooseData);
				base.ChooseBox.transform.position = Vector3.zero;
			}

			private void DoOnChoosedSave()
			{
				base.ChooseBox.Hide();
				CancelClick();
			}

			public override void NoteBtnHover(UINoteBtn btn, bool isOver)
			{
			}

			public override void OkClick()
			{
			}
		}

		private class NoteLoader : NotesBase
		{
			public override void Update()
			{
				base.NoteInfo.UpdateInfoByMemento(base.BCData, 0);
			}

			public override void NoteBtnClick(UINoteBtn btn)
			{
				ChooseData chooseData = new ChooseData();
				chooseData.Text = UIStringDefine.Load;
				chooseData.OnChoose = delegate
				{
					base.BCData.Load(btn.Id);
					OnLoadFinish();
				};
				ChooseData chooseData2 = new ChooseData();
				chooseData2.Text = UIStringDefine.Cancel;
				chooseData2.IsMask = true;
				chooseData2.OnChoose = base.ChooseBox.Hide;
				base.ChooseBox.Show(chooseData, chooseData2);
				Vector3 position = btn.transform.position;
				position.x = base.ChooseBox.StartPosition.x;
				base.ChooseBox.transform.position = position;
			}

			private void OnLoadFinish()
			{
				ChooseData chooseData = new ChooseData();
				chooseData.Text = UIStringDefine.Success;
				chooseData.IsMask = true;
				chooseData.OnChoose = DoOnChooseFinish;
				base.ChooseBox.Show(chooseData);
				base.ChooseBox.transform.position = Vector3.zero;
			}

			private void DoOnChooseFinish()
			{
				base.ChooseBox.Hide();
				OkClick();
			}

			public override void NoteBtnHover(UINoteBtn btn, bool isOver)
			{
				base.NoteInfo.UpdateInfoByMemento(base.BCData, btn.Id);
			}

			public override void OkClick()
			{
				base.OnModeSelect.SafeInvoke(Mode.Ok);
			}
		}

		[SerializeField]
		private UINoteInfo _noteInfo;

		[SerializeField]
		private UIChooseBox _chooseBox;

		[SerializeField]
		private UIButton _cancelBtn;

		private List<UINoteBtn> Btns;

		private NoteSaver Saver = new NoteSaver();

		private NoteLoader Loader = new NoteLoader();

		private bool _isSaver;

		private NotesBase CurrentNotes { get; set; }

		public bool IsSaver
		{
			get
			{
				return _isSaver;
			}
			set
			{
				_isSaver = value;
				CurrentNotes = ((!value) ? ((NotesBase)Loader) : ((NotesBase)Saver));
			}
		}

		public BattleConsoleData BCData { get; set; }

		public Action<Mode> OnModeSelect { get; set; }

		private void OnEnable()
		{
			if (Btns == null)
			{
				Timing.RunCoroutine(Init());
			}
			else
			{
				UpdateMenu();
			}
		}

		private IEnumerator<float> Init()
		{
			yield return Timing.WaitForOneFrame;
			Btns = new List<UINoteBtn>(GetComponentsInChildren<UINoteBtn>());
			for (int j = 0; j < Btns.Count; j++)
			{
				Btns[j].OnClickCb = OnNoteBtnClick;
				Btns[j].OnHoverCb = OnNoteBtnHover;
			}
			NotesBase[] notes = new NotesBase[2] { Saver, Loader };
			for (int i = 0; i < notes.Length; i++)
			{
				notes[i].BCData = BCData;
				notes[i].ChooseBox = _chooseBox;
				notes[i].NoteInfo = _noteInfo;
				notes[i].OnModeSelect = OnModeSelect;
			}
			EventDelegate.Add(_cancelBtn.onClick, OnCancelCb);
			UpdateMenu();
		}

		private void OnNoteBtnClick(UINoteBtn btn)
		{
			CurrentNotes.NoteBtnClick(btn);
		}

		private void OnNoteBtnHover(UINoteBtn btn, bool isOver)
		{
			CurrentNotes.NoteBtnHover(btn, isOver);
		}

		private void OnOkCb()
		{
			CurrentNotes.OkClick();
		}

		private void OnCancelCb()
		{
			CurrentNotes.CancelClick();
		}

		private void UpdateMenu()
		{
			CurrentNotes.Update();
			RefreshBtns();
		}

		private void RefreshBtns()
		{
			int num = 0;
			UINoteBtn uINoteBtn = null;
			for (int i = 0; i < Btns.Count; i++)
			{
				uINoteBtn = Btns[num];
				if (i < BCData.Mementos.Count)
				{
					if (!IsSaver && BCData.Mementos[i].JoinIds.Count < 1)
					{
						uINoteBtn.Disable();
					}
					else
					{
						uINoteBtn.Enable();
					}
					uINoteBtn.SetNote(BCData, i);
				}
				else
				{
					uINoteBtn.Disable();
				}
				num++;
			}
		}
	}
}
