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
    public partial class frmMemberDetails : Form
    {
        public frmMemberDetails(string Id , string Name , string Email , string Phone, string Date,int ImageIndx)
        {
            InitializeComponent();


            lblID.Text = Id;
            lblName.Text = Name;
            lblEmail.Text = Email;
            lblPhone.Text = Phone;
            lblDate.Text = Date;
            pictureBox1.Image = BigImage.Images[ImageIndx];


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
