using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace My_practes
{
    public partial class Form1 : Form
    {
        string connstring =
            @"Data Source=DESKTOP-EAKGH34\SQLEXPRESS;Initial Catalog=Practes;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();

            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            listView1.Columns.Clear();
            listView1.Columns.Add("ID", 60);
            listView1.Columns.Add("Name", 120);
            listView1.Columns.Add("Mobile", 120);

            LoadContacts();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            SaveContact(
                "INSERT INTO dbo.Contact (ID, [Name], Mobile) " +
                "VALUES (@ID, @Name, @Mobile)",
                true,
                "Contact Inserted Successfully"
            );
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SaveContact(
                "UPDATE dbo.Contact SET [Name]=@Name, " +
                "Mobile=@Mobile WHERE ID=@ID",
                true,
                "Contact Updated Successfully"
            );
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SaveContact(
                "DELETE FROM dbo.Contact WHERE ID=@ID",
                false,
                "Contact Deleted Successfully"
            );
        }

        private void SaveContact(
            string query, bool includeDetails, string message)
        {
            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("Enter a valid ID.");
                return;
            }

            if (includeDetails &&
                (string.IsNullOrWhiteSpace(txtName.Text) ||
                 string.IsNullOrWhiteSpace(txtNumber.Text)))
            {
                MessageBox.Show("Enter name and mobile.");
                return;
            }

            try
            {
                using (SqlConnection conn =
                       new SqlConnection(connstring))
                using (SqlCommand cmd =
                       new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                    if (includeDetails)
                    {
                        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100)
                            .Value = txtName.Text.Trim();

                        cmd.Parameters.Add("@Mobile", SqlDbType.NVarChar, 30)
                            .Value = txtNumber.Text.Trim();
                    }

                    conn.Open();
                    int result = cmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0
                        ? message
                        : "Contact Not Found");
                }

                LoadContacts();
                ClearFields();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadContacts()
        {
            try
            {
                using (SqlConnection conn =
                       new SqlConnection(connstring))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ID, [Name], Mobile FROM dbo.Contact",
                    conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    listView1.Items.Clear();

                    foreach (DataRow row in dt.Rows)
                    {
                        ListViewItem item =
                            new ListViewItem(row["ID"].ToString());

                        item.SubItems.Add(row["Name"].ToString());
                        item.SubItems.Add(row["Mobile"].ToString());

                        listView1.Items.Add(item);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listView1_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            ListViewItem item = listView1.SelectedItems[0];

            txtID.Text = item.SubItems[0].Text;
            txtName.Text = item.SubItems[1].Text;
            txtNumber.Text = item.SubItems[2].Text;
        }

        private void ClearFields()
        {
            txtID.Clear();
            txtName.Clear();
            txtNumber.Clear();
            listView1.SelectedItems.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}