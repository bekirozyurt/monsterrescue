using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public sealed class HarborBoard
{
    public int level, width, turns, rings, score;
    public string cells, saved="";
    public int Height => cells.Length / width;
    public bool Won => !cells.Any(Pet);
    public enum Outcome { Playing, LastChance, Lost, Won }

    // A legal move elsewhere does not mean the last monster can be freed.
    // Search only the endgame. Exhausting the work budget must never cost a life.
    public Outcome Evaluate(out Move? rescue)
    {
        rescue=null;
        if(Won)return Outcome.Won;
        if(turns<=0)return Outcome.Lost;
        bool group=false;
        int blocks=0;
        for(int i=0;i<cells.Length;i++){
            if(!Block(cells[i]))continue;
            blocks++;
            if((i%width!=0 && cells[i-1]==cells[i]) ||
               (i>=width && cells[i-width]==cells[i]))group=true;
        }
        if(group && blocks>12 && Depth()>1)return Outcome.Playing;

        var dead=new HashSet<(string,int,int)>();
        int budget=768;
        bool Possible(HarborBoard b)
        {
            if(b.Won)return true;
            if(b.turns<=0)return false;
            var key=(b.cells,b.turns,b.rings);
            if(dead.Contains(key))return false;
            foreach(var step in b.Choices()){
                if(--budget<0 || Possible(step.after))return true;
            }
            dead.Add(key);
            return false;
        }
        // Check immediate rescues before exploring unrelated branches.
        var options=Choices().OrderBy(s=>s.after.Depth());
        foreach(var step in options){
            if(!Possible(step.after))continue;
            rescue=step.move;
            return group ? Outcome.Playing : Outcome.LastChance;
        }
        return Outcome.Lost;
    }
    public static bool Pet(char c) => c>='A' && c<='F';
    public static bool Block(char c) => c>='0' && c<='4';

    // Data rows: number, width, moves, lifebuoys, board, verified solution
    public static HarborBoard Load(string row)
    {
        var v=row.Split(';');
        return new HarborBoard { level=int.Parse(v[0]), width=int.Parse(v[1]),
            turns=int.Parse(v[2]), rings=int.Parse(v[3]), cells=v[4] };
    }

    public struct Move
    {
        public int a,b;
        public Move(int a,int b=-1){this.a=a;this.b=b;}
        public bool Swap => b>=0;
        public bool Ring => b==-2;
        public override string ToString()=>a+","+b;
    }

    public class Step
    {
        public Move move;
        public int[] popped, destinations;
        public List<int> rescued=new List<int>();
        public HarborBoard after;
    }

    public bool Near(int a,int b) => Math.Abs(a%width-b%width)+Math.Abs(a/width-b/width)==1;

    // The queue doubles as the result. Always check for row wrap.
    int[] Group(char[] data, int start)
    {
        var queue=new List<int>{start};
        var seen=new bool[data.Length];
        seen[start]=true;
        void Add(int j){
            if(j>=0 && j<data.Length && !seen[j] && data[j]==data[start]){
                seen[j]=true;
                queue.Add(j);
            }
        }
        for(int n=0;n<queue.Count;n++){
            int i=queue[n];
            if(i%width>0)Add(i-1);
            if(i%width<width-1)Add(i+1);
            Add(i-width);
            Add(i+width);
        }
        return queue.Count>1 ? queue.ToArray() : Array.Empty<int>();
    }

    public int[] Cluster(int i)
    {
        if(i<0 || i>=cells.Length || !Block(cells[i]))return Array.Empty<int>();
        return Group(cells.ToCharArray(),i);
    }

    public Step Play(Move m)
    {
        int a=m.a,b=m.b,n=cells.Length;
        if(turns<=0 || Won || a<0 || a>=n || !Block(cells[a]) || b< -2)return null;
        var data=cells.ToCharArray();
        int[] hits;
        if(m.Ring){
            if(rings<=0)return null;
            hits=new[]{a};
        }else if(m.Swap){
            if(b>=n || !Near(a,b) || !Block(data[b]) || data[a]==data[b])return null;
            (data[a],data[b])=(data[b],data[a]);
            hits=Group(data,a).Concat(Group(data,b)).ToArray();
        }else hits=Group(data,a);
        if(hits.Length==0)return null;
        foreach(int i in hits)data[i]='.';
        var next=(HarborBoard)MemberwiseClone();
        var result=new Step{move=m,popped=hits,after=next,destinations=new int[n]};
        var output=new char[n];
        for(int i=0;i<n;i++){output[i]='.';result.destinations[i]=-1;}
        int column=0;
        for(int x=0;x<width;x++){
            int row=Height-1;
            for(int i=n-width+x;i>=0;i-=width){
                if(data[i]=='.')continue;
                if(row==Height-1 && Pet(data[i])){
                    result.rescued.Add(i);
                    next.saved+=data[i];
                    continue;
                }
                int j=row*width+column;
                output[j]=data[i];
                result.destinations[i]=j;
                row--;
            }
            if(row<Height-1)column++;
        }
        next.cells=new string(output);
        next.score+=10*hits.Length*hits.Length+250*result.rescued.Count;
        next.rings=Math.Min(3,rings+(hits.Length>=6?1:0)-(m.Ring?1:0));
        next.turns--;
        return result;
    }

    public IEnumerable<Step> Choices()
    {
        if(Won || turns<=0)yield break;
        var used=new bool[cells.Length];
        for(int i=0;i<cells.Length;i++){
            if(used[i] || !Block(cells[i]))continue;
            var step=Play(new Move(i));
            if(step==null)continue;
            foreach(int j in step.popped)used[j]=true;
            yield return step;
        }
        for(int i=0;i<cells.Length;i++){
            if(!Block(cells[i]))continue;
            if(i%width!=width-1){
                var right=Play(new Move(i,i+1));
                if(right!=null)yield return right;
            }
            if(i+width<cells.Length){
                var down=Play(new Move(i,i+width));
                if(down!=null)yield return down;
            }
            if(rings>0)yield return Play(new Move(i,-2));
        }
    }

    public int Depth()
    {
        int total=0;
        for(int i=0;i<cells.Length;i++)if(Pet(cells[i]))total+=Height-1-i/width;
        return total;
    }

    public static void Verify(string[] rows)
    {
        void Check(bool test){if(!test)throw new Exception("Harbor rules check failed");}
        var board=Load("1;3;1;0;A..012340");
        Check(board.Evaluate(out _)==Outcome.Lost);
        // A lone support, including cases with unrelated groups or a spare ring.
        Check(Load("1;2;4;0;A.0.").Evaluate(out _)==Outcome.Lost);
        Check(Load("1;3;4;0;A..011").Evaluate(out _)==Outcome.Lost);
        Check(Load("1;3;4;1;A..01.342").Evaluate(out _)==Outcome.Lost);
        Check(Load("1;2;0;1;A.0.").Evaluate(out _)==Outcome.Lost);
        var last=Load("1;2;1;1;A.0.");
        Check(last.Evaluate(out var rescue)==Outcome.LastChance && rescue.Value.Ring);
        Check(last.Play(rescue.Value).after.Evaluate(out _)==Outcome.Won);
        Check(Load("1;2;1;0;A.0110").Evaluate(out var swap)==Outcome.LastChance && swap.Value.Swap);
        Check(Load("1;2;1;0;A.00").Evaluate(out _)==Outcome.Playing);
        Check(board.Play(new Move(3))==null && board.Play(new Move(5,6))==null);
        Check(board.Play(new Move(3,-2))==null && board.Play(new Move(0,3))==null);
        Check(Load("1;2;1;0;A.0110").Play(new Move(2))==null);
        Check(Load("1;2;1;0;A.0112").Play(new Move(2,3))!=null);
        Check(Load("1;3;1;0;A..012340").Play(new Move(3,4))==null);
        board=Load("1;2;1;1;ABCD0110");
        var s=board.Play(new Move(4,5));
        Check(s.popped.Length==4 && s.after.Won && s.after.saved=="CADB" && s.after.turns==0);
        board=Load("1;3;2;1;A.B001");
        Check(board.Play(new Move(3)).after.cells=="B..1..");
        Check(board.Play(new Move(5,-2)).after.rings==0);
        Check(Load("1;3;1;0;A..222222").Play(new Move(3)).after.rings==1);
        Check(rows.Length==24);
        for(int l=0;l<rows.Length;l++){
            var cur=Load(rows[l]);
            var ids=cur.cells.Where(Pet).OrderBy(c=>c).ToArray();
            Check(cur.level==l+1 && cur.cells.Length==cur.width*(cur.width+1));
            foreach(var token in rows[l].Split(';')[5].Split(' ')){
                Check(cur.Evaluate(out _)==Outcome.Playing);
                var pair=token.Split(',');
                Check(pair[1]=="-1");
                var step=cur.Play(new Move(int.Parse(pair[0])));
                Check(step!=null && step.after.turns==cur.turns-1);
                cur=step.after;
            }
            Check(cur.Won && cur.saved.Length>=2 && cur.saved.OrderBy(c=>c).SequenceEqual(ids));
        }
    }
}
