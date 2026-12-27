"""Render LastBlip's shortcut and the measured interval from the example replay.

blender -b --factory-startup -t 8 -P tools/cover.py -- light [mobile] [preview]
Use dark for the second palette. Add pad for the demo page or use dark social for Open Graph. Preview writes to build/ only.
"""
import math
import re
import sys
from math import cos, pi, radians, sin
from pathlib import Path

import bpy as b
from mathutils import Vector

args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
if not b.app.background or not args or args[0] not in ('light', 'dark'):
    raise SystemExit('Run in Blender background mode with light or dark.')
dark = args[0] == 'dark'
mobile = 'mobile' in args
preview = 'preview' in args
social = 'social' in args
standalone = 'pad' in args
if sum((standalone, mobile, social)) > 1 or set(args[1:]) - {'mobile', 'social', 'pad', 'preview'}:
    raise SystemExit('Choose one of mobile, social, pad or the default desktop layout.')
root = Path(__file__).resolve().parent.parent
stem = ('keys-mobile-' if mobile else 'keys-') + args[0]
width = (540 if preview else 1080) if mobile else (1000 if preview else 2160)
if social:
    width = 800 if preview else 1280
    stem = 'lastblip'
if standalone:
    width = 528 if preview else 1056
    stem = 'pad-' + args[0]
ratio = 1.76 if standalone else (2 if social else (1.48 if mobile else 3))
spp = 10 if preview else 56
b.ops.wm.read_factory_settings(use_empty=True)
scene=b.context.scene
scene.render.engine='CYCLES'
scene.cycles.samples=spp
scene.cycles.use_denoising=True
scene.cycles.max_bounces=7
scene.cycles.transmission_bounces=5
scene.cycles.diffuse_bounces=3
scene.cycles.sample_clamp_indirect=3.8
scene.render.resolution_x=width
scene.render.resolution_y=round(width/ratio)
scene.render.resolution_percentage=100
scene.render.film_transparent=not social
scene.render.image_settings.file_format='PNG' if social else 'WEBP'
scene.render.image_settings.color_mode='RGB' if social else 'RGBA'
scene.render.image_settings.color_depth='8'
scene.render.image_settings.quality=95
scene.render.filepath = str((root / ('build' if preview else 'docs/images')) / (stem + ('.png' if social else '.webp')))
scene.view_settings.view_transform='Standard'
scene.view_settings.look='None'
scene.view_settings.exposure = -1.15
def col(rgb):
    f=lambda a: ((a/255+.055)/1.055)**2.4 if a>10 else a/255/12.92
    return tuple(f(int(rgb[i:i+2],16)) for i in range(0,6,2))
def material(name,rgb,met=0,rough=.25,trans=0,coat=.15,emit=0):
    m=b.data.materials.new(name)
    sh=m.node_tree.nodes.get('Principled BSDF')
    for k,v in [('Base Color',(*col(rgb),1)),('Metallic',met),('Roughness',rough),('Transmission Weight',trans),('Coat Weight',coat),('Coat Roughness',.135),('Emission Color',(*col(rgb),1)),('Emission Strength',emit)]:
        sh.inputs[k].default_value=v
    return m
def paint(o,m,bevel=0):
    o.data.materials.append(m)
    if bevel:
        for f in o.data.polygons:f.use_smooth=True
        mod=o.modifiers.new('soft edge','BEVEL')
        mod.width=bevel
        mod.segments=6
        mod.harden_normals=True
        o.modifiers.new('weighted','WEIGHTED_NORMAL')
    return o
def poly(name,verts,h,loc,rot,m,bevel=.015):
    n=len(verts)
    points=[(x,y,z) for z in [-h/2,h/2] for x,y in verts]
    fs=[tuple(reversed(range(n))),tuple(range(n,n*2))]
    fs.extend((i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n))
    mesh=b.data.meshes.new(name)
    mesh.from_pydata(points,[],fs)
    mesh.update()
    o=b.data.objects.new(name,mesh)
    b.context.collection.objects.link(o)
    o.location=loc
    o.rotation_euler=rot
    return paint(o,m,bevel)
