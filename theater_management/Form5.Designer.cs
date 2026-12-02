namespace theater_management
{
    partial class Form5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTotalMovies = new System.Windows.Forms.Label();
            this.lblTotalCustomers = new System.Windows.Forms.Label();
            this.lblTotalTickets = new System.Windows.Forms.Label();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.dgvMethodSales = new System.Windows.Forms.DataGridView();
            this.lblRecentSales = new System.Windows.Forms.Label();
            this.lvRecentSales = new System.Windows.Forms.ListView();
            this.colResId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCustName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMovieName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPayMethod = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPayAmount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colResStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.dgvMethodSales)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTotalMovies
            // 
            this.lblTotalMovies.AutoSize = true;
            this.lblTotalMovies.Location = new System.Drawing.Point(89, 70);
            this.lblTotalMovies.Name = "lblTotalMovies";
            this.lblTotalMovies.Size = new System.Drawing.Size(155, 24);
            this.lblTotalMovies.TabIndex = 0;
            this.lblTotalMovies.Text = "lblTotalMovies";
            // 
            // lblTotalCustomers
            // 
            this.lblTotalCustomers.AutoSize = true;
            this.lblTotalCustomers.Location = new System.Drawing.Point(462, 70);
            this.lblTotalCustomers.Name = "lblTotalCustomers";
            this.lblTotalCustomers.Size = new System.Drawing.Size(192, 24);
            this.lblTotalCustomers.TabIndex = 1;
            this.lblTotalCustomers.Text = "lblTotalCustomers";
            // 
            // lblTotalTickets
            // 
            this.lblTotalTickets.AutoSize = true;
            this.lblTotalTickets.Location = new System.Drawing.Point(89, 152);
            this.lblTotalTickets.Name = "lblTotalTickets";
            this.lblTotalTickets.Size = new System.Drawing.Size(157, 24);
            this.lblTotalTickets.TabIndex = 2;
            this.lblTotalTickets.Text = "lblTotalTickets";
            // 
            // lblTotalSales
            // 
            this.lblTotalSales.AutoSize = true;
            this.lblTotalSales.Location = new System.Drawing.Point(462, 152);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(138, 24);
            this.lblTotalSales.TabIndex = 3;
            this.lblTotalSales.Text = "lblTotalSales";
            // 
            // dgvMethodSales
            // 
            this.dgvMethodSales.AllowUserToAddRows = false;
            this.dgvMethodSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMethodSales.Location = new System.Drawing.Point(93, 215);
            this.dgvMethodSales.Name = "dgvMethodSales";
            this.dgvMethodSales.ReadOnly = true;
            this.dgvMethodSales.RowHeadersWidth = 82;
            this.dgvMethodSales.RowTemplate.Height = 37;
            this.dgvMethodSales.Size = new System.Drawing.Size(610, 145);
            this.dgvMethodSales.TabIndex = 4;
            // 
            // lblRecentSales
            // 
            this.lblRecentSales.AutoSize = true;
            this.lblRecentSales.Location = new System.Drawing.Point(93, 375);
            this.lblRecentSales.Name = "lblRecentSales";
            this.lblRecentSales.Size = new System.Drawing.Size(260, 24);
            this.lblRecentSales.TabIndex = 5;
            this.lblRecentSales.Text = "최근 예매/결제 내역 (상세 조회)";
            // 
            // lvRecentSales
            // 
            this.lvRecentSales.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colResId,
            this.colCustName,
            this.colMovieName,
            this.colPayMethod,
            this.colPayAmount,
            this.colResStatus});
            this.lvRecentSales.FullRowSelect = true;
            this.lvRecentSales.GridLines = true;
            this.lvRecentSales.HideSelection = false;
            this.lvRecentSales.Location = new System.Drawing.Point(93, 405);
            this.lvRecentSales.Name = "lvRecentSales";
            this.lvRecentSales.Size = new System.Drawing.Size(610, 185);
            this.lvRecentSales.TabIndex = 6;
            this.lvRecentSales.UseCompatibleStateImageBehavior = false;
            this.lvRecentSales.View = System.Windows.Forms.View.Details;
            // 
            // colResId
            // 
            this.colResId.Text = "예매번호";
            this.colResId.Width = 75;
            // 
            // colCustName
            // 
            this.colCustName.Text = "고객명";
            this.colCustName.Width = 85;
            // 
            // colMovieName
            // 
            this.colMovieName.Text = "영화제목";
            this.colMovieName.Width = 170;
            // 
            // colPayMethod
            // 
            this.colPayMethod.Text = "결제수단";
            this.colPayMethod.Width = 95;
            // 
            // colPayAmount
            // 
            this.colPayAmount.Text = "결제금액";
            this.colPayAmount.Width = 95;
            // 
            // colResStatus
            // 
            this.colResStatus.Text = "상태";
            this.colResStatus.Width = 80;
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 620);
            this.Controls.Add(this.lvRecentSales);
            this.Controls.Add(this.lblRecentSales);
            this.Controls.Add(this.dgvMethodSales);
            this.Controls.Add(this.lblTotalSales);
            this.Controls.Add(this.lblTotalTickets);
            this.Controls.Add(this.lblTotalCustomers);
            this.Controls.Add(this.lblTotalMovies);
            this.Name = "Form5";
            this.Text = "settlement_info";
            this.Load += new System.EventHandler(this.Form5_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMethodSales)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotalMovies;
        private System.Windows.Forms.Label lblTotalCustomers;
        private System.Windows.Forms.Label lblTotalTickets;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.DataGridView dgvMethodSales;
        private System.Windows.Forms.Label lblRecentSales;
        private System.Windows.Forms.ListView lvRecentSales;
        private System.Windows.Forms.ColumnHeader colResId;
        private System.Windows.Forms.ColumnHeader colCustName;
        private System.Windows.Forms.ColumnHeader colMovieName;
        private System.Windows.Forms.ColumnHeader colPayMethod;
        private System.Windows.Forms.ColumnHeader colPayAmount;
        private System.Windows.Forms.ColumnHeader colResStatus;
    }
}