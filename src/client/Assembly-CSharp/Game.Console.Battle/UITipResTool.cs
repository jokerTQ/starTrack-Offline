using System.Collections.Generic;
using Game.Design;
using Game.Res;
using Game.Res.Cutin;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UITipResTool : MonoBehaviour
	{
		private class Cmd
		{
			public UISprite Sprite { get; private set; }

			public int Id { get; private set; }

			public Cmd(UISprite uiSprite, int id)
			{
				Sprite = uiSprite;
				Id = id;
			}
		}

		private ResAgent _resAgent;

		private Queue<Cmd> _queue = new Queue<Cmd>();

		private ResAgent ResAgent
		{
			get
			{
				if (!_resAgent)
				{
					GameObject gameObject = new GameObject("BattleConsoleResAgent");
					_resAgent = gameObject.AddComponent<ResAgent>();
					_resAgent.ShowErrorMsgAndReturnInit = false;
				}
				return _resAgent;
			}
		}

		public void LoadAtlas(UISprite uiSprite, int battlePortraitID)
		{
			if (ResAgent.IsAgentExecuting)
			{
				_queue.Enqueue(new Cmd(uiSprite, battlePortraitID));
				return;
			}
			ResAgent.CallBack = delegate
			{
				uiSprite.atlas = ResAgent.GetObject<CutInRes>(ResType.CutIn, battlePortraitID).Atlas;
				uiSprite.spriteName = "icon";
				if (_queue.Count > 0)
				{
					Cmd cmd = _queue.Dequeue();
					LoadAtlas(cmd.Sprite, cmd.Id);
				}
			};
			ResAgent.ResetProgress();
			ResAgent.AddCommand(ResType.CutIn, battlePortraitID, new CutInResCmd(GetDesignAtlas(battlePortraitID)));
			ResAgent.ExecuteAllCmd(0f);
		}

		private void OnDisable()
		{
			_queue.Clear();
			if (ResAgent.IsAgentExecuting)
			{
				ResAgent.CallBack = ResAgent.ReleaseAllRes;
			}
			else
			{
				ResAgent.ReleaseAllRes();
			}
		}

		private static string GetDesignAtlas(int id)
		{
			return (!RTDesignUtil.SpriteForm.HasRow(id)) ? string.Empty : RTDesignUtil.SpriteForm.GetRow(id).Atlas;
		}
	}
}
