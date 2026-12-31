using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LastBlip
{
    // Deliberately separate from the event search. The index only contains
    // curated actions and public examples, never local names or imported text.
    internal sealed class QuickAction
    {
        public readonly string Id, Icon, Shortcut;
        public readonly CaseFile Example;
        private readonly string en, zh, keys;

        private QuickAction(string id, string icon, string english, string chinese, string aliases,
                            string shortcut = "", CaseFile example = null)
        {
            Id = id; Icon = icon; en = english; zh = chinese; Shortcut = shortcut; Example = example;
            keys = String.Join(" ", en, zh, aliases, shortcut);
        }
        public string Name(Words w) { return w.T(en,zh); }

        public static bool IsShortcut(Key key, ModifierKeys mods)
        {
            return (key == Key.K && mods == ModifierKeys.Control) ||
                (key == Key.P && mods == (ModifierKeys.Control | ModifierKeys.Shift));
        }

        // Keep a small allowlist. There is no free-form execution, recording
        // toggle, overwrite, clear, copy or save action in this list.
        public static QuickAction[] List(Mode mode, bool repeats, bool dark, Func<string,bool> enabled)
        {
            var result = new List<QuickAction>();
            Action<QuickAction> add = item => { if (enabled(item.Id)) result.Add(item); };
            add(new QuickAction("BookButton","book","Browse cases","浏览排查案例库","casebook troubleshoot guide 排查 故障 示例"));
            add(new QuickAction("ReadButton","code","Read a replay code or file","读取回放码或文件",
                "open import report LB1 LB2 LB3 paste drop compare files .txt .md markdown 选择文件 导入文件 打开文件 拖入 粘贴 报告 文本 批量 多份 对照"));
            add(new QuickAction("ShelfButton","shelf","Open clip shelf","打开片段夹",
                "bookmark keep review collection clips 收藏 暂存 收集 跨分钟 对照","Ctrl+B"));
            const string formats = "share export report save file offline .html .md .txt .png markdown 导出文件 保存报告 保存回放 离线文件 离线回放 图片 脱敏";
            if (repeats)
            {
                add(new QuickAction("GroupOverview","all","Group overview","整组对照","summary groups compare all 汇总 统计 分组"));
                add(new QuickAction("ExportPair","compare","A/B review","两段对照",formats+" compare pair clips AB comparison 对比 双段 复核"));
                add(new QuickAction("ExportClip","share","Preview clip to share","预览分享片段",formats));
                add(new QuickAction("MinuteTab","timeline","Back to timeline","返回时间线","minute events 一分钟 事件"));
            }
            else
            {
                if (mode != Mode.Paused)
                    add(new QuickAction("Search","find","Find events","搜索事件","find search app device alias 查找 应用 设备 代号","Ctrl+F"));
                if (mode == Mode.Live)
                    add(new QuickAction("Pin","pin","Pin last minute","固定最近一分钟","freeze mark capture 留住 标记 记录"));
                if (mode != Mode.Replay)
                {
                    add(new QuickAction("RepeatTab","repeat","Open repeats","打开重复观察","repeat watch compare triggers 对比 触发条件 场景"));
                    add(new QuickAction("UsePreset","hint","Review suggested preset","查看推荐场景预设","trigger settings setup 触发 设置 条件"));
                    add(new QuickAction("Zoom","zoom","Inspect ±2 seconds","查看前后 2 秒","zoom selection 2s 放大 细节 前后两秒"));
                    add(new QuickAction("Overview","clock","Show all 60 seconds","显示完整 60 秒","overview reset zoom minute 全览 缩小 一分钟"));
                }
                if (mode!=Mode.Paused) add(new QuickAction("Measure","ruler","Measure interval","测量间隔",
                    "measure duration time elapsed delta milliseconds gap between events 时差 两点 时间差 毫秒 持续","Ctrl+M"));
                add(new QuickAction("Share","share","Preview masked report","预览脱敏分享报告",formats+" 片段"));
                add(new QuickAction("AutoBrief","document","Show summary","查看自动摘要","brief summary 总结 分析"));
                add(new QuickAction("EvidenceTab","timeline","Inspect evidence","查看事件依据","nearby related clues 线索 附近 证据"));
            }
            if (mode != Mode.Demo && mode != Mode.Replay)
                add(new QuickAction("DemoButton","demo","Try demo","查看演示","example sample fictional 试用 虚构 示例"));
            add(new QuickAction("Help","help","How it works","使用说明","help shortcuts privacy sensors 帮助 教程 快捷键 隐私"));
            add(new QuickAction("Theme",dark ? "sun" : "moon",dark ? "Light theme" : "Dark theme",
                dark ? "浅色模式" : "深色模式","theme appearance switch mode 外观 主题 切换 颜色"));
            add(new QuickAction("Language","globe","Switch to 中文","切换到 English","language Chinese en zh 语言 英文 中文 中英"));
            add(new QuickAction("TrayButton","tray","Hide to tray","收至托盘","hide minimize background 隐藏 收起 最小化 后台"));
            foreach (var file in Casebook.All)
                result.Add(new QuickAction(file.Number, Icons.Tracks[(int)file.Lane], file.English.Title,
                    file.Chinese.Title, "", file.Number, file));
            return result.ToArray();
        }

        public static QuickAction[] Find(QuickAction[] source, string query)
        {
            query = query.Trim();
            if (query.Length == 0) return source;
            var terms = query.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            var cases = Casebook.Search(query, -1);
            const StringComparison comparison = StringComparison.OrdinalIgnoreCase;
            return source.Where(item => item.Example != null ? cases.Contains(item.Example) :
                    terms.All(term => item.keys.IndexOf(term, comparison) >= 0))
                .OrderBy(item => item.Example!=null ? Casebook.MatchRank(item.Example,query) :
                    item.Shortcut.Equals(query, comparison) ? 0 :
                    item.en.StartsWith(query, comparison) || item.zh.StartsWith(query, comparison) ? 1 :
                    item.en.IndexOf(query, comparison) >= 0 || item.zh.IndexOf(query, comparison) >= 0 ? 2 : 3)
                .ToArray();
        }
    }

    internal sealed partial class Dialogs
    {
        public QuickAction QuickPick(QuickAction[] options)
        {
            QuickAction choice = null;
            Present(T("Quick actions","快捷操作"), QuickView(options, item => choice = item));
            return choice;
        }

        internal Border QuickView(QuickAction[] options, Action<QuickAction> choose)
        {
            var page = new StackPanel { Width = 536 };
            KeyboardNavigation.SetTabNavigation(page, KeyboardNavigationMode.Cycle);
            var field = new DockPanel { Margin = new Thickness(13,0,6,0) };
            var glass = Icons.Make("find",20,Colors.Accent);
            glass.Margin = new Thickness(0,0,10,0);
            field.Children.Add(glass);
            var input = new TextBox { Height = 46, FontSize = 16, MaxLength = 80, IsUndoEnabled = false,
                VerticalContentAlignment = VerticalAlignment.Center, BorderThickness = new Thickness(0),
                Foreground = Colors.Ink, CaretBrush = Colors.Accent, Background = Brushes.Transparent };
            AutomationProperties.SetName(input,T("Search actions and cases","搜索操作和排查案例"));
            var placeholder = new TextBlock { Text = T("Search actions or cases, e.g. USB, F03","搜索操作或案例，如「外放」、F03"),
                VerticalAlignment = VerticalAlignment.Center, FontSize = 15, Foreground = Colors.Muted, IsHitTestVisible = false };
            var reset = new Button { Width = 32, Height = 32, Padding = new Thickness(0), Visibility = Visibility.Collapsed };
            Icons.Label(reset,T("Clear search","清除搜索"),"close",16,true);
            reset.Click += delegate { input.Clear(); input.Focus(); };
            DockPanel.SetDock(reset,Dock.Right);
            field.Children.Add(reset);
            var editor = new Grid();
            editor.Children.Add(input);
            editor.Children.Add(placeholder);
            field.Children.Add(editor);
            var frame = new Border { Child = field, Background = Colors.Panel, CornerRadius = new CornerRadius(9),
                BorderBrush = Colors.Line, BorderThickness = new Thickness(1), Margin = new Thickness(0,0,0,10) };
            input.IsKeyboardFocusedChanged += delegate { frame.BorderBrush = input.IsKeyboardFocused ? Colors.Accent : Colors.Line; };
            page.Children.Add(frame);
            var list = new StackPanel { Margin = new Thickness(2) };
            var scroll = new ScrollViewer { Content = list, Height = SystemParameters.WorkArea.Height < 620 ? 232 : 323,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Focusable = false };
            var empty = new TextBlock { Text = T("No results. Try “share” or “F03”.","没有匹配项。试试「分享」或「F03」。"),
                Foreground = Colors.Muted, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center };
            var body = new Grid();
            body.Children.Add(scroll);
            body.Children.Add(empty);
            // Give short result lists an example, without making the dialog
            // jump as the user types. Only the built-in case text is used.
            var detail = new StackPanel();
            var caption = new TextBlock { FontSize = 13, FontWeight = FontWeights.SemiBold };
            var clue = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 14,
                LineHeight = 21, Margin = new Thickness(0,4,0,0), Foreground = Colors.Ink };
            detail.Children.Add(caption);
            var rail = new Border { Margin = new Thickness(0,5,0,3) };
            detail.Children.Add(rail);
            detail.Children.Add(clue);
            var sample = new Border { Child = detail, VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(2,0,2,4), Padding = new Thickness(15,13,15,14),
                CornerRadius = new CornerRadius(10), Background = Palette.Scope.Canvas };
            body.Children.Add(sample);
            page.Children.Add(body);
            var footer = new DockPanel();
            var count = new TextBlock { FontSize = 13, Foreground = Colors.Muted };
            DockPanel.SetDock(count,Dock.Right);
            footer.Children.Add(count);
            string instructions = T("↑ ↓  Move      Enter  Open      Esc  Close","↑ ↓  选择      Enter  打开      Esc  关闭");
            AutomationProperties.SetHelpText(input,instructions);
            footer.Children.Add(new TextBlock { Text = instructions, FontSize = 13, Foreground = Colors.Muted });
            page.Children.Add(new Border { Child = footer, BorderThickness = new Thickness(0,1,0,0), BorderBrush = Colors.Line,
                Margin = new Thickness(0,10,0,0), Padding = new Thickness(4,12,4,0) });

            QuickAction[] matches = options;
            int selected = -1;
            Action<QuickAction> accept = item => {
                choose(item);
                var dialog = Window.GetWindow(page);
                if (dialog != null) dialog.Close();
            };
            Action<int> move = index => {
                if (selected >= 0) MarkChoice((Button)list.Children[selected],false);
                selected = index;
                sample.Visibility = Visibility.Collapsed;
                string status = empty.Text;
                if (selected >= 0)
                {
                    var row = (Button)list.Children[selected];
                    MarkChoice(row,true);
                    row.BringIntoView();
                    status = AutomationProperties.GetName(row);
                    var file = matches[selected].Example;
                    if (file != null && matches.Length * 45 + 150 <= scroll.Height)
                    {
                        caption.Text = file.Number + "   /   " + w.Lane(file.Lane) + T("   ·   Example","   ·   虚构示例");
                        caption.Foreground = Palette.Scope.Lanes[(int)file.Lane];
                        clue.Foreground = Palette.Scope.Ink;
                        var clip = file.Sample();
                        rail.Child = new ExampleRuler(clip) { Selected=clip.Center, Height=32, Margin=new Thickness(5,0,5,0) };
                        clue.Text = file.Text(w).Clue;
                        sample.Visibility = Visibility.Visible;
                    }
                }
                count.Text = (selected + 1) + " / " + matches.Length;
                AutomationProperties.SetItemStatus(input, status + "  " + count.Text);
            };
            Action refresh = delegate {
                placeholder.Visibility = input.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
                reset.Visibility = input.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
                matches = QuickAction.Find(options,input.Text);
                list.Children.Clear();
                selected = -1;
                empty.Visibility = matches.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
                foreach (var match in matches)
                {
                    var row = QuickRow(match);
                    row.Click += delegate { accept(match); };
                    row.GotKeyboardFocus += delegate { move(list.Children.IndexOf(row)); };
                    list.Children.Add(row);
                }
                scroll.ScrollToTop();
                move(matches.Length == 0 ? -1 : 0);
            };
            input.TextChanged += delegate { refresh(); };
            page.PreviewKeyDown += delegate(object sender, KeyEventArgs e) {
                if (e.Handled || Keyboard.Modifiers != ModifierKeys.None || selected < 0) return;
                if (e.Key == Key.Down || e.Key == Key.Up)
                {
                    move((selected + matches.Length + (e.Key == Key.Down ? 1 : -1)) % matches.Length);
                    input.Focus();
                    e.Handled = true;
                }
                else if (e.Key == Key.Enter && input.IsKeyboardFocused)
                {
                    e.Handled = true;
                    if (!e.IsRepeat) accept(matches[selected]);
                }
            };
            page.Loaded += delegate { input.Focus(); };
            refresh();
            return Body(page);
        }

        private Button QuickRow(QuickAction action)
        {
            var strip = new DockPanel { VerticalAlignment = VerticalAlignment.Center };
            var tint = action.Example == null ? Colors.Muted : Colors.Lanes[(int)action.Example.Lane];
            var icon = Icons.Make(action.Icon,18,tint);
            icon.Margin = new Thickness(0,0,12,0);
            strip.Children.Add(icon);
            if (action.Shortcut.Length != 0)
            {
                var key = new TextBlock { Text = action.Shortcut, VerticalAlignment = VerticalAlignment.Center,
                    FontFamily = new FontFamily("Consolas"), FontSize = 14, Foreground = tint };
                DockPanel.SetDock(key,Dock.Right);
                strip.Children.Add(key);
            }
            string label = action.Name(w);
            strip.Children.Add(new TextBlock { Text = label, FontSize = 14.5, TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center });
            var row = new Button { Content = strip, Height = 43, Padding = new Thickness(12,0,14,0),
                HorizontalContentAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0,1,2,1),
                FontWeight = FontWeights.Normal, Foreground = Colors.Ink };
            AutomationProperties.SetName(row, action.Example == null ? label : action.Example.Number + " · " + label);
            if (action.Example == null && action.Shortcut.Length != 0)
                AutomationProperties.SetAcceleratorKey(row,action.Shortcut);
            return row;
        }
    }
}
