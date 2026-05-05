using LogicAPI.Server;
using PixLogicWorldUtils.Shared;

namespace PixLogicWorldUtils.Server
{
	public class PixLogicWorldUtilsServer : ServerMod
	{
		protected override void Initialize()
		{
			Logger.Info("[✔️] loaded PixLogicWorldUtilsServer");
			Migration.Initialize();
		}
	}
}
