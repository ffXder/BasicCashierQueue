using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BasicQueuingCashier
{
    public partial class CustomerView : Form
    {
        public CustomerView()
        {
            InitializeComponent();
        }

        private void CustomerView_Load(object sender, EventArgs e)
        {
            try
            {
                lblDisplayQueue.Text = CashierClass.CashierQueue.Peek();
                CashierClass.CashierQueue.Dequeue(); //remove the customer from queue
            } catch
            {
                lblDisplayQueue.Text = "No queue.";
            }
        }
    }
}
