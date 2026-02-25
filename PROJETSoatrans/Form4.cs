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
using System.Globalization;

namespace PROJETSoatrans
{
    public partial class Trajet : Form
    {
        SqlDataReader dr;
        SqlCommand cmd;
        SqlConnection cnx;
        public Trajet()
        {
            InitializeComponent();
            cnx = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\USER\Documents\Visual Studio 2012\Projects\PROJETSoatrans\PROJETSoatrans\SoatransPlus.mdf");
            ChargerChauffeur();
            cbHeureDep.Items.AddRange(new String[] { "7h00", "9h00" });
        }

        private void ChargerChauffeur()
        {
            try
            {
                cnx.Open();
                cmd = new SqlCommand("Select id_Chauffeur from Chauffeur", cnx);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cbid_Chauffeur.Items.Add(dr["id_Chauffeur"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des Chauffeurs : " + ex.Message);
            }
            finally
            {
                dr.Close();
                cnx.Close();
            }
        }

        private void Trajet_Load(object sender, EventArgs e)
        {
            cnx.Open();
            cmd = new SqlCommand("select id_Trajet from Trajets", cnx);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0].ToString());
            }
            dr.Dispose();
            cnx.Close();
            chagerTounsTrajet();

        }

        private void chagerTounsTrajet()
        {
            try
            {
                cnx.Open();
                string sql = "Select * From Trajets";
                SqlCommand cmd = new SqlCommand(sql, cnx);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de chargement : " + ex.Message);
            }
            finally
            {
                cnx.Close();
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cnx.State == ConnectionState.Open)
                {
                    cnx.Close();
                }
                cnx.Open();
                string sql = "Select * from Trajets where id_Trajet = @id_trajet";
                using (SqlCommand cmd = new SqlCommand(sql, cnx))
                {
                    cmd.Parameters.AddWithValue("@id_Trajet", comboBox1.Text);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            id_Trajet.Text = dr[0].ToString();
                            VilleDep.Text = dr[1].ToString();
                            VilleArr.Text = dr[2].ToString();
                            Distance.Text = dr[3].ToString();
                            Tarif.Text = dr[4].ToString();
                            cbHeureDep.Text = dr[5].ToString();
                            cbid_Chauffeur.Text = dr[6].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
            finally {
                if (cnx.State == ConnectionState.Open) 
                {
                    cnx.Close();
                }
            }
         }
        

        private void btAjouter_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(VilleDep.Text) || string.IsNullOrWhiteSpace(VilleArr.Text) || cbHeureDep.SelectedItem == null || cbid_Chauffeur.SelectedItem == null)
            {
                MessageBox.Show("Veullez remplir tous les chaps !");
                return;
            }
            try
            {
                cnx.Open();
                int idTrajet = 1;
                cmd = new SqlCommand("Select Max(id_Trajet) from Trajets", cnx);
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                {
                    idTrajet = Convert.ToInt32(result) + 1;
                }
                string villeDep = VilleDep.Text.Trim();
                string villeArr = VilleArr.Text.Trim();
                int distance_Km = int.Parse(Distance.Text.Trim());
                decimal tarif = decimal.Parse(Tarif.Text.Trim());
                String heureDep = cbHeureDep.SelectedItem.ToString();
                int idChauffeur = int.Parse(cbid_Chauffeur.SelectedItem.ToString());

                cmd = new SqlCommand("Insert into Trajets (id_Trajet,VilleDep,VilleArr,Distance_Km,Tarif,HeureDep,id_Chauffeur) values (@Id,@VilleDep,@VilleArr,@Distance,@Tarif,@Heure,@Chauffeur)", cnx);
                cmd.Parameters.AddWithValue("@Id", idTrajet);
                cmd.Parameters.AddWithValue("@VilleDep", villeDep);
                cmd.Parameters.AddWithValue("@VilleArr", villeArr);
                cmd.Parameters.AddWithValue("@Distance", distance_Km);
                cmd.Parameters.AddWithValue("@Tarif", tarif);
                cmd.Parameters.AddWithValue("@Heure", heureDep);
                cmd.Parameters.AddWithValue("@Chauffeur", idChauffeur);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Trajet ajouté avec succes ! Id " + idTrajet);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout du trajet : " + ex.Message);
            }
            finally
            {
                cnx.Close();
            }

        }


        private void Supprimer_Click(object sender, EventArgs e)
        {
            try
            {
                cnx.Open();
                string sql = "Delete From Trajets Where id_Trajet = '" + id_Trajet.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, cnx);
                cmd.ExecuteNonQuery();
                cnx.Close();
                id_Trajet.Text = "";
                VilleDep.Text = "";
                VilleArr.Text = "";
                Distance.Text = "";
                Tarif.Text = "";
                cbHeureDep.Text = "";
                cbid_Chauffeur.Text = "";
                MessageBox.Show("Suppression reussie");
                cnx.Open();
                cmd = new SqlCommand("Select *From Trajets", cnx);
                SqlDataReader dr = cmd.ExecuteReader();
                comboBox1.Items.Clear();
                while (dr.Read())
                {
                    comboBox1.Items.Add(dr[0].ToString());
                }
                dr.Dispose();
                cnx.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btModifier_Click(object sender, EventArgs e)
        {
            try
            {
                cnx.Open();
                string sql = "UPDATE Trajets SET VilleDep = @VilleDep, VilleArr = @VilleArr, Distance_Km = @Distance, Tarif = @Tarif, HeureDep = @HeureDep, id_Chauffeur = @idChauffeur WHERE id_Trajet = @Id";
                using (SqlCommand cmd = new SqlCommand(sql, cnx))
                {
                    // Conversion explicite de l'ID du trajet
                    int idTrajet;
                    if (!int.TryParse(id_Trajet.Text.Trim(), out idTrajet))
                    {
                        throw new Exception("ID trajet invalide. Veuillez entrer un nombre entier.");
                    }
                    cmd.Parameters.AddWithValue("@Id", idTrajet);

                    // Paramètres textuels pour les villes (pas besoin de conversion spéciale)
                    cmd.Parameters.AddWithValue("@VilleDep", VilleDep.Text.Trim());
                    cmd.Parameters.AddWithValue("@VilleArr", VilleArr.Text.Trim());

                    // Conversion pour la distance en km (valeur numérique)
                    decimal distance;
                    if (!decimal.TryParse(Distance.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out distance))
                    {
                        throw new Exception("Distance invalide. Veuillez entrer un nombre valide.");
                    }
                    cmd.Parameters.AddWithValue("@Distance", distance);

                    // Conversion pour le tarif (valeur numérique)
                    decimal tarif;
                    if (!decimal.TryParse(Tarif.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out tarif))
                    {
                        throw new Exception("Tarif invalide. Veuillez entrer un montant valide.");
                    }
                    cmd.Parameters.AddWithValue("@Tarif", tarif);

                    // Paramètre pour l'heure de départ
                    cmd.Parameters.AddWithValue("@HeureDep", cbHeureDep.Text.Trim());

                    // Conversion explicite de l'ID chauffeur
                    int idChauffeur;
                    if (!int.TryParse(cbid_Chauffeur.Text.Trim(), out idChauffeur))
                    {
                        throw new Exception("ID chauffeur invalide. Veuillez sélectionner un chauffeur valide.");
                    }
                    cmd.Parameters.AddWithValue("@idChauffeur", idChauffeur);

                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Modification réussie");

                // Réinitialiser les champs après la mise à jour
                id_Trajet.Text = "";
                VilleDep.Text = "";
                VilleArr.Text = "";
                Distance.Text = "";
                Tarif.Text = "";
                cbHeureDep.Text = "";
                cbid_Chauffeur.Text = "";

                // Mettre à jour les éléments de comboBox1
                comboBox1.Items.Clear();
                using (SqlCommand cmd = new SqlCommand("SELECT id_Trajet FROM Trajets", cnx))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        comboBox1.Items.Add(dr["id_Trajet"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
            finally
            {
                if (cnx.State == ConnectionState.Open)
                {
                    cnx.Close();
                }
            }
        }

        private void btAfficher_Click(object sender, EventArgs e)
        {
            ViderChoampsTrajet();
        }

        private void ViderChoampsTrajet()
        {
            cnx.Close();
            id_Trajet.Text = "";
            VilleDep.Text = "";
            VilleArr.Text = "";
            Distance.Text = "";
            Tarif.Text = "";
            cbHeureDep.Text = "";
            cbid_Chauffeur.Text = "";
            dataGridView1.ClearSelection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtRecherche.Text.Trim() == "")
                {
                    MessageBox.Show("Veuillez entrer un identifiant Trajet.");
                    return;
                }
                int idRecherche = int.Parse(txtRecherche.Text.Trim());
                string sql = "Select * From Trajets where id_Trajet = @id_Trajet";
                SqlCommand cmd = new SqlCommand(sql, cnx);
                cmd.Parameters.AddWithValue("@id_Trajet", idRecherche);

                cnx.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    id_Trajet.Text = reader["id_Trajet"].ToString();
                    VilleDep.Text = reader["VilleDep"].ToString();
                    VilleArr.Text = reader["VilleArr"].ToString();
                    Distance.Text = reader["Distance_Km"].ToString();
                    Tarif.Text = reader["Tarif"].ToString();
                    cbHeureDep.Text = reader["HeureDep"].ToString();
                    cbid_Chauffeur.Text = reader["id_Chauffeur"].ToString();
                }
                else
                {
                    MessageBox.Show("Aucun trajet trouvé avec cet id.");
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
