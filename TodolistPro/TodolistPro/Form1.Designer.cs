namespace TodolistPro
{
    partial class Form1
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
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnCompleted = new System.Windows.Forms.Button();
            this.btnUpcoming = new System.Windows.Forms.Button();
            this.btnAll = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.listViewTasks = new System.Windows.Forms.ListView();
            this.txtTask = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panelSidebar.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();

            
            this.panelSidebar.BackColor = System.Drawing.Color.White;
            this.panelSidebar.Controls.Add(this.btnCompleted);
            this.panelSidebar.Controls.Add(this.btnUpcoming);
            this.panelSidebar.Controls.Add(this.btnAll);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(200, 600);

            
            this.btnAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAll.FlatAppearance.BorderSize = 0;
            this.btnAll.BackColor = System.Drawing.Color.White;
            this.btnAll.ForeColor = System.Drawing.Color.Black;
            this.btnAll.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAll.Location = new System.Drawing.Point(0, 80);
            this.btnAll.Size = new System.Drawing.Size(200, 45);
            this.btnAll.Text = "All";
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);

            
            this.btnUpcoming.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpcoming.FlatAppearance.BorderSize = 0;
            this.btnUpcoming.BackColor = System.Drawing.Color.White;
            this.btnUpcoming.ForeColor = System.Drawing.Color.Black;
            this.btnUpcoming.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnUpcoming.Location = new System.Drawing.Point(0, 130);
            this.btnUpcoming.Size = new System.Drawing.Size(200, 45);
            this.btnUpcoming.Text = "Upcoming";
            this.btnUpcoming.Click += new System.EventHandler(this.btnUpcoming_Click);

            
            this.btnCompleted.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompleted.FlatAppearance.BorderSize = 0;
            this.btnCompleted.BackColor = System.Drawing.Color.White;
            this.btnCompleted.ForeColor = System.Drawing.Color.Black;
            this.btnCompleted.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCompleted.Location = new System.Drawing.Point(0, 180);
            this.btnCompleted.Size = new System.Drawing.Size(200, 45);
            this.btnCompleted.Text = "Completed";
            this.btnCompleted.Click += new System.EventHandler(this.btnCompleted_Click);

            
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(242, 243, 245);
            this.panelMain.Controls.Add(this.btnSave);
            this.panelMain.Controls.Add(this.listViewTasks);
            this.panelMain.Controls.Add(this.txtTask);
            this.panelMain.Controls.Add(this.txtSearch);
            this.panelMain.Controls.Add(this.btnAdd);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(200, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(800, 600);

            
            this.txtSearch.Location = new System.Drawing.Point(20, 20);
            this.txtSearch.Size = new System.Drawing.Size(400, 30);
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            
            this.txtTask.Location = new System.Drawing.Point(20, 65);
            this.txtTask.Size = new System.Drawing.Size(400, 30);
            this.txtTask.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTask.BackColor = System.Drawing.Color.White;

            
            this.btnAdd.Location = new System.Drawing.Point(440, 65);
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.Text = "Add";
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(220, 76, 62);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            
            this.btnSave.Location = new System.Drawing.Point(550, 65);
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Text = "Save";
            this.btnSave.BackColor = System.Drawing.Color.Gray;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            
            this.listViewTasks.Location = new System.Drawing.Point(20, 110);
            this.listViewTasks.Size = new System.Drawing.Size(720, 450);
            this.listViewTasks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listViewTasks.BackColor = System.Drawing.Color.White;
            this.listViewTasks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listViewTasks.FullRowSelect = true;
            this.listViewTasks.CheckBoxes = true;
            this.listViewTasks.HideSelection = false;
            this.listViewTasks.View = System.Windows.Forms.View.Details;

            
            this.listViewTasks.Columns.Add("Task", 650);

            
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Todolist Pro";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.panelSidebar.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnCompleted;
        private System.Windows.Forms.Button btnUpcoming;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.TextBox txtTask;
        private System.Windows.Forms.ListView listViewTasks;
    }
}