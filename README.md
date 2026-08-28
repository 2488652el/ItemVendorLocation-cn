# ItemVendorLocation 物品兑换位置（简体中文汉化版）

> 本仓库是 [electr0sheep/ItemVendorLocation](https://github.com/electr0sheep/ItemVendorLocation) 的简体中文汉化分支，适配国服客户端（卫月）。
> 所有界面、聊天输出与提示文本均已汉化，物品名、商人名、商店名等游戏数据由国服客户端自动提供中文。

## 安装方法（卫月自定义插件仓库）

1. 打开卫月插件管理器设置（聊天栏输入 `/xlplugins` → 右上角齿轮「设置」）
2. 切换到「自定义插件仓库」选项卡，添加以下仓库地址并保存：

   ```
   https://raw.githubusercontent.com/2488652el/ItemVendorLocation-cn/main/pluginmaster.json
   ```

3. 在插件管理器中搜索 `Item Vendor Location` 并安装

仓库清单文件为 [pluginmaster.json](pluginmaster.json)，插件包通过 [Releases](https://github.com/2488652el/ItemVendorLocation-cn/releases) 分发。

## 功能介绍

为可从商人处购买的物品添加右键菜单，用于查找出售该物品的商人位置。
同时提供聊天指令搜索物品：
`/pvendor` 打开设置窗口
`/pvendor 青磷水车` 搜索名称中包含“青磷水车”的物品。搜索不区分大小写，结果最多显示 50 条。

插件通过以下方式提示物品是否可由商人出售：
1. 游戏本身会显示商店贩售价格，无需插件

![Alt text](/Images/GilVendor.png?raw=true "Item Sold for Gil")

2. 如果插件判断物品由国防联军商人出售，物品提示框中会显示对应国防联军的军票价格

![Alt text](/Images/GCVendor.png?raw=true "Item Sold for GC Seals")

3. 如果插件判断物品由其他商人出售，物品提示框中会显示为特殊商店

![Alt text](/Images//SpecialVendor.png?raw=true "Item Sold for other currency")

4. 如果没有任何商人出售该物品，商店贩售价格将显示为“无”

![Alt text](/Images/NoVendors.png?raw=true "Item not sold for any currency")

如果物品可由商人出售，物品的右键菜单中会新增一个选项。点击后，结果可以两种方式显示。

![Alt text](/Images/ContextMenu.png?raw=true "Item Context Menu")

1. 在插件窗口中显示所有出售该物品的商人列表

![Alt text](/Images/VendorLocations.png?raw=true "Vendor Locations")

2. 直接找到第一个商人，并将其坐标发送到游戏内聊天栏

![Alt text](/Images/ChatVendorLocation.png?raw=true "Vendor Location")

此外，还可以使用聊天指令，例如 `/pvendor 青铜追击者之锤`

# 贡献者
感谢所有为原版插件做出贡献的人（可在原仓库右侧查看）。

特别感谢 [Nuko](https://github.com/NukoOoOoOoO) 对插件近乎完全的重写。
他/她 rework 了整个插件，彻底移除了 Garland Tools 数据源。这项工作量巨大，
不胜感激！此外，Nuko 仍在持续维护并为插件添加新功能。非常感谢 Nuko！

# 汉化说明
- 汉化范围为插件全部用户可见文本（右键菜单、设置窗口、结果窗口、聊天输出、物品提示框等）。
- 汉化通过 [CheapLoc](https://github.com/kawaiiDango/CheapLoc) 接入，简体中文由 `ClientLanguage` 为 4（国服/卫月）时自动启用，其他语言客户端仍显示原有文本。
- 术语与国服客户端保持一致（如“商店贩售价格”“部队战绩”“收藏品交易”等）。
