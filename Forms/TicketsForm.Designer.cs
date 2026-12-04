namespace Cinema.Forms
{
    partial class TicketsForm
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
            this.cmbSession = new System.Windows.Forms.ComboBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.dgvSeats = new System.Windows.Forms.DataGridView();
            this.txtCustomer = new System.Windows.Forms.TextBox();
            this.btnSell = new System.Windows.Forms.Button();
            this.btnReturnTicket = new System.Windows.Forms.Button();
            this.lblUsName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeats)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbSession
            // 
            this.cmbSession.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSession.FormattingEnabled = true;
            this.cmbSession.Location = new System.Drawing.Point(31, 326);
            this.cmbSession.Name = "cmbSession";
            this.cmbSession.Size = new System.Drawing.Size(375, 24);
            this.cmbSession.TabIndex = 0;
            this.cmbSession.SelectedIndexChanged += new System.EventHandler(this.cmbSession_SelectedIndexChanged_1);
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(38, 293);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(43, 16);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "Цена:";
            // 
            // dgvSeats
            // 
            this.dgvSeats.AllowUserToAddRows = false;
            this.dgvSeats.BackgroundColor = System.Drawing.Color.MistyRose;
            this.dgvSeats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSeats.Location = new System.Drawing.Point(3, 3);
            this.dgvSeats.Name = "dgvSeats";
            this.dgvSeats.ReadOnly = true;
            this.dgvSeats.RowHeadersWidth = 51;
            this.dgvSeats.RowTemplate.Height = 24;
            this.dgvSeats.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvSeats.Size = new System.Drawing.Size(721, 278);
            this.dgvSeats.TabIndex = 2;
            // 
            // txtCustomer
            // 
            this.txtCustomer.Location = new System.Drawing.Point(31, 390);
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.Size = new System.Drawing.Size(213, 22);
            this.txtCustomer.TabIndex = 3;
            // 
            // btnSell
            // 
            this.btnSell.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnSell.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold);
            this.btnSell.Location = new System.Drawing.Point(282, 381);
            this.btnSell.Name = "btnSell";
            this.btnSell.Size = new System.Drawing.Size(160, 37);
            this.btnSell.TabIndex = 4;
            this.btnSell.Text = "Продать билет";
            this.btnSell.UseVisualStyleBackColor = false;
            this.btnSell.Click += new System.EventHandler(this.btnSell_Click);
            // 
            // btnReturnTicket
            // 
            this.btnReturnTicket.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnReturnTicket.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold);
            this.btnReturnTicket.Location = new System.Drawing.Point(522, 381);
            this.btnReturnTicket.Name = "btnReturnTicket";
            this.btnReturnTicket.Size = new System.Drawing.Size(160, 37);
            this.btnReturnTicket.TabIndex = 5;
            this.btnReturnTicket.Text = "Вернуть билет";
            this.btnReturnTicket.UseVisualStyleBackColor = false;
            this.btnReturnTicket.Click += new System.EventHandler(this.btnReturnTicket_Click);
            // 
            // lblUsName
            // 
            this.lblUsName.AutoSize = true;
            this.lblUsName.Location = new System.Drawing.Point(38, 371);
            this.lblUsName.Name = "lblUsName";
            this.lblUsName.Size = new System.Drawing.Size(121, 16);
            this.lblUsName.TabIndex = 6;
            this.lblUsName.Text = "ФИО покупателя:";
            // 
            // TicketsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(728, 442);
            this.Controls.Add(this.lblUsName);
            this.Controls.Add(this.btnReturnTicket);
            this.Controls.Add(this.btnSell);
            this.Controls.Add(this.txtCustomer);
            this.Controls.Add(this.dgvSeats);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.cmbSession);
            this.Name = "TicketsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Продажа билетов";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeats)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbSession;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.DataGridView dgvSeats;
        private System.Windows.Forms.TextBox txtCustomer;
        private System.Windows.Forms.Button btnSell;
        private System.Windows.Forms.Button btnReturnTicket;
        private System.Windows.Forms.Label lblUsName;
    }
}