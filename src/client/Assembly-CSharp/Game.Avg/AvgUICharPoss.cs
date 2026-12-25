using System.Collections.Generic;
using Game.Avg.Assets;
using UnityEngine;

namespace Game.Avg
{
	public class AvgUICharPoss : MonoBehaviour
	{
		public class AvgCharPosComparer : IEqualityComparer<AvgCharPos>
		{
			private static AvgCharPosComparer _inst;

			public static AvgCharPosComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new AvgCharPosComparer();
					}
					return _inst;
				}
			}

			public bool Equals(AvgCharPos x, AvgCharPos y)
			{
				return x == y;
			}

			public int GetHashCode(AvgCharPos x)
			{
				return (int)x;
			}
		}

		public GameObject posLeftAnchor;

		public GameObject posCenterAnchor;

		public GameObject posRightAnchor;

		private Dictionary<AvgCharPos, UISprite> _charPoss;

		private bool _initDone;

		private void OnEnable()
		{
			if (!_initDone)
			{
				Init();
			}
		}

		private void OnDestroy()
		{
			UnInit();
		}

		private void Init()
		{
			if (!_initDone)
			{
				_initDone = true;
				_charPoss = new Dictionary<AvgCharPos, UISprite>(AvgCharPosComparer.CommInst);
			}
		}

		private void UnInit()
		{
			if (_initDone)
			{
				_charPoss.Clear();
				_charPoss = null;
				ClearModel();
				_initDone = false;
			}
		}

		private void InitModel(AssetsLoadChar assetsChar, DialogueFrame df)
		{
			if (assetsChar == null)
			{
				return;
			}
			GameObject gameObject = assetsChar.GetAsset(df.character.charID, df.expression) as GameObject;
			if (gameObject == null)
			{
				return;
			}
			gameObject.SetGoActive(bActive: true);
			UISprite component = gameObject.GetComponent<UISprite>();
			component.color = Color.white;
			GameObject gameObject2 = component.transform.FindChild("face").gameObject;
			UISprite component2 = gameObject2.GetComponent<UISprite>();
			component2.color = Color.white;
			component2.spriteName = assetsChar.GetSpriteName(df.character.charID, df.expression);
			switch (df.charPos)
			{
			case AvgCharPos.Center:
				gameObject.transform.SetParent(posCenterAnchor.transform, worldPositionStays: false);
				if (posCenterAnchor.transform.childCount > 1)
				{
					for (int k = 0; k < posCenterAnchor.transform.childCount - 1; k++)
					{
						posCenterAnchor.transform.GetChild(k).gameObject.SetGoActive(bActive: false);
					}
				}
				if (!_charPoss.ContainsKey(AvgCharPos.Center))
				{
					_charPoss.Add(AvgCharPos.Center, component);
				}
				else
				{
					_charPoss[AvgCharPos.Center] = component;
				}
				break;
			case AvgCharPos.Left:
				gameObject.transform.SetParent(posLeftAnchor.transform, worldPositionStays: false);
				if (posLeftAnchor.transform.childCount > 1)
				{
					for (int j = 0; j < posLeftAnchor.transform.childCount - 1; j++)
					{
						ResetChar(posLeftAnchor.transform.GetChild(j).gameObject);
						posLeftAnchor.transform.GetChild(j).gameObject.SetGoActive(bActive: false);
					}
				}
				if (!_charPoss.ContainsKey(AvgCharPos.Left))
				{
					_charPoss.Add(AvgCharPos.Left, component);
				}
				else
				{
					_charPoss[AvgCharPos.Left] = component;
				}
				break;
			case AvgCharPos.Right:
				gameObject.transform.SetParent(posRightAnchor.transform, worldPositionStays: false);
				if (posRightAnchor.transform.childCount > 1)
				{
					for (int i = 0; i < posRightAnchor.transform.childCount - 1; i++)
					{
						ResetChar(posRightAnchor.transform.GetChild(i).gameObject);
						posRightAnchor.transform.GetChild(i).gameObject.SetGoActive(bActive: false);
					}
				}
				if (!_charPoss.ContainsKey(AvgCharPos.Right))
				{
					_charPoss.Add(AvgCharPos.Right, component);
				}
				else
				{
					_charPoss[AvgCharPos.Right] = component;
				}
				break;
			}
			if (df.template == AvgTemplate.Template1)
			{
				float roleScale = assetsChar.GetRoleScale(df.character.charID, df.expression);
				float xPosition = assetsChar.GetXPosition(df.character.charID, df.expression);
				if (xPosition != 0f)
				{
					if (df.charPos == AvgCharPos.Right)
					{
						posRightAnchor.transform.localPosition = new Vector3(0f + xPosition, 0f, 0f);
					}
					else
					{
						posLeftAnchor.transform.localPosition = new Vector3(0f - xPosition, 0f, 0f);
					}
				}
				else if (df.charPos == AvgCharPos.Right)
				{
					posRightAnchor.transform.localPosition = new Vector3(0f, 0f, 0f);
				}
				else
				{
					posLeftAnchor.transform.localPosition = new Vector3(0f, 0f, 0f);
				}
				if (df.character.mirror)
				{
					component.transform.localScale = new Vector3(roleScale * -1f, roleScale, 1f);
				}
				else
				{
					component.transform.localScale = new Vector3(roleScale, roleScale, 1f);
				}
			}
			else if (df.character.mirror)
			{
				component.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			else
			{
				component.transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}

		public void RestCharPos(AvgCharPos pos, int charID, bool isNoImage)
		{
			switch (pos)
			{
			case AvgCharPos.Center:
				if (_charPoss.ContainsKey(AvgCharPos.Right))
				{
					_charPoss.Remove(AvgCharPos.Right);
				}
				if (_charPoss.ContainsKey(AvgCharPos.Left))
				{
					_charPoss.Remove(AvgCharPos.Left);
				}
				break;
			case AvgCharPos.Left:
				if (_charPoss.ContainsKey(AvgCharPos.Left))
				{
					_charPoss[AvgCharPos.Left].color = Color.white;
					GameObject gameObject3 = _charPoss[AvgCharPos.Left].transform.FindChild("face").gameObject;
					UISprite component3 = gameObject3.GetComponent<UISprite>();
					component3.color = Color.white;
					if (isNoImage)
					{
						_charPoss[AvgCharPos.Left].gameObject.SetGoActive(bActive: false);
						_charPoss.Remove(AvgCharPos.Left);
					}
				}
				if (_charPoss.ContainsKey(AvgCharPos.Center))
				{
					_charPoss.Remove(AvgCharPos.Center);
				}
				if (_charPoss.ContainsKey(AvgCharPos.Right))
				{
					_charPoss[AvgCharPos.Right].color = Color.gray;
					GameObject gameObject4 = _charPoss[AvgCharPos.Right].transform.FindChild("face").gameObject;
					UISprite component4 = gameObject4.GetComponent<UISprite>();
					component4.color = Color.gray;
				}
				break;
			case AvgCharPos.Right:
				if (_charPoss.ContainsKey(AvgCharPos.Right))
				{
					_charPoss[AvgCharPos.Right].color = Color.white;
					GameObject gameObject = _charPoss[AvgCharPos.Right].transform.FindChild("face").gameObject;
					UISprite component = gameObject.GetComponent<UISprite>();
					component.color = Color.white;
					if (isNoImage)
					{
						_charPoss[AvgCharPos.Right].gameObject.SetGoActive(bActive: false);
						_charPoss.Remove(AvgCharPos.Right);
					}
				}
				if (_charPoss.ContainsKey(AvgCharPos.Center))
				{
					_charPoss.Remove(AvgCharPos.Center);
				}
				if (_charPoss.ContainsKey(AvgCharPos.Left))
				{
					_charPoss[AvgCharPos.Left].color = Color.gray;
					GameObject gameObject2 = _charPoss[AvgCharPos.Left].transform.FindChild("face").gameObject;
					UISprite component2 = gameObject2.GetComponent<UISprite>();
					component2.color = Color.gray;
				}
				break;
			default:
				if (_charPoss.ContainsKey(AvgCharPos.Center))
				{
					_charPoss.Remove(AvgCharPos.Center);
				}
				if (_charPoss.ContainsKey(AvgCharPos.Left))
				{
					_charPoss.Remove(AvgCharPos.Left);
				}
				if (_charPoss.ContainsKey(AvgCharPos.Right))
				{
					_charPoss.Remove(AvgCharPos.Right);
				}
				break;
			}
		}

		private void ResetChar(GameObject go)
		{
			UISprite component = go.GetComponent<UISprite>();
			GameObject gameObject = component.transform.FindChild("face").gameObject;
			UISprite component2 = gameObject.GetComponent<UISprite>();
			component.color = Color.white;
			component2.color = Color.white;
		}

		public void SetModel(AssetsLoadChar assetsChar, DialogueFrame df)
		{
			if (!_initDone)
			{
				Init();
			}
			RestCharPos(df.charPos, df.character.charID, isNoImage: false);
			if (df.charPos != 0)
			{
				InitModel(assetsChar, df);
			}
		}

		public void ClearModel()
		{
			if (!_initDone || _charPoss == null)
			{
				return;
			}
			if (_charPoss.ContainsKey(AvgCharPos.Center))
			{
				_charPoss.Remove(AvgCharPos.Center);
				if (posCenterAnchor.transform.childCount >= 1)
				{
					for (int i = 0; i < posCenterAnchor.transform.childCount; i++)
					{
						posCenterAnchor.transform.GetChild(i).GetComponent<UISprite>().color = Color.white;
						posCenterAnchor.transform.GetChild(i).FindChild("face").GetComponent<UISprite>()
							.color = Color.white;
						posCenterAnchor.transform.GetChild(i).gameObject.SetGoActive(bActive: false);
					}
				}
			}
			if (_charPoss.ContainsKey(AvgCharPos.Left))
			{
				_charPoss.Remove(AvgCharPos.Left);
				if (posLeftAnchor.transform.childCount >= 1)
				{
					for (int j = 0; j < posLeftAnchor.transform.childCount; j++)
					{
						posLeftAnchor.transform.GetChild(j).GetComponent<UISprite>().color = Color.white;
						posLeftAnchor.transform.GetChild(j).FindChild("face").GetComponent<UISprite>()
							.color = Color.white;
						posLeftAnchor.transform.GetChild(j).gameObject.SetGoActive(bActive: false);
					}
				}
			}
			if (!_charPoss.ContainsKey(AvgCharPos.Right))
			{
				return;
			}
			_charPoss.Remove(AvgCharPos.Right);
			if (posRightAnchor.transform.childCount >= 1)
			{
				for (int k = 0; k < posRightAnchor.transform.childCount; k++)
				{
					posRightAnchor.transform.GetChild(k).GetComponent<UISprite>().color = Color.white;
					posRightAnchor.transform.GetChild(k).FindChild("face").GetComponent<UISprite>()
						.color = Color.white;
					posRightAnchor.transform.GetChild(k).gameObject.SetGoActive(bActive: false);
				}
			}
		}
	}
}
