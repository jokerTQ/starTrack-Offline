using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Complete
{
	public class UICompleteRating : MonoBehaviour
	{
		private string _rating;

		[SerializeField]
		private UISprite _SpriteBgRating;

		[SerializeField]
		private UIPlayTween _TweenBgRating;

		public string Rating
		{
			get
			{
				return _rating;
			}
			set
			{
				_rating = value;
				InitRating();
			}
		}

		public void PlayRating()
		{
			_SpriteBgRating.gameObject.SetActive(value: true);
			_TweenBgRating.Play(forward: true);
		}

		private void InitRating()
		{
			switch (_rating)
			{
			case "S":
				_SpriteBgRating.spriteName = "ui_dungeon_rating_stamp_s";
				break;
			case "A":
				_SpriteBgRating.spriteName = "ui_dungeon_rating_stamp_a";
				break;
			case "B":
				_SpriteBgRating.spriteName = "ui_dungeon_rating_stamp_b";
				break;
			case "C":
				_SpriteBgRating.spriteName = "ui_dungeon_rating_stamp_c";
				break;
			case "D":
				_SpriteBgRating.spriteName = "ui_dungeon_rating_stamp_d";
				break;
			default:
				Log.Error("Exceed 'S A B C D' range of Evaluation");
				break;
			}
			_SpriteBgRating.gameObject.SetActive(value: false);
		}
	}
}
