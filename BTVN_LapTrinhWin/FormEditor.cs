using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace BTVN_LapTrinhWin
{
    public partial class FormEditor : Form
    {
        // ====================== CẤU HÌNH ======================
        
       
        private const string GccDirThuCong = @"D:\Dev-Cpp\MinGW64\bin";

        private const int MaxStatusLines = 8;   // số dòng tối đa hiện trên StatusStrip

        // ====================== TRẠNG THÁI ======================
        private string? _filePath;      // file đang soạn (null = chưa lưu lần nào)
        private bool _dirty;            // đã sửa nhưng chưa lưu
        private bool _highlighting;     // cờ chống gọi lặp khi đang tô màu
        private string? _gccDir;        // thư mục chứa gcc.exe (null = dùng PATH của máy)

        // Tắt/bật vẽ lại RichTextBox khi tô màu để không bị nháy
        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, IntPtr lParam);
        private const int WM_SETREDRAW = 0x000B;

        // ====================== REGEX TÔ MÀU ======================
        private static readonly string[] Keywords =
        {
            "int", "float", "double", "char", "long", "short", "unsigned", "signed", "void", "bool",
            "if", "else", "for", "while", "do", "switch", "case", "default", "break", "continue", "return",
            "include", "define", "main", "struct", "const", "static", "using", "namespace", "class",
            "new", "delete", "true", "false"
        };

        private static readonly Regex PreprocRegex = new(@"^[ \t]*#\s*\w+", RegexOptions.Multiline);
        private static readonly Regex KeywordRegex = new(@"\b(" + string.Join("|", Keywords) + @")\b");
        private static readonly Regex StringRegex = new(@"""(\\.|[^""\\\r\n])*""");
        private static readonly Regex CommentRegex = new(@"//[^\n]*|/\*[\s\S]*?\*/");

        public FormEditor()
        {
            InitializeComponent();

            // Bật double buffer cho Panel để vẽ số dòng không bị nháy
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(pnlLineNumbers, true);

            TimGcc();
        }

        // ====================== SỰ KIỆN MENU / TOOLBAR ======================
        // Menu và nút toolbar dùng chung một hàm 
        private void mnuTaoMoi_Click(object? sender, EventArgs e) => TaoMoi();
        private void mnuMoFile_Click(object? sender, EventArgs e) => MoFile();
        private void mnuLuuFile_Click(object? sender, EventArgs e) => LuuFile();
        private void mnuThoat_Click(object? sender, EventArgs e) => Close();
        private void mnuBienDich_Click(object? sender, EventArgs e) => BienDich();
        private void mnuThucThi_Click(object? sender, EventArgs e) => ThucThi();

        private void FormEditor_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!XacNhanLuu()) e.Cancel = true;
        }

        // ====================== RICHTEXTBOX + SỐ DÒNG ======================
        private void rtbCode_TextChanged(object? sender, EventArgs e)
        {
            if (_highlighting) return;          // thay đổi do chính việc tô màu thì bỏ qua
            _dirty = true;
            pnlLineNumbers.Invalidate();
            HighlightSyntax();
        }

        private void rtbCode_VScroll(object? sender, EventArgs e) => pnlLineNumbers.Invalidate();
        private void rtbCode_Resize(object? sender, EventArgs e) => pnlLineNumbers.Invalidate();

        private void pnlLineNumbers_Paint(object? sender, PaintEventArgs e)
        {
            int first = rtbCode.GetLineFromCharIndex(
                rtbCode.GetCharIndexFromPosition(new Point(0, 0)));
            int last = rtbCode.GetLineFromCharIndex(
                rtbCode.GetCharIndexFromPosition(new Point(0, rtbCode.ClientSize.Height)));

            using var sf = new StringFormat { Alignment = StringAlignment.Far };   // canh phải

            for (int i = first; i <= last; i++)
            {
                int idx = rtbCode.GetFirstCharIndexFromLine(i);
                if (idx < 0) break;

                Point p = rtbCode.GetPositionFromCharIndex(idx);
                var rect = new RectangleF(0, p.Y, pnlLineNumbers.Width - 6, rtbCode.Font.Height);
                e.Graphics.DrawString((i + 1).ToString(), rtbCode.Font, Brushes.Black, rect, sf);
            }

            // đường kẻ ngăn giữa panel và vùng soạn thảo
            e.Graphics.DrawLine(Pens.Gray, pnlLineNumbers.Width - 1, 0,
                                pnlLineNumbers.Width - 1, pnlLineNumbers.Height);
        }

        // ====================== TÔ MÀU CÚ PHÁP ======================
        private void HighlightSyntax()
        {
            if (_highlighting) return;
            _highlighting = true;
            SendMessage(rtbCode.Handle, WM_SETREDRAW, 0, IntPtr.Zero);   // tạm ngưng vẽ
            try
            {
                string text = rtbCode.Text;
                int selStart = rtbCode.SelectionStart;
                int selLen = rtbCode.SelectionLength;

                // 1. Reset toàn bộ về màu đen
                rtbCode.SelectAll();
                rtbCode.SelectionColor = Color.Black;

                // 2. Tô theo thứ tự: từ khóa -> chuỗi -> chú thích (chú thích đè lên cuối cùng)
                ToMau(text, PreprocRegex, Color.Blue);
                ToMau(text, KeywordRegex, Color.Blue);
                ToMau(text, StringRegex, Color.Brown);
                ToMau(text, CommentRegex, Color.Green);

                // 3. Trả con trỏ về chỗ cũ, chữ gõ tiếp theo có màu đen
                rtbCode.Select(selStart, selLen);
                rtbCode.SelectionColor = Color.Black;
            }
            finally
            {
                SendMessage(rtbCode.Handle, WM_SETREDRAW, 1, IntPtr.Zero);
                rtbCode.Invalidate();
                _highlighting = false;
            }
        }

        private void ToMau(string text, Regex regex, Color color)
        {
            foreach (Match m in regex.Matches(text))
            {
                rtbCode.Select(m.Index, m.Length);
                rtbCode.SelectionColor = color;
            }
        }

        // ====================== TẠO MỚI / MỞ / LƯU ======================
        private void TaoMoi()
        {
            if (!XacNhanLuu()) return;
            rtbCode.Clear();
            _filePath = null;
            _dirty = false;
            HienTrangThai("Ready", Color.Green);
        }

        private void MoFile()
        {
            if (!XacNhanLuu()) return;
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

            try
            {
                string text = File.ReadAllText(openFileDialog1.FileName);
                rtbCode.Text = text;                 // TextChanged sẽ tự tô màu + vẽ số dòng
                _filePath = openFileDialog1.FileName;
                _dirty = false;                      // vừa mở xong nên chưa có thay đổi nào
                HighlightSyntax();
                HienTrangThai("Ready", Color.Green);
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool LuuFile()
        {
            if (_filePath == null)
            {
                if (saveFileDialog1.ShowDialog() != DialogResult.OK) return false;
                _filePath = saveFileDialog1.FileName;
            }

            try
            {
                // RichTextBox dùng "\n", đổi sang xuống dòng của Windows; ghi UTF-8 không BOM cho gcc
                string text = rtbCode.Text.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
                File.WriteAllText(_filePath, text, new UTF8Encoding(false));
                _dirty = false;
                return true;
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Hỏi lưu trước khi làm mất nội dung. Trả về false nếu người dùng bấm Cancel.
        private bool XacNhanLuu()
        {
            if (!_dirty) return true;

            var kq = MessageBox.Show("Nội dung đã thay đổi. Bạn có muốn lưu không?", "Xác nhận",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (kq == DialogResult.Cancel) return false;
            if (kq == DialogResult.Yes) return LuuFile();
            return true;
        }

        // ====================== BIÊN DỊCH / THỰC THI ======================
        private void TimGcc()
        {
            if (GccDirThuCong != "" && File.Exists(Path.Combine(GccDirThuCong, "gcc.exe")))
            {
                _gccDir = GccDirThuCong;
                return;
            }

            string[] dirs =
            {
                @"C:\Program Files (x86)\Dev-Cpp\MinGW64\bin",
                @"C:\Program Files\Dev-Cpp\MinGW64\bin",
                @"C:\Dev-Cpp\MinGW64\bin",
                @"C:\Program Files (x86)\Dev-Cpp\MinGW32\bin",
                @"C:\MinGW\bin",
                @"C:\msys64\ucrt64\bin",
                @"C:\msys64\mingw64\bin"
            };

            foreach (string d in dirs)
            {
                if (File.Exists(Path.Combine(d, "gcc.exe")))
                {
                    _gccDir = d;
                    return;
                }
            }
            // không thấy thì để null: sẽ gọi "gcc" theo biến môi trường PATH
        }

        private bool BienDich()
        {
            if (string.IsNullOrWhiteSpace(rtbCode.Text))
            {
                HienTrangThai("Chưa có mã nguồn để biên dịch.", Color.Red);
                return false;
            }

            // File chưa lưu (hoặc đã sửa) -> lưu trước; chưa có tên thì mở hộp thoại lưu
            if (_filePath == null || _dirty)
            {
                if (!LuuFile()) return false;
            }

            string src = _filePath!;
            string exe = Path.ChangeExtension(src, ".exe");
            try { if (File.Exists(exe)) File.Delete(exe); } catch { /* exe đang chạy thì bỏ qua */ }

            string gcc = _gccDir != null ? Path.Combine(_gccDir, "gcc.exe") : "gcc";

            (int code, string output) kq = (0, "");
            UseWaitCursor = true;
            try
            {
                kq = Chay(gcc, $"\"{src}\" -o \"{exe}\" -lstdc++", Path.GetDirectoryName(src), 30000);
            }
            finally
            {
                UseWaitCursor = false;
            }

            if (kq.code == 0 && File.Exists(exe))
            {
                HienTrangThai("Compilation succeeded.", Color.Green);
                return true;
            }

            HienTrangThai(string.IsNullOrWhiteSpace(kq.output) ? "Biên dịch thất bại." : kq.output, Color.Red);
            return false;
        }

        private void ThucThi()
        {
            if (!BienDich()) return;        // lỗi biên dịch thì dừng, StatusStrip đã hiện chữ đỏ

            string exe = Path.ChangeExtension(_filePath!, ".exe");

            (int code, string output) kq = (0, "");
            UseWaitCursor = true;
            try
            {
                kq = Chay(exe, "", Path.GetDirectoryName(_filePath), 5000);
            }
            finally
            {
                UseWaitCursor = false;
            }

            if (kq.code < 0)
            {
                HienTrangThai(kq.output, Color.Red);
                return;
            }

            HienTrangThai(kq.output.Length == 0 ? "(Chương trình không in ra kết quả nào.)" : kq.output,
                          Color.Green);
        }

        // Chạy một chương trình, lấy toàn bộ output (stdout + stderr).
        // code = -1: quá thời gian; code = -2: không chạy được.
        private (int code, string output) Chay(string exe, string args, string? workDir, int timeoutMs)
        {
            var psi = new ProcessStartInfo(exe, args)
            {
                WorkingDirectory = workDir ?? "",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            // Để gcc và file .exe tìm được các DLL của MinGW
            if (_gccDir != null)
                psi.Environment["PATH"] = _gccDir + ";" + (Environment.GetEnvironmentVariable("PATH") ?? "");

            try
            {
                using var p = Process.Start(psi)!;
                p.StandardInput.Close();    // chương trình dùng scanf sẽ nhận EOF, không bị treo

                var outTask = p.StandardOutput.ReadToEndAsync();
                var errTask = p.StandardError.ReadToEndAsync();

                if (!p.WaitForExit(timeoutMs))
                {
                    try { p.Kill(true); } catch { }
                    return (-1, $"Chương trình chạy quá {timeoutMs / 1000} giây nên đã bị dừng.");
                }

                return (p.ExitCode, outTask.Result + errTask.Result);
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                return (-2, $"Không chạy được \"{exe}\": {ex.Message}\n" +
                            "Hãy cài gcc (Dev-C++/MinGW) hoặc sửa hằng GccDirThuCong ở đầu FormEditor.cs.");
            }
        }

        // ====================== STATUSSTRIP ======================
        private void HienTrangThai(string text, Color color)
        {
            string full = text.Replace("\r\n", "\n").Trim('\n', '\r', ' ');
            string[] lines = full.Split('\n');

            string shown = lines.Length > MaxStatusLines
                ? string.Join("\r\n", lines.Take(MaxStatusLines)) + "\r\n..."
                : string.Join("\r\n", lines);

            tsslStatus.Text = shown;
            tsslStatus.ToolTipText = full;      // rê chuột vào để xem đầy đủ
            tsslStatus.ForeColor = color;
        }
    }
}
