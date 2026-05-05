using System;
using EccsLogicWorldAPI.Client.Hooks;
using EccsLogicWorldAPI.Shared;
using LogicAPI.Client;
using LogicAPI.Data;
using LogicWorld.Interfaces;
using PixLogicWorldUtils.Client;
using PixLogicWorldUtils.Client.Menus;
using PixLogicWorldUtils.Shared;

namespace PixLogicWorldUtils
{
	public class PixLogicWorldUtilsClient : ClientMod
	{
		public static object harmony;

		protected override void Initialize()
		{
			HarmonyApplyPatches();
			Logger.Info("[✔️] loaded PixLogicWorldUtils");
		}

		public void HarmonyApplyPatches()
		{
			try
			{
				harmony = HarmonyAtRuntime.getHarmonyInstance("PixLogicWorldUtils");
				HarmonyPatchDiagramState(harmony);
				HarmonyPatchCircuitBoardMaxSize(harmony);
			}
			catch (Exception e)
			{
				Logger.Error($"❌ Failed to apply Harmony patches: {e}");
			}
		}

		public void HarmonyPatchDiagramState(object harmony)
		{
			var diagramStateSelectorType = Type.GetType("LogicWorld.UI.Displays.DiagramStateSelector, LogicWorld.UI");
			NullChecker.check(diagramStateSelectorType,
				"⚠️ Could not find DiagramStateSelector type"
			);

			var originalMethod = diagramStateSelectorType
				.GetMethod("SetInputsReference", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
			NullChecker.check(originalMethod,
				"⚠️ Could not find DiagramStateSelector.SetInputsReference"
			);
			var prefixMethod = typeof(DiagramStateSelectorPatch)
				.GetMethod("SetInputsReferencePrefix", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
			NullChecker.check(originalMethod,
				"⚠️ Could not find DiagramStateSelectorPatch.SetInputsReferencePrefix"
			);
			HarmonyAtRuntime.patch(harmony, originalMethod, prefix: prefixMethod);
			Logger.Info("✔️ Patched DiagramStateSelector.SetInputsReference");
		}

		public void HarmonyPatchCircuitBoardMaxSize(object harmony)
		{
			var CircuitBoard = Type.GetType("LogicWorld.ClientCode.CircuitBoard, LogicWorld.ClientCode");
			NullChecker.check(CircuitBoard,
				"⚠️ Could not find CircuitBoard type"
			);
			var prefixMethod = typeof(CircuitBoard_MaxPatch)
				.GetMethod("PrefixMax", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
			NullChecker.check(prefixMethod,
				"⚠️ Could not find CircuitBoard_MaxPatch.PrefixMax"
			);
			var originalMethod = CircuitBoard
				.GetMethod("get_MaxX", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
			NullChecker.check(originalMethod,
				"⚠️ Could not find CircuitBoard.get_MaxX"
			);
			HarmonyAtRuntime.patch(harmony, originalMethod, prefix: prefixMethod);
			Logger.Info("✔️ Patched CircuitBoard.get_MaxX");

			originalMethod = CircuitBoard
				.GetMethod("get_MaxZ", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
			NullChecker.check(originalMethod,
				"⚠️ Could not find CircuitBoard.get_MaxZ"
			);
			HarmonyAtRuntime.patch(harmony, originalMethod, prefix: prefixMethod);
			Logger.Info("✔️ Patched CircuitBoard.get_MaxZ");
		}
	}
}
