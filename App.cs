using System;
using System.Linq;
using System.Windows.Media;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Controls.Primitives;

using System.Net.NetworkInformation;
using System.Threading.Tasks;


using N = System.Net.NetworkInformation.NetworkInterface;
[assembly:System.Reflection.AssemblyTitle("DNS Changer")]
class App : Window {
 static string[][] profiles = {
 new[]{"Automático (DHCP)","","","",""},
 new[]{"Cloudflare","1.1.1.1","1.0.0.1","2606:4700:4700::1111","2606:4700:4700::1001"},
 new[]{"Google","8.8.8.8","8.8.4.4","2001:4860:4860::8888","2001:4860:4860::8844"},
 new[]{"Quad9","9.9.9.9","149.112.112.112","2620:fe::fe","2620:fe::9"} };
 static N[] Networks(){
 return N.GetAllNetworkInterfaces().Where(n=>n.OperationalStatus==OperationalStatus.Up &&
 n.NetworkInterfaceType!=NetworkInterfaceType.Loopback && n.NetworkInterfaceType!=NetworkInterfaceType.Tunnel &&
 n.Supports(NetworkInterfaceComponent.IPv4)).OrderByDescending(n=>n.Name=="Ethernet").ThenByDescending(n=>n.GetIPProperties().GatewayAddresses.Count>0).ToArray();
 }
 static string[] Plan(int index,int profile,bool six){
 var p=profiles[profile];
 string prefix="interface ipv"+(six?"6":"4");
 string set=prefix+" set dnsservers name="+index+" source=";
 int i=six?3:1;
 if(profile==0)return new[]{set+"dhcp"};
 return new[]{set+"static address="+p[i]+" validate=no",prefix+" add dnsservers name="+index+" address="+p[i+1]+" index=2 validate=no"};
 }
 static int Change(string[] a){
 var n=Networks().Single(x=>x.Id==a[1]);
 int profile=int.Parse(a[2]);
 var ip=n.GetIPProperties();
 var commands=Plan(ip.GetIPv4Properties().Index,profile,false);
 if(a[3]=="both")commands=commands.Concat(Plan(ip.GetIPv6Properties().Index,profile,true)).ToArray();
 foreach(string c in commands){
 var info=new ProcessStartInfo(System.IO.Path.Combine(Environment.SystemDirectory,"netsh.exe"),c){UseShellExecute=false,CreateNoWindow=true};
 using(var proc=Process.Start(info)){proc.WaitForExit();if(proc.ExitCode!=0)return 2;}
 }
 return 0;
 }

