using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Аптека
{
    public partial class ChoiseForm : Form
    {
        public ChoiseForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            new MainMenu().Show();
            this.Close();
        }

        private void btnAddRemove_Click(object sender, EventArgs e)
        {
            new AddRemoveForm().Show();
            this.Hide();
        }

        private void btnView_Click(object sender, EventArgs e)
        {

        }
    }
}
