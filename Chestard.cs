using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Media;

class Round {
 public int[] h=new int[6];
 public int score,lines,die;
 public bool over;
 public void Drop(int d){
  if(over)return;
  die=d;
  score+=Math.Max(1,lines);
  over=++h[d-1]==12;
  if(!over && Array.IndexOf(h,0)<0){
   lines++;
   for(int i=0;i<6;i++)h[i]--;
  }
 }
}
partial class Chestard:Form {
 static Color blue=Color.FromArgb(63,72,204), gold=Color.FromArgb(255,242,0);
 Brush ink=new SolidBrush(gold),paper=new SolidBrush(blue);
 Bitmap original=new Bitmap(Assembly.GetExecutingAssembly().GetManifestResourceStream("board.png"));
 Bitmap screen=new Bitmap(333,239);
 Dictionary<char,Bitmap> font=new Dictionary<char,Bitmap>();
 string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Chestard","scores.txt");
 string[] names={"?????","?????","?????","?????"};
 int[] scores=new int[4];
 Round r=new Round();
 Random random=new Random();
 Timer timer=new Timer();
 int moving,level,slot=-1,clearTicks,boot;

 bool held,mute,saveFailed;
 string initials="";
 SoundPlayer[] sounds=new SoundPlayer[4];
 static SoundPlayer Tone(int pitch,int duration){
  var m=new MemoryStream();var w=new BinaryWriter(m);
  int n=duration*22;
  w.Write(0x46464952);w.Write(36+n);w.Write(0x45564157);w.Write(0x20746d66);
  w.Write(16);w.Write(65537);w.Write(22050);w.Write(22050);w.Write(0x00080001);w.Write(0x61746164);w.Write(n);
  double phase=0;
  for(int i=0;i<n;i++){
   phase+=pitch*(pitch==330?1+(i*3/n)*.25:pitch==220?1-.7*i/n:1)/22050.0;
   w.Write((byte)(128+(phase%1<.5?16:-16)*(1.0-i/(double)n)));
  }
  m.Position=0;return new SoundPlayer(m);
 }
 void Play(int i){if(!mute)try{sounds[i].Play();}catch{}}
 void Read(string s,int x,int y,int step){
  foreach(char c in s){if(c!=' ')font[c]=original.Clone(new Rectangle(x,y,8,9),original.PixelFormat);x+=step;}
 }
 void Glyph(char c,params int[] rows){
  Bitmap b=new Bitmap(8,9);
  for(int y=0;y<9;y++)for(int x=0;x<7;x++)if((rows[y]&(64>>x))!=0)b.SetPixel(x,y,gold);
  font[c]=b;
 }
 public Chestard(){
  Text="Chestard";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  DoubleBuffered=true;ResizeRedraw=true;BackColor=blue;
  StartPosition=FormStartPosition.CenterScreen;
  var area=Screen.PrimaryScreen.WorkingArea;
  int k=Math.Max(1,Math.Min(4,Math.Min((area.Width-20)/333,(area.Height-50)/239)));
  ClientSize=new Size(333*k,239*k);MinimumSize=new Size(349,278);
  Read("CHESTARD",176,19,16);Read("SCORE",176,43,8);Read("LINES",176,55,8);
  Read("LEADERBOARD",176,91,8);Read("SPACE TO ROLL",176,175,8);
  Read("MADE BY JESSE COCHRAN",72,199,8);Read("123456",32,175,16);
  Read("0",232,43,8);Read("?",176,115,8);
  Glyph('7',126,102,6,12,24,24,24,24,24);
  Glyph('8',60,102,102,102,60,102,102,102,60);
  Glyph('9',60,102,102,102,62,6,6,12,56);
  Glyph('F',127,49,48,50,62,50,48,48,120);
  Glyph('G',30,51,99,96,103,99,99,51,31);
  Glyph('K',99,102,108,120,112,120,108,102,99);
  Glyph('Q',28,54,99,99,99,107,102,54,27);
  Glyph('U',102,102,102,102,102,102,102,102,60);
  Glyph('V',102,102,102,102,102,102,102,60,24);
  Glyph('W',99,99,99,99,107,107,127,119,99);
  Glyph('X',99,99,54,28,28,28,54,99,99);
  Glyph('Z',127,99,6,12,24,48,96,99,127);
  Glyph('_',0,0,0,0,0,0,0,0,127);
  try{int i=0;foreach(string line in File.ReadAllLines(path)){
   string[] a=line.Split(' ');int v;
   if(a.Length==2 && int.TryParse(a[1],out v) && v>0 && a[0].Length<=5){
    names[i]=a[0];scores[i]=v;if(++i==4)break;}
  }}catch{}
  sounds[0]=Tone(880,45);sounds[1]=Tone(145,65);sounds[2]=Tone(330,300);sounds[3]=Tone(220,520);
  timer.Interval=20;timer.Tick+=(s,e)=>Step();Shown+=(s,e)=>timer.Start();
 }
 void Roll(){
  
  moving=random.Next(1,7);level=11;Play(0);timer.Start();
 }
 void Step(){
  if(boot<68){if(++boot==68)timer.Stop();}
  else if(clearTicks>0){
   if(++clearTicks==36){clearTicks=0;timer.Stop();}
  }
  else if(moving!=0){
   if(--level<=r.h[moving-1]){
    int before=r.lines;r.Drop(moving);moving=0;
    if(r.over){
     Play(3);
     slot=Array.FindIndex(scores,v=>v<r.score);
     timer.Stop();
    }
    else if(before!=r.lines){Play(2);clearTicks=1;}
    else {Play(1);timer.Stop();}
   }
  }
  else timer.Stop();
  Invalidate();
 }
 void SaveScore(){
  for(int i=3;i>slot;i--){scores[i]=scores[i-1];names[i]=names[i-1];}
  scores[slot]=r.score;names[slot]=initials.Length==0?"JESSE":initials;slot=-1;initials="";
  try{
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   string[] data=new string[4];for(int i=0;i<4;i++)data[i]=names[i]+" "+scores[i];
   File.WriteAllLines(path,data);saveFailed=false;
  }catch{saveFailed=true;}
 }
 protected override void OnKeyUp(KeyEventArgs e){if(e.KeyCode==Keys.Space)held=false;}
 protected override void OnDeactivate(EventArgs e){held=false;base.OnDeactivate(e);}
 protected override void OnKeyDown(KeyEventArgs e){

  if(e.KeyCode==Keys.F11){
   bool full=FormBorderStyle==FormBorderStyle.None;
   WindowState=FormWindowState.Normal;FormBorderStyle=full?FormBorderStyle.Sizable:FormBorderStyle.None;
   if(!full)WindowState=FormWindowState.Maximized;return;
  }
  if(slot>=0){
   if(e.KeyCode==Keys.Enter)SaveScore();
   else if(e.KeyCode==Keys.Back && initials.Length>0)initials=initials.Substring(0,initials.Length-1);
   else if(initials.Length<5 && ((e.KeyValue>=65 && e.KeyValue<=90)||(e.KeyValue>=48 && e.KeyValue<=57)))initials+=(char)e.KeyValue;
   Invalidate();return;
  }
  if(e.KeyCode==Keys.M)mute=!mute;
  if(e.KeyCode!=Keys.Space || held || moving!=0 || clearTicks!=0)return;
  held=true;
  if(boot<68){boot=68;timer.Stop();}
  if(r.over){r=new Round();}
  else Roll();
  Invalidate();
 }
 void Print(Graphics g,int x,int y,string s){
  foreach(char c in s){if(font.ContainsKey(c))g.DrawImageUnscaled(font[c],x,y);x+=8;}
 }
 void Piece(Graphics g,int col,int row){
  int x=34+16*col,y=151-12*row;
  g.FillRectangle(paper,x-1,y,14,9);
  for(int j=0;j<9;j++){int d=Math.Max(0,Math.Abs(j-4)-1);g.FillRectangle(ink,x+d,y+j,2,1);g.FillRectangle(ink,x+10-d,y+j,2,1);}
 }
 protected override void OnPaint(PaintEventArgs e){
  using(var g=Graphics.FromImage(screen)){
   g.DrawImageUnscaled(original,0,0);
   // The model has already cleared the row. Hold the stack up until the wipe finishes.
   int rowShift=clearTicks==0?0:1;
   for(int i=0;i<6;i++){
    if(clearTicks>0 && i>=clearTicks/5)Piece(g,i,0);
    for(int j=0;j<r.h[i];j++)Piece(g,i,j+rowShift);
   }
   if(moving>0)Piece(g,moving-1,level);
   g.FillRectangle(paper,232,43,96,10);Print(g,232,43,r.score.ToString());
   g.FillRectangle(paper,232,55,96,10);Print(g,232,55,r.lines.ToString());
   if(moving+r.die>0){g.FillRectangle(paper,264,67,9,10);Print(g,264,67,(moving>0?moving:r.die).ToString());}
   g.FillRectangle(paper,176,115,156,46);
   for(int i=0;i<4;i++){Print(g,176,115+12*i,names[i]);Print(g,224,115+12*i,scores[i].ToString());}
   if(r.over){
    g.FillRectangle(paper,176,175,155,22);
    Print(g,176,175,slot>=0?"NAME "+initials.PadRight(5,'_'):"SPACE TO RETRY");
    if(slot>=0)Print(g,176,187,"ENTER TO SAVE");
    Print(g,176,31,"GAME OVER");
   }
   if(saveFailed)Print(g,176,103,"SAVE FAILED");

   if(boot<68){
    int y=19+12*(boot/4),x=boot%4*84;
    if(y==211)y=219;
    g.FillRectangle(paper,0,y+12,333,239);
    g.FillRectangle(paper,x,y,333,12);
    g.FillRectangle(ink,x,y+8,7,2);
   }
  }


  int scale=Math.Max(1,Math.Min(ClientSize.Width/333,ClientSize.Height/239));
  e.Graphics.InterpolationMode=InterpolationMode.NearestNeighbor;e.Graphics.PixelOffsetMode=PixelOffsetMode.Half;
  e.Graphics.DrawImage(screen,(ClientSize.Width-333*scale)/2,(ClientSize.Height-239*scale)/2,333*scale,239*scale);
 }
 [STAThread]static void Main(){Application.EnableVisualStyles();Application.Run(new Chestard());}
}




