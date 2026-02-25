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
    public partial class Reservation : Form
    {
        SqlDataReader dr;
        SqlCommand cmd;
        SqlConnection cnx;
        public Reservation()
        {
            cnx = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\USER\Documents\Visual Studio 2012\Projects\PROJETSoatrans\PROJETSoatrans\SoatransPlus.mdf");
            InitializeComponent();
            ChargerClient();
            ChargerTrajets();
            cbStatut.Items.AddRange(new String[] { "En attente", "Annulée", "Confirmée" });
            cbStatut.SelectedIndex = 0;
        }

        private void ChargerTrajets()
        {
            try
            {
                cnx.Open();
                cmd = new SqlCommand("Select id_Trajet from Trajets", cnx);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cbid_Trajet.Items.Add(dr["id_Trajet"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des Trajet: " + ex.Message);
            }
            finally
            {
                dr.Close();
                cnx.Close();
            }
        }

        private void ChargerClient()
        {
            try
            {
                cnx.Open();
                cmd = new SqlCommand("Select id_Client from Client", cnx);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cbid_Client.Items.Add(dr["id_Client"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des Client : " + ex.Message);
            }
            finally
            {
                dr.Close();
                cnx.Close();
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            cnx.Open();
            cmd = new SqlCommand("select*from Reservation", cnx);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0].ToString());
            }
            dr.Dispose();
            cnx.Close();
            chagerTounsReservation();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            cnx.Open();
            cmd = new SqlCommand("Select * from Reservation where id_Reservation = @id_Reservation", cnx);
            cmd.Parameters.AddWithValue("@id_Reservation", comboBox1.Text);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                id_Reservation.Text = dr[0].ToString();
                cbid_Client.Text = dr[1].ToString();
                cbid_Trajet.Text = dr[2].ToString();
                Nombre_Place.Text = dr[3].ToString();
                Date_Reservation.Text = dr[4].ToString();
                cbStatut.Text = dr[5].ToString();
            }
            dr.Close();
            cnx.Close();
        }

        private void chagerTounsReservation()
        {
            try
            {
                cnx.Open();
                string sql = "Select * From Reservation";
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

        private void btAjouter_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(id_Reservation.Text) || String.IsNullOrWhiteSpace(Nombre_Place.Text) || String.IsNullOrWhiteSpace(Date_Reservation.Text) || cbid_Client.SelectedItem == null || cbid_Trajet.SelectedItem == null ||cbStatut.SelectedItem == null)
            {
                MessageBox.Show("Veullez remplir tous les chaps !");
                return;
            }
            try
            {
                cnx.Open();
                int idReservation = 1;
                cmd = new SqlCommand("Select Max(id_Reservation) from Reservation", cnx);
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                {
                    idReservation = Convert.ToInt32(result) + 1;
                }
                string cbStat = cbStatut.Text.Trim();
                int NbPlace = int.Parse(Nombre_Place.Text.Trim());
                DateTime date = DateTime.Parse(Date_Reservation.Text.Trim());
                int idClient = int.Parse(cbid_Client.SelectedItem.ToString());
                int idtrajet = int.Parse(cbid_Trajet.SelectedItem.ToString());

                cmd = new SqlCommand("Insert into Reservation (id_Reservation,id_Client,id_Trajet,Nombre_Place,Date_Reservation,Statut) values (@Id,@id_Client,@id_Trajet,@Nombre_Place,@Date_Reservation,@Statut)", cnx);
                cmd.Parameters.AddWithValue("@Id", idReservation);
                cmd.Parameters.AddWithValue("@id_Client", idClient);
                cmd.Parameters.AddWithValue("@id_Trajet", idtrajet);
                cmd.Parameters.AddWithValue("@Nombre_Place", NbPlace);
                cmd.Parameters.AddWithValue("@Date_Reservation", date);
                cmd.Parameters.AddWithValue("@Statut", cbStat);


                cmd.ExecuteNonQuery();
                MessageBox.Show("Reservation ajouté avec succes ! Id " + idReservation);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout dureservation : " + ex.Message);
            }
            finally
            {
                cnx.Close();
            }
        }

        private void btAfficher_Click(object sender, EventArgs e)
        {
            ViderChoampsReservation();
        }

        private void ViderChoampsReservation()
        {
            cnx.Close();
            id_Reservation.Text = "";
            cbid_Client.Text = "";
            cbid_Trajet.Text = "";
            Nombre_Place.Text = "";
            Date_Reservation.Text = "";
            cbStatut.Text = "";
            dataGridView1.ClearSelection();
        }

        private void btSupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                cnx.Open();
                string sql = "Delete From Reservation Where id_Reservation = '" + id_Reservation.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, cnx);
                cmd.ExecuteNonQuery();
                cnx.Close();
                id_Reservation.Text = "";
                cbid_Client.Text = "";
                cbid_Trajet.Text = "";
                Nombre_Place.Text = "";
                Date_Reservation.Text = "";
                cbStatut.Text = "";
                MessageBox.Show("Suppression reussie");
                cnx.Open();
                cmd = new SqlCommand("Select *From Reservation", cnx);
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
                string sql = "UPDATE Reservation SET id_Client = @id_Client, id_Trajet = @id_Trajet, Nombre_Place = @Nombre_Place, Date_Reservation = @Date_Reservation, Statut = @Statut WHERE id_Reservation = @id_Reservation";
                using (SqlCommand cmd = new SqlCommand(sql, cnx))
                {
                    // Conversion explicite de l'ID de réservation
                    int idReservation;
                    if (!int.TryParse(id_Reservation.Text.Trim(), out idReservation))
                    {
                        throw new Exception("ID de réservation invalide. Veuillez entrer un nombre entier.");
                    }
                    cmd.Parameters.AddWithValue("@id_Reservation", idReservation);

                    // Conversion explicite de l'ID client
                    int idClient;
                    if (!int.TryParse(cbid_Client.Text.Trim(), out idClient))
                    {
                        throw new Exception("ID client invalide. Veuillez sélectionner un client valide.");
                    }
                    cmd.Parameters.AddWithValue("@id_Client", idClient);

                    // Conversion explicite de l'ID trajet
                    int idTrajet;
                    if (!int.TryParse(cbid_Trajet.Text.Trim(), out idTrajet))
                    {
                        throw new Exception("ID trajet invalide. Veuillez sélectionner un trajet valide.");
                    }
                    cmd.Parameters.AddWithValue("@id_Trajet", idTrajet);

                    // Conversion explicite du nombre de places
                    int nombrePlace;
                    if (!int.TryParse(Nombre_Place.Text.Trim(), out nombrePlace))
                    {
                        throw new Exception("Nombre de places invalide. Veuillez entrer un nombre entier.");
                    }
                    cmd.Parameters.AddWithValue("@Nombre_Place", nombrePlace);

                    // Conversion explicite de la date de réservation
                    DateTime dateReservation;
                    string[] formats = { "dd/MM/yyyy", "dd-MM-yyyy", "d/M/yyyy", "d-M-yyyy" };
                    if (!DateTime.TryParseExact(Date_Reservation.Text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateReservation))
                    {
                        throw new Exception("Format de date invalide. Formats acceptés: jj/mm/aaaa ou jj-mm-aaaa");
                    }
                    cmd.Parameters.AddWithValue("@Date_Reservation", dateReservation);

                    // Paramètre statut (pas besoin de conversion spéciale car c'est du texte)
                    cmd.Parameters.AddWithValue("@Statut", cbStatut.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Modification réussie");

                // Réinitialiser les champs après la mise à jour
                id_Reservation.Text = "";
                cbid_Client.Text = "";
                cbid_Trajet.Text = "";
                Nombre_Place.Text = "";
                Date_Reservation.Text = "";
                cbStatut.Text = "";

                // Mettre à jour les éléments de comboBox1
                comboBox1.Items.Clear();
                using (SqlCommand cmd = new SqlCommand("SELECT id_Reservation FROM Reservation", cnx))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        comboBox1.Items.Add(dr["id_Reservation"].ToString());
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

        private void btnReservation_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtRecherche.Text.Trim() == "")
                {
                    MessageBox.Show("Veuillez entrer un identifiant reservation.");
                    return;
                }
                int idRecherche = int.Parse(txtRecherche.Text.Trim());
                string sql = "Select * From Reservation where id_Reservation = @id_Reservation";
                SqlCommand cmd = new SqlCommand(sql, cnx);
                cmd.Parameters.AddWithValue("@id_Reservation", idRecherche);

                cnx.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    id_Reservation.Text = reader["id_Reservation"].ToString();
                    cbid_Client.Text = reader["id_Client"].ToString();
                    cbid_Trajet.Text = reader["id_Trajet"].ToString();
                    Nombre_Place.Text = reader["Nombre_Place"].ToString();
                    Date_Reservation.Text = reader["Date_Reservation"].ToString();
                    cbStatut.Text = reader["Statut"].ToString();
                }
                else
                {
                    MessageBox.Show("Aucun reservation trouvé avec cet id.");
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
