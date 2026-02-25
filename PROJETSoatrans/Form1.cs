using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace PROJETSoatrans
{
    public partial class Client : Form
    {
        SqlConnection cnx;
        SqlCommand cmd;
        SqlDataAdapter adapter;
        DataTable dt;
        public Client()
        {
            cnx = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\USER\Documents\Visual Studio 2012\Projects\PROJETSoatrans\PROJETSoatrans\SoatransPlus.mdf");
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            chagerTounsClients();

        }
        private void chagerTounsClients()
        {
            try
            {
                if (cnx.State == ConnectionState.Closed)
                    cnx.Open();

                cmd = new SqlCommand("SELECT * FROM Client", cnx);
                adapter = new SqlDataAdapter(cmd);
                dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
            finally
            {
                if (cnx.State == ConnectionState.Open)
                    cnx.Close();
            }
        }
        private void ViderChoampsClient()
        {
            txtid_Client.Clear();
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtTel.Clear();
            txtAdresse.Clear();
        }


        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (ValiderFormulaire())
            {
                try
                {
                    if (cnx.State == ConnectionState.Closed)
                        cnx.Open();
                    cmd = new SqlCommand("INSERT INTO Client(id_Client,Nom,Prenom,email,Tel,Adresse) VALUES (@id_Client,@Nom,@Prenom,@email,@Tel,@Adresse)",cnx);
                    cmd.Parameters.AddWithValue("@id_Client", txtid_Client.Text);
                    cmd.Parameters.AddWithValue("@Nom", txtNom.Text);
                    cmd.Parameters.AddWithValue("@Prenom", txtPrenom.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Tel", txtTel.Text);
                    cmd.Parameters.AddWithValue("@Adresse", txtAdresse.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Client ajouter !");
                    chagerTounsClients();
                    ViderChoampsClient();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur :" + ex.Message);
                }
                finally
                {
                    if (cnx.State == ConnectionState.Open)
                        cnx.Close();
                }
            }

        }
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (ValiderFormulaire())
            {
                try
                {
                    if (cnx.State == ConnectionState.Closed)
                        cnx.Open();
                    cmd = new SqlCommand("update Client set Nom = @Nom, Prenom = @Prenom, email = @email,Tel = @Tel, Adresse = @Adresse where id_Client = @Id",cnx);
                    cmd.Parameters.AddWithValue("@Id", txtid_Client.Text);
                    cmd.Parameters.AddWithValue("@Nom", txtNom.Text);
                    cmd.Parameters.AddWithValue("@Prenom", txtPrenom.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Tel", txtTel.Text );
                    cmd.Parameters.AddWithValue("@Adresse", txtAdresse.Text);
                    cmd.ExecuteNonQuery();             
                
                    MessageBox.Show("modification reussite");
                    chagerTounsClients();
                    ViderChoampsClient();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message); 
                }
                finally
                {
                    if (cnx.State == ConnectionState.Open)
                        cnx.Close();
                }
            }
        }
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtid_Client.Text))
            {
                MessageBox.Show("Veuillez sélectionner un enregistrement !");
                return;
            }

            DialogResult confirm = MessageBox.Show("Voulez-vous vraiment supprimer cette personne ?", "Confirmation", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    if (cnx.State == ConnectionState.Closed)
                        cnx.Open();

                    cmd = new SqlCommand("DELETE FROM Client WHERE id_Client = @Id", cnx);
                    cmd.Parameters.AddWithValue("@Id", txtid_Client.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Suppression réussie !");
                    chagerTounsClients();
                    ViderChoampsClient();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
                finally
                {
                    if (cnx.State == ConnectionState.Open)
                        cnx.Close();
                }
            }
        }
        private void btnAfficherClient_Click(object sender, EventArgs e)
        {
            ViderChoampsClient();
            dataGridView1.ClearSelection();

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtid_Client.Text = dataGridView1.Rows[e.RowIndex].Cells["id_Client"].Value.ToString();
                txtNom.Text = dataGridView1.Rows[e.RowIndex].Cells["Nom"].Value.ToString();
                txtPrenom.Text = dataGridView1.Rows[e.RowIndex].Cells["Prenom"].Value.ToString();
                txtEmail.Text = dataGridView1.Rows[e.RowIndex].Cells["email"].Value.ToString();
                txtTel.Text = dataGridView1.Rows[e.RowIndex].Cells["Tel"].Value.ToString();
                txtAdresse.Text = dataGridView1.Rows[e.RowIndex].Cells["Adresse"].Value.ToString();
            }

        }

        private bool ValiderFormulaire()
        {
            if (String.IsNullOrWhiteSpace(txtid_Client.Text) || String.IsNullOrWhiteSpace(txtNom.Text) || String.IsNullOrWhiteSpace(txtPrenom.Text) || String.IsNullOrWhiteSpace(txtEmail.Text) || String.IsNullOrWhiteSpace(txtTel.Text) || String.IsNullOrWhiteSpace(txtAdresse.Text))
            {
                MessageBox.Show("Tous les champs sont obligatoires!");
                return false;
            }
            int idClient;
            if (!int.TryParse(txtid_Client.Text.Trim(), out idClient) || idClient <= 0)
            {
                MessageBox.Show("L'id_Client doit etre un nombre !");
                return false;
            }
            if (!txtEmail.Text.Contains("@gmail.com") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("L'adresse e_mail n'est pas valide !");
                return false;
            }
            long Telephone;
            if (!long.TryParse(txtTel.Text.Trim(), out Telephone) || txtTel.Text.Length == 9)
            {
                MessageBox.Show("Le numero telephone doit etre valide(10) chiffres !");
                return false;
            }
            return true;  
        }

  
        private void btnRechercher_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtRecherche.Text.Trim() == "")
                {
                    MessageBox.Show("Veuillez entrer un identifiant client.");
                    return;
                }
                int idRecherche = int.Parse(txtRecherche.Text.Trim());
                string sql = "Select * From Client where id_Client = @id_Client";
                SqlCommand cmd = new SqlCommand(sql, cnx);
                cmd.Parameters.AddWithValue("@id_Client", idRecherche);

                cnx.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtid_Client.Text = reader["id_Client"].ToString();
                    txtNom.Text = reader["Nom"].ToString();
                    txtPrenom.Text = reader["Prenom"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                    txtTel.Text = reader["Tel"].ToString();
                    txtAdresse.Text = reader["Adresse"].ToString();
                }
                else
                {
                    MessageBox.Show("Aucun client trouvé avec cet id.");
                }
                reader.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message);
            }
            finally {
                cnx.Close();
            }
        }
    }
}