def rnd(name,x,y,z,w,h,d,r,m,bevel=.018,rot=(0,0,0)):
    pts=[]
    for i in range(4):
        a=i*pi/2
        cx=(1 if i in [0,3] else -1)*(w/2-r)
        cy=(1 if i<2 else -1)*(h/2-r)
        for j in range(12):
            t=a+pi/2*j/11
            pts.append((cx+r*cos(t),cy+r*sin(t)))
    return poly(name,pts,d,(x,y,z),rot,m,bevel)
def light(loc,dim,power,rgb,target=(2,0,0),sy=None):
    d=b.data.lights.new('Softbox','AREA')
    d.energy=power
    d.color=col(rgb)
    d.shape='RECTANGLE'
    d.size=dim
    d.size_y=sy if sy else dim
    d.use_shadow=True
    o=b.data.objects.new('Softbox',d)
    b.context.collection.objects.link(o)
    o.location=loc
    o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler()
def attach(o,parent):
    o.parent=parent
    return o
world=b.data.worlds.new("Blue hour" if dark else "Day")
scene.world=world
bg=world.node_tree.nodes.get('Background')
bg.inputs[0].default_value=(*col('859CC5' if dark else 'EBF2FF'),1)
bg.inputs[1].default_value=.38 if dark else .84
cam=b.data.cameras.new("Orthographic")
cam.type='ORTHO'
cam.ortho_scale=10.8 if mobile else 16
cam.clip_end=120
camera=b.data.objects.new('Camera',cam)
camera.location=(0,0,20)
b.context.collection.objects.link(camera)
scene.camera=camera

wave=[(-1.15,0),(-.66,0),(-.29,.878),(.16,-.83),(.536,.29),(.78,0),(1.103,0)]
def outline(line,half):
    points=[Vector(v) for v in line]
    edges=[(t-s).normalized() for s,t in zip(points,points[1:])]
    norms=[Vector((e.y,-e.x)) for e in edges]
    side=[]
    def arc(o,start,sweep):
        arg=math.atan2(start.y,start.x)
        for j in range(17):
            a=arg+sweep*(j/16)
            side.append(o+Vector((cos(a),sin(a)))*half)
    arc(points[0],-norms[0],pi)
    for i in range(1,len(points)-1):
        previous,nxt=norms[i-1],norms[i]
        angle=math.atan2(previous.x*nxt.y-previous.y*nxt.x,previous.dot(nxt))
        if angle>0:arc(points[i],previous,angle)
        else:side.append(points[i]+(previous+nxt)*half/(1+previous.dot(nxt)))
    return side

def ink(hex):
    v=b.data.materials.new('Letterpress')
    g=v.node_tree
    g.nodes.clear()
    wall=g.nodes.new('ShaderNodeOutputMaterial')
    emit=g.nodes.new('ShaderNodeEmission')
    emit.inputs['Color'].default_value=(*col(hex),1)
    emit.inputs['Strength'].default_value=2**(-scene.view_settings.exposure)
    g.links.new(emit.outputs[0],wall.inputs['Surface'])
    return v
def facepath(path,pigment,scale,x,y):
    d=b.data.curves.new('LastBlip lettering',type='CURVE')
    d.dimensions='2D'
    d.fill_mode='BOTH'
    d.resolution_u=12
    paths=[]
    points=[]
    toks=iter(re.findall('[MCLZ]|-?[0-9.]+',path))
    def xy():return Vector((float(next(toks)),float(next(toks))))
    for token in toks:
        if token=='M':points=[xy()]
        if token=='L':points.append(xy())
        if token=='C':
            a,u,v,z=points[-1],xy(),xy(),xy()
            for i in range(1,19):
                t=i/18
                points.append((1-t)**3*a+3*(1-t)**2*t*u+3*(1-t)*t**2*v+t**3*z)
        if token=='Z':
            if points[0]==points[-1]:points.pop()
            paths.append(points)
    for pts in paths:
        s=d.splines.new('POLY')
        s.points.add(len(pts)-1)
        for (px,py),p in zip(pts,s.points):p.co=(px*scale,-py*scale,0,1)
        s.use_cyclic_u=True
    o=b.data.objects.new('Wordmark',d)
    b.context.collection.objects.link(o)
    o.location=(x,y,4.0)
    o.visible_shadow=o.visible_diffuse=o.visible_glossy=o.visible_transmission=False
    paint(o,pigment)
