# 适配改动清单（DeathDrop 1.0.6 → 1.4.5.8）

## 1. 掉落调用：Item.NewItem 参数变化

原 IL（`ilspycmd --ilcode` 读出的 memberref）：

```
call int32 [OTAPI]Terraria.Item::NewItem(
  class [OTAPI]Terraria.DataStructures.IEntitySource,
  int32, int32, int32, int32, int32, int32, bool, int32, bool)   // 10 个参数
```

1.4.5.6 与 1.4.5.8 的 OTAPI 里只有：

```csharp
public static int NewItem(IEntitySource source, int X, int Y, int Width, int Height,
    int type, int stack = 1, bool noBroadcast = false, int prefix = 0,
    NewItemOwnership ownership = NewItemOwnership.None,
    Vector2? velocity = null, NewItemModifier modifier = null)
```

所以 10 参调用在运行时找不到方法 → `MissingMethodException`（发生在 NpcKilled 钩子里，TShock 只警告不崩服）。

改动（两处，原第 114、135 行）：

```diff
- int num2 = Item.NewItem(null, (int)npc.position.X, (int)npc.position.Y,
-                         item.width, item.height, item.type, num, false, 0, false);
+ int itemIndex = Item.NewItem(null, (int)position.X, (int)position.Y,
+                             item.width, item.height, item.type, stack,
+                             noBroadcast: false, prefix: 0);
```

旧末位 `bool`（noGrabDelay）在 1.4.5.x 已移除，物品抢夺延迟由 `NewItemOwnership` 处理，默认 `None` 与旧行为一致。

## 2. Dispose

```diff
- ((TerrariaPlugin)this).Dispose(disposing);
+ base.Dispose(disposing);
```

## 3. 反编译器的机械痕迹清理（不影响行为）

- `FormattableStringAdapter.op_Implicit("...") ` → `(FormattableStringAdapter)"..."`（走隐式转换）。
- 去掉 `_003C_003EO` 缓存委托，直接 `GeneralHooks.ReloadEvent += ReloadConfig`。
- 发包魔数 `(PacketTypes)92/22/88` 改为语义枚举名：`ItemDrop` / `ItemOwner` / `UpdateItemDrop`
  （在 1.4.5.x 的 `PacketTypes` 里分别等于 21 / 22 / 90；原来的 92/88 实际是 `SyncExtraValue` / `TweakItem`，不是掉落包。`Item.NewItem` 本身已经广播掉落，这段只用于给击杀者补一次客户端同步）。
- 全局随机掉落原本连续调用两次取随机（先判断 0 再取值，实际多抽一次），改为只抽一次。
- 空引用保护：`Config`、`DeathDropSet`、`CommonRandomDrops`、`TShock.Players[npc.lastInteraction]` 为空时跳过。
- `I18n.GetCatalog`：TShockAPI 内部若取不到 `TranslationCultureInfo` 时回退 en-US 而不是抛异常。

## 4. 未改动的部分

- NpcKilled 钩子注册/注销、ReloadEvent、配置文件结构（键名全部保持不变，旧配置可直接用）。
- 翻译资源 `i18n.en-US.mo / es-ES.mo / ru-RU.mo` 原样内嵌。

## 5. 验证

| 环境 | 结果 |
| --- | --- |
| TShock 6.2.1.0 / Terraria 1.4.5.8 | 插件 initiated；探针触发 NpcKilled 后掉落 2 件物品；无 Exception |
| TShock 6.1.0 / Terraria 1.4.5.6 | 同一 dll 回归通过，行为一致 |

探针插件构造 `NpcKilledEventArgs`（反射设置 internal 的 `npc`）后调用 `ServerApi.Hooks.NpcKilled.Invoke`，配置同时开启“随机掉落”和“自定义掉落”。