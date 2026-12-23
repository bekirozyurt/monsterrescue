import AppKit
// Vector artwork in a 200-unit coordinate system, y increases down.
let space = CGColorSpaceCreateDeviceRGB()
var g: CGContext!
func c(_ n:Int,_ a:CGFloat=1)->CGColor{
    CGColor(red:CGFloat(n>>16)/255,green:CGFloat((n>>8)&255)/255,blue:CGFloat(n&255)/255,alpha:a)
}
func draw(_ file:String,_ w:Int=200,_ h:Int=200,_ scale:Int=2,_ body:()->Void){
    g=CGContext(data:nil,width:w*scale,height:h*scale,bitsPerComponent:8,bytesPerRow:0,space:space,bitmapInfo:CGImageAlphaInfo.premultipliedLast.rawValue)!
    g.translateBy(x:0,y:CGFloat(h*scale))
    g.scaleBy(x:CGFloat(scale),y:CGFloat(-scale))
    body()
    try! NSBitmapImageRep(cgImage:g.makeImage()!).representation(using:.png,properties:[:])!.write(to:URL(fileURLWithPath:"Assets/Resources/"+file+".png"))
}
func box(_ x:CGFloat,_ y:CGFloat,_ w:CGFloat,_ h:CGFloat,_ r:CGFloat)->CGPath{
    CGPath(roundedRect:CGRect(x:x,y:y,width:w,height:h),cornerWidth:r,cornerHeight:r,transform:nil)
}
func fill(_ p:CGPath,_ color:CGColor){g.addPath(p);g.setFillColor(color);g.fillPath()}
func grad(_ p:CGPath,_ a:CGColor,_ b:CGColor){
    g.saveGState(); g.addPath(p);g.clip()
    let r=p.boundingBoxOfPath
    g.drawLinearGradient(CGGradient(colorsSpace:space,colors:[a,b] as CFArray,locations:nil)!,start:CGPoint(x:0,y:r.minY),end:CGPoint(x:0,y:r.maxY),options:[])
    g.restoreGState()
}
func circle(_ x:CGFloat,_ y:CGFloat,_ r:CGFloat)->CGPath{box(x-r,y-r,r*2,r*2,r)}
func mark(_ k:Int)->CGPath{
    let p=CGMutablePath()
    func m(_ x:CGFloat,_ y:CGFloat){p.move(to:CGPoint(x:x,y:y))}
    func l(_ x:CGFloat,_ y:CGFloat){p.addLine(to:CGPoint(x:x,y:y))}
    func b(_ x:CGFloat,_ y:CGFloat,_ a:CGFloat,_ d:CGFloat,_ e:CGFloat,_ f:CGFloat){
        p.addCurve(to:CGPoint(x:e,y:f),control1:CGPoint(x:x,y:y),control2:CGPoint(x:a,y:d))
    }
    switch k{
    case 0:
        m(100,70);b(73,35,20,80,100,134);b(180,80,127,35,100,70)
    case 1:
        m(100,46);b(92,61,65,86,65,104);b(65,146,135,146,135,104);b(135,86,108,61,100,46)
    case 2:
        for i in 0..<10 {
            let a=CGFloat(i)*CGFloat.pi/5
            let r:CGFloat=i%2==0 ? 49:25
            let x=100+sin(a)*r,y=96-cos(a)*r
            if i==0{m(x,y)}else{l(x,y)}
        }
    case 3:
        m(66,126);b(44,64,109,73,139,52);b(144,87,130,143,75,130);l(116,82)
    default:
        m(100,46);l(141,94);l(100,142);l(59,94)
    }
    p.closeSubpath()
    return p
}
let colors=[[0xff8c89,0xff3458,0xb11949],[0x72f4ff,0x1398fc,0x1153b9],[0xfff17d,0xffb109,0xce6a0b],[0xa5fc6d,0x29cb73,0x078966],[0xe0a4ff,0xa650fa,0x6334bd]]
for (k,v) in colors.enumerated(){
    draw("Tile"+String(k)){
        fill(box(2,6,196,194,37),c(0x051942,0.5))
        fill(box(3,2,194,193,36),c(v[2]))
        grad(box(4,2,192,181,36),c(v[0]),c(v[1]))
        grad(box(11,10,178,163,30),c(v[0]),c(v[1]))
        grad(box(12,8,176,78,28),c(0xffffff,0.29),c(0xffffff,0))
        fill(box(27,13,79,6,3),c(0xffffff,0.57))
        fill(circle(119,16,3),c(0xffffff,0.52))
        fill(box(120,165,39,4,2),c(0xffffff,0.21))
        let p=mark(k)
        g.saveGState();g.translateBy(x:0,y:4);fill(p,c(0xffffff,0.4));g.restoreGState()
        grad(p,c(v[2],0.60),c(v[2],0.35))
    }
}
func ring(){
    g.setLineWidth(48)
    for j in 0..<3{
        g.addPath(circle(100,CGFloat(107-3*j),70))
        g.setStrokeColor(c([0x992337,0xcf2436,0xff4e46][j]));g.strokePath()
    }
    for i in 0..<4{
        let a=CGFloat(i)*CGFloat.pi/2
        g.addArc(center:CGPoint(x:100,y:101),radius:70,startAngle:a-0.36,endAngle:a+0.36,clockwise:false)
        g.setStrokeColor(c(0xfff9e3));g.strokePath()
    }
    g.setLineWidth(7);g.setLineCap(.round)
    g.addArc(center:CGPoint(x:100,y:100),radius:81,startAngle:3.5,endAngle:5.42,clockwise:false)
    g.setStrokeColor(c(0xffffff,0.62));g.strokePath()
}
draw("Ring"){ring()}
draw("Jetty",680,82){
    fill(box(0,7,680,75,20),c(0x713741))
    for j in 0..<8{
        let x=CGFloat(j*85)
        grad(box(x+1,1,83,72,10),c(0xffdf8c),c(0xd77a39))
        fill(box(x+6,6,71,4,2),c(0xfff5b5))
        fill(box(x+14,46,47,3,2),c(0x903424,0.15))
        for s:CGFloat in [12,73]{fill(circle(x+s,62,4),c(0x834834))}
    }
}
draw("HarborIcon",200,200,5){
    let url=URL(fileURLWithPath:"Assets/Resources/Portraits/Miso.png")
    let cat=NSBitmapImageRep(data:try! Data(contentsOf:url))!.cgImage!
    g.saveGState()
    g.translateBy(x:20,y:170);g.scaleBy(x:0.8,y:0.8);g.scaleBy(x:1,y:-1)
    g.draw(cat,in:CGRect(x:0,y:0,width:200,height:200))
    g.restoreGState()
    g.translateBy(x:0,y:100);g.scaleBy(x:1,y:0.48)
    g.clip(to:CGRect(x:0,y:83,width:200,height:120))
    ring()
}
