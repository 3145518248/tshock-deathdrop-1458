using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using Microsoft.Xna.Framework;
using TShockAPI;
using Terraria;
using TerrariaApi.Server;

namespace DdProbe;

[ApiVersion(2, 1)]
public class Probe : TerrariaPlugin
{
	public override string Name => "DdProbe";
	public override Version Version => new Version(1, 0, 0, 0);
	public override string Author => "test";
	public override string Description => "tests DeathDrop.NpcKilled handler";

	public Probe(Main game) : base(game) { }

	public override void Initialize()
	{
		ServerApi.Hooks.GamePostInitialize.Register(this, OnPostInit);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			ServerApi.Hooks.GamePostInitialize.Deregister(this, OnPostInit);
		}
		base.Dispose(disposing);
	}

	private void OnPostInit(EventArgs args)
	{
		Thread t = new Thread(Run)
		{
			IsBackground = true,
			Name = "ddprobe"
		};
		t.Start();
	}

	private void Run()
	{
		try
		{
			Thread.Sleep(4000);
			NPC npc = new NPC();
			npc.netID = 1;
			npc.position = new Vector2(200f, 200f);
			npc.life = 0;
			NpcKilledEventArgs e = new NpcKilledEventArgs();
			FieldInfo field = typeof(NpcKilledEventArgs).GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
				.FirstOrDefault(f => f.FieldType == typeof(NPC));
			if (field == null)
			{
				TShock.Log.ConsoleError("[DDProbe] FAIL no npc field");
				return;
			}
			field.SetValue(e, npc);
			ServerApi.Hooks.NpcKilled.Invoke(e);
			TShock.Log.ConsoleInfo("[DDProbe] invoke ok");
			Thread.Sleep(3000);
			int activeItems = Main.item.Count(i => i != null && i.active);
			TShock.Log.ConsoleInfo("[DDProbe] active items = " + activeItems);
			TShock.Log.ConsoleInfo(activeItems > 0 ? "[DDProbe] OK drops" : "[DDProbe] FAIL no drops");
		}
		catch (Exception ex)
		{
			TShock.Log.ConsoleError("[DDProbe] FAIL " + ex);
		}
	}
}
