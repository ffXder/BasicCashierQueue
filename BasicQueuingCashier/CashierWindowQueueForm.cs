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
    public partial class CashierWindowQueueForm : Form
    {

        public CashierWindowQueueForm()
        {
            InitializeComponent();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue);
        }

        public void DisplayCashierQueue(IEnumerable<string> CashierList)
        {
            listCashierView.Items.Clear();
            foreach (Object obj in CashierList)
                listCashierView.Items.Add(obj.ToString());
        }

        private void CashierWindowQueueForm_Load(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer(); //timer
            timer.Interval = 2000; // 2 second
            timer.Tick += (s, args) =>
            {
                DisplayCashierQueue(CashierClass.CashierQueue); //display every 2 seconds
            };
            timer.Start();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            CustomerView customerView = new CustomerView();
            customerView.ShowDialog(); //show customer view dialog
            CashierClass.getNumberInQueue = CashierClass.CashierQueue.Dequeue(); //remove the customer from queue
        }
    }
}


