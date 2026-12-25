using Game.Core.Common;

namespace Game.Core.Scene
{
	public sealed class SceneException : ExceptionBase
	{
		public SceneException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 1:
				return string.Format("loading panel still running, {0} ,loadin panel name: {1}, switch name: {2}", "please check your previous procedure is finished.", args[0], args[1]);
			case 2:
				return string.Format("loading panel is NULL, {0} ,loadin panel name: {1}", "please check you loaded these loadin panel.", args[0]);
			case 3:
				return string.Format("main scene previous procedure is running, {0} ,switching name: {1}", "please check you finished previous procedure.", args[0]);
			default:
				return string.Empty;
			}
		}
	}
}
