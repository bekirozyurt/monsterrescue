using System;
using System.Linq;
using System.Collections.Generic;
using static HarborBoard;

class Levels
{
    static void Main()
    {
        var random=new Random(11231);
        var rows=new List<string>();
        for(int id=1;id<=24;id++){
            int w=6+(id-1)/8;
            int count=id<=4?2:id<=12?3:id<=18?4:id<=21?5:6;
            int colors=id<=4?3:id<=16?4:5;
            int slack=id<=4?5:id<=8?4:id<=16?3:id<=21?2:1;
            int rings=id==1?1:id<=8?2:1;
            for(int trial=0; ;trial++){
                if(trial>2500)throw new Exception("No level "+id);
                var data=new char[w*(w+1)];
                for(int i=0;i<data.Length;i++)data[i]=(char)('0'+random.Next(colors));
                int[] xs=Enumerable.Range(0,w).OrderBy(i=>random.Next()).Take(count).ToArray();
                int[] pets=Enumerable.Range(0,6).OrderBy(i=>random.Next()).ToArray();
                for(int i=0;i<count;i++){
                    int y=random.Next(id<=4?2:3);
                    for(int j=0;j<y;j++)data[xs[i]+j*w]='.';
                    data[xs[i]+y*w]=(char)('A'+pets[i]);
                }
                // Seed a mixture of vertical and horizontal groups. Scattered
                // singletons will need to meet again after gravity.
                for(int j=0;j<data.Length;j++){
                    if(!Block(data[j]) || random.NextDouble()>.44)continue;
                    int to=j+(random.Next(2)==0 && j%w<w-1?1:w);
                    if(to<data.Length && Block(data[to]))data[to]=data[j];
                }
                string layout=new string(data);
                if(id==1)layout=".A..D."+"102120"+"202121"+"101020"+"210201"+"012102"+"212201";
                string Prefix(int turns)=>$"{id};{w};{turns};{rings};{layout}";
                var b=Load(Prefix(40));
                var path=new List<Move>();
                if(id==1){
                    foreach(int i in new[]{7,10,31,33}){
                        var move=new Move(i);
                        b=(b.Play(move)??throw new Exception(b.cells+" at "+i)).after;
                        path.Add(move);
                    }
                }
                while(!b.Won){
                    int depth=b.Depth();
                    double Weight(Step s)=> (depth-s.after.Depth())*3+s.popped.Length+
                        random.NextDouble()*1.5;
                    var best=b.Choices().Where(s=>!s.move.Swap && !s.move.Ring)
                        .OrderByDescending(Weight).FirstOrDefault();
                    if(best==null)break;
                    b=best.after;
                    path.Add(best.move);
                }
                if(!b.Won || path.Count<3+id/3 || path.Count>6+id/2)continue;
                
                Console.WriteLine($"Bölüm {id}, {path.Count} taps after {trial} attempts");
                rows.Add(Prefix(path.Count+slack)+";"+string.Join(" ",path));
                break;
            }
        }
        HarborBoard.Verify(rows.ToArray());
        System.IO.File.WriteAllLines("Assets/Resources/HarborLevels.txt",rows);
        Console.WriteLine("24 boards verified");
    }
}
