using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gym_Manage_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        void ClearInputs()
        {
            txtEmail.Clear();
            txtId.Clear();
            txtName.Clear();
            txtPhone.Clear();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) || string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtPhone.Text))
            {
                return;
            }

            ListViewItem item = new ListViewItem(txtId.Text.Trim());
            if (rbNo.Checked)
                item.ImageIndex = 1;
            else
                item.ImageIndex = 2;

            item.SubItems.Add(txtName.Text.Trim());
            item.SubItems.Add(txtEmail.Text.Trim());
            item.SubItems.Add((string)txtPhone.Text);
            item.SubItems.Add(DateTime.Now.ToString());
            if (rbNo.Checked)
                item.SubItems.Add("Didn't Paid");
            else
                item.SubItems.Add("Paid");

            listView2.Items.Add(item);
            ClearInputs();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listView2.Items.Count > 0)
            {
                listView2.Items.Remove(listView2.SelectedItems[0]);
            }
        }

        private void listView2_DoubleClick(object sender, EventArgs e)
        {
            if (listView2.SelectedItems.Count == 0)
                return;
            ListViewItem item = listView2.SelectedItems[0];
            frmMemberDetails frm = new frmMemberDetails(item.SubItems[0].Text, item.SubItems[1].Text, item.SubItems[2].Text, item.SubItems[3].Text, item.SubItems[4].Text,item.ImageIndex);
            frm.ShowDialog();
        }

        private void txtName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                e.Cancel = true;
                txtName.Focus();
                errorProvider1.SetError(txtName, "وين رايح اخوي كتوب اسمك اول");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtName, "");
            }
        }
    }
}
