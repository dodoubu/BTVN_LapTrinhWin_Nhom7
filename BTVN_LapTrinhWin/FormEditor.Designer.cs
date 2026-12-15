#nullable disable
namespace BTVN_LapTrinhWin
{
    partial class FormEditor
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTaoMoi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMoFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLuuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBienDichThucThi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBienDich = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThucThi = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbTaoMoi = new System.Windows.Forms.ToolStripButton();
            this.tsbMoFile = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbThucThi = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tsslStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlLineNumbers = new System.Windows.Forms.Panel();
            this.rtbCode = new System.Windows.Forms.RichTextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuBienDichThucThi});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(900, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTaoMoi,
            this.mnuMoFile,
            this.mnuLuuFile,
            this.toolStripSeparator1,
            this.mnuThoat});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(37, 20);
            this.mnuFile.Text = "File";
            // 
            // mnuTaoMoi
            // 
            this.mnuTaoMoi.Name = "mnuTaoMoi";
            this.mnuTaoMoi.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
            this.mnuTaoMoi.Size = new System.Drawing.Size(180, 22);
            this.mnuTaoMoi.Text = "Tạo mới";
            this.mnuTaoMoi.Click += new System.EventHandler(this.mnuTaoMoi_Click);
            // 
            // mnuMoFile
            // 
            this.mnuMoFile.Name = "mnuMoFile";
            this.mnuMoFile.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
            this.mnuMoFile.Size = new System.Drawing.Size(180, 22);
            this.mnuMoFile.Text = "Mở File";
            this.mnuMoFile.Click += new System.EventHandler(this.mnuMoFile_Click);
            // 
            // mnuLuuFile
            // 
            this.mnuLuuFile.Name = "mnuLuuFile";
            this.mnuLuuFile.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            this.mnuLuuFile.Size = new System.Drawing.Size(180, 22);
            this.mnuLuuFile.Text = "Lưu File";
            this.mnuLuuFile.Click += new System.EventHandler(this.mnuLuuFile_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.ShortcutKeyDisplayString = "Alt+F4";
            this.mnuThoat.Size = new System.Drawing.Size(180, 22);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // mnuBienDichThucThi
            // 
            this.mnuBienDichThucThi.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBienDich,
            this.mnuThucThi});
            this.mnuBienDichThucThi.Name = "mnuBienDichThucThi";
            this.mnuBienDichThucThi.Size = new System.Drawing.Size(134, 20);
            this.mnuBienDichThucThi.Text = "Biên dịch và thực thi";
            // 
            // mnuBienDich
            // 
            this.mnuBienDich.Name = "mnuBienDich";
            this.mnuBienDich.ShortcutKeys = System.Windows.Forms.Keys.F6;
            this.mnuBienDich.Size = new System.Drawing.Size(180, 22);
            this.mnuBienDich.Text = "Biên dịch";
            this.mnuBienDich.Click += new System.EventHandler(this.mnuBienDich_Click);
            // 
            // mnuThucThi
            // 
            this.mnuThucThi.Name = "mnuThucThi";
            this.mnuThucThi.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.mnuThucThi.Size = new System.Drawing.Size(180, 22);
            this.mnuThucThi.Text = "Thực thi";
            this.mnuThucThi.Click += new System.EventHandler(this.mnuThucThi_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbTaoMoi,
            this.tsbMoFile,
            this.toolStripSeparator2,
            this.tsbThucThi});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(900, 25);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbTaoMoi
            // 
            this.tsbTaoMoi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbTaoMoi.Name = "tsbTaoMoi";
            this.tsbTaoMoi.Size = new System.Drawing.Size(55, 22);
            this.tsbTaoMoi.Text = "Tạo mới";
            this.tsbTaoMoi.Click += new System.EventHandler(this.mnuTaoMoi_Click);
            // 
            // tsbMoFile
            // 
            this.tsbMoFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbMoFile.Name = "tsbMoFile";
            this.tsbMoFile.Size = new System.Drawing.Size(46, 22);
            this.tsbMoFile.Text = "Mở File";
            this.tsbMoFile.Click += new System.EventHandler(this.mnuMoFile_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbThucThi
            // 
            this.tsbThucThi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbThucThi.Name = "tsbThucThi";
            this.tsbThucThi.Size = new System.Drawing.Size(60, 22);
            this.tsbThucThi.Text = "Thực Thi";
            this.tsbThucThi.Click += new System.EventHandler(this.mnuThucThi_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 578);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(900, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tsslStatus
            // 
            this.tsslStatus.ForeColor = System.Drawing.Color.Green;
            this.tsslStatus.Name = "tsslStatus";
            this.tsslStatus.Size = new System.Drawing.Size(39, 17);
            this.tsslStatus.Text = "Ready";
            // 
            // pnlLineNumbers
            // 
            this.pnlLineNumbers.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlLineNumbers.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLineNumbers.Location = new System.Drawing.Point(0, 49);
            this.pnlLineNumbers.Name = "pnlLineNumbers";
            this.pnlLineNumbers.Size = new System.Drawing.Size(60, 529);
            this.pnlLineNumbers.TabIndex = 4;
            this.pnlLineNumbers.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLineNumbers_Paint);
            // 
            // rtbCode
            // 
            this.rtbCode.AcceptsTab = true;
            this.rtbCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbCode.Font = new System.Drawing.Font("Cascadia Mono", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rtbCode.Location = new System.Drawing.Point(60, 49);
            this.rtbCode.Name = "rtbCode";
            this.rtbCode.Size = new System.Drawing.Size(840, 529);
            this.rtbCode.TabIndex = 0;
            this.rtbCode.Text = "";
            this.rtbCode.WordWrap = false;
            this.rtbCode.VScroll += new System.EventHandler(this.rtbCode_VScroll);
            this.rtbCode.TextChanged += new System.EventHandler(this.rtbCode_TextChanged);
            this.rtbCode.Resize += new System.EventHandler(this.rtbCode_Resize);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "CPP Files (*.cpp)|*.cpp|All Files (*.*)|*.*";
            this.openFileDialog1.Title = "Mở file";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.DefaultExt = "cpp";
            this.saveFileDialog1.Filter = "CPP Files (*.cpp)|*.cpp|All Files (*.*)|*.*";
            this.saveFileDialog1.Title = "Lưu file";
            // 
            // FormEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.rtbCode);
            this.Controls.Add(this.pnlLineNumbers);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bài tập LT Windows";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormEditor_FormClosing);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuTaoMoi;
        private System.Windows.Forms.ToolStripMenuItem mnuMoFile;
        private System.Windows.Forms.ToolStripMenuItem mnuLuuFile;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuBienDichThucThi;
        private System.Windows.Forms.ToolStripMenuItem mnuBienDich;
        private System.Windows.Forms.ToolStripMenuItem mnuThucThi;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbTaoMoi;
        private System.Windows.Forms.ToolStripButton tsbMoFile;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tsbThucThi;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
        private System.Windows.Forms.Panel pnlLineNumbers;
        private System.Windows.Forms.RichTextBox rtbCode;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}
