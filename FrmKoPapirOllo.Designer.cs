namespace WFA25100601
{
    partial class FrmKoPapirOllo
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            components = new System.ComponentModel.Container();
            tlpLayout = new TableLayoutPanel();
            btnKo = new Button();
            btnPapir = new Button();
            btnOllo = new Button();
            lblKo = new Label();
            lblPapir = new Label();
            lblOllo = new Label();
            lblUI001 = new Label();
            lblUI002 = new Label();
            lblJatekosPont = new Label();
            lblGepPont = new Label();
            lblInfo = new Label();
            timer = new System.Windows.Forms.Timer(components);
            tlpLayout.SuspendLayout();
            SuspendLayout();
            // 
            // tlpLayout
            // 
            tlpLayout.ColumnCount = 5;
            tlpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpLayout.Controls.Add(btnKo, 1, 0);
            tlpLayout.Controls.Add(btnPapir, 2, 0);
            tlpLayout.Controls.Add(btnOllo, 3, 0);
            tlpLayout.Controls.Add(lblKo, 1, 1);
            tlpLayout.Controls.Add(lblPapir, 2, 1);
            tlpLayout.Controls.Add(lblOllo, 3, 1);
            tlpLayout.Controls.Add(lblUI001, 0, 0);
            tlpLayout.Controls.Add(lblUI002, 0, 1);
            tlpLayout.Controls.Add(lblJatekosPont, 4, 0);
            tlpLayout.Controls.Add(lblGepPont, 4, 1);
            tlpLayout.Controls.Add(lblInfo, 0, 2);
            tlpLayout.Location = new Point(12, 12);
            tlpLayout.Name = "tlpLayout";
            tlpLayout.RowCount = 3;
            tlpLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tlpLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tlpLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpLayout.Size = new Size(506, 183);
            tlpLayout.TabIndex = 0;
            // 
            // btnKo
            // 
            btnKo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnKo.Location = new Point(106, 5);
            btnKo.Margin = new Padding(5);
            btnKo.Name = "btnKo";
            btnKo.Size = new Size(91, 63);
            btnKo.TabIndex = 1;
            btnKo.Text = "KŐ";
            btnKo.UseVisualStyleBackColor = true;
            // 
            // btnPapir
            // 
            btnPapir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPapir.Location = new Point(207, 5);
            btnPapir.Margin = new Padding(5);
            btnPapir.Name = "btnPapir";
            btnPapir.Size = new Size(91, 63);
            btnPapir.TabIndex = 2;
            btnPapir.Text = "PAPÍR";
            btnPapir.UseVisualStyleBackColor = true;
            // 
            // btnOllo
            // 
            btnOllo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnOllo.Location = new Point(308, 5);
            btnOllo.Margin = new Padding(5);
            btnOllo.Name = "btnOllo";
            btnOllo.Size = new Size(91, 63);
            btnOllo.TabIndex = 3;
            btnOllo.Text = "OLLÓ";
            btnOllo.UseVisualStyleBackColor = true;
            // 
            // lblKo
            // 
            lblKo.BackColor = Color.White;
            lblKo.BorderStyle = BorderStyle.Fixed3D;
            lblKo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblKo.Location = new Point(106, 78);
            lblKo.Margin = new Padding(5);
            lblKo.Name = "lblKo";
            lblKo.Size = new Size(91, 63);
            lblKo.TabIndex = 1;
            lblKo.Text = "KŐ";
            lblKo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPapir
            // 
            lblPapir.BackColor = Color.White;
            lblPapir.BorderStyle = BorderStyle.Fixed3D;
            lblPapir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPapir.Location = new Point(207, 78);
            lblPapir.Margin = new Padding(5);
            lblPapir.Name = "lblPapir";
            lblPapir.Size = new Size(91, 63);
            lblPapir.TabIndex = 1;
            lblPapir.Text = "PAPÍR";
            lblPapir.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblOllo
            // 
            lblOllo.BackColor = Color.White;
            lblOllo.BorderStyle = BorderStyle.Fixed3D;
            lblOllo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblOllo.Location = new Point(308, 78);
            lblOllo.Margin = new Padding(5);
            lblOllo.Name = "lblOllo";
            lblOllo.Size = new Size(91, 63);
            lblOllo.TabIndex = 1;
            lblOllo.Text = "OLLÓ";
            lblOllo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUI001
            // 
            lblUI001.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUI001.Location = new Point(3, 0);
            lblUI001.Name = "lblUI001";
            lblUI001.Size = new Size(95, 70);
            lblUI001.TabIndex = 2;
            lblUI001.Text = "Játékos:";
            lblUI001.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUI002
            // 
            lblUI002.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUI002.Location = new Point(3, 73);
            lblUI002.Name = "lblUI002";
            lblUI002.Size = new Size(95, 73);
            lblUI002.TabIndex = 2;
            lblUI002.Text = "Gép:";
            lblUI002.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblJatekosPont
            // 
            lblJatekosPont.Location = new Point(407, 0);
            lblJatekosPont.Name = "lblJatekosPont";
            lblJatekosPont.Size = new Size(96, 73);
            lblJatekosPont.TabIndex = 2;
            lblJatekosPont.Text = "0 pont";
            lblJatekosPont.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGepPont
            // 
            lblGepPont.Location = new Point(407, 73);
            lblGepPont.Name = "lblGepPont";
            lblGepPont.Size = new Size(96, 73);
            lblGepPont.TabIndex = 2;
            lblGepPont.Text = "0 pont";
            lblGepPont.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblInfo
            // 
            tlpLayout.SetColumnSpan(lblInfo, 5);
            lblInfo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblInfo.Location = new Point(3, 146);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(500, 37);
            lblInfo.TabIndex = 2;
            lblInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer
            // 
            timer.Interval = 1000;
            // 
            // FrmKoPapirOllo
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(530, 207);
            Controls.Add(tlpLayout);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FrmKoPapirOllo";
            Text = "Kő - Papír - Olló";
            tlpLayout.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpLayout;
        private Button btnKo;
        private Button btnPapir;
        private Button btnOllo;
        private Label lblKo;
        private Label lblPapir;
        private Label lblOllo;
        private Label lblUI001;
        private Label lblUI002;
        private Label lblJatekosPont;
        private Label lblGepPont;
        private Label lblInfo;
        private System.Windows.Forms.Timer timer;
    }
}
