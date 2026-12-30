using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static void QuickActionsChecks()
        {
            Check(QuickAction.IsShortcut(Key.K,ModifierKeys.Control) &&
                QuickAction.IsShortcut(Key.P,ModifierKeys.Control | ModifierKeys.Shift) &&
                !QuickAction.IsShortcut(Key.F,ModifierKeys.Control) &&
                !QuickAction.IsShortcut(Key.K,ModifierKeys.Control | ModifierKeys.Alt) &&
                !QuickAction.IsShortcut(Key.P,ModifierKeys.Control),"picker shortcuts are exact and leave Ctrl+F alone");
            var live = QuickAction.List(Mode.Live,false,false,id => true);
            Check(QuickAction.Find(live,"   ").SequenceEqual(live),"blank quick query");
            Check(QuickAction.Find(live,"  耳机 外放 ").First().Id == "O01" &&
                QuickAction.Find(live,"掉桌面").First().Id == "F01" &&
                QuickAction.Find(live,"USB   DisConnect").Any(c=>c.Id=="U01"),"both languages and whitespace");
            Check(QuickAction.Find(live," USB ").Take(3).Select(c=>c.Id).SequenceEqual(new[]{"U01","U02","U03"}),
                "picker and casebook keep track cases together");
            Check(QuickAction.Find(live,"ctrl+f").Single().Id == "Search" &&
                QuickAction.Find(live,"保存报告").Single().Id == "Share" &&
                QuickAction.Find(live,"LB3").Single().Id == "ReadButton","search for actions by task");
            Check(QuickAction.Find(live,"离线文件").Single().Id == "Share" &&
                QuickAction.Find(live,"save .html").Single().Id == "Share" &&
                QuickAction.Find(live,"import txt").Single().Id == "ReadButton" &&
                QuickAction.Find(live,"打开文件 .md").Single().Id == "ReadButton" &&
                QuickAction.Find(live,"import html").Length==0,"file types resolve to preview or import only");
            var captures = QuickAction.List(Mode.Pinned,true,false,id => true);
            Check(QuickAction.Find(captures,"双段 HTML").Single().Id == "ExportPair" &&
                QuickAction.Find(captures,"片段 txt").Single().Id == "ExportClip","one or two masked clips");
            Check(QuickAction.Find(live,".*").Length == 0 && QuickAction.Find(live,"OrbitRacer.exe").Length == 0 &&
                QuickAction.Find(live,"LB1DN1/-420FAB/0FBA").Length == 0,"quick search excludes event and replay data");
            foreach (var c in Casebook.All)
                Check(QuickAction.Find(live,c.Number.ToLowerInvariant()).Single().Example == c &&
                    QuickAction.Find(live,c.Chinese.Title).First().Example == c &&
                    QuickAction.Find(live,c.English.Title).First().Example == c,"direct access to "+c.Number);
            foreach (Mode mode in Enum.GetValues(typeof(Mode)))
            foreach (bool repeats in new []{false,true})
            {
                var menu = QuickAction.List(mode,repeats,false,id => true);
                Check(menu.Select(item=>item.Id).Distinct().Count() == menu.Length &&
                    !menu.Any(item=>new[]{"Clear","Pause","ClearClips","Start","Stop","Leave"}.Contains(item.Id)) &&
                    menu.Count(item=>item.Example!=null) == Casebook.All.Length,"bounded action index");
                Check(menu.Any(item=>item.Id=="Pin") == (!repeats && mode==Mode.Live) &&
                    menu.Any(item=>item.Id=="Search") == (!repeats && mode!=Mode.Paused) &&
                    menu.Any(item=>item.Id=="GroupOverview") == repeats,"context-aware commands");
                var filtered = QuickAction.List(mode,repeats,true,id => id=="Theme");
                Check(filtered.Single(item=>item.Example==null).Name(new Words(false))=="Light theme",
                    "hidden or disabled actions are absent");
            }

            if (Array.IndexOf(Environment.GetCommandLineArgs(),"--render")<0) return;
            Directory.CreateDirectory("build/previews");
            foreach (bool zh in new[]{false,true})
            foreach (bool dark in new[]{false,true})
            {
                var w = new Words(zh);
                var dashboard = new Dashboard();
                dashboard.SetTheme(dark);
                var demo = Demo.Example();
                var selected = demo.Suggest(null);
                dashboard.Show(w,demo,selected,null,Mode.Demo,false,false,"",true);
                Check(AutomationProperties.GetAcceleratorKey(dashboard.B("Quick"))=="Ctrl+K" &&
                    AutomationProperties.GetName(dashboard.B("Quick"))==w.T("Quick actions","快捷操作"),
                    "accessible quick actions button");
                var options = QuickAction.List(Mode.Demo,false,dark,id=>true);
                QuickAction choice = null;
                var picker = new Dialogs(null,dashboard,w).QuickView(options,item => choice=item);
                string suffix = (dark ? "-night-" : "-") + (zh ? "zh" : "en");
                SavePanel("quick"+suffix,picker);
                var input = Child<TextBox>(picker);
                Check(!input.IsUndoEnabled && AutomationProperties.GetName(input)==w.T("Search actions and cases","搜索操作和排查案例"),
                    "picker input has a name and no history");
                input.Text="not-a-case-or-action";
                picker.UpdateLayout();
                Check(AutomationProperties.GetItemStatus(input).Contains("0 / 0") && choice==null,"empty search cannot execute");
                Press(picker,w.T("Clear search","清除搜索"));
                Check(input.Text=="" && choice==null,"reset keeps picker open");
                input.Text=zh ? "掉桌面" : "game";
                SavePanel("quick-cases"+suffix,picker);
                input.Text="f03";
                picker.UpdateLayout();
                var entry = Casebook.All.Single(c=>c.Number=="F03");
                string name="F03 · "+entry.Text(w).Title;
                Check(AutomationProperties.GetItemStatus(input).Contains(name),"announce case under keyboard cursor");
                Press(picker,name);
                Check(choice!=null && choice.Example==entry,"open the requested public case");
            }
        }
    }
}
