using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace EdgeGame {


 public partial class MainForm : Form {
    [STAThread] static void Main(){
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MainForm());
    }
    Panel last;
    
    public MainForm(){ InitializeComponent(); }
    protected override void OnLoad(EventArgs e){
        base.OnLoad(e);
        DoubleBuffered=true;
        BackgroundImage=Forest();
        board.AllowUserToAddRows=false;
        board.AllowUserToDeleteRows=false;
        board.AllowUserToResizeColumns=false;
        board.AllowUserToResizeRows=false;
        board.ReadOnly=true;
        board.RowHeadersVisible=false;
        board.ColumnHeadersVisible=false;
        board.BorderStyle=BorderStyle.None;
        board.ScrollBars=ScrollBars.None;
        board.RowTemplate.Height=76;
        for(int i=0;i<6;i++) board.Columns.Add(new DataGridViewTextBoxColumn{Width=76});
        board.Rows.Add(6);
        board.CellPainting+=DrawSquare;
        ShowPage(startPanel);
    }
   
    
    void DrawSquare(object sender,DataGridViewCellPaintingEventArgs e){
        int r=e.RowIndex,c=e.ColumnIndex;
        if(r<0||c<0)return;
        var g=e.Graphics;var b=e.CellBounds;
        bool dark=(r+c)%2==1;
            using (var fill = new SolidBrush(ColorTranslator.FromHtml(dark ? "#376566" : "#C5DCC3"))) g.FillRectangle(fill, b);
            e.Handled=true;
        if(!dark||r==2||r==3)return;
        var state=g.Save();
        g.SmoothingMode=SmoothingMode.AntiAlias;
        int x=b.X+9,y=b.Y+7;
        bool light=r>=4;
        using(var shadow=new SolidBrush(Color.FromArgb(95,0,20,30)))g.FillEllipse(shadow,x,y+6,58,58);
        using(var side=new SolidBrush(light?Color.Peru:Color.FromArgb(7,22,32)))g.FillEllipse(side,x,y+4,58,58);
        var face=new Rectangle(x,y,58,58);
        using(var brush=new LinearGradientBrush(face,light?Color.White:Color.FromArgb(78,109,117),light?Color.FromArgb(246,207,136):Color.FromArgb(11,31,42),55f))g.FillEllipse(brush,face);
        Color rim=light?Color.FromArgb(181,125,61):Color.FromArgb(133,167,168);
        using(var pen=new Pen(rim,2))g.DrawEllipse(pen,x+7,y+7,44,44);
        using(var diamond=new SolidBrush(rim))g.FillPolygon(diamond,new Point[]{new Point(x+29,y+16),new Point(x+35,y+29),new Point(x+29,y+42),new Point(x+23,y+29)});
        g.Restore(state);
    }
    void ShowPage(Panel page){
        foreach(Panel p in new Panel[]{startPanel,game,finish,rules})p.Visible=p==page;
        page.BringToFront();
        if(page!=rules)last=page;
    }
    
    
    
    Bitmap Forest(){
        Bitmap result=new Bitmap(960,600);
        Random rand=new Random(24);
        using(Graphics g=Graphics.FromImage(result)){
            using(var sky=new LinearGradientBrush(new Rectangle(0,0,960,340),Color.FromArgb(58,126,150),Color.FromArgb(255,230,167),90f))g.FillRectangle(sky,0,0,960,600);
            g.FillEllipse(Brushes.LemonChiffon,736,48,98,98);
            for(int i=0;i<95;i++)g.FillRectangle(Brushes.Cornsilk,rand.Next(960),rand.Next(150),rand.Next(2,30),1);
            string[] colors={"#76A8A7","#508C90","#306A71","#184D57","#0D3341"};
            for(int k=0;k<5;k++)using(var tree=new SolidBrush(ColorTranslator.FromHtml(colors[k]))){
                for(int x=-30;x<990;x+=3){
                    int y=215+90*k+(int)(54*Math.Sin(x/104.0+k*2));
                    g.FillRectangle(tree,x,y,4,650-y);
                    if(rand.Next(5)>0)continue;
                    int h=(k+1)*rand.Next(14,32);
                    for(int j=0;j<5;j++){
                        int t=y-h+j*h/6,w=(j+2)*h/32;
                        g.FillPolygon(tree,new Point[]{new Point(x,t),new Point(x-w,t+h*2/5),new Point(x+w,t+h*2/5)});
                    }
                }
            }
        }
        return result;
    }
 }
}
