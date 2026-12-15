#nullable disable
namespace QuanLyDongTien
{
    partial class FormBangKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            lblTongSoTien = new Label();
            txtTongSoTien = new TextBox();
            dgvBangKe = new DataGridView();
            colMenhGia = new DataGridViewTextBoxColumn();
            colSoTo = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            btnLuu = new Button();
            lblTongCong = new Label();
            txtTongCong = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvBangKe).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Segoe UI", 20F);
            lblTieuDe.ForeColor = Color.Blue;
            lblTieuDe.Location = new Point(0, 17);
            lblTieuDe.Margin = new Padding(4, 0, 4, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(743, 75);
            lblTieuDe.TabIndex = 10;
            lblTieuDe.Text = "Bảng kê các loại tiền";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTongSoTien
            // 
            lblTongSoTien.AutoSize = true;
            lblTongSoTien.Location = new Point(157, 115);
            lblTongSoTien.Margin = new Padding(4, 0, 4, 0);
            lblTongSoTien.Name = "lblTongSoTien";
            lblTongSoTien.Size = new Size(115, 25);
            lblTongSoTien.TabIndex = 11;
            lblTongSoTien.Text = "Tổng số tiền:";
            // 
            // txtTongSoTien
            // 
            txtTongSoTien.BackColor = Color.White;
            txtTongSoTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtTongSoTien.Location = new Point(286, 105);
            txtTongSoTien.Margin = new Padding(4, 5, 4, 5);
            txtTongSoTien.Name = "txtTongSoTien";
            txtTongSoTien.ReadOnly = true;
            txtTongSoTien.Size = new Size(298, 37);
            txtTongSoTien.TabIndex = 0;
            txtTongSoTien.TabStop = false;
            txtTongSoTien.TextAlign = HorizontalAlignment.Right;
            // 
            // dgvBangKe
            // 
            dgvBangKe.AllowUserToAddRows = false;
            dgvBangKe.AllowUserToDeleteRows = false;
            dgvBangKe.AllowUserToResizeRows = false;
            dgvBangKe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBangKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangKe.BackgroundColor = Color.DarkGray;
            dgvBangKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBangKe.Columns.AddRange(new DataGridViewColumn[] { colMenhGia, colSoTo, colThanhTien });
            dgvBangKe.Location = new Point(29, 175);
            dgvBangKe.Margin = new Padding(4, 5, 4, 5);
            dgvBangKe.Name = "dgvBangKe";
            dgvBangKe.RowHeadersWidth = 62;
            dgvBangKe.RowTemplate.Height = 25;
            dgvBangKe.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvBangKe.Size = new Size(886, 567);
            dgvBangKe.TabIndex = 1;
            dgvBangKe.CellEndEdit += dgvBangKe_CellEndEdit;
            dgvBangKe.CellValidating += dgvBangKe_CellValidating;
            dgvBangKe.DataError += dgvBangKe_DataError;
            // 
            // colMenhGia
            // 
            colMenhGia.FillWeight = 120F;
            colMenhGia.HeaderText = "Mệnh giá";
            colMenhGia.MinimumWidth = 8;
            colMenhGia.Name = "colMenhGia";
            colMenhGia.ReadOnly = true;
            colMenhGia.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSoTo
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoTo.DefaultCellStyle = dataGridViewCellStyle1;
            colSoTo.FillWeight = 70F;
            colSoTo.HeaderText = "Số tờ";
            colSoTo.MinimumWidth = 8;
            colSoTo.Name = "colSoTo";
            colSoTo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colThanhTien
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle2;
            colThanhTien.FillWeight = 110F;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 8;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            colThanhTien.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLuu.Enabled = false;
            btnLuu.Location = new Point(29, 780);
            btnLuu.Margin = new Padding(4, 5, 4, 5);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(186, 63);
            btnLuu.TabIndex = 2;
            btnLuu.Text = "Lưu / Cập nhật";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // lblTongCong
            // 
            lblTongCong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTongCong.AutoSize = true;
            lblTongCong.Location = new Point(507, 800);
            lblTongCong.Margin = new Padding(4, 0, 4, 0);
            lblTongCong.Name = "lblTongCong";
            lblTongCong.Size = new Size(102, 25);
            lblTongCong.TabIndex = 12;
            lblTongCong.Text = "Tổng cộng:";
            // 
            // txtTongCong
            // 
            txtTongCong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtTongCong.BackColor = Color.White;
            txtTongCong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtTongCong.Location = new Point(614, 790);
            txtTongCong.Margin = new Padding(4, 5, 4, 5);
            txtTongCong.Name = "txtTongCong";
            txtTongCong.ReadOnly = true;
            txtTongCong.Size = new Size(298, 37);
            txtTongCong.TabIndex = 3;
            txtTongCong.TabStop = false;
            txtTongCong.Text = "0";
            txtTongCong.TextAlign = HorizontalAlignment.Right;
            // 
            // FormBangKe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(943, 875);
            Controls.Add(txtTongCong);
            Controls.Add(lblTongCong);
            Controls.Add(btnLuu);
            Controls.Add(dgvBangKe);
            Controls.Add(txtTongSoTien);
            Controls.Add(lblTongSoTien);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBangKe";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bảng kê các loại tiền";
            ((System.ComponentModel.ISupportInitialize)dgvBangKe).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTongSoTien;
        private System.Windows.Forms.TextBox txtTongSoTien;
        private System.Windows.Forms.DataGridView dgvBangKe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenhGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Label lblTongCong;
        private System.Windows.Forms.TextBox txtTongCong;
    }
}
