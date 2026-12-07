# DeathDrop — TShock 1.4.5.8 / 1.4.5.6 适配版

原插件 **DeathDrop v1.0.6**（怪物死亡随机掉落 + 按生物自定义掉落，作者：大豆子，肝帝熙恩更新优化）在 TShock 6.2.1（Terraria 1.4.5.8）里每次怪物死亡都会报：

```
System.MissingMethodException: Method not found:
'Int32 Terraria.Item.NewItem(Terraria.DataStructures.IEntitySource, Int32, Int32, Int32, Int32, Int32, Boolean, Int32, Boolean)'
```

本仓库是修好之后的源码 + 可直接用的 dll，两个版本通用：

| 环境 | 状态 |
| --- | --- |
| TShock 6.2.1.0 / Terraria 1.4.5.8 | ✅ 实测通过 |
| TShock 6.1.0 / Terraria 1.4.5.6 | ✅ 实测通过（同一个 dll） |

## 原因

原 dll 按 Terraria 1.4.4 编译，`Item.NewItem` 在 1.4.4 是 10 个参数（末位 `bool noGrabDelay`），
1.4.5.x 去掉了这个参数、并加了 `ownership / velocity / modifier` 可选参数，于是老调用在运行时找不到方法。
修复就是把两处掉落调用改成 9 参重载（到 `prefix` 为止）。详细对照见 [CHANGES.md](CHANGES.md)。

## 用法

1. 下载 `dist/DeathDrop.dll`（和 `dist/DeathDrop.pdb`，可选）放进服务器 `ServerPlugins/`。
2. 启动服务器，配置生成在 `tshock/死亡掉落配置表.json`，键名与旧版一致，旧配置可直接用。
3. `/reload` 重载配置。

依赖 TShock 6.x 自带的 `GetText`、`Newtonsoft.Json`、`OTAPI` 等，不需要额外装东西。

## 目录

- `src/DeathDropPlugin/` — 适配后的源码（.NET 9 类库）
- `dist/` — 编译好的 DeathDrop.dll / .pdb
- `tools/DdProbe/` — 测试用探针插件（构造 `NpcKilledEventArgs` 调用 `ServerApi.Hooks.NpcKilled.Invoke`，验证掉落不抛异常）
- `CHANGES.md` — 逐条改动与验证记录
- `build.sh` — 编译脚本

## 编译

```bash
TShockLibs=/path/to/libs dotnet build src/DeathDropPlugin/DeathDropPlugin.csproj -c Release
```

`TShockLibs` 里需要有对应 TShock 版本的 `TShockAPI.dll`、`TerrariaServer.dll`、`OTAPI.dll`、`Newtonsoft.Json.dll`、`GetText.dll`。

## 许可

原作者保留权利；本仓库仅提供 1.4.5.8 兼容性修复，二进制免费分发。
