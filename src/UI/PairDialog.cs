using System;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace LastBlip
{
    internal sealed partial class Dialogs
    {
        public void Compare(PairSelection selection)
        {
            if (selection!=null) Present(T("Compare two clips","两段对照"),PairView(selection));
        }
        internal Border PairView(PairSelection selection)
        {
            var page=new StackPanel {Width=PairCard.CardWidth};
            var header=new DockPanel();
            var tracks=new StackPanel {Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
            DockPanel.SetDock(tracks,Dock.Right);
            header.Children.Add(tracks);
            header.Children.Add(Heading(selection.Received ? T("Shared comparison","收到的对照") :
                T("Compare two clips","两段对照"),"compare"));
            page.Children.Add(header);
            var selectors=new StackPanel {Orientation=Orientation.Horizontal,Margin=new Thickness(0,9,0,0)};
            var first=new ComboBox {Width=138,Height=33,VerticalContentAlignment=VerticalAlignment.Center};
            var second=new ComboBox {Width=138,Height=33,VerticalContentAlignment=VerticalAlignment.Center};
            Action refresh=null;
            bool selecting=false, showText=false;
            if (!selection.Received)
            {
                foreach (var box in new[]{first,second})
                {
                    string name=(box==first?"A":"B");
                    AutomationProperties.SetName(box,name+w.T(" clip"," 片段"));
                    for (int n=0;n<selection.Count;n++)
                        box.Items.Add(new ComboBoxItem {Content=name+w.T("    Clip ","    片段 ")+(n+1)});
                    box.Margin=new Thickness(0,0,10,0);
                    box.SelectionChanged+=delegate {
                        if (selecting) return;
                        selection.Pick(box==first,box.SelectedIndex);
                        refresh();
                    };
                    selectors.Children.Add(box);
                }
                var swap=ButtonFor(T("Swap","交换"),"repeat",false,()=>{selection.Swap();refresh();});
                swap.Padding=new Thickness(11,6,11,6);
                selectors.Children.Add(swap);
                var suggest=ButtonFor(T("Suggest A","推荐 A"),"hint",false,()=>{selection.Suggest();refresh();});
                suggest.Padding=new Thickness(11,6,11,6);
                suggest.ToolTip=T("Keep B. Look for a clip with a different result on this track.",
                    "固定 B，优先选择这条轨道上有无变化不同的片段。");
                if (selection.Count>2) selectors.Children.Add(suggest);
                if (selection.Imported)
                {
                    // Keep the source caveat visible while copy and save
                    // messages use the normal status line below the chart.
                    var strip=new DockPanel();
                    var warning=Note(T("Sources unverified","来源未经验证"));
                    warning.VerticalAlignment=VerticalAlignment.Center;
                    DockPanel.SetDock(warning,Dock.Right);
                    strip.Children.Add(warning);
                    strip.Children.Add(selectors);
                    page.Children.Add(strip);
                }
                else page.Children.Add(selectors);
            }
            for(int i=0;i<4;i++)
            {
                var lane=(Track)i;
                var button=new Button {Padding=new Thickness(10,7,10,7),Margin=new Thickness(2,0,0,0)};
                Icons.Label(button,w.Lane(lane),Icons.Tracks[i],15);
                button.Click+=delegate { selection.Inspect(lane); refresh(); };
                tracks.Children.Add(button);
            }
            var preview=new Border {Margin=new Thickness(0,14,0,5)};
            page.Children.Add(preview);
            var message=new TextBox {IsReadOnly=true,TextWrapping=TextWrapping.Wrap,FontSize=14,
                FontFamily=new FontFamily("Consolas, Microsoft YaHei UI"),Background=Colors.Panel,
                Padding=new Thickness(14),BorderThickness=new Thickness(0),Foreground=Colors.Ink,
                VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
            AutomationProperties.SetName(message,T("Markdown preview","Markdown 预览"));
            var info=new DockPanel();
            var toggle=new Button {Padding=new Thickness(9,6,9,6),Foreground=Colors.Accent,
                VerticalAlignment=VerticalAlignment.Center};
            DockPanel.SetDock(toggle,Dock.Right);
            toggle.Click+=delegate {showText=!showText;refresh();};
            info.Children.Add(toggle);
            var status=Note("");
            info.Children.Add(status);
            page.Children.Add(info);
            refresh=delegate
            {
                selecting=true;
                if (!selection.Received)
                {
                    for(int i=0;i<selection.Count;i++)
                    {
                        ((ComboBoxItem)first.Items[i]).IsEnabled=i!=selection.Right;
                        ((ComboBoxItem)second.Items[i]).IsEnabled=i!=selection.Left;
                    }
                    first.SelectedIndex=selection.Left;
                    second.SelectedIndex=selection.Right;
                }
                selecting=false;
                ClipPair pair=selection.Current;
                for(int i=0;i<4;i++)
                {
                    var b=(Button)tracks.Children[i];
                    bool on=i==(int)pair.Lane;
                    b.Foreground=on ? Colors.Lanes[i] : Colors.Muted;
                    b.Background=on ? Colors.Bands[i] : Brushes.Transparent;
                    AutomationProperties.SetItemStatus(b,on?T("Selected","已选中"):"");
                }
                var card=new PairCard(pair,w);
                message.Text=w.PairReport(pair);
                message.Height=card.Height;
                preview.Child=showText ? (UIElement)message : card;
                message.ScrollToHome();
                Icons.Label(toggle,showText ? T("View image","预览图片") : T("View Markdown","预览 Markdown"),
                    showText ? "photo":"document",15);
                status.Text=selection.Received ? T("Sender-provided data. The source cannot be verified.",
                    "这是分享者提供的两段记录，无法验证其真实性。") :
                    T("LB3 includes both clips, with no gaps or other captures.",
                      "LB3 只包含图中两段，省略其他片段和捕获间隔。");
                status.Foreground=Colors.Muted;
            };
            Action<Action,string> perform=(task,done) =>
            {
                try {task();status.Text=done;status.Foreground=Colors.Lanes[1];}
                catch (Exception)
                {
                    status.Foreground=Colors.Lanes[3];
                    status.Text=T("Could not copy or save. Check the destination and try again.","复制或保存失败，请检查目标后重试。");
                }
            };
            var actions=Actions();
            actions.Margin=new Thickness(0,9,0,0);
            actions.Children.Add(ReplayButton(page,status,()=>new ReplayFiles(selection.Current)));
            actions.Children.Add(ButtonFor(T("Copy Markdown","复制 Markdown"),"document",false,()=>
                perform(()=>Clipboard.SetText(message.Text),T("Table and replay code copied.","已复制对照表和回放码。"))));
            actions.Children.Add(ButtonFor(T("Copy LB3 code","复制 LB3 码"),"code",false,()=>
                perform(()=>Clipboard.SetText(selection.Current.Code),T("Two-clip code copied.","已复制两段对照码。"))));
            actions.Children.Add(ButtonFor(T("Copy image","复制图片"),"photo",false,()=>
                perform(()=>Clipboard.SetImage(PairCard.ImageOf(selection.Current,w)),T("Image copied.","已复制图片。"))));
            actions.Children.Add(ButtonFor(T("Save PNG","保存 PNG"),"save",false,delegate
            {
                var pair=selection.Current;
                var save=new SaveFileDialog {FileName="LastBlip-AB"+(pair.Demo?"-demo":"")+".png",
                    Filter="PNG (*.png)|*.png",AddExtension=true,DefaultExt=".png",OverwritePrompt=true};
                if (save.ShowDialog(Window.GetWindow(page))==true)
                    perform(()=>File.WriteAllBytes(save.FileName,Art.Encode(PairCard.ImageOf(pair,w))),T("PNG saved.","已保存 PNG。"));
            }));
            foreach (Button b in actions.Children) b.Padding=new Thickness(10,9,10,9);
            page.Children.Add(actions);
            refresh();
            return Body(page);
        }
    }
}