 const string white="#F6F3FF", muted="#B4AEC6",accent="#C1A2FF",field="#252331";
 static Brush B(string c){return (Brush)new BrushConverter().ConvertFromString(c);}
 static TextBlock T(string s,double size=13,string color=white,bool bold=false){
 return new TextBlock{Text=s,FontSize=size,Foreground=B(color),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center,TextWrapping=TextWrapping.Wrap};}
 static Border Box(UIElement e,string color,int r,int pad){
 return new Border{Child=e,Background=B(color),Padding=new Thickness(pad),CornerRadius=new CornerRadius(r)};}
 static Button Btn(object text,string color=field,int height=38){
 var b=new Button{Content=text,Height=height,Foreground=B(white),Background=B(color),Cursor=Cursors.Hand,FontWeight=FontWeights.SemiBold};
 var frame=new FrameworkElementFactory(typeof(Border));
 frame.SetValue(Border.CornerRadiusProperty,new CornerRadius(10));
 frame.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(Control.BackgroundProperty));
 var content=new FrameworkElementFactory(typeof(ContentPresenter));
 content.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);
 content.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
 frame.AppendChild(content);b.Template=new ControlTemplate(typeof(Button)){VisualTree=frame};
 b.MouseEnter+=delegate{b.Opacity=.78;};b.MouseLeave+=delegate{b.Opacity=1;};return b;}
 static void Add(Panel panel,FrameworkElement item,int gap=0){item.Margin=new Thickness(0,gap,0,0);panel.Children.Add(item);}
 static DockPanel Row(UIElement left,params UIElement[] right){
 var row=new DockPanel();
 foreach(var e in right){DockPanel.SetDock(e,Dock.Right);row.Children.Add(e);}row.Children.Add(left);return row;}
 N[] nets;int selected=1;
 Button net=Btn(""),apply=Btn("Aplicar DNS","#7643DE",46),toggle=Btn("",field,28);
 Button[] cards=new Button[4];
 TextBlock current=T("",13,muted),preview=T("",13,muted),status=T("",12,accent),badge=T("",12,accent,true);
 bool both;
 ContextMenu NetworkMenu(){
 var menu=new ContextMenu{PlacementTarget=net,Placement=PlacementMode.Bottom,
 Width=net.ActualWidth,VerticalOffset=5,FontFamily=FontFamily,HasDropShadow=false};
 var shell=new FrameworkElementFactory(typeof(Border));
 shell.SetValue(Border.BackgroundProperty,B("#201E2C"));
 shell.SetValue(Border.BorderBrushProperty,B("#493D62"));
 shell.SetValue(Border.BorderThicknessProperty,new Thickness(1));
 shell.SetValue(Border.PaddingProperty,new Thickness(5));
 shell.SetValue(Border.CornerRadiusProperty,new CornerRadius(12));
 var scroll=new FrameworkElementFactory(typeof(ScrollViewer));
 scroll.SetValue(ScrollViewer.VerticalScrollBarVisibilityProperty,ScrollBarVisibility.Auto);
 scroll.SetValue(FrameworkElement.MaxHeightProperty,240.0);
 scroll.AppendChild(new FrameworkElementFactory(typeof(ItemsPresenter)));
 shell.AppendChild(scroll);
 menu.Template=new ControlTemplate(typeof(ContextMenu)){VisualTree=shell};
 foreach(var n in nets){
 bool chosen=n.Id==active.Id;
 var mark=T(chosen?"\uE73E":"",14,accent);
 mark.FontFamily=new FontFamily("Segoe MDL2 Assets");
 mark.VerticalAlignment=VerticalAlignment.Center;
 var name=T(n.Name,13,chosen?"#E6D8FF":white,chosen);
 name.TextTrimming=TextTrimming.CharacterEllipsis;
 name.VerticalAlignment=VerticalAlignment.Center;
 var item=new MenuItem{Header=Row(name,mark),Height=36,Margin=new Thickness(0,1,0,1),
 Cursor=Cursors.Hand,Background=chosen?B("#3B2B58"):Brushes.Transparent};
 System.Windows.Automation.AutomationProperties.SetName(item,n.Name);
 var frame=new FrameworkElementFactory(typeof(Border));
 frame.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(Control.BackgroundProperty));
 frame.SetValue(Border.PaddingProperty,new Thickness(12,0,12,0));
 frame.SetValue(Border.CornerRadiusProperty,new CornerRadius(8));
 var label=new FrameworkElementFactory(typeof(ContentPresenter));
 label.SetValue(ContentPresenter.ContentSourceProperty,"Header");
 frame.AppendChild(label);
 var template=new ControlTemplate(typeof(MenuItem)){VisualTree=frame};
 var hover=new Trigger{Property=MenuItem.IsHighlightedProperty,Value=true};
 hover.Setters.Add(new Setter(Control.BackgroundProperty,B(chosen?"#49346C":"#322D44")));
 template.Triggers.Add(hover);
 item.Template=template;
 item.Click+=delegate{active=n;Display();};
 menu.Items.Add(item);
 }
 return menu;
 }
 App(){
 Title="DNS Changer";Width=560;SizeToContent=SizeToContent.Height;WindowStartupLocation=WindowStartupLocation.CenterScreen;
 WindowStyle=WindowStyle.None;AllowsTransparency=true;ResizeMode=ResizeMode.NoResize;Background=Brushes.Transparent;
 FontFamily=new FontFamily("Segoe UI");FontSize=13;UseLayoutRounding=true;
 var root=new StackPanel();var shell=Box(root,"#100F17",18,22);shell.BorderBrush=B("#403650");shell.BorderThickness=new Thickness(1);Content=shell;
 var close=Btn("✕","#100F17",34);close.Width=34;close.Click+=delegate{Close();};
 var mini=Btn("—","#100F17",34);mini.Width=34;mini.Click+=delegate{WindowState=WindowState.Minimized;};
 var title=T("DNS Changer",22,white,true);
 var image=new System.Windows.Media.Imaging.BitmapImage();
 using(var stream=typeof(App).Assembly.GetManifestResourceStream("icon.png")){
 image.BeginInit();image.CacheOption=System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
 image.StreamSource=stream;image.EndInit();image.Freeze();}
 Icon=image;
 var logo=new Image{Source=image,Width=46,Height=46};
 var brand=new StackPanel{Orientation=Orientation.Horizontal};brand.Children.Add(logo);title.Margin=new Thickness(12,0,0,0);brand.Children.Add(title);
 var pill=Box(badge,"#2D2344",16,9);pill.VerticalAlignment=VerticalAlignment.Center;pill.Margin=new Thickness(0,0,12,0);
 var header=Row(brand,close,mini,pill);header.Background=Brushes.Transparent;header.MouseLeftButtonDown+=delegate{DragMove();};Add(root,header);
 var network=new StackPanel();Add(root,Box(network,"#1B1925",18,17),19);
 var refresh=Btn("\uE72C",field,38);refresh.FontFamily=new FontFamily("Segoe MDL2 Assets");refresh.Width=40;refresh.Margin=new Thickness(8,0,0,0);refresh.ToolTip="Atualizar conexões";refresh.Click+=delegate{Reload();};
 Add(network,T("Conexão",16,white,true));Add(network,Row(net,refresh),10);
 net.Click+=delegate{NetworkMenu().IsOpen=true;};
 current.MaxHeight=62;current.TextTrimming=TextTrimming.CharacterEllipsis;Add(network,current,11);
 var panel=new StackPanel();Add(root,Box(panel,"#1B1925",18,17),12);
 Add(panel,T("Provedor de DNS",16,white,true));
 var grid=new UniformGrid{Columns=2,Rows=2};Add(panel,grid,8);
 for(int j=0;j<4;j++){
 int i=(j+1)%4;var stack=new StackPanel{Width=184};
 Add(stack,T(i==0?"Automático":profiles[i][0],15,white,true));
 Add(stack,T(i==0?"Receber da rede (DHCP)":profiles[i][1]+"   /   "+profiles[i][2],12,"#D4CDE6"),3);
 var card=cards[i]=Btn(stack,field,66);card.Margin=new Thickness(3);card.Click+=delegate{selected=i;Display();};grid.Children.Add(card);}
 toggle.Width=92;toggle.Click+=delegate{both=!both;Display();};
 Add(panel,Row(T("Alterar também o IPv6",14),toggle),13);Add(panel,preview,7);
 Add(root,apply,16);apply.Click+=async delegate{await Apply();};status.TextAlignment=TextAlignment.Center;Add(root,status,9);
 Reload();
 }
 N active;
 void Reload(){
 nets=Networks();active=nets.FirstOrDefault(x=>active!=null&&x.Id==active.Id)??nets.FirstOrDefault();Display();}
 void Display(){
 badge.Text=active==null?"Sem conexão":"●  Conectado";
 net.IsEnabled=apply.IsEnabled=active!=null;
 net.Content=active==null?"Nenhuma conexão ativa":active.Name+"     ▾";
 var dns=active==null?"":string.Join("   ·   ",active.GetIPProperties().DnsAddresses.Select(d=>d.ToString()).Distinct());
 current.Text="DNS atual    "+(dns.Length==0?"Nenhum":dns);current.ToolTip=current.Text;
 for(int i=0;i<4;i++)cards[i].Background=B(i==selected?"#553B87":field);
 toggle.IsEnabled=active!=null&&active.Supports(NetworkInterfaceComponent.IPv6);
 both=both&&toggle.IsEnabled;toggle.Content=both?"●  Ativado":"Desativado";toggle.Background=B(both?"#7643DE":field);
 preview.Text=!both?"Somente o IPv4 será alterado.":selected==0?"IPv4 e IPv6 automáticos.":profiles[selected][3]+"    /    "+profiles[selected][4];
 apply.Content=selected==0?"Restaurar DNS automático":"Aplicar "+profiles[selected][0];
 status.Text=active==null?"Atualize a lista de conexões.":"O Windows pedirá autorização ao aplicar.";
 }
 async Task Apply(){
 var n=this.active;int p=selected;
 IsEnabled=false;status.Text="Aguardando autorização do Windows…";
 try{
 var info=new ProcessStartInfo(System.Reflection.Assembly.GetExecutingAssembly().Location,"/apply "+n.Id+" "+p+(both?" both":" v4")){Verb="runas",UseShellExecute=true};
 using(var proc=Process.Start(info)){
 status.Text="Aplicando DNS…";await Task.Run(()=>proc.WaitForExit());
 await Task.Delay(600);Reload();
 var active=nets.FirstOrDefault(x=>x.Id==n.Id);
 bool ok=proc.ExitCode==0 && active!=null;
 if(ok && p!=0){
 var dns=active.GetIPProperties().DnsAddresses;
 ok=profiles[p].Skip(1).Take(both?4:2).All(s=>dns.Contains(System.Net.IPAddress.Parse(s)));
 }
 status.Text=ok?"DNS aplicado em "+n.Name+".":"Alteração incompleta ou não confirmada. Confira o DNS atual ou aplique Automático.";
 }
 }catch(System.ComponentModel.Win32Exception e){status.Text=e.NativeErrorCode==1223?"Alteração cancelada.":e.Message;}
 catch(Exception e){status.Text=e.Message;}
 finally{IsEnabled=true;}
 }

 static void SavePreview(App f){var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap(560,(int)f.ActualHeight,96,96,PixelFormats.Pbgra32);bmp.Render(f);var enc=new System.Windows.Media.Imaging.PngBitmapEncoder();enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));using(var stream=System.IO.File.Create("preview.png"))enc.Save(stream);}
 [STAThread] static int Main(string[] args){
 try{
 if(args.Length==4&&args[0]=="/apply")return Change(args);
 var app=new Application();var f=new App();
 if(args.Length==1&&(args[0]=="/test"||args[0]=="/demo")){
 f.Show();f.UpdateLayout();
 if(f.active==null||!f.current.Text.Contains("DNS atual"))return 2;
 if(args[0]=="/demo"){
 f.net.Content="Ethernet     \u25BE";f.current.Text="DNS atual    1.1.1.1   \u00B7   1.0.0.1";
 f.UpdateLayout();SavePreview(f);f.Close();return 0;
 }
 for(int i=0;i<4;i++){
 f.cards[i].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 for(int k=0;k<2;k++){
 f.toggle.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));f.UpdateLayout();
 if(f.selected!=i||Plan(11,i,f.both).Length!=(i==0?1:2)||f.ActualHeight>SystemParameters.WorkArea.Height)return 3;
 }}
 var menu=f.NetworkMenu();menu.IsOpen=true;menu.UpdateLayout();
 if(menu.Items.Count!=f.nets.Length||menu.ActualWidth<1)return 4;
 var snap=new System.Windows.Media.Imaging.RenderTargetBitmap((int)Math.Ceiling(menu.ActualWidth),(int)Math.Ceiling(menu.ActualHeight),96,96,PixelFormats.Pbgra32);
 snap.Render(menu);
 var png=new System.Windows.Media.Imaging.PngBitmapEncoder();
 png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(snap));
 using(var file=System.IO.File.Create("menu.png"))png.Save(file);
 menu.IsOpen=false;
 for(int i=0;i<f.nets.Length;i++){
 ((MenuItem)menu.Items[i]).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
 if(f.active.Id!=f.nets[i].Id)return 5;
 }
 f.active=f.nets[0];
 f.Reload();f.selected=1;f.Display();f.UpdateLayout();SavePreview(f);f.Close();return 0;}
 return app.Run(f);
 }catch(Exception e){if(args.Length==0)MessageBox.Show(e.Message);else if(args.Length==1)System.IO.File.WriteAllText("test-error.log",e.ToString());return 1;}
 }
}