# Drawn at a 100 unit cap height. Pulse-shaped cuts echo the desktop mark.
lettering="""
M0 0 L22 0 L22 80 L61 80 L55 100 L0 100 Z
M65 64 C65 41 79 25 99 25 C109 25 117 29 122 36 L122 27 L142 27 L142 100 L122 100 L122 91 C117 98 109 102 99 102 C79 102 65 86 65 64 Z
M86 63 C86 75 93 83 104 83 C115 83 122 75 122 63 C122 52 115 44 104 44 C94 44 86 52 86 63 Z
M148 88 L161 75 C167 82 174 85 183 85 C190 85 194 83 194 79 C194 74 188 73 178 70 C165 67 153 63 153 48 C153 34 165 25 183 25 C195 25 205 29 213 37 L201 50 C196 45 190 42 182 42 C176 42 173 44 173 48 C173 52 179 54 188 56 C202 59 214 64 214 78 C214 93 202 102 183 102 C168 102 156 97 148 88 Z
M217 27 L228 27 L228 8 L249 2 L249 27 L267 27 L267 45 L249 45 L249 73 C249 80 252 83 259 83 C262 83 265 82 267 81 L267 99 C264 101 259 102 253 102 C236 102 228 94 228 76 L228 45 L217 45 Z
M278 0 L319 0 C339 0 351 11 351 27 C351 37 346 44 338 48 C349 51 356 60 356 72 C356 89 343 100 322 100 L278 100 Z
M300 18 L300 40 L318 40 C326 40 330 36 330 29 C330 22 325 18 318 18 Z
M300 58 L300 82 L320 82 C329 82 334 78 334 70 C334 63 329 58 320 58 Z
M366 -4 L387 -4 L387 100 L366 100 Z
M401 27 L422 27 L422 100 L401 100 Z
M436 27 L456 27 L456 36 C461 29 469 25 479 25 C499 25 513 41 513 64 C513 86 499 102 479 102 C469 102 462 98 457 92 L457 124 L436 130 Z
M456 63 C456 75 463 83 474 83 C485 83 492 75 492 63 C492 52 484 44 474 44 C463 44 456 52 456 63 Z
"""
dot="M399 5 C399 -2 404 -7 411.5 -7 C419 -7 424 -2 424 5 C424 12 419 17 411.5 17 C404 17 399 12 399 5 Z"


# A low-profile, three-key macro pad. Rounded rings form the change in
# section between its support skirt, chamfered sides and crown.
def ring_mesh(name, rings, mat, parent, center=(0,0,0)):
    vertices, faces = [], []
    segments = 16
    n = segments * 4
    for level, (w, h, r, z) in enumerate(rings):
        for corner in range(4):
            cx = (w/2-r) * (1 if corner in (0,3) else -1)
            cy = (h/2-r) * (1 if corner < 2 else -1)
            for k in range(segments):
                a = (corner + k/(segments-1)) * pi/2
                vertices.append((cx+r*cos(a), cy+r*sin(a), z))
        if level == 0:
            faces.append(tuple(reversed(range(n))))
        else:
            base = (level - 1) * n
            for k in range(n):
                i, j = base+k, base+(k+1)%n
                faces.append((i, j, j+n, i+n))
    faces.append(tuple(range(len(vertices)-n,len(vertices))))
    mesh = b.data.meshes.new(name)
    mesh.from_pydata(vertices, [], faces)
    mesh.update()
    for f in mesh.polygons:
        f.use_smooth = f.index not in (0, len(faces)-1)
    obj = b.data.objects.new(name, mesh)
    b.context.collection.objects.link(obj)
    obj.location = center
    return attach(paint(obj, mat), parent)


def texture(m, scale, strength, distance):
    g = m.node_tree
    noise = g.nodes.new('ShaderNodeTexNoise')
    noise.inputs['Scale'].default_value = scale
    noise.inputs['Detail'].default_value = 2
    coord = g.nodes.new('ShaderNodeTexCoord')
    bump = g.nodes.new('ShaderNodeBump')
    bump.inputs['Strength'].default_value = strength
    bump.inputs['Distance'].default_value = distance
    g.links.new(coord.outputs['Object'], noise.inputs['Vector'])
    g.links.new(noise.outputs['Fac'], bump.inputs['Height'])
    g.links.new(bump.outputs['Normal'], g.nodes['Principled BSDF'].inputs['Normal'])
    return m


def font(name):
    f = Path('C:/Windows/Fonts', name + '.ttf')
    if not f.is_file():
        raise FileNotFoundError(f'Render on Windows with {f.name} installed.')
    return b.data.fonts.load(str(f))


def legend(text, x, y, z, height, face, m, parent=None):
    c = b.data.curves.new(text,'FONT')
    c.font = face
    c.body = text
    c.resolution_u = 24
    o = b.data.objects.new(text,c)
    b.context.collection.objects.link(o)
    b.context.view_layer.update()
    bounds = [Vector(v) for v in o.bound_box]
    factor = height / o.dimensions.y
    dx, dy, _ = sum(bounds,Vector()) * (factor/8)
    o.scale = (factor,)*3
    o.location = (x-dx, y-dy, z)
    paint(o,m)
    if not parent:
        o.visible_shadow = o.visible_diffuse = o.visible_glossy = False
    return attach(o,parent)


def graphic(o):
    o.visible_shadow = o.visible_diffuse = o.visible_glossy = False
    return o


def pad(x,y,z,w,h,d,r,m,bevel):
    return attach(rnd('Plate',x,y,z,w,h,d,r,m,bevel),pivot)


def cap(x, width, mat, label, pigment, level=0):
    w, h = width, 2.13
    crown = 1.23 + level
    rings = [(w-2*cut, h-2*cut, r, height+level) for cut,r,height in [
        (.085,.22,.38),(.037,.227,.393),(.009,.23,.419),(0,.232,.451),
        (.008,.23,.518),(.128,.266,1.10),(.143,.282,1.15),(.16,.288,1.18),
        (.183,.284,1.201),(.216,.27,1.218),(.252,.24,1.228),(.287,.218,1.23),
        (.31,.20,1.23)]]
    pad(x,0,.35,w-.28,h-.28,.36,.19,switch,.048)
    ring_mesh(label,rings,mat,pivot,(x,0,0))
    if label == 'F8':
        legend(label,x,-.411,crown+.002,.433,regular,pigment,pivot)
        stroke = [(a*.37, b*.37) for a,b in wave]
        path = outline(stroke,.055) + outline(stroke[::-1],.055)
        attach(poly('LastBlip',path,.012,(x,.297,crown+.001),(0,0,0),pigment,.002),pivot)
        pad(x+.409,.297,crown+.012,.237,.237,.016,.118,mint,.004)
    else:
        legend(label,x,0,crown+.002,.517,regular,pigment,pivot)

regular = font('seguisb')
mono = font('consolab')
desk = texture(material('Powder coat','111826' if dark else 'F8FAFF',.06,.62,coat=0),69,.22,.01)
shell = texture(material('Bead blasted aluminum','8296AE' if dark else '63738A',.64,.36,coat=.05),120,.19,.01)
chrome = material('Diamond cut edge','78859B' if dark else 'EFF5FF',.73,.21)
switch = material('Stem','0A0F1A',.04,.54,coat=.03)
gasket = material('Gasket','101421' if dark else '425068',.19,.42)
polymer = texture(material('Double shot PBT','384258' if dark else 'F9F8F7',.035,.37,coat=.04),90,.16,.02)
blue = texture(material('Ultramarine','164AEC' if dark else '1440EB',.09,.32,coat=.07,emit=.15),85,.14,.018)
ivory = material('Legends','F6FAFF',.03,.45,coat=.02,emit=.9 if dark else .43)
graphite = material('Type','152037',.01,.5,coat=0)
mint = material('Photoluminescent resin','42F3C4',0,.22,emit=1.1)

pivot=b.data.objects.new('Shortcut',None)
b.context.collection.objects.link(pivot)
pivot.rotation_euler = tuple(map(radians,(-31,12,23 if social else 13)))
pivot.location = (-.016,-1.041,-.22) if mobile else (3.51,-.022,-.08)
pivot.scale = (.983,)*3 if mobile else (.895,)*3
if social:
    pivot.scale = (.886,)*3
    pivot.location = (3.34,.05,.29)
if standalone:
    cam.ortho_scale = 8.48
    camera.location.x = 3.51
span = cam.ortho_scale
height = span * scene.render.resolution_y / width
ground = rnd('Backdrop',0,0,-1.91,span+.02,height+.02,.02,.009 if social else .343,desk,0)
ground.visible_camera = not standalone
pad(0,0,-.272,7.86,2.66,.658,.42,shell,.129)
# The four indicators follow the track colors in the native viewer.
for i, color in enumerate(('2372FF','21F8CC','B282FE','FF962F')):
    x = 2.245 + .232*i
    lightpipe = material('Track indicator',color,rough=.29,emit=1.46)
    attach(rnd('Inset',x,-1.33,-.29,.158,.158,.026,.078,gasket,.008,(pi/2,0,0)),pivot)
    attach(rnd('Indicator',x,-1.346,-.29,.124,.124,.018,.061,lightpipe,.005,(pi/2,0,0)),pivot)
pad(0,0,.021,7.864,2.66,.06,.415,gasket,.018)
pad(0,0,.105,7.875,2.673,.12,.42,shell,.048)
pad(0,0,.156,7.80,2.61,.033,.387,chrome,.012)
pad(0,0,.186,7.754,2.56,.058,.37,shell,.022)
pad(0,0,.217,7.44,2.288,.055,.303,switch,.022)
cap(-2.452,2.355,polymer,'Ctrl',ivory if dark else graphite)
cap(.232,2.82,polymer,'Shift',ivory if dark else graphite)
cap(2.68,1.90,blue,'F8',ivory)
if dark:
    light((-1,5,8),5,750,'D6E5FF',(2,1,0))
    light((7.5,4.5,3.5),4,820,'779CFF',(4.5,0,0),.82)
    light((6,-4,4),6,204,'97B3FF',(5,0,0),2.45)
    light((-.5,-1,1.7),2.5,20,'B2DEFF',(2,-1,0),.44)
else:
    light((-3,5,9),3.8,1360,'FFFCF6',(1,1,0))
    light((9,3,6),6,690,'CADCFF',(5,0,0),1.8)
    light((2,-6,6),6,325,'D0DEFF',(3,0,0),2.8)

# The pulse timing under the wordmark is a ruler. The marks are 420 ms
# apart, matching the two focus events encoded in the README.
headline = ink('F4F8FF' if dark else '10192B')
accent = ink('5DF4CE' if dark else '204EEE')
if social:
    x, y, scale = -6.72, 1.24, .0112
elif mobile:
    x, y, scale = -2.924, 2.992, .0114
else:
    x, y, scale = -7.036, 1.224, .0116
if not standalone:
    facepath(lettering,headline,scale,x,y)
    facepath(dot,accent,scale,x,y)
if social:
    legend('Pin the last minute on Windows',-3.865,-.972,4.02,.301,regular,headline)
elif not mobile and not standalone:
    center = x + 252*scale
    track = ink('A0B2D5' if dark else '657895')
    def bar(px,py,w,h,m):
        graphic(rnd('Tick',center+px,py,4,w,h,.001,min(w,h)*.49,m,0))
    for k in range(-25,26):
        if abs(k) < 10:
            continue
        t = k * .12
        major = k%5==0
        bar(t,-.805,.022,.149 if major else .075,track)
    for sign in (-1,1):
        bar(sign*1.74,-.885,.042,.395,accent)
        bar(sign*1.425,-1.063,.672,.035,accent)
    legend('420 ms',center,-.918,4.02,.325,mono,accent)
b.ops.render.render(write_still=True)
