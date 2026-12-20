"""Generate the nine original Sprout animation sheets and README preview with Pillow."""
from PIL import Image, ImageDraw, ImageFont
import math
colors = ['8DE9AE','FFB5C6','FFC472','97CFFF','C8AEFF','FF9783','6CE3DA','FFE582','EEE8DA']
ink='#203248'
def sprite(i,r,j):
    art=Image.new('RGBA',(48,52))
    d=ImageDraw.Draw(art)
    c='#'+colors[i]
    t=math.pi*j/4
    y=round(2*math.cos(t))
    if r==4: y=-round(9*math.sin(t/2))
    if r==10: y=3
    x=1 if r==1 else -1 if r==2 else 0
    def oval(a,b,w,h,col=c,edge=ink):
        d.ellipse((a,b+y,a+w,b+y+h),fill=col,outline=edge,width=2)
    def line(points,col=ink,w=2):
        d.line([(a,b+y) for a,b in points],fill=col,width=w)
    step=round(3*math.sin(t*2)) if r in (1,2,8) else 0
    oval(11,39+step,10,6)
    oval(26,39-step,10,6)
    if i in (1,8):
        for a in (13,26):
            oval(a,6,8,22)
            oval(a+3,10,2,11,'#F795A0',None)
    elif i in (2,4):
        for a in (9,27):
            pts=[(a,24),(a+2,9),(a+12,18)]
            d.polygon([(u,v+y) for u,v in pts],c,ink,width=2)
    elif i in (3,5):
        for a in (8,27): oval(a,12,12,12)
    elif i==6:
        for a in (10,25):
            oval(a,10,12,13)
            oval(a+5,14,3,5,ink,None)
    else:
        k=round(math.sin(t)*2)
        line([(24,18),(24+k,10)])
        oval(12+k,7,12,7,'#5BCD83')
        oval(23+k,4,12,8,'#9CE456')
    oval(7,16,33,27)
    oval(13,22,21,16,'#FFFAE8',None)
    for a in (16,28):
        a+=x*2
        if r==10 or (j==6 and r==0) or r==8: line([(a,29),(a+2,28),(a+4,29)])
        else:
            oval(a,26,3,5,ink,None)
            d.point((a+1,27+y),'white')
        oval(a-2,32,5,1,'#FF9292',None)
    if r in (4,5,8): oval(21,31,5,5,ink,None)
    else: line([(21,31),(23,33),(26,31)])
    lift=round(5*math.sin(t)) if r in (3,5,8) else 0
    oval(4,32+step,7,7)
    oval(36,23+lift if r in (3,5,8) else 32-step,7,7)
    if r==7:
        d.rectangle((13,34+y,34,44+y),'#7898B0',ink,2)
        oval(22,37,3,3,'white',None)
    if r==9: art=art.rotate(-45*j,resample=Image.Resampling.NEAREST,center=(24,27))
    if r==6: art=art.rotate(round(math.sin(t)*8),center=(24,30))
    return art

if __name__=='__main__':
    for i in range(9):
        page=Image.new('RGBA',(1536,2288))
        for r in range(11):
            for j in range(8):
                page.paste(sprite(i,r,j).resize((192,208),0),(192*j,208*r))
        page.save('assets/p%d.png'%i)
    frames=[]
    for j in range(32):
        b=Image.new('RGB',(960,262),'#112D35')
        d=ImageDraw.Draw(b)
        for i in range(9):
            frame=sprite(i,[0,3,4,8][(i+j//8)%4],j%8).resize((96,104),0)
            b.paste(frame,(16+i*104,118),frame)
        d.text((480,58),'S P R O U T',font=ImageFont.load_default(54),fill='#AFF4BE',anchor='mm')
        d.text((480,102),'A tiny companion for your Windows desktop',font=ImageFont.load_default(20),fill='#F6EECF',anchor='mm')
        frames.append(b)
    frames[0].save('docs/preview.gif',save_all=True,append_images=frames[1:],duration=140,loop=0)
