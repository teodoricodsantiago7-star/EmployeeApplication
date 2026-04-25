using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeNameSpace;

namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {
        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

        private void frmEmployeeDatabase_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string employeeID = EmployeeIDTB.Text;
            string firstName = FirstNameTB.Text;
            string lastName = LastNameTB.Text;
            string position = PositionTB.Text;

            Employee employee = new Employee(employeeID, firstName, lastName, position);
            EmployeeDGV.Rows.Add(employee.EmployeeID, employee.FirstName, employee.LastName, employee.Position);
            EmployeeIDTB.Clear();
            FirstNameTB.Clear();
            LastNameTB.Clear();
            PositionTB.Clear();
        }
    }
}
