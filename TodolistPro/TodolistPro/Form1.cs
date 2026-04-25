using System;
using System.Drawing;
using System.Windows.Forms;

namespace TodolistPro
{
    public partial class Form1 : Form
    {
        private ListViewItem editingItem = null;

        public Form1()
        {
            InitializeComponent();
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            listViewTasks.Columns.Clear();
            listViewTasks.Columns.Add("Task", 650);
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTask.Text))
                return;

            ListViewItem item = new ListViewItem(txtTask.Text);
            item.Tag = "active";

            listViewTasks.Items.Add(item);
            txtTask.Clear();
        }

       
        private void listViewTasks_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
        
            UpdateView();
        }

        
        private void listViewTasks_DoubleClick(object sender, EventArgs e)
        {
            if (listViewTasks.SelectedItems.Count == 0) return;

            editingItem = listViewTasks.SelectedItems[0];
            txtTask.Text = editingItem.Text;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (editingItem != null)
            {
                editingItem.Text = txtTask.Text;
                editingItem = null;
                txtTask.Clear();
            }
        }

        
        private string filter = "all";

        private void btnAll_Click(object sender, EventArgs e)
        {
            filter = "all";
            UpdateView();
        }

        private void btnUpcoming_Click(object sender, EventArgs e)
        {
            filter = "active";
            UpdateView();
        }

        private void btnCompleted_Click(object sender, EventArgs e)
        {
            filter = "completed";
            UpdateView();
        }

        
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            UpdateView();
        }

        
        private void UpdateView()
        {
            string search = txtSearch.Text.ToLower();

            listViewTasks.BeginUpdate();

            foreach (ListViewItem item in listViewTasks.Items)
            {
                bool completed = item.Checked;

                bool matchFilter =
                    filter == "all" ||
                    (filter == "active" && !completed) ||
                    (filter == "completed" && completed);

                bool matchSearch =
                    string.IsNullOrWhiteSpace(search) ||
                    item.Text.ToLower().Contains(search);

                
                item.Selected = false;

                item.BackColor = (matchFilter && matchSearch)
                    ? Color.White
                    : Color.WhiteSmoke;

                item.ForeColor = (matchFilter && matchSearch)
                    ? (completed ? Color.Gray : Color.Black)
                    : Color.WhiteSmoke;
            }

            listViewTasks.EndUpdate();
        }
    }
}