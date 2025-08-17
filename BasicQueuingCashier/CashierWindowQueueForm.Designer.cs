namespace BasicQueuingCashier
{
    partial class CashierWindowQueueForm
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
            listCashierView = new ListView();
            columnHeader1 = new ColumnHeader();
            btnRefresh = new Button();
            btnNext = new Button();
            SuspendLayout();
            // 
            // listCashierView
            // 
            listCashierView.Activation = ItemActivation.OneClick;
            listCashierView.Columns.AddRange(new ColumnHeader[] { columnHeader1 });
            listCashierView.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listCashierView.FullRowSelect = true;
            listCashierView.HotTracking = true;
            listCashierView.HoverSelection = true;
            listCashierView.Location = new Point(122, 12);
            listCashierView.Name = "listCashierView";
            listCashierView.RightToLeft = RightToLeft.Yes;
            listCashierView.Size = new Size(255, 347);
            listCashierView.TabIndex = 0;
            listCashierView.UseCompatibleStateImageBehavior = false;
            listCashierView.View = View.List;
            // 
            // columnHeader1
            // 
            columnHeader1.Width = 100;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(12, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(104, 30);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnNext
            // 
            btnNext.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNext.Location = new Point(12, 48);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(104, 31);
            btnNext.TabIndex = 2;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // CashierWindowQueueForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 371);
            Controls.Add(btnNext);
            Controls.Add(btnRefresh);
            Controls.Add(listCashierView);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "CashierWindowQueueForm";
            Text = "CashierWindowQueueForm";
            Load += CashierWindowQueueForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListView listCashierView;
        private Button btnRefresh;
        private Button btnNext;
        private ColumnHeader columnHeader1;
    }
}