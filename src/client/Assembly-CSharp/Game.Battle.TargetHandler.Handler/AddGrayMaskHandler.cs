using Game.Battle.Role.Doll;
using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Handler
{
	public class AddGrayMaskHandler : HandlerBase
	{
		public AddGrayMaskHandler(StateUserData userData)
			: base(userData)
		{
		}

		protected override void OnExcute(HandlerRequest request)
		{
			for (int i = 0; i < request.Answer.Unselectables.Count; i++)
			{
				request.Answer.Unselectables[i].Doll.AddMask(EnMask.BeGray);
			}
		}
	}
}
