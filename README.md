<div align="center">

# Sprout · 桌面上的小伙伴

**自用整合版 1.8.0**　｜　Windows x64　｜　C# · WPF

[下载便携包](https://github.com/havanaback/Sprout/releases/latest/download/Sprout-Personal.zip)　 · 　[单文件 EXE](https://github.com/havanaback/Sprout/releases/latest/download/Sprout.exe)　 · 　[联系作者与侵权反馈](https://github.com/havanaback/Sprout/issues/new)

</div>

> [!IMPORTANT]
> 本自用整合版仅供个人学习、技术研究与非商业体验。未经相关权利人授权，不得将本整合包用于销售、付费分发、商业推广、捆绑收费或其他营利活动。已按独立许可证发布的代码和组件，仍按各自许可证使用。角色及第三方素材不因收录在本仓库而获得 MIT 授权。

## 初次见面

下载并完整解压便携包到可写文件夹，运行 **Sprout.exe**。全新配置默认显示奶龙。升级时先退出旧版，再替换程序并保留原来的 SproutData 文件夹。已有配置会恢复上次选择的伙伴。

| 我想…… | 操作 |
| --- | --- |
| 移动、缩放 | 左键拖动，滚轮调大小 |
| 换个伙伴 | 右键 → 切换桌宠。共 13 款，含奶龙、奶蛙·捧腹大笑、超级赛亚人悟空·像素版和柚柚 |
| 添加循环提醒 | 悬停后点铅笔，填写内容和分钟数，按回车保存。铃铛数字显示提醒总数 |
| 喂水、喂饭、摸摸 | 右键 → 陪伴桌宠。来回移动鼠标也可轻抚。主动撒娇和 160 句日常气泡可单独关闭 |
| 自定义桌宠 | 拖入 GIF、PNG 或兼容的 ZIP 包。ZIP 的同一目录需有 pet.json 和 spritesheet.webp |
| 查看说明 | 右键 → 使用说明，内含操作、隐私、卸载和反馈入口 |

每条提醒独立计时。比如 10:30 到点，10:38 点击确认，30 分钟后的下一次提醒就是 11:08。点击「不再提醒」只移除当前这一条。程序退出期间无法提醒。

## 本机数据与卸载

配置、提醒内容、亲密度和导入素材保存在程序旁的 SproutData 中。请勿把个人数据文件夹上传到公开仓库。开启液态玻璃时，程序会在内存中读取胶囊覆盖区域的背景用于折射渲染，可在右键菜单关闭。WebP 解码器会解包至本地运行。

「开机自启动」默认关闭，开启后在当前用户的启动文件夹创建快捷方式。卸载前先取消勾选并退出，备份需要的素材，再删除程序目录。程序未进行数字签名，请从本仓库发布页下载并核对 SHA-256。

## 从源码构建

使用 64 位 Windows、PowerShell 和带有 WPF 编译器的 .NET Framework 4.8。在项目根目录执行以下命令。

```powershell
.\build.ps1
.\build.ps1 -Test
```

程序输出到 bin/Sprout.exe。测试使用独立目录，检查默认选择、13 款桌宠加载和柚柚的 18 组动作。

## 素材与许可

- Sprout 开源代码适用 [MIT 许可证](LICENSE)。历史版本中已授予的许可不变。
- 柚柚为本项目制作的像素桌宠。部分素材来自 Codex 桌宠资源、[奶蛙项目](https://github.com/timerring/codex-pet-naiwa)、[PetsCodex 奶龙](https://github.com/mn8821236/petscodex/tree/main/cozy-nailoong) 和 [PetsCodex 悟空](https://github.com/mn8821236/petscodex/tree/main/cozy-goku-super-saiyan-pixel)。本项目与相关品牌及角色权利人无官方合作关系。第三方角色和素材的权利归各自权利人所有，未确认其公开再分发或商业授权。
- 液态玻璃交互参考 [Liquid Glass](https://github.com/bilalgursen/liquid-glass)，附[许可文本](vendor/LiquidGlass-LICENSE.txt)。内置 [Google WebP 1.6.0 解码工具](https://storage.googleapis.com/downloads.webmproject.org/releases/webp/libwebp-1.6.0-windows-x64.zip)，附[许可文本](vendor/WebP-LICENSE.txt)。

## 权利人联系与侵权处理

如您认为项目中的代码、图片、角色、名称或其他内容侵犯了您的合法权益，请通过 [GitHub Issues 联系作者](https://github.com/havanaback/Sprout/issues/new)，标题建议使用「权利反馈 + 涉及内容」。请提供具体文件或页面链接、权利依据及希望采取的措施，便于维护者核实并视情况更正、替换或移除。Issues 公开可见，请勿上传身份证件、私人联系方式或未公开的授权合同。
