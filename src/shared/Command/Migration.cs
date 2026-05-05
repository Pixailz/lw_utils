using JECS;
using LICC;
using System.Collections.Generic;
using System.Linq;
using System.IO;

using LogicWorld.SharedCode.Saving;
using LogicWorld.SharedCode.Saving.Data;



namespace PixLogicWorldUtils.Shared
{
	// migrate_rc t2 PixLogicWorldComponents.Decoder PixLogicWorldComponents.DecoderNew
	public static class Migration
	{
		private static readonly Dictionary<string, string> PendingReplacements =
			[];
		private static readonly string MigrationFilePath =
			Path.Combine(JecsUtilities.DefaultPath, "pix_lw_utils_migrate_rc.tsv");

		public static void Initialize()
		{
			LoadReplacementsFromDisk();
			SaveReader.PostParseSaveTransformers += ApplyReplacements;
		}

		[Command(
			"migrate_rc",
			Description = "Rename old components in save: migrate_rc <saveName> <from> <to>")
		]
		public static void MigrateRenameComponents(string saveName, string from, string to)
		{
			LConsole.WriteLine($"migrate_rc: {saveName} | {from} -> {to}");
			PendingReplacements[from] = to;
			Directory.CreateDirectory(Path.GetDirectoryName(MigrationFilePath));
			File.WriteAllLines(MigrationFilePath, PendingReplacements.Select(e => $"{e.Key}\t{e.Value}"));
		}

		private static void ApplyReplacements(SaveFileData data)
		{
			if (data.BaseInfo.SaveType != SaveType.World || PendingReplacements.Count == 0)
				return;

			var map = data.BaseInfo.ComponentIDsMap as IDictionary<ushort, string>;
			if (map == null)
				return;

			int renamedCount = 0;

			foreach (var id in map.Keys.ToList())
			{
				var oldType = map[id];
				if (PendingReplacements.TryGetValue(oldType, out var newType))
				{
					map[id] = newType;
					LConsole.WriteLine($"Renamed component ID {id}: '{oldType}' -> '{newType}'");
					renamedCount++;
				}
			}

			LConsole.WriteLine($"Applied {renamedCount} component rename(s)");
			PendingReplacements.Clear();
			try
			{
				File.Delete(MigrationFilePath);
			}
			catch (FileNotFoundException)
			{}
		}

		private static void LoadReplacementsFromDisk()
		{
			if (!File.Exists(MigrationFilePath))
				return;

			foreach (var line in File.ReadAllLines(MigrationFilePath))
			{
				if (string.IsNullOrWhiteSpace(line))
					continue;

				var parts = line.Split('\t');
				if (parts.Length == 2)
					PendingReplacements[parts[0]] = parts[1];
			}
		}
	}
}

/*
migrate_rc riscv_unpriv PixLogicUtils.Decoder PixLogicWorldComponents.Decoder
migrate_rc riscv_unpriv PixLogicUtils.DoubleReadRam PixLogicWorldComponents.DoubleReadRam

migrate_rc riscv_unpriv PixLogicUtils.HexDisplay PixLogicWorldComponents.HexDisplay
migrate_rc riscv_unpriv PixLogicUtils.MultiplexerFast1 PixLogicWorldComponents.MultiplexerFast1
migrate_rc riscv_unpriv PixLogicUtils.MultiplexerFast3 PixLogicWorldComponents.MultiplexerFast3
migrate_rc riscv_unpriv PixLogicUtils.MultiplexerFast4 PixLogicWorldComponents.MultiplexerFast4
migrate_rc riscv_unpriv PixLogicUtils.Pulser PixLogicWorldComponents.Pulser
migrate_rc riscv_unpriv PixLogicUtils.Register PixLogicWorldComponents.Register

*/