using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RX_Store
{
    public partial class frmReceipt : Form
    {
        private string Date;
        private int _printID;
        private decimal _printTotal;

        public frmReceipt(int printID, decimal printTotal)
        {
            InitializeComponent();
            Date = DateTime.Now.ToString("MM/dd/yyyy");
            _printID = printID;
            _printTotal = printTotal;
            lbInvoiceID.Text = _printID.ToString();
            lbInvoiceTotal.Text = _printTotal.ToString();
        }


        // Receipt Load
        private void frmReceipt_Load(object sender, EventArgs e)
        {
            GetDataFromDatabase();

            //dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgv.ColumnHeadersVisible = false;
            dgv.BackgroundColor = SystemColors.ButtonShadow;
            dgv.DefaultCellStyle.BackColor = SystemColors.ButtonShadow;

            dgv.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;


            // Set the default cell style to ButtonShadow
            dgv.DefaultCellStyle.BackColor = SystemColors.ButtonShadow;
            dgv.DefaultCellStyle.ForeColor = SystemColors.ControlText; // Optional: Ensure text is readable

            // Set the alternating rows to match ButtonShadow color
            dgv.AlternatingRowsDefaultCellStyle.BackColor = SystemColors.ButtonShadow;

            // Set column headers to ButtonShadow color
            dgv.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.ButtonShadow;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText; // Optional for readability

            // Set row headers to ButtonShadow color
            dgv.RowHeadersDefaultCellStyle.BackColor = SystemColors.ButtonShadow;
            dgv.RowHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;

            // Ensure the background behind the grid is also ButtonShadow
            dgv.BackgroundColor = SystemColors.ButtonShadow;

            dgv.Enabled = false;


            lbDate.Text = Date;
        }

        private void pbPrint_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(pbPrint, "Print");
        }



        // Mthod Print
        private void Print(Panel pnl)
        {
            PrinterSettings ps = new PrinterSettings();
            pnlPrint = pnl;
            getprintarea(pnl);
            printPreviewDialog1.Document = printDocument1;
            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
            printPreviewDialog1.ShowDialog();
        }

        private Bitmap memorying;
        private void getprintarea(Panel pnl)
        {
            memorying = new Bitmap(pnl.Width, pnl.Height);
            pnl.DrawToBitmap(memorying, new Rectangle(0, 0, pnl.Width, pnl.Height));
        }

        // Event Handler for Document Print
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Rectangle pagearea = e.PageBounds;
            e.Graphics.DrawImage(memorying, (pagearea.Width / 2) - (this.pnlPrint.Width / 2), this.pnlPrint.Location.Y);
        }

        private void pbPrint_Click(object sender, EventArgs e)
        {
            Print(this.pnlPrint);
        }

        // Method Catch data from DB
        public void GetDataFromDatabase()
        {
            // Define the connection string
            string connectionString = @"Data Source=MSI;Initial Catalog=dbStore2K25;Integrated Security=True";

            // Use `SqlConnection` object to establish a connection
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    // Open the connection
                    connection.Open();

                    // Define the query with a parameterized WHERE clause
                    string query = @"
                    SELECT 
                     
                    p.Description, 
                    ii.Quantity, 
                    p.UnitPrice

                    FROM tbProduct p
                    INNER JOIN tbInvoiceDetail ii ON p.ProductID = ii.ProductID
                    INNER JOIN tbInvoice i ON i.InvoiceID = ii.InvoiceID
                    WHERE i.InvoiceID = @InvoiceID";

                    // Create the SqlCommand object
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // Add parameter to avoid SQL injection and hardcoding values
                        cmd.Parameters.AddWithValue("@InvoiceID", _printID);

                        // Use SqlDataAdapter to execute the query and fill the DataTable
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Bind the DataTable to the DataGridView
                        dgv.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    // Display error message in case of an exception
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // The connection is automatically closed here due to the `using` statement
        }
    }
}
