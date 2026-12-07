using System;
using GetText;
using Localizer;
using Microsoft.Xna.Framework;
using TShockAPI;
using TShockAPI.Hooks;
using Terraria;
using TerrariaApi.Server;

namespace DeathDrop;

[ApiVersion(2, 1)]
public class DeathDrop : TerrariaPlugin
{
	public static readonly Random RandomGenerator = new Random();

	public static Configuration Config = null;

	public override string Author => "大豆子，肝帝熙恩更新优化";

	public override string Description => I18n.GetString((FormattableStringAdapter)"怪物死亡随机和自定义掉落物品");

	public override string Name => "DeathDrop";

	public override Version Version => new Version(1, 0, 6);

	public DeathDrop(Main game) : base(game)
	{
	}

	public override void Initialize()
	{
		GeneralHooks.ReloadEvent += ReloadConfig;
		ServerApi.Hooks.NpcKilled.Register(this, NPCDead);
		LoadConfig();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			GeneralHooks.ReloadEvent -= ReloadConfig;
			ServerApi.Hooks.NpcKilled.Deregister(this, NPCDead);
		}
		base.Dispose(disposing);
	}

	private static void LoadConfig()
	{
		Config = Configuration.Read(Configuration.FilePath);
		Config.Write(Configuration.FilePath);
	}

	private static void ReloadConfig(ReloadEventArgs args)
	{
		LoadConfig();
		args.Player?.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)"[死亡掉落] 重新加载配置完毕。"));
	}

	private void NPCDead(NpcKilledEventArgs args)
	{
		NPC npc = args.npc;
		if (npc == null || Config == null)
		{
			return;
		}

		int netID = npc.netID;
		Vector2 position = npc.position;
		TSPlayer killer = (npc.lastInteraction >= 0 && npc.lastInteraction != 255) ? TShock.Players[npc.lastInteraction] : null;

		if (Config.EnableRandomDrops)
		{
			int itemId = GetRandomItemIdFromGlobalConfig(Config);
			if (itemId != 0 && Candorp(Config.RandomDropChance))
			{
				Item item = TShock.Utils.GetItemById(itemId);
				if (item != null)
				{
					int stack = RandomGenerator.Next(Config.MinRandomDropAmount, Config.MaxRandomDropAmount + 1);
					int itemIndex = SpawnDrop(npc, position, item, stack);
					NotifyKiller(killer, itemIndex);
				}
			}
		}

		if (!Config.EnableCustomDrops || Config.DeathDropSet == null)
		{
			return;
		}

		foreach (Configuration.Monster monster in Config.DeathDropSet)
		{
			if (monster != null && monster.NPCID == netID && Candorp(monster.DropChance))
			{
				int itemId = GetRandomItemIdFromMonsterConfig(monster);
				if (itemId == 0)
				{
					continue;
				}
				Item item = TShock.Utils.GetItemById(itemId);
				if (item == null)
				{
					continue;
				}
				int stack = RandomGenerator.Next(monster.RandomDropMinAmount, monster.RandomDropMaxAmount + 1);
				int itemIndex = SpawnDrop(npc, position, item, stack);
				NotifyKiller(killer, itemIndex);
			}
		}
	}

	/// <summary>
	/// 1.4.5.x 的 Item.NewItem 去掉了 1.4.4 最后一个 bool 参数（noGrabDelay），
	/// 改成 (source, X, Y, Width, Height, type, stack, noBroadcast, prefix, ...)。
	/// 多传一个 bool 会导致运行时 MissingMethodException。
	/// </summary>
	private static int SpawnDrop(NPC npc, Vector2 position, Item item, int stack)
	{
		return Item.NewItem(null, (int)position.X, (int)position.Y, item.width, item.height, item.type, stack, noBroadcast: false, prefix: 0);
	}

	private static void NotifyKiller(TSPlayer player, int itemIndex)
	{
		if (player == null || itemIndex < 0)
		{
			return;
		}
		player.SendData(PacketTypes.ItemDrop, null, itemIndex, 0f, 0f, 0f, 0);
		player.SendData(PacketTypes.ItemOwner, null, itemIndex, 0f, 0f, 0f, 0);
		player.SendData(PacketTypes.UpdateItemDrop, null, itemIndex, 255f, 63f, 0f, 0);
	}

	private static int GetRandomItemIdFromGlobalConfig(Configuration config)
	{
		if (config.FullRandomDrops)
		{
			int itemId;
			do
			{
				itemId = RandomGenerator.Next(1, 5453);
			}
			while (config.FullRandomExcludedItems != null && config.FullRandomExcludedItems.Contains(itemId));
			return itemId;
		}
		if (config.CommonRandomDrops != null && config.CommonRandomDrops.Count > 0)
		{
			int index = RandomGenerator.Next(config.CommonRandomDrops.Count);
			return config.CommonRandomDrops[index];
		}
		return 0;
	}

	private static int GetRandomItemIdFromMonsterConfig(Configuration.Monster monster)
	{
		if (monster.FullRandomDrops)
		{
			int itemId = RandomGenerator.Next(1, 5453);
			while (monster.FullRandomExcludedItems != null && monster.FullRandomExcludedItems.Contains(itemId))
			{
				itemId = RandomGenerator.Next(1, 5453);
			}
			return itemId;
		}
		if (monster.CommonRandomDrops != null && monster.CommonRandomDrops.Count > 0)
		{
			int index = RandomGenerator.Next(monster.CommonRandomDrops.Count);
			return monster.CommonRandomDrops[index];
		}
		return 0;
	}

	private static bool Candorp(int probability)
	{
		return RandomGenerator.Next(100) <= probability;
	}
}