# Original LastBlip cover. Build the four event rails and the raised pulse from geometry.
# Blender 5.2, project root. Repeat with dark for the night version.
# blender -b --factory-startup -t 8 -P tools/cover.py -- light
import bpy as b, math, sys, re
from mathutils import Vector
from math import cos,sin,pi
from pathlib import Path
args=sys.argv[sys.argv.index('--')+1:]
if not b.app.background or args not in (['light'], ['dark']):
    raise SystemExit('Run in Blender background mode with light or dark.')
dark=args[0]=='dark'
width,spp=1848,36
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
scene.render.resolution_y=round(width/3.08)
scene.render.resolution_percentage=100
scene.render.film_transparent=False
scene.render.image_settings.file_format='WEBP'
scene.render.image_settings.color_mode='RGB'
scene.render.image_settings.color_depth='8'
scene.render.image_settings.quality=95
scene.render.filepath=str(Path(__file__).resolve().parent.parent/'docs'/'images'/('cover-'+args[0]+'.webp'))
scene.view_settings.view_transform='Standard'
scene.view_settings.look='None'
scene.view_settings.exposure=-.85 if dark else -1.0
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
def bead(name,x,y,z,r,m):
    b.ops.mesh.primitive_uv_sphere_add(segments=48,ring_count=28,radius=r,location=(x,y,z))
    o=b.context.object
    o.name=name
    b.ops.object.shade_smooth()
    return paint(o,m)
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
bg.inputs[0].default_value=(*col('616FDA' if dark else 'DDEFFF'),1)
bg.inputs[1].default_value=.22 if dark else .65
cam=b.data.cameras.new("Orthographic")
cam.type='ORTHO'
cam.ortho_scale=16
cam.clip_end=120
camera=b.data.objects.new('Camera',cam)
camera.location=(0,0,20)
b.context.collection.objects.link(camera)
scene.camera=camera
# A porcelain base with the four sensor lanes swept beneath the switch.
base=material('Desk','101E47' if dark else 'DAE8FA',.06,.54,0,.025)
b.ops.mesh.primitive_plane_add(size=100,location=(0,0,-1.19))
paint(b.context.object,base)
tints=['459CFF','1CEDBF','C19BFF','FFA34A']
keys=[material('color '+str(i),h,.19,.20,.06,.28,.54 if dark else .035) for i,h in enumerate(tints)]
wire=material('Inset','244674' if dark else 'A6C3EC',.42,.26,0,.13)
stroke=material('inlay','678BCD' if dark else 'F7FFFF',.4,.26,0,.18)
body=material('Housing','133AAA',.28,.22,0,.3)
face=material('Enamel','215BEA',.22,.225,0,.4,.05)
edge=material('Edge','7FABFF',.55,.155,0,.28)
glass=material('Acrylic','638CFF' if dark else '9ABBFF',.14,.17,.51,.42)
ivory=material('Pulse','F8FCFF',.08,.17,0,.24,1.05 if dark else .55)
mint=material('Time','45FFCE',.05,.155,.11,.4,.6 if dark else .3)
def lanept(u,v):
    return (3.9+u*cos(theta)-v*sin(theta), -.32+u*sin(theta)+v*cos(theta))
theta=math.radians(22)
for i,offset in enumerate([1.32,.44,-.44,-1.32]):
    px,py=lanept(0,offset)
    # cut rails on the diagonal
    rnd('rail',px,py,-1.15,35,.104,.076,.042,wire,.015,(0,0,theta))
    rnd('glint',px,py,-1.102,35,.018,.019,.008,stroke,.005,(0,0,theta))
    for t in [[-3.45,-4.36,-3.1,-5.4][i], [2.59,3.59,2.6,3.03][i]]:
        x,y=lanept(t,offset)
        if i==1:
            bead('Peak',x,y,-.83,.33,keys[i])
        elif i==3:
            verts=[(.46*cos(a),.46*sin(a)) for a in [pi/2,7*pi/6,11*pi/6]]
            poly('USB',verts,.23,(x,y,-1.047),(0,0,theta-.14),keys[i],.064)
        else:
            rnd('Output' if i==2 else 'Focus',x,y,-.99,.55,.55,.32,.098,keys[i],.056,(0,0,theta+(pi/4 if i==2 else 0)))
    for j in range(-14,8):
        x,y=lanept(j*.74,offset)
        rnd('Interval',x,y,-1.085,.026,.19,.025,.009,stroke,.003,(0,0,theta))
# Tablet with the actual LastBlip pulse.
pivot=b.data.objects.new('LastBlip',None)
b.context.collection.objects.link(pivot)
pivot.location=(3.53,.01,.32)
pivot.rotation_euler=tuple(math.radians(x) for x in (23,-23,-11))
def tile(z,size,h,r,m,bv):
    return attach(rnd('Tile',0,0,z,size,size,h,r,m,bv),pivot)
tile(-.32,3.44,.16,.84,glass,.065)
tile(-.105,3.32,.24,.84,body,.08)
tile(.064,3.33,.124,.84,edge,.043)
tile(.21,3.32,.28,.83,face,.118)
# Extruded pulse stroke, with rounded bevel and joins.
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
wave_pts=outline(wave,.144)+outline(wave[::-1],.144)
attach(poly('Pulse',wave_pts,.165,(0,0,.442),(0,0,0),ivory,.033),pivot)
attach(bead('Time dot',1.08,0,.529,.318,mint),pivot)
if dark:
    light((-2,3,9),5.5,950,'AEC7FF',(3,1,0))
    light((8,3,6),4.5,1300,'6DA5FF',(4,0,0),1.8)
    light((3,-5,3),5,430,'427EFF',(4,0,0),1.0)
    light((.3,1,2.4),3,120,'64E5FF',(3,1,0),.6)
else:
    light((-2,4,10),6.2,1510,'FEFFFF')
    light((10,2,7),5.5,1040,'BCDFFF',(5,0,0),1.8)
    light((3,-6,5),6,410,'90ADFF',(4,0,0),1.0)
    light((-7,0,5),9,490,'FFFFFF',(-6,0,0))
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
x,y,scale=-6.92,.80,.01135
facepath(lettering,ink('F7FCFF' if dark else '112849'),scale,x,y)
facepath(dot,ink('54EAC3' if dark else '1260E8'),scale,x,y)
b.ops.render.render(write_still=True)
