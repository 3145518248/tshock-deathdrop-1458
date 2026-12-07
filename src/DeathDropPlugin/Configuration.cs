using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using TShockAPI;

namespace DeathDrop;

public class Configuration
{
	public class Monster
	{
		[JsonProperty("生物id")]
		public int NPCID { get; set; }

		[JsonProperty("完全随机掉落")]
		public bool FullRandomDrops { get; set; }

		[JsonProperty("完全随机掉落排除物品ID")]
		public List<int> FullRandomExcludedItems { get; set; } = new List<int>();

		[JsonProperty("普通随机掉落物")]
		public List<int> CommonRandomDrops { get; set; } = new List<int>();

		[JsonProperty("随机掉落数量最小值")]
		public int RandomDropMinAmount { get; set; } = 1;

		[JsonProperty("随机掉落数量最大值")]
		public int RandomDropMaxAmount { get; set; } = 1;

		[JsonProperty("掉落概率")]
		public int DropChance { get; set; } = 100;
	}

	public static readonly string FilePath = Path.Combine(TShock.SavePath, "死亡掉落配置表.json");

	[JsonProperty("是否开启随机掉落")]
	public bool EnableRandomDrops { get; set; }

	[JsonProperty("完全随机掉落")]
	public bool FullRandomDrops { get; set; }

	[JsonProperty("完全随机掉落排除物品ID")]
	public List<int> FullRandomExcludedItems { get; set; } = new List<int>();

	[JsonProperty("普通随机掉落物")]
	public List<int> CommonRandomDrops { get; set; } = new List<int>();

	[JsonProperty("随机掉落概率")]
	public int RandomDropChance { get; set; } = 100;

	[JsonProperty("随机掉落数量最小值")]
	public int MinRandomDropAmount { get; set; } = 1;

	[JsonProperty("随机掉落数量最大值")]
	public int MaxRandomDropAmount { get; set; } = 1;

	[JsonProperty("是否开启自定义掉落")]
	public bool EnableCustomDrops { get; set; }

	[JsonProperty("自定义掉落设置")]
	public Monster[] DeathDropSet { get; set; } = new Monster[1] { new Monster() };

	public void Write(string path)
	{
		using FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Write);
		string json = JsonConvert.SerializeObject(this, Formatting.Indented);
		using StreamWriter writer = new StreamWriter(stream);
		writer.Write(json);
	}

	public static Configuration Read(string path)
	{
		if (!File.Exists(path))
		{
			return new Configuration();
		}
		using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		using StreamReader reader = new StreamReader(stream);
		return JsonConvert.DeserializeObject<Configuration>(reader.ReadToEnd());
	}
}