using System;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using Microsoft.Win32;

namespace LastBlip
{
    internal sealed partial class Dialogs
    {
        private void SaveReplay(FrameworkElement parent, TextBlock status, ReplayFiles replay)
        {
            try
            {
                var save = new SaveFileDialog {
                    FileName = "LastBlip-" + (replay.Pair == null ? "Replay" : "AB") + (replay.Demo ? "-demo" : ""),
                    Filter = T("Interactive offline replay (*.html)|*.html|Markdown report (*.md)|*.md|Replay code (*.txt)|*.txt",
                               "互动离线回放 (*.html)|*.html|Markdown 报告 (*.md)|*.md|纯回放码 (*.txt)|*.txt"),
                    AddExtension = true, OverwritePrompt = true, RestoreDirectory = true, CheckPathExists = true
                };
                if (save.ShowDialog(Window.GetWindow(parent)) != true) return;
                var ext = Path.GetExtension(save.FileName);
                var expected = new[] { ".html", ".md", ".txt" }[save.FilterIndex-1];
                if (!string.Equals(ext,expected,StringComparison.OrdinalIgnoreCase))
                {
                    status.Text = T("Choose the matching file type or leave out the extension.",
                        "文件名与所选格式不符。请匹配后缀，或仅填写文件名。");
                    status.Foreground = Colors.Lanes[3];
                    return;
                }
                File.WriteAllBytes(save.FileName,replay.Bytes(ext,w));
                status.Text = expected == ".html" ? T("Saved. Open the HTML file in a browser, even offline.",
                    "已保存。用浏览器打开 HTML 文件即可离线回放。") :
                    T("Saved. Drop the file into Open reports or the offline reader.",
                      "已保存。把文件拖入「读取回放码」或离线回放页即可查看。");
                status.Foreground = Colors.Lanes[1];
            }
            catch (Exception)
            {
                status.Text = T("Could not save the file. Choose another folder and try again.",
                    "未能保存文件，请选择其他目录重试。");
                status.Foreground = Colors.Lanes[3];
            }
        }

        private Button ReplayButton(FrameworkElement page,TextBlock status,Func<ReplayFiles> current)
        {
            var button = ButtonFor(T("Save replay…","保存回放…"),"save",true,
                () => SaveReplay(page,status,current()));
            button.ToolTip = T("Interactive HTML, Markdown report or a plain-text code. Uses only this preview.",
                "按当前预览另存为互动 HTML、Markdown 报告或纯文本回放码。");
            AutomationProperties.SetHelpText(button,(string)button.ToolTip);
            return button;
        }

        private string ReportFileHint()
        {
            return T("Choose one UTF-8 .md or .txt report, or 2–8 single clips with matching triggers. Keep demo and shared clips separate. Up to 8 KiB and 2,048 characters each.",
                "请选择一份 UTF-8 的 .md 或 .txt 报告，或 2 至 8 份同类触发的单段报告。演示与实际记录不能混用。每份最多 8 KiB、2,048 字符。");
        }

        private void FilePicker(StackPanel page, TextBox input, TextBlock note, DockPanel header)
        {
            Action<string,bool> explain = (text,error) => {
                note.Text=text+(error && input.Text.Length!=0 ?
                    T(" The previous input is unchanged."," 仍保留上一次的输入。") : "");
                note.Foreground = error ? Colors.Lanes[3] : Colors.Muted;
            };
            var format = ReportFileHint();
            Action<string[]> receive = paths => {
                try
                {
                    ReportSet reports;
                    ReportProblem problem;
                    if (ReportSet.TryOpen(paths,out reports,out problem))
                    {
                        input.Text=reports.Lines;
                        explain(w.ReportHint(reports)+T(" Capture gaps removed."," 已去除捕获间隔。"),false);
                        input.Focus();
                        return;
                    }
                    if (problem!=null)
                    {
                        explain(w.ReportError(problem,true),true);
                        return;
                    }
                    ReplayFiles replay;
                    if (!ReplayFiles.TryOpen(paths,out replay))
                    {
                        explain(T("Could not open the selected files. ","无法打开所选文件。")+format,true);
                        return;
                    }
                    // Only the canonical code enters the text box. Do not display
                    // an arbitrary report's paths, Markdown or other prose.
                    input.Text = replay.Code;
                    explain(replay.Pair != null ?
                        T("Two clips ready. Select Open replay to review A and B. The source is unverified.",
                          "已读入两段。点「查看回放」对照 A 和 B，来源未经验证。") :
                        T("Code extracted. Select Open replay to review it. The source is unverified.",
                          "已提取回放码。点「查看回放」核对内容，来源未经验证。"), false);
                    input.Focus();
                }
                catch (Exception)
                {
                    explain(T("Could not read the file. Check access or paste the code instead.",
                        "未能读取文件，请检查权限或直接粘贴回放码。"),true);
                }
            };
            var picker = ButtonFor(T("Choose files…","选择文件…"),"folder",false,delegate {
                var open = new OpenFileDialog {
                    Filter=T("LastBlip reports (*.txt, *.md)|*.txt;*.md","LastBlip 报告 (*.txt, *.md)|*.txt;*.md"),
                    Multiselect=true, RestoreDirectory=true, CheckFileExists=true, CheckPathExists=true
                };
                if (open.ShowDialog(Window.GetWindow(page)) == true) receive(open.FileNames);
            });
            picker.Margin=new Thickness(0);
            picker.Padding=new Thickness(12,7,12,7);
            picker.MinHeight=36;
            picker.ToolTip=format;
            AutomationProperties.SetHelpText(picker,format);
            DockPanel.SetDock(picker,Dock.Right);
            header.Children.Insert(0,picker);
            // Include the space between controls in the drop target.
            page.Background=System.Windows.Media.Brushes.Transparent;
            page.AllowDrop=true;
            input.AllowDrop=true;
            DragEventHandler inspect=delegate(object sender,DragEventArgs e) {
                e.Handled=true;
                e.Effects=e.Data.GetDataPresent(DataFormats.FileDrop,false) && (e.AllowedEffects&DragDropEffects.Copy)!=0
                    ? DragDropEffects.Copy : DragDropEffects.None;
            };
            page.PreviewDragEnter+=inspect;
            page.PreviewDragOver+=inspect;
            page.PreviewDrop+=delegate(object sender,DragEventArgs e) {
                inspect(sender,e);
                if (e.Effects!=DragDropEffects.Copy) return;
                try { receive(e.Data.GetData(DataFormats.FileDrop,false) as string[]); }
                catch (System.Runtime.InteropServices.ExternalException) { explain(format,true); }
            };
            // WPF's MaxLength silently truncates paste. Reject overflow before
            // it can turn trailing invalid data into a different, valid code.
            DataObject.AddPastingHandler(input,delegate(object sender,DataObjectPastingEventArgs e) {
                string paste = e.DataObject.GetData(DataFormats.UnicodeText) as string;
                if (paste==null || paste.IndexOf('\0')>=0 || input.Text.Length-input.SelectionLength+paste.Length>ReplayFiles.MaxChars)
                {
                    e.CancelCommand();
                    explain(T("Paste only the last code line or a report up to 2,048 characters.",
                        "请只粘贴末行回放码，或不超过 2,048 字符的报告。"),true);
                }
            });
        }
    }
}
