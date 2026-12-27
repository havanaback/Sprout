<div align="center">

# Sprout　·　把桌宠养在电脑上

12 款桌宠陪你工作和休息。让小黑猫在桌上散步，或让熊猫坐在角落，等你专注结束。

<a href="https://github.com/havanaback/Sprout/blob/main/docs/Sprout-25s.mp4"><img src="docs/noodles.gif" width="31%" alt="奶龙吃面与奶蛙大笑"> <img src="docs/reminder.gif" width="31%" alt="Windows 实录，旧版演示，填写喝水提醒"> <img src="docs/laugh.gif" width="31%" alt="点击声波，奶蛙弹出日常气泡"></a>

### [▶ 打开 25 秒有声视频](https://github.com/havanaback/Sprout/blob/main/docs/Sprout-25s.mp4)　·　[下载 MP4](https://raw.githubusercontent.com/havanaback/Sprout/main/docs/Sprout-25s.mp4)

视频为旧版实录。新版请单击桌宠打开工具栏，点铅笔添加提醒，点声波听它说句话。

**[下载便携包 ZIP](https://github.com/havanaback/Sprout/releases/latest/download/Sprout-Personal.zip)**　 · 　[直接下载 EXE](https://github.com/havanaback/Sprout/releases/latest/download/Sprout.exe)　 · 　[版本记录](https://github.com/havanaback/Sprout/releases)

Windows x64　 · 　自用整合版 v2.2.4　 · 　12 款桌宠

</div>

> [!IMPORTANT]
> 本自用整合版仅供个人学习、技术研究与非商业体验。未经相关权利人授权，不得将本整合包用于销售、付费分发、商业推广、捆绑收费或其他营利活动。已按独立许可证发布的代码和组件，仍按各自许可证使用。角色及第三方素材不因收录在本仓库而获得 MIT 授权。

## v2.2.4 · 想让它散步，还是陪你坐一会儿？

**右键桌宠 → 桌面行走**。默认开启，取消勾选就会停在原地，日常动作和手动拖动照常可用。切换伙伴或重启后都会记住这个选择。

<p align="center"><img src="docs/companions.png" width="720" alt="从左至右依次为狮子、熊猫、波斯猫、杰克罗素梗和青蛙的动作预览"></p>

| 新变化 | 在桌面上试试 |
| --- | --- |
| 六只会移动的伙伴 | 右键选择「切换桌宠」。狮子、熊猫、波斯猫、杰克罗素梗会散步，青蛙跳着走。只有小黑猫保留了追逐的小黑球，还会伸懒腰、打盹。 |
| 亲密度条 | 鼠标移到桌宠上方查看，移开就隐藏。悬停时也会暂停行走。 |
| 更安静的陪伴 | 自动说话默认每 10 分钟一次。休息日和下班提示在 7 秒后收起。 |
| 更新与启动 | 首次运行默认开启开机自启动，右键可关闭。启动时及运行期间每 30 分钟检查 GitHub Releases，也可右键手动检查。 |

## 初次见面

下载并完整解压便携包到可写文件夹，运行 **Sprout.exe**。全新配置默认显示奶龙。升级时先退出旧版，再替换程序并保留原来的 SproutData 文件夹。已有配置会恢复上次选择的伙伴。

| 我想…… | 操作 |
| --- | --- |
| 移动、缩放 | 左键拖动，滚轮调大小 |
| 换个伙伴 | 右键 → 切换桌宠。共 12 款，含奶龙、奶蛙·捧腹大笑、超级赛亚人悟空·像素版 |
| 添加循环提醒 | 左键单击桌宠后点铅笔，填写内容和分钟数，按回车保存。铃铛数字显示提醒总数 |
| 日常互动 | 右键 → 陪伴桌宠。来回移动鼠标也可轻抚。主动撒娇和 120 句气泡（60 条土味情话、60 条网络热梗，轮完再重复，重启接续）可单独关闭 |
| 自定义桌宠 | 拖入 GIF、PNG 或兼容的 ZIP 包。ZIP 的同一目录需有 pet.json 和 spritesheet.webp |
| 查看说明 | 右键 → 使用说明，内含操作、隐私、卸载和反馈入口 |

每条提醒独立计时。比如 10:30 到点，10:38 点击确认，30 分钟后的下一次提醒就是 11:08。点击「不再提醒」只移除当前这一条。程序退出期间无法提醒。

## 右键菜单

| 菜单 | 用法 |
| --- | --- |
| 陪伴桌宠 | 查看水分、饱腹、心情、精力和亲密度。桌宠撒娇时可以直接在气泡上回应。 |
| 番茄专注 | 默认专注 25 分钟、休息 5 分钟。专注时暂停闲聊并保留循环提醒。 |
| 工资与下班倒计时 | 默认显示工作时间状态，按 09:00 到 18:00、双休计算。工资条与说话气泡优先显示在桌宠左右。填写月薪后分两行显示今日估算收入和下班倒计时，金额与时间加粗，每秒更新，按当月工作日和工时均摊，未计节假日与午休。 |

**Ctrl + Alt + H** 隐藏或恢复桌宠及附属窗口。隐藏时到期的提醒将在恢复后显示。快捷键被其他软件占用时不可用。


## 穿衣与带伞提醒

默认使用 [ipwho.is](https://ipwho.is/) 根据出口 IP 估算城市，向 [Open-Meteo](https://open-meteo.com/) 查询城市附近的气温和降雨预报。高温、低温或预计有雨时会弹出提醒，点「知道啦」才收起。使用代理时城市可能不准，可在右键 → 陪伴桌宠 → 穿衣与带伞提醒中纠正或关闭。

## 亲密度与成长

鼠标悬停在桌宠上时，头顶才显示亲密度，最高 1000。主动互动加 1，完成照顾任务或专注加 3。满值时比滚轮设定的基础大小大 40%。点「稍后」可推迟照顾任务。

## 本机数据与卸载

工资设置在本机以明文保存。配置、提醒内容、亲密度和导入素材保存在程序旁的 SproutData 中。请勿把个人数据文件夹上传到公开仓库。开启液态玻璃时，程序会在内存中读取胶囊覆盖区域的背景用于折射渲染，可在右键菜单关闭。WebP 解码器会解包至本地运行。

「开机自启动」默认开启，可右键取消，开启后在当前用户的启动文件夹创建快捷方式。卸载前先取消勾选并退出，备份需要的素材，再删除程序目录。此版本未进行数字签名。

## 从源码构建

使用 64 位 Windows、PowerShell 和带有 WPF 编译器的 .NET Framework 4.8。在项目根目录执行以下命令。

```powershell
.\build.ps1
.\build.ps1 -Test
```

程序输出到 bin/Sprout.exe。测试使用独立目录，检查默认选择、12 款桌宠加载和 120 条气泡轮播。

## 素材与许可

- Sprout 开源代码适用 [MIT 许可证](LICENSE)。历史版本中已授予的许可不变。
- 部分素材来自 Codex 桌宠资源、[奶蛙项目](https://github.com/timerring/codex-pet-naiwa)、[PetsCodex 奶龙](https://github.com/mn8821236/petscodex/tree/main/cozy-nailoong) 和 [PetsCodex 悟空](https://github.com/mn8821236/petscodex/tree/main/cozy-goku-super-saiyan-pixel)。本项目与相关品牌及角色权利人无官方合作关系。第三方角色和素材的权利归各自权利人所有，未确认其公开再分发或商业授权。
- 液态玻璃交互参考 [Liquid Glass](https://github.com/bilalgursen/liquid-glass)，附[许可文本](vendor/LiquidGlass-LICENSE.txt)。内置 [Google WebP 1.6.0 解码工具](https://storage.googleapis.com/downloads.webmproject.org/releases/webp/libwebp-1.6.0-windows-x64.zip)，附[许可文本](vendor/WebP-LICENSE.txt)。

## 权利人联系与侵权处理

如您认为项目中的代码、图片、角色、名称或其他内容侵犯了您的合法权益，请通过 [GitHub Issues 联系作者](https://github.com/havanaback/Sprout/issues/new)，标题建议使用「权利反馈 + 涉及内容」。请提供具体文件或页面链接、权利依据及希望采取的措施，便于维护者核实并视情况更正、替换或移除。Issues 公开可见，请勿上传身份证件、私人联系方式或未公开的授权合同。