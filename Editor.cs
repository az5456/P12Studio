// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;
using System.Linq;

partial class Editor:Form {
 TextBox input=new TextBox{WordWrap=false,Multiline=true,MaxLength=500,ScrollBars=ScrollBars.Both};
 ComboBox fonts=new ComboBox(), devices=new ComboBox();
 NumericUpDown size=new NumericUpDown{Minimum=6,Maximum=88,Value=64},height=new NumericUpDown{Minimum=4,Maximum=88,Value=88};
 NumericUpDown offset=new NumericUpDown{Minimum=-8,Maximum=8,Value=-8};
 Label offsetInfo=new Label();
 sealed class ToneSlider:TrackBar {
 public const int DefaultTone=145;
 int lastDown;
 Point previousClick;
 bool pending;
 public ToneSlider(){
 Minimum=1;Maximum=254;Value=DefaultTone;TickStyle=TickStyle.None;
 }
 protected override void WndProc(ref Message m){
 const int LeftDown=0x201,LeftDoubleClick=0x203;
 if(m.Msg==LeftDown||m.Msg==LeftDoubleClick){
 // Some native trackbars deliver two button-down messages instead of a double click.
 int now=Environment.TickCount;
 int xy=m.LParam.ToInt32();
 var point=new Point((short)xy,(short)(xy>>16));
 var area=SystemInformation.DoubleClickSize;
 if(m.Msg==LeftDoubleClick||(pending&&unchecked((uint)(now-lastDown))<=SystemInformation.DoubleClickTime
 &&Math.Abs(point.X-previousClick.X)*2<=area.Width&&Math.Abs(point.Y-previousClick.Y)*2<=area.Height)){
 pending=false;
 Value=DefaultTone;
 return;
 }
 pending=true;lastDown=now;previousClick=point;
 }
 base.WndProc(ref m);
 }
 }
 ToneSlider tone=new ToneSlider();
 CheckBox bold=new CheckBox{Text="Fett"}, italic=new CheckBox{Text="Kursiv"}, raster=new CheckBox{Text="Foto rastern"};
 PictureBox preview=new PictureBox{BackColor=Color.FromArgb(223,233,238),SizeMode=PictureBoxSizeMode.Zoom};
 Label info=new Label(),status=new Label(),file=new Label{Text="Kein Bild",AutoEllipsis=true};
 Bitmap photo,label;
 Button print,save,scan;
 bool busy;
 Color teal=Color.FromArgb(0,104,97);
 void Put(Control c,int x,int y,int w,int h){
 c.SetBounds(x,y,w,h);Controls.Add(c);
 }
 void Caption(string s,string en,string hu,int x,int y,int w){var c=new Label{ForeColor=Color.FromArgb(62,86,103)};Bind(c,s,en,hu);Put(c,x,y,w,24);}
 Button Btn(string s,string en,string hu,int x,int y,int w,EventHandler action){
 var b=new Button{Text=s,FlatStyle=FlatStyle.Flat,BackColor=Color.White,Cursor=Cursors.Hand};
 b.FlatAppearance.BorderColor=Color.LightSlateGray;Bind(b,s,en,hu);b.Click+=action;Put(b,x,y,w,37);return b;
 }
 struct LineStyle {
 public string Name;
 public int Height;
 public FontStyle Style;
 }
 readonly System.Collections.Generic.List<LineStyle> styles=new System.Collections.Generic.List<LineStyle>();
 LineStyle last;
 string previous="";
 bool syncing;
 Label current=new Label{ForeColor=Color.FromArgb(0,104,97),TextAlign=ContentAlignment.MiddleRight};
 int alignment;
 RadioButton[] buttons=new RadioButton[3];
 ToolTip hints=new ToolTip();
 NumericUpDown lineGap=new NumericUpDown{Maximum=64,Value=4},imageGap=new NumericUpDown{Maximum=800,Value=14};
 void AddAlignment(int index,string name){
 var b=buttons[index]=new RadioButton{Appearance=Appearance.Button,FlatStyle=FlatStyle.Flat,
 AccessibleName=name,BackColor=Color.White,UseVisualStyleBackColor=false};
 b.FlatAppearance.CheckedBackColor=Color.FromArgb(202,235,230);
 b.FlatAppearance.BorderColor=Color.LightSlateGray;
 b.Paint+=(sender,e)=>{
 int unit=Math.Max(1,b.ClientSize.Height/15);
 using(var brush=new SolidBrush(b.Checked?teal:ForeColor)){
 for(int i=0;i<4;i++){
 int width=(i%2==0?12:8)*unit;
 int x=(b.ClientSize.Width-12*unit)/2+(12*unit-width)*index/2;
 e.Graphics.FillRectangle(brush,x,(b.ClientSize.Height-10*unit)/2+i*3*unit,width,unit);
 }}
 };
 b.CheckedChanged+=delegate{if(b.Checked){alignment=index;Render();}};
 hints.SetToolTip(b,name);Put(b,80+index*46,302,43,32);
 }
 ComboBox side=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
 string settings=Path.Combine(Application.StartupPath,"settings.xml");
 void LoadPreferences(){
 try{
 var root=System.Xml.Linq.XElement.Load(settings);
 string code=(string)root.Element("Language");
 language.SelectedIndex=code=="hu"?2:code=="de"?1:0;
 string name=(string)root.Element("Font");
 if(name!=null&&fonts.Items.Contains(name))fonts.SelectedItem=name;
 int value;
 if(int.TryParse((string)root.Element("Height"),out value)&&value>=size.Minimum&&value<=size.Maximum)size.Value=value;
 if(int.TryParse((string)root.Element("Offset"),out value)&&value>=offset.Minimum&&value<=offset.Maximum)offset.Value=value;
 if(int.TryParse((string)root.Element("Alignment"),out value)&&value>=0&&value<=2)alignment=value;
 if(int.TryParse((string)root.Element("LineGap"),out value)&&value>=0&&value<=lineGap.Maximum)lineGap.Value=value;
 if(int.TryParse((string)root.Element("ImageGap"),out value)&&value>=0&&value<=imageGap.Maximum)imageGap.Value=value;
 if((string)root.Element("Side")=="right")side.SelectedIndex=1;
 }catch(IOException){}catch(System.Xml.XmlException){}catch(UnauthorizedAccessException){}
 last=ReadStyle();styles.Add(last);
 }
 void SavePreferences(){
 try{
 Directory.CreateDirectory(Path.GetDirectoryName(settings));
 new System.Xml.Linq.XElement("P12Studio",
 new System.Xml.Linq.XElement("Language",Hungarian?"hu":German?"de":"en"),
 new System.Xml.Linq.XElement("Font",last.Name),new System.Xml.Linq.XElement("Height",last.Height),
 new System.Xml.Linq.XElement("Alignment",alignment),
 new System.Xml.Linq.XElement("LineGap",(int)lineGap.Value),new System.Xml.Linq.XElement("ImageGap",(int)imageGap.Value),
 new System.Xml.Linq.XElement("Offset",(int)offset.Value),new System.Xml.Linq.XElement("Side",side.SelectedIndex==1?"right":"left")).Save(settings);
 }catch(Exception ex){MessageBox.Show(L("Einstellungen konnten nicht gespeichert werden. ","Could not save settings. ","Nem sikerült menteni a beállításokat. ")+ex.Message);}
 }
 LineStyle ReadStyle(){
 return new LineStyle{Name=fonts.Text,Height=(int)size.Value,Style=(bold.Checked?FontStyle.Bold:0)|(italic.Checked?FontStyle.Italic:0)};
 }
 int ActiveLine(){
 return Math.Max(0,Math.Min(styles.Count-1,input.GetLineFromCharIndex(input.SelectionStart)));
 }
 void SelectLine(){
 int i=ActiveLine();
 var f=styles[i];
 syncing=true;
 try{
 current.Text=L("Zeile ","Line ","Sor ")+(i+1)+L(" von "," of "," / ")+styles.Count;
 fonts.SelectedItem=f.Name;size.Value=f.Height;
 bold.Checked=(f.Style&FontStyle.Bold)!=0;italic.Checked=(f.Style&FontStyle.Italic)!=0;
 }finally{syncing=false;}
 }
 void EditStyle(object sender,EventArgs e){
 if(syncing)return;
 styles[ActiveLine()]=last=ReadStyle();Render();
 }
 void EditText(object sender,EventArgs e){
 string next=input.Text;
 int delta=next.Count(c=>c=='\n')+1-styles.Count;
 if(delta!=0){
 int pos=0;
 while(pos<previous.Length&&pos<next.Length&&pos<input.SelectionStart&&previous[pos]==next[pos])pos++;
 int line=previous.Substring(0,pos).Count(c=>c=='\n');
 if(delta>0)styles.InsertRange(line+1,Enumerable.Repeat(styles[line],delta));
 else{
 int start=Math.Min(line+1,styles.Count+delta);
 if((pos==0||previous[pos-1]=='\n')&&previous.Substring(pos).EndsWith(next.Substring(pos),StringComparison.Ordinal))start=line;
 styles.RemoveRange(start,-delta);
 }
 }
 previous=next;SelectLine();Render();
 }
 void HeaderImage(string name,int x,int y,int w,int h){
 var box=new PictureBox{AccessibleName=name=="Printer.png"?"P12":"P12 Studio"};
 using(var stream=typeof(Editor).Assembly.GetManifestResourceStream(name))
 using(var source=Image.FromStream(stream)){
 var scaled=new Bitmap(w,h);
 using(var g=Graphics.FromImage(scaled)){
 g.InterpolationMode=InterpolationMode.HighQualityBicubic;
 g.PixelOffsetMode=PixelOffsetMode.HighQuality;
 float ratio=Math.Min((float)w/source.Width,(float)h/source.Height);
 float width=source.Width*ratio,height=source.Height*ratio;
 g.DrawImage(source,(w-width)/2,(h-height)/2,width,height);
 }
 box.Image=scaled;box.Disposed+=delegate{scaled.Dispose();};
 }
 Put(box,x,y,w,h);
 }
 Editor(string preferencesPath=null){
 if(preferencesPath!=null)settings=preferencesPath;
 Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 Text="P12 Studio   •   0.12";Font=new Font("Segoe UI",10);ForeColor=Color.FromArgb(22,46,63);
 BackColor=Color.FromArgb(245,248,250);ClientSize=new Size(810,660);
 FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 HeaderImage("Printer.png",18,3,66,66);
 HeaderImage("Wordmark.png",87,0,234,70);
 devices.DropDownStyle=fonts.DropDownStyle=ComboBoxStyle.DropDownList;
 language.Items.AddRange(new object[]{"English","Deutsch","Magyar"});
 language.SelectedIndex=0;
 Put(language,640,7,145,28);
 Put(devices,370,46,260,32);scan=Btn("P12 suchen","Find P12","P12 keresése",640,41,145,delegate{Scan();});
 Caption("DRUCKVORSCHAU     /     12 mm","PRINT PREVIEW     /     12 mm","NYOMTATÁSI KÉP     /     12 mm",24,72,350);
 Put(preview,25,98,760,165);Put(info,25,272,760,27);
 Caption("Text","Text","Szöveg",20,309,59);
 AddAlignment(0,"Linksbündig");AddAlignment(1,"Zentriert");AddAlignment(2,"Rechtsbündig");
 Put(current,250,306,210,24);Put(input,25,338,435,81);
 Caption("Schriftart","Font","Betűtípus",24,432,185);Put(fonts,25,458,210,29);
 foreach(var f in FontFamily.Families)fonts.Items.Add(f.Name);
 fonts.SelectedItem="Segoe UI";if(fonts.SelectedIndex<0)fonts.SelectedIndex=0;
 Caption("Höhe (Punkte)","Height (dots)","Magasság (pont)",245,432,150);Put(size,245,458,77,30);
 Put(bold,325,456,89,30);Put(italic,414,456,72,30);
 Caption("Bild","Image","Kép",490,310,60);
 side.Items.AddRange(new object[]{"Links vom Text","Rechts vom Text"});side.SelectedIndex=0;
 Put(side,558,304,227,29);
 Btn("Bild öffnen …","Open image…","Kép megnyitása…",490,338,145,OpenImage);
 Btn("Entfernen","Remove","Eltávolítás",645,338,140,delegate{if(photo!=null)photo.Dispose();photo=null;file.Text=L("Kein Bild","No image","Nincs kép");Render();});
 Put(file,490,383,290,27);Caption("Höhe (Punkte)","Height (dots)","Magasság (pont)",490,415,130);Put(height,490,441,80,30);
 Put(raster,620,439,155,30);Caption("Hell","Light","Világos",490,484,58);Put(tone,548,480,169,39);hints.SetToolTip(tone,"Doppelklick zum Zurücksetzen");Caption("Dunkel","Dark","Sötét",722,484,65);
 Caption("Versatz (Punkte)","Offset (dots)","Eltolás (pont)",25,506,135);Put(offset,162,502,69,28);Put(offsetInfo,244,506,235,26);
 offset.ValueChanged+=Render;
 Caption("Zeilenabstand (Punkte)","Line spacing (dots)","Sorköz (pont)",25,544,196);Put(lineGap,225,540,80,30);
 Caption("Bildabstand (Punkte)","Image gap (dots)","Kép és szöveg köze (pont)",490,544,202);Put(imageGap,705,540,80,30);
 Put(status,25,580,435,73);
 save=Btn("PNG speichern","Save PNG","PNG mentése",490,590,145,SaveImage);print=Btn("Drucken","Print","Nyomtatás",645,590,140,Print);
 print.UseVisualStyleBackColor=false;print.BackColor=teal;print.ForeColor=Color.White;
 print.Font=new Font(Font,FontStyle.Bold);
 print.FlatAppearance.MouseOverBackColor=Color.FromArgb(0,116,107);
 print.FlatAppearance.MouseDownBackColor=Color.FromArgb(0,78,73);
 print.Paint+=(sender,e)=>{
 if(print.Enabled)return;
 e.Graphics.Clear(Color.FromArgb(221,230,233));
 TextRenderer.DrawText(e.Graphics,print.Text,print.Font,print.ClientRectangle,Color.FromArgb(66,84,94),
 TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
 };
 Bind(bold,"Fett","Bold","Félkövér");Bind(italic,"Kursiv","Italic","Dőlt");Bind(raster,"Foto rastern","Dither photo","Fotó raszterezése");
 LoadPreferences();SelectLine();
 input.TextChanged+=EditText;
 input.KeyUp+=delegate{SelectLine();};input.MouseUp+=delegate{SelectLine();};input.Leave+=delegate{SelectLine();};
 buttons[alignment].Checked=true;lineGap.ValueChanged+=Render;imageGap.ValueChanged+=Render;side.SelectedIndexChanged+=Render;fonts.SelectedIndexChanged+=EditStyle;size.ValueChanged+=EditStyle;height.ValueChanged+=Render;
 bold.CheckedChanged+=EditStyle;italic.CheckedChanged+=EditStyle;tone.ValueChanged+=Render;raster.CheckedChanged+=Render;
 devices.SelectedIndexChanged+=delegate{Ready();};
 FormClosing+=(s,e)=>{e.Cancel=busy;};
 FormClosed+=delegate{SavePreferences();};
 ApplyLanguage();
 language.SelectedIndexChanged+=delegate{ApplyLanguage();SavePreferences();};
 Scan();Render();ActiveControl=input;
 }
 readonly ComboBox language=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
 bool German {get{return language.SelectedIndex==1;}}
 bool Hungarian {get{return language.SelectedIndex==2;}}
 string L(string de,string en,string hu){return Hungarian?hu:German?de:en;}
 readonly System.Collections.Generic.List<Action> translations=new System.Collections.Generic.List<Action>();
 void Bind(Control control,string de,string en,string hu){
 translations.Add(delegate{control.Text=L(de,en,hu);});
 }
 Func<string> statusMessage;
 void SetStatus(Func<string> message){statusMessage=message;status.Text=message();}
 void ApplyLanguage(){
 foreach(var update in translations)update();
 language.AccessibleName=L("Sprache","Language","Nyelv");
 hints.SetToolTip(tone,L("Doppelklick zum Zurücksetzen","Double-click to reset","Dupla kattintás az alapérték visszaállításához"));
 string[] names={L("Linksbündig","Align left","Balra igazítás"),L("Zentriert","Center","Középre igazítás"),L("Rechtsbündig","Align right","Jobbra igazítás")};
 for(int i=0;i<3;i++){buttons[i].AccessibleName=names[i];hints.SetToolTip(buttons[i],names[i]);}
 int index=side.SelectedIndex;
 side.SelectedIndexChanged-=Render;
 side.SelectedIndex=-1;
 side.Items[0]=L("Links vom Text","Left of text","A szövegtől balra");
 side.Items[1]=L("Rechts vom Text","Right of text","A szövegtől jobbra");
 side.SelectedIndex=index;
 side.SelectedIndexChanged+=Render;
 if(photo==null)file.Text=L("Kein Bild","No image","Nincs kép");
 if(statusMessage!=null)status.Text=statusMessage();
 SelectLine();Render();
 }
 void Scan(){
 devices.Items.Clear();
 try{foreach(var d in Radio.Devices())devices.Items.Add(d);
 if(devices.Items.Count>0)devices.SelectedIndex=0;
 SetStatus(()=>devices.Items.Count==0?L("Bitte P12 in den Windows-Bluetooth-Einstellungen koppeln und erneut suchen.","Pair your P12 in Windows Bluetooth settings, then click Find P12.","Párosítsa a P12-t a Windows Bluetooth-beállításaiban, majd kattintson a „P12 keresése” gombra."):L("P12 in Windows gefunden. Verbindung beim Drucken.","P12 found in Windows. The printer will connect when you print.","A Windows felismerte a P12-t. A kapcsolat nyomtatáskor jön létre."));
 }catch(Exception e){SetStatus(()=>e.Message);}Ready();
 }
 void Ready(){print.Enabled=!busy&&label!=null&&devices.SelectedIndex>=0;save.Enabled=label!=null;scan.Enabled=devices.Enabled=!busy;}
 void OpenImage(object s,EventArgs e){
 using(var dlg=new OpenFileDialog{Filter=L("Bilddateien","Image files","Képfájlok")+"|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff"}){
 if(dlg.ShowDialog()!=DialogResult.OK)return;
 try{using(var src=Image.FromFile(dlg.FileName)){
 var next=new Bitmap(src);if(photo!=null)photo.Dispose();photo=next;file.Text=Path.GetFileName(dlg.FileName);}
 Render();}catch(Exception ex){MessageBox.Show(L("Bild konnte nicht geladen werden. ","Could not load image. ","Nem sikerült betölteni a képet. ")+ex.Message);}
 }}
 void SaveImage(object s,EventArgs e){
 using(var dlg=new SaveFileDialog{Filter="PNG|*.png",FileName=L("Etikett.png","Label.png","Címke.png")}){
 if(dlg.ShowDialog()==DialogResult.OK)try{label.Save(dlg.FileName,System.Drawing.Imaging.ImageFormat.Png);}catch(Exception ex){MessageBox.Show(ex.Message);}
 }}
 void Render(object sender=null,EventArgs args=null){
 preview.Image=null;if(label!=null)label.Dispose();label=null;
 try{
 int shift=(int)offset.Value;
 int limit=Math.Min(88,96-2*Math.Abs(shift));
 offsetInfo.Text=shift==0?L("Ohne Korrektur","No offset","Nincs eltolás"):string.Format(L("{0:0.###} mm nach {1}","{0:0.###} mm {1}","{0:0.###} mm {1}"),Math.Abs(shift)/8.0,shift<0?L("oben","up","felfelé"):L("unten","down","lefelé"));
 string t=input.Text.Trim();
 if(t==""&&photo==null){info.Text=L("Text eingeben oder ein Bild öffnen.","Enter text or open an image.","Írjon be szöveget, vagy nyisson meg egy képet.");return;}
 using(var path=new GraphicsPath()){
 int h=Math.Min(limit,(int)height.Value),w=photo==null?0:Math.Max(1,(int)Math.Round(photo.Width*(double)h/photo.Height));
 int gap=w>0&&t!=""?(int)imageGap.Value:0,tw=0;
 bool right=side.SelectedIndex==1;
 int total=0;
 if(t!=""){
 var lines=input.Text.Split('\n');
 int first=Array.FindIndex(lines,x=>!string.IsNullOrWhiteSpace(x));
 int end=Array.FindLastIndex(lines,x=>!string.IsNullOrWhiteSpace(x));
 int spacing=(int)lineGap.Value;
 total=(end-first)*spacing;
 for(int i=first;i<=end;i++)total+=styles[i].Height;
 float fit=Math.Min(1f,(float)limit/total);
 float top=(96-total*fit)/2;
 var rows=new System.Collections.Generic.List<GraphicsPath>();
 try{
 for(int i=first;i<=end;i++){
 var f=styles[i];
 string line=lines[i].Trim();
 if(line.Length>0){
 using(var row=new GraphicsPath())
 using(var family=new FontFamily(f.Name)){
 row.AddString(line,family,(int)f.Style,128,Point.Empty,StringFormat.GenericTypographic);
 var box=row.GetBounds();
 if(box.Height<=0)throw new Exception(L("Bitte eine andere Schrift wählen.","Please choose a different font.","Válasszon másik betűtípust."));
 float scale=f.Height*fit/box.Height;
 tw=Math.Max(tw,(int)Math.Ceiling(box.Width*scale));
 using(var m=new Matrix(scale,0,0,scale,8+(right?0:w+gap)-box.Left*scale,top-box.Top*scale))row.Transform(m);
 rows.Add((GraphicsPath)row.Clone());
 }}
 top+=(f.Height+spacing)*fit;
 }
 foreach(var row in rows){
 float dx=(tw-row.GetBounds().Width)*alignment/2f;
 using(var translation=new Matrix()){
 translation.Translate(dx,0);row.Transform(translation);
 }
 path.AddPath(row,false);
 }
 }finally{
 foreach(var row in rows)row.Dispose();
 }
 }
 int imageX=right?8+tw+gap:8;
 int length=w+gap+tw+16;
 if(length>8000)throw new Exception(L("Motiv länger als 1 m. Bitte Höhe verringern oder Text kürzen.","Design exceeds 1 m. Reduce the height or shorten the text.","A címke 1 méternél hosszabb. Csökkentse a magasságot, vagy rövidítse a szöveget."));
 var bmp=new Bitmap(length,96);
 using(var g=Graphics.FromImage(bmp)){
 g.Clear(Color.White);g.SmoothingMode=SmoothingMode.AntiAlias;g.InterpolationMode=InterpolationMode.HighQualityBicubic;
 g.PixelOffsetMode=PixelOffsetMode.HighQuality;
 if(photo!=null)g.DrawImage(photo,new Rectangle(imageX,(96-h)/2,w,h));
 if(t!="")g.FillPath(Brushes.Black,path);
 }
 bool ink=false;
 var err=new float[length+2];
 for(int y=0;y<96;y++){
 var next=new float[length+2];
 for(int x=0;x<length;x++){
 var c=bmp.GetPixel(x,y);bool img=x>=imageX&&x<imageX+w&&y>=(96-h)/2&&y<(96-h)/2+h;
 float v=(299*c.R+587*c.G+114*c.B)/1000f;
 if(img&&raster.Checked)v+=err[x+1];
 bool black=y>=(96-limit)/2&&y<(96+limit)/2&&v<(img?tone.Value:145);ink|=black;
 if(img&&raster.Checked){float d=(v-(black?0:255))/16;err[x+2]+=7*d;next[x]+=3*d;next[x+1]+=5*d;next[x+2]+=d;}
 bmp.SetPixel(x,y,black?Color.Black:Color.White);
 }err=next;
 }
 if(!ink){bmp.Dispose();throw new Exception(L("Kein Schwarz im Motiv. Bitte Kontrast oder Größe ändern.","No black pixels. Adjust contrast or size.","Nincs fekete képpont. Módosítsa a kontrasztot vagy a méretet."));}
 label=bmp;preview.Image=bmp;info.Text=string.Format(L("{0} × 96 Punkte    ·    ca. {1:0.0} mm Länge ohne Vorschub    ·    maximal {2} Punkte Motivhöhe","{0} × 96 dots    ·    approx. {1:0.0} mm excluding feed    ·    max. height {2} dots","{0} × 96 pont    ·    kb. {1:0.0} mm előtolás nélkül    ·    max. magasság: {2} pont"),length,length/8.0,limit);
 if((total>limit)||(photo!=null&&height.Value>limit))info.Text+=L("  (automatisch verkleinert)","  (scaled down)","  (kicsinyítve)");
 }
 }catch(Exception ex){info.Text=ex.Message;}finally{Ready();}
 }
 public static byte[] Job(Bitmap b,int shift,bool german=false,bool hungarian=false){
 if(Math.Abs(shift)>8||b.Height!=96)throw new ArgumentOutOfRangeException();
 // Apply mechanical alignment only to the printer stream. Preview and PNG stay centred.
 int n=b.Width;var bytes=new byte[10+n*12];
 byte[] header={27,64,29,118,48,0,12,0,(byte)n,(byte)(n>>8)};header.CopyTo(bytes,0);
 for(int x=0;x<n;x++)for(int y=0;y<96;y++)if(b.GetPixel(x,y).R==0){
 int row=y+shift;
 if(row<0||row>=96)throw new InvalidOperationException(hungarian?"A címke túlnyúlik a nyomtatható területen.":german?"Motiv liegt außerhalb des Druckbereichs.":"Design exceeds the printable area.");
 bytes[10+12*x+(95-row)/8]|=(byte)(1<<(row%8));
 }
 return bytes;
 }
 async void Print(object s,EventArgs e){
 var device=(Radio)devices.SelectedItem;byte[] data;
 try{data=Job(label,(int)offset.Value,German,Hungarian);}catch(Exception ex){MessageBox.Show(ex.Message);return;}
 busy=true;Ready();SetStatus(()=>L("Druckdaten werden übertragen …","Sending print data…","Nyomtatási adatok küldése…"));
 bool german=German,hungarian=Hungarian;
 double seconds=0;
 try{await Task.Run(delegate{
 using(device){
 device.Open(german,hungarian);
 foreach(byte[] cmd in new[]{new byte[]{31,17,56},new byte[]{31,17,17,31,17,18,31,17,9,31,17,19},new byte[]{31,17,9},new byte[]{31,17,25,31,17,17},new byte[]{31,17,25},new byte[]{31,17,7}}){device.Send(cmd);System.Threading.Thread.Sleep(60);}
 var timer=System.Diagnostics.Stopwatch.StartNew();
 device.Send(data);
 seconds=timer.Elapsed.TotalSeconds;
 device.Send(new byte[]{27,100,13,27,100,13});
 }
 });SetStatus(()=>string.Format(L("Gesendet in {0:0.00} s  ·  {1:0.0} kB/s. Bitte Ausdruck prüfen.","Sent in {0:0.00} s  ·  {1:0.0} kB/s. Check the printout.","Elküldve {0:0.00} mp alatt  ·  {1:0.0} kB/s. Ellenőrizze a nyomatot."),seconds,data.Length/1000.0/Math.Max(0.001,seconds)));
 }catch(Exception ex){SetStatus(()=>L("Übertragung fehlgeschlagen. ","Transfer failed. ","Az átvitel sikertelen. ")+ex.Message);MessageBox.Show(status.Text+L("\nBitte Drucker einschalten und Handy-App trennen.","\nTurn on the printer and disconnect the mobile app.","\nKapcsolja be a nyomtatót, és bontsa a kapcsolatot a mobilalkalmazásban."));}
 finally{busy=false;Ready();}
 }
 [STAThread] static void Main(string[] args){
 Application.EnableVisualStyles();
 try{using(var f=new Editor()){
 Application.Run(f); }}catch(Exception ex){MessageBox.Show(ex.Message);} } }












