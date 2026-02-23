using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AreaAndPerimeter
{
    public partial class frmAreaAndPerimeter : Form
    {
        public frmAreaAndPerimeter()
        {
            InitializeComponent();
        }

        private void txtPerimeter_TextChanged(object sender, EventArgs e)
        {

        }
        //This is an event handler for the Calculate button
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            //Get the values the user enters for the length and width
            decimal length = Convert.ToDecimal(txtLength.Text);
            decimal width = Convert.ToDecimal(txtWidth.Text);

            //Calculation
            //calculate the area (length x width) and perimeter (2 x length + 2 x width)
            decimal area = length * width;
            decimal perimeter = (2 * length) + (2 * width);

            //Display to the form
            txtArea.Text = area.ToString();
            txtPerimeter.Text = perimeter.ToString();

            //Move the focus to the Length text box
            txtLength.Focus();
        }

        //This is the event handler for the Exit button
        private void btnExit_Click(object sender, EventArgs e)
        {
            //Close the form
            this.Close();
        }
    }
}
