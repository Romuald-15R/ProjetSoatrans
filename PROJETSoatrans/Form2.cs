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
    public partial class Chauffeur : Form
    {
        private int previouseSelectedIndex = 0;
        SqlConnection cnx;
        SqlCommand cmd;
        SqlDataAdapter adapter;
        DataTable dt;
        public Chauffeur()
        {
            cnx = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\USER\Documents\Visual Studio 2012\Projects\PROJETSoatrans\PROJETSoatrans\SoatransPlus.mdf");
            InitializeComponent();
            Statut.Items.AddRange(new String[] { "Disponible", "En service", "En pause"});
            Statut.SelectedIndex = 0;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            chagerTounsChauffeur();

        }
        private void chagerTounsChauffeur()
        {
            try
            {
                if (cnx.State == ConnectionState.Closed)
                    cnx.Open();

                cmd = new SqlCommand("SELECT * FROM Chauffeur", cnx);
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
        private void ViderChoampsChaffeur()
        {
            cnx.Close();
            txtid_Chauffeur.Text = "";
            txtNom.Text = "";
            txtPrenom.Text = "";
            txtTel.Text = "";
            txtPermis.Text = "";
            txtExperience.Text = "";
            Statut.Text = "";
        }
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (ValiderFormulaire())
            {
                try
                {
                    if (cnx.State == ConnectionState.Closed)
                        cnx.Open();
                    cmd = new SqlCommand("INSERT INTO Chauffeur(id_Chauffeur,Nom,Prenom,Tel,Permis_Conduire,Experience,Statut) VALUES (@id_Chauffeur,@Nom,@Prenom,@Tel,@Permis_Conduire,@Experience,@Statut)",cnx);
                    cmd.Parameters.AddWithValue("@id_Chauffeur", txtid_Chauffeur.Text);
                    cmd.Parameters.AddWithValue("@Nom", txtNom.Text);
                    cmd.Parameters.AddWithValue("@Prenom", txtPrenom.Text);
                    cmd.Parameters.AddWithValue("@Tel", txtTel.Text);
                    cmd.Parameters.AddWithValue("@Permis_Conduire", txtPermis.Text);
                    cmd.Parameters.AddWithValue("@Experience", txtExperience.Text);
                    cmd.Parameters.AddWithValue("@Statut", Statut.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Chauffeur ajouter !");
                    chagerTounsChauffeur();
                    ViderChoampsChaffeur();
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
        private void btnMisAJours_Click(object sender, EventArgs e)
        {

            if (ValiderFormulaire())
            {
                try
                {
                    if (cnx.State == ConnectionState.Closed)
                        cnx.Open();
                    cmd = new SqlCommand("Update Chauffeur set Nom = @Nom, Prenom = @Prenom, Tel = @Tel,Permis_Conduire = @Permis_Conduire, Experience = @Experience,Statut = @Statut where id_Chauffeur = @id_Chauffeur", cnx);
                    cmd.Parameters.AddWithValue("@id_Chauffeur", txtid_Chauffeur.Text);
                    cmd.Parameters.AddWithValue("@Nom", txtNom.Text);
                    cmd.Parameters.AddWithValue("@Prenom", txtPrenom.Text);
                    cmd.Parameters.AddWithValue("@Tel", txtTel.Text);
                    cmd.Parameters.AddWithValue("@Permis_Conduire", txtPermis.Text);
                    cmd.Parameters.AddWithValue("@Experience", txtExperience.Text);
                    cmd.Parameters.AddWithValue("@Statut", Statut.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("modification reussite");
                    chagerTounsChauffeur();
                    ViderChoampsChaffeur();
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
            if (string.IsNullOrWhiteSpace(txtid_Chauffeur.Text))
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

                    cmd = new SqlCommand("DELETE FROM Chauffeur WHERE id_Chauffeur = @id_Chauffeur", cnx);
                    cmd.Parameters.AddWithValue("@id_Chauffeur", txtid_Chauffeur.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Suppression réussie !");
                    chagerTounsChauffeur();
                    ViderChoampsChaffeur();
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
        private void btnAfficher_Click(object sender, EventArgs e)
        {
            chagerTounsChauffeur();
            ViderChoampsChaffeur();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtid_Chauffeur.Text = dataGridView1.Rows[e.RowIndex].Cells["id_Chauffeur"].Value.ToString();
                txtNom.Text = dataGridView1.Rows[e.RowIndex].Cells["Nom"].Value.ToString();
                txtPrenom.Text = dataGridView1.Rows[e.RowIndex].Cells["Prenom"].Value.ToString();
                txtTel.Text = dataGridView1.Rows[e.RowIndex].Cells["Tel"].Value.ToString();
                txtPermis.Text = dataGridView1.Rows[e.RowIndex].Cells["Permis_Conduire"].Value.ToString();
                txtExperience.Text = dataGridView1.Rows[e.RowIndex].Cells["Experience"].Value.ToString();
                Statut.Text = dataGridView1.Rows[e.RowIndex].Cells["Statut"].Value.ToString();
            }
        }

        private void Statut_SelectedIndexChanged(object sender, EventArgs e)
        {
            int newSelectedIndex = Statut.SelectedIndex;
            if (newSelectedIndex != previouseSelectedIndex)
            {
                previouseSelectedIndex = newSelectedIndex;
            }
        }

       

        private bool ValiderFormulaire()
        {
            if (String.IsNullOrWhiteSpace(txtid_Chauffeur.Text) || String.IsNullOrWhiteSpace(txtNom.Text) || String.IsNullOrWhiteSpace(txtPrenom.Text) || String.IsNullOrWhiteSpace(txtTel.Text) || String.IsNullOrWhiteSpace(txtTel.Text) || String.IsNullOrWhiteSpace(txtPermis.Text) || String.IsNullOrWhiteSpace(txtExperience.Text) || String.IsNullOrWhiteSpace(Statut.Text))
            {
                MessageBox.Show("Tous les champs sont obligatoires!");
                return false;
            }
            int idChauffeur;
            if (!int.TryParse(txtid_Chauffeur.Text.Trim(), out idChauffeur) || idChauffeur <= 0)
            {
                MessageBox.Show("L'id_Cchauffeut doit etre un nombre !");
                return false;
            }

            long Telephone;
            if (!long.TryParse(txtTel.Text.Trim(), out Telephone) || txtTel.Text.Length < 10 || txtTel.Text.Length > 13)
            {
                MessageBox.Show("Le numéro de téléphone doit être valide (entre 10 et 13 chiffres) !");
                return false;
            }
            return true; 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtRecherche.Text.Trim() == "")
                {
                    MessageBox.Show("Veuillez entrer un identifiant chauffeur.");
                    return;
                }
                int idRecherche = int.Parse(txtRecherche.Text.Trim());
                string sql = "Select * From Chauffeur where id_Chauffeur = @id_Chauffeur";
                SqlCommand cmd = new SqlCommand(sql, cnx);
                cmd.Parameters.AddWithValue("@id_Chauffeur", idRecherche);

                cnx.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtid_Chauffeur.Text = reader["id_Chauffeur"].ToString();
                    txtNom.Text = reader["Nom"].ToString();
                    txtPrenom.Text = reader["Prenom"].ToString();
                    txtTel.Text = reader["Tel"].ToString();
                    txtPermis.Text = reader["Permis_Conduire"].ToString();
                    txtExperience.Text = reader["Experience"].ToString();
                    Statut.Text = reader["Statut"].ToString();
                }
                else
                {
                    MessageBox.Show("Aucun chauffeur trouvé avec cet id.");
                }
                reader.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message);
            }
            finally
            {
                cnx.Close();
            }
        }
    }
}
