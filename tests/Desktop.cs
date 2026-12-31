using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Automation;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static T Child<T>(DependencyObject node) where T : DependencyObject
        {
            if (node is T) return (T)node;
            for (int i=0;i<VisualTreeHelper.GetChildrenCount(node);++i)
            {
                var match=Child<T>(VisualTreeHelper.GetChild(node,i));
                if (match!=null) return match;
            }
            return null;
        }
        private static void SavePanel(string name,FrameworkElement view)
        {
            view.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
            Save(name,view,(int)Math.Ceiling(view.DesiredSize.Width),(int)Math.Ceiling(view.DesiredSize.Height));
        }
        private static void Press(FrameworkElement host,string label)
        {
            var button=FindButton(host,label);
            Check(button!=null && button.IsEnabled,"available control "+label);
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            host.UpdateLayout();
        }
        private static void DialogChecks(Words w,Slice sample,Slice dense,string suffix)
        {
            var app = new Dashboard();
            foreach (bool night in new [] {false,true})
            {
                app.SetTheme(night);
                string tag=(night ? "-night-" : "-")+suffix;
                var dialogs=new Dialogs(null,app,w);
                Slice received=null;
                Preset setup=Preset.Custom;
                var guide=dialogs.BookView(Casebook.All[0],s=>received=s,p=>setup=p);
                SavePanel("book-start"+tag,guide);
                Press(guide,CaseFile.Answer(w,0));
                SavePanel("book"+tag,guide);
                var cardView=dialogs.CardPreview(Casebook.All[0],2);
                SavePanel("book-card-preview"+tag,cardView);
                Press(cardView,w.T("Back","返回"));
                if (!night)
                    System.IO.File.WriteAllBytes("build/previews/case-card-"+suffix+".png",Art.Encode(CaseCard.ImageOf(Casebook.All[0],w,2)));
                var search=Child<TextBox>(guide);
                Check(search!=null && !search.IsUndoEnabled,"guide search does not keep undo");
                search.Text="does-not-exist"; guide.UpdateLayout();
                Press(guide,w.T("Show all cases","显示全部案例"));
                Check(search.Text=="","clear empty guide search");
                foreach(var caseItem in Casebook.All)
                {
                    if(!night)
                    {
                        for(int branch=-1;branch<=2;branch++)
                        {
                            var png=CaseCard.ImageOf(caseItem,w,branch);
                            Check(png.PixelWidth==1080 && png.PixelHeight==1350,"portrait case card");
                            if(Array.IndexOf(Environment.GetCommandLineArgs(),"--cards")>=0)
                            {
                                System.IO.Directory.CreateDirectory("build/guide-cards");
                                System.IO.File.WriteAllBytes("build/guide-cards/"+caseItem.Number+"-"+suffix+"-"+branch+".png",Art.Encode(png));
                            }
                        }
                    }
                    search.Text=caseItem.Number;
                    guide.UpdateLayout();
                    Press(guide,caseItem.Number+" · "+caseItem.Text(w).Title);
                    for (int index=0;index<3;index++) Press(guide,CaseFile.Answer(w,index));
                    Press(guide,w.T("Preview Markdown","预览 Markdown"));
                    Press(guide,w.T("Hide Markdown","收起 Markdown"));
                    Press(guide,w.T("Use preset","使用预设"));
                    Check(setup==caseItem.Setup,"preset for "+caseItem.Number);
                    Press(guide,w.T("Open sample","打开示例"));
                    Check(received!=null && received.Demo && received.Code==caseItem.Code,"sample "+caseItem.Number);
                    if (caseItem.Number=="O01" || caseItem.Number=="U02") SavePanel("book-"+caseItem.Number+tag,guide);
                }
                var locked=dialogs.BookView(Casebook.All[2],s=>{},null);
                SavePanel("book-locked"+tag,locked);
                Check(!FindButton(locked,w.T("Use preset","使用预设")).IsEnabled,"guide preserves an existing watch");
                received=null;
                var reader=dialogs.ReaderView(s=>received=s);
                SavePanel("read-dialog"+tag,reader);
                var entry=Child<TextBox>(reader);
                entry.Text="untrusted incomplete input";
                Press(reader,w.T("Open replay","查看回放"));
                Check(received==null,"malformed code stays in the dialog");
                Press(reader,w.T("Try a sample","填入示例"));
                Check(entry.Text==sample.Code,"sample button fills LB2");
                Press(reader,w.T("Open replay","查看回放"));
                Check(received!=null && received.Code==sample.Code,"read masked sample");
                ClipPair ab=null;
                var incoming=dialogs.ReaderView(s=>received=s,p=>ab=p);
                SavePanel("read-pair"+tag,incoming);
                Press(incoming,w.T("Try A/B","双段示例"));
                Check(Child<TextBox>(incoming).Text==DemoPair,"dual sample inserted");
                Press(incoming,w.T("Open replay","查看回放"));
                Check(ab!=null && ab.Code==DemoPair,"paste into comparison reader");
                var g=Demo.Patterns().Ordered()[0];
                var selection=new PairSelection(g,g.Latest,null,true);
                var review=dialogs.PairView(selection);
                SavePanel("pair"+tag,review);
                Check(Child<PairCard>(review)!=null,"masked pair image opens first");
                var accessible=System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(Child<PairCard>(review));
                Check(accessible!=null && accessible.GetName().Contains("+460 ms") &&
                    accessible.GetName().Contains(w.PairHeadline(ab)) && !accessible.GetName().Contains("Orbit"),
                    "assistive technology can read the masked chart");
                Press(review,w.T("Swap","交换"));
                Check(selection.Left==3 && selection.Right==2,"swap clips");
                Press(review,w.Lane(Track.Focus));
                Check(selection.Lane==Track.Focus && selection.Right==2,"inspect new lane without changing selection");
                Press(review,w.T("View Markdown","预览 Markdown"));
                SavePanel("markdown"+tag,review);
                Check(Child<TextBox>(review).Text==w.PairReport(selection.Current).Replace("\r\n","\n") ||
                    Child<TextBox>(review).Text==w.PairReport(selection.Current),"complete table preview");
                Press(review,w.T("View image","预览图片"));
                var external=dialogs.PairView(new PairSelection(ab));
                SavePanel("received"+tag,external);
                Check(Child<ComboBox>(external)==null && FindButton(external,w.T("Swap","交换"))==null,"no capture selectors on incoming pairs");
                if (!night) File.WriteAllBytes("build/previews/pair-card-"+suffix+".png",Art.Encode(PairCard.ImageOf(ab,w)));
                var raw=dense.WithSpacing(null);
                var maxPair=new ClipPair(raw,raw,'R',Track.Output);
                SavePanel("pair-dense"+tag,dialogs.PairView(new PairSelection(maxPair)));
                FileViewChecks(dialogs,w,tag);
                var share=dialogs.ShareView(sample);
                SavePanel("share-dialog"+tag,share);
                var box=Child<CheckBox>(share);
                Check(box!=null && box.IsChecked==true,"sharing has spacing opt out");
                Check(Child<TextBox>(share).Text==sample.Code,"share code in preview");
                Press(share,w.T("Preview copied text","预览复制的文字"));
                Check(Child<TextBox>(share).Text==w.Summary(sample),"full masked summary matches clipboard");
                box.IsChecked=false;
                share.UpdateLayout();
                Check(Child<TextBox>(share).Text==w.Summary(sample.WithSpacing(null)),"no gaps after opt out");
                Press(share,w.T("Show image preview","预览图片"));
                share.UpdateLayout();
                Check(Child<TextBox>(share).Text==sample.WithSpacing(null).Code,"LB1 in preview");
                box.IsChecked=true;
                share.UpdateLayout();
                Check(Child<TextBox>(share).Text==sample.Code,"LB2 restored");
                var large=dialogs.ShareView(dense);
                SavePanel("dense-dialog"+tag,large);
                var code=Child<TextBox>(large);
                Check(code.IsReadOnly && code.Text==dense.Code,"long code selectable");
                Check(code.ExtentHeight<=code.ViewportHeight+1,"wrapped code fits");
                SavePanel("help-dialog"+tag,dialogs.HelpView(w.T("4 tracks active   ·   Memory only","4 条轨道可用   ·   仅在内存中保留")));
            }
        }
        private static void NewViews(Words w, Frame demo, PointEvent selected, string suffix)
        {
            var app = new Dashboard();
            foreach (Size viewport in new [] {new Size(710,461),new Size(860,1070),new Size(1366,680),new Size(1850,520)})
            {
                var canvas=Dashboard.LayoutSize(viewport.Width,viewport.Height);
                Check(canvas.Width>=Dashboard.MinWidth-.01 && canvas.Height>=Dashboard.MinHeight-.01,"fits small work area");
                Check(Math.Abs(canvas.Width/canvas.Height-viewport.Width/viewport.Height)<.001,"fills wide and tall windows");
                Check(canvas==viewport || Math.Abs(canvas.Width-Dashboard.MinWidth)<.001 || Math.Abs(canvas.Height-Dashboard.MinHeight)<.001,
                    "no scaling unless needed");
            }
            var session = new Session();
            session.ShowDemo();
            Frame frame = session.View(0);
            string off = w.T("Fictional events   ·   Sensors off","示例数据   ·   未开启观察");
            string on = w.T("4 tracks active   ·   Memory only","4 条轨道可用   ·   仅在内存中保留");
            Action paint = delegate {
                frame=session.View(60000);
                app.Show(w,frame,session.Selection(frame),session.Filter,session.Mode,session.Running,true,
                    session.Running ? on : off,session.Synthetic,session.Received,null,false,0,session.Search);
                app.Root.UpdateLayout();
            };
            app.Find += text => { session.Find(text); paint(); };
            app.Choose += e=> {session.Choose(frame,e); paint();};
            app.Filter += lane=> {session.FilterBy(lane); paint();};
            Action<string> press = id=> {
                Check(app.B(id).IsEnabled,"available: "+id);
                app.B(id).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                app.Root.UpdateLayout();
            };
            paint();
            Save("compact-"+suffix,app.Root,Dashboard.MinWidth,Dashboard.MinHeight);
            var plot=(Plot)app.Get<Grid>("PlotHost").Children[0];
            var current=plot.Selected;
            var input=app.Get<TextBox>("Search");
            input.Text="Overlay";
            Check(app.Log.Items.Count==6 && plot.Selected==current && !input.IsUndoEnabled,"match both directions without undo history");
            Save("search-"+suffix,app.Root,Dashboard.Width,Dashboard.Height);
            app.MoveMatch(false);
            Check(plot.Selected==frame.Events[16],"next match follows sort");
            app.MoveMatch(true);
            Check(plot.Selected==current,"previous match");
            press("Order");
            app.MoveMatch(false);
            Check(plot.Selected==frame.Events[6],"wrap when oldest first");
            press("Order");
            input.Text="USB";
            Check(app.Log.Items.Count==4 && plot.Selected==frame.Events[14],"USB label on two tracks");
            press("FocusFilter");
            Check(app.Log.Items.Count==0 && plot.Selected==null && !app.B("Share").IsEnabled,"no-match cannot share");
            Save("no-match-"+suffix,app.Root,Dashboard.MinWidth,Dashboard.MinHeight);
            press("All");
            press("ClearSearch");
            Check(input.Text=="" && app.Log.Items.Count==18 && plot.Selected==current,"reset query");
            press("Zoom");
            Check(plot.Small && plot.Origin==current.At,"zoom centered");
            Check(Math.Abs(plot.X(current.At+420)-plot.X(current.At))>40,"420ms is legible");
            Save("zoom-"+suffix,app.Root,Dashboard.Width,Dashboard.Height);
            double focusY=28+(plot.ActualHeight-29)/8;
            Check(plot.Hit(new Point(plot.X(current.At),focusY))==current,"selected focus target");
            Check(plot.Hit(new Point(plot.X(current.At-207),focusY))==frame.Events[16],"duration hit");
            Check(plot.Hit(new Point(plot.X(current.At+1200),focusY))==null,"unobserved focus not extended");
            press("Order");
            Check(((LogRow)app.Log.Items[0]).Source==frame.Events.First() && plot.Selected==current,"ordered selection");
            press("Order");
            press("Overview");
            Check(!plot.Small && plot.Origin==frame.End,"zoom out");
            press("UsbFilter");
            Check(app.Log.Items.Count==2 && plot.Selected.Kind==Kind.UsbOut,"filter USB");
            press("All");
            app.SetTheme(true);
            paint();
            Save("night-"+suffix,app.Root,Dashboard.Width,Dashboard.Height);
            Check(app.Log.Items.Count==18 && plot.Selected==current && app.Colors.Night,"dark view selection");
            var watch=Demo.Patterns();
            app.Navigate(watch,true,true,false,0);
            Save("repeat-night-"+suffix,app.Root,Dashboard.Width,Dashboard.Height);
            var clip=app.Repeats.Selected();
            Check(clip!=null && clip.Rhythm.Example==3,"last of 4");
            ClickDemo(app.Root,w.T("Compare Sound","对照声音"));
            Check(app.Repeats.Selected().Rhythm.Example==3,"measure without selecting a different clip");
            ClickDemo(app.Root,w.T("Compare Output","对照输出"));
            ClickDemo(app.Root,w.T("Capture 1","片段 1"));
            Check(app.Repeats.Selected().Rhythm.Example==0,"first of 4");
            ClickDemo(app.Root,w.T("One clip","单段详情"));
            Save("individual-"+suffix,app.Root,Dashboard.Width,Dashboard.Height);
            Check(app.Repeats.Selected().Rhythm.Example==0,"preserve selection on detail");
            ClickDemo(app.Root,w.T("Compare","对齐对照"));
            app.SetTheme(false);
            app.Navigate(watch,true,true,false,0);
            Check(app.Repeats.Selected().Rhythm.Example==0,"theme preserves clip");
            ClickDemo(app.Root,"USB Headset");
            Save("usb-compact-"+suffix,app.Root,Dashboard.MinWidth,Dashboard.MinHeight);
            var full = Watching(Triggers.Focus);
            for (int i=0; i<9; ++i) {
                long t=10000+10000*i;
                Feed(full,F(t,A,B),new PointEvent(t+32,Kind.UsbIn,C),F(t+400,B,A));
            }
            full.Stop(90500);
            app.Show(w,frame,null,null,Mode.Live,true,true,on,false,null,full,true,91000);
            Save("eight-"+suffix,app.Root,Dashboard.MinWidth,Dashboard.MinHeight);
            var lastRow=FindButton(app.Root,w.T("Capture 8","片段 8"));
            var scroll=(ScrollViewer)lastRow.FindName("CompareScroll");
            var excerpt=(ScrollViewer)lastRow.FindName("Excerpt");
            Check(lastRow.ActualHeight>=30 && lastRow.TranslatePoint(new Point(0,lastRow.ActualHeight),scroll).Y<=scroll.ActualHeight+1 &&
                lastRow.TranslatePoint(new Point(0,0),scroll).Y>=-1, "latest of eight stays in view");
            Check(excerpt.ActualHeight>=27 && excerpt.TranslatePoint(new Point(0,27),app.Root).Y<Dashboard.MinHeight-49,
                "space for at least one complete event under eight rows");
            ClickDemo(app.Root,w.T("Capture 2","片段 2"));
            Check(app.Repeats.Selected().Rhythm.Example==1,"select retained clip after eviction");
            full.Clear();
            app.Navigate(full,true,false,true,91000);
            Check(app.Repeats.Selected()==null && FindButton(app.Root,w.T("Capture 2","片段 2"))==null,"discard rows on clear");
            app.SetTheme(true);
            app.Show(w,new Frame(0,new PointEvent[0]),null,null,Mode.Live,true,true,on,false,null,new Watch(),true);
            Save("setup-night-"+suffix,app.Root,Dashboard.Width,Dashboard.Height);
            session.Reset(true);
            foreach (var item in demo.Events) session.Add(item,60000);
            paint();
            Save("live-night-"+suffix,app.Root,Dashboard.Width,Dashboard.Height);
            press("Zoom");
            Check(session.HasPin && plot.Small && plot.Selected==selected,"live zoom pins visible minute");
            Check(session.Export(frame,plot.Selected).Code==Slice.Create(demo,selected,false).Code,"zoom does not change export");
            Save("zoom-night-"+suffix,app.Root,Dashboard.Width,Dashboard.Height);
            session.Unpin(); paint();
            Check(!plot.Small && !session.HasPin,"return to live at 60 seconds");
            input.Text="Overlay";
            Check(!session.HasPin && app.Log.Items.Count==6,"search keeps live rolling");
            app.MoveMatch(false);
            Check(session.HasPin && plot.Selected==selected && plot.Frame.Events.Length==18,"live Enter pins exact match and context");
            session.Reset(false); paint();
            Check(input.Text=="" && !input.CanUndo,"no search value after pause");
            Check(plot.Selected==null && !app.B("Zoom").IsEnabled && app.Log.Items.Count==0,"clear timeline");
            Save("paused-"+suffix,app.Root,Dashboard.MinWidth,Dashboard.MinHeight);
            foreach (int height in new[]{Dashboard.MinHeight,660,683,684,698,699,700,Dashboard.Height})
            {
                var root=app.Root;
                root.Height=height;root.Measure(new Size(Dashboard.MinWidth,height));
                root.Arrange(new Rect(0,0,Dashboard.MinWidth,height));root.UpdateLayout();
                var usb=app.B("UsbFilter");
                var bottom=usb.TranslatePoint(new Point(0,usb.ActualHeight),root).Y;
                var top=app.B("DemoButton").TranslatePoint(new Point(0,0),root).Y;
                Check(usb.ActualHeight>=32 && bottom+5<top,"all five filters fit above footer at "+height);
            }
        }
    }
}
