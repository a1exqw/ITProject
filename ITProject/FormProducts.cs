using ITProject.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ITProject
{
    public partial class FormProducts : Form
    {
        public User CurrentUser { get; private set; }
        public bool isGuest { get; private set; }
        public FormProducts(User currentUser, bool isGuest)
        {
            InitializeComponent();
            CurrentUser = currentUser;
            this.isGuest = isGuest;
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }
    }
}
