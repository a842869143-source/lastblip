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
                var share=dialogs.ShareView(sample);
                SavePanel("share-dialog"+tag,share);
                var box=Child<CheckBox>(share);
                Check(box!=null && box.IsChecked==true,"sharing has spacing opt out");
                Check(Child<TextBox>(share).Text==sample.Code,"share code in preview");
                box.IsChecked=false;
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
                    session.Running ? on : off,session.Synthetic,session.Received);
                app.Root.UpdateLayout();
            };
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
            ClickDemo(app.Root,w.T("Capture 1","片段 1"));
            Check(app.Repeats.Selected().Rhythm.Example==0,"first of 4");
            app.SetTheme(false);
            app.Navigate(watch,true,true,false,0);
            Check(app.Repeats.Selected().Rhythm.Example==0,"theme preserves clip");
            ClickDemo(app.Root,"USB Headset");
            Save("usb-compact-"+suffix,app.Root,Dashboard.MinWidth,Dashboard.MinHeight);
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
            session.Reset(false); paint();
            Check(plot.Selected==null && !app.B("Zoom").IsEnabled && app.Log.Items.Count==0,"clear timeline");
            Save("paused-"+suffix,app.Root,Dashboard.MinWidth,Dashboard.MinHeight);
        }
    }
}
