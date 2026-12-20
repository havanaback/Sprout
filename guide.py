import pymupdf as f
d=f.open()
p=d.new_page(width=595,height=842)
ink='#173B35';green='#087962'
def color(c):return f.utils.getColor(c) if not c.startswith('#') else tuple(int(c[i:i+2],16)/255 for i in (1,3,5))
def box(x,y,w,h,c):p.draw_rect((x,y,x+w,y+h),color=None,fill=color(c))
def t(x,y,s,n=11,b=False,c=ink):
 font='b' if b else 'r'
 p.insert_font(fontname=font,fontfile='C:/Windows/Fonts/msyh'+('bd' if b else '')+'.ttc')
 p.insert_text((x,y),s,fontname=font,fontsize=n,color=color(c))
def head(y,i,s):
 t(40,y,i,13,True,green);t(74,y,s,16,True)
def row(y,l,s):
 t(41,y,l,11,True,green);t(148,y,s)
box(0,0,595,138,'#E4F4EB')
t(40,38,'SPROUT    /    WINDOWS  x64',11,True,green)
t(40,82,'桌宠使用指南',30,True)
t(41,113,'单文件便携版     ·     9 款内置桌宠     ·     无需安装 Codex',11)
for x,y in [(468,58),(500,45),(516,45),(532,45),(500,61),(516,61),(484,77),(468,93),(452,61),(436,61),(452,77)]:box(x,y,16,16,green)
head(176,'01','首次运行')
t(41,201,'把 Sprout.exe 放进一个可写的专用文件夹，例如 D:\\Sprout，再双击运行。')
t(41,222,'默认显示小芽。右键点击宠物打开菜单，同时只能运行一只桌宠。')
row(249,'移动与缩放','按住鼠标左键拖动宠物，滚动滚轮调整大小。')
row(271,'切换与互动','右键选择「切换桌宠」或「播放动作」。可用动作因素材而异。')
t(41,293,'右键「设置提醒」可自填内容与分钟数。点「点击确认」重计时，点「不再提醒」停止。',10)
head(319,'02','下载与导入素材')
box(40,331,515,39,'#E4F4EB')
t(52,356,'打开 Pets Codex 素材库     https://petscodex.com/zh/',12,True,green)
p.insert_link(dict(kind=f.LINK_URI,**{"from":f.Rect(40,331,555,370)},uri='https://petscodex.com/zh/'))
t(41,392,'在素材库预览桌宠，打开详情页，找到「手动导入 ZIP」并点击「下载 ZIP」。')
t(41,414,'把 ZIP 直接拖到宠物身上，或右键选择「导入桌宠 ZIP…」。无需解压或运行命令。')
t(41,436,'包内同一目录需有 pet.json 和 spritesheet.webp，支持 1536×1872 或 1536×2288。',10)
t(41,458,'也可拖入 GIF 或 PNG。每种格式只保留最近一次导入的图片，原文件不受影响。')
head(502,'03','默认位置与迁移')
t(41,528,'没有固定安装路径。程序就在你存放 EXE 的位置，首次运行会在旁边创建 SproutData。')
row(555,'Pets','ZIP 导入的桌宠素材。内置桌宠已打包在 EXE 中。')
row(577,'Images','自定义 GIF 和 PNG 的本地副本。')
row(599,'Config','保存桌宠、位置和提醒。退出时不提醒，重启后补发已到期的提醒。')
t(41,626,'换电脑时先退出，再一起复制 Sprout.exe 和 SproutData。只发 EXE 可从默认设置开始。',10)
t(41,646,'右键勾选「开机自启动」后，登录 Windows 时自动运行。移动程序后请重新勾选。',10)
head(673,'04','彻底卸载')
t(41,700,'先取消「开机自启动」，再右键退出。如果要保留素材，先备份 SproutData。')
t(41,722,'删除 Sprout.exe 和同目录下的 SproutData，即可清除本版程序及其保存的数据。')
t(41,744,'另存的说明书、下载的 ZIP、原始图片及其他副本请按需单独删除，确认后清空回收站。',10)
box(40,774,515,1,'#C4DFD5')
t(41,800,'SPROUT    /    便携版使用说明',10,True,green)
t(474,800,'WINDOWS   01',10,True,green)
d.subset_fonts()
d.save('docs/guide.pdf',garbage=4,deflate=True)




