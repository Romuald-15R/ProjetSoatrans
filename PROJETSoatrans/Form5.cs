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
    public partial class Paiment : Form
    {
        SqlDataReader dr;
        SqlCommand cmd;
        SqlConnection cnx;
        public Paiment()
        {
            cnx = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\USER\Documents\Visual Studio 2012\Projects\PROJETSoatrans\PROJETSoatrans\SoatransPlus.mdf");
            InitializeComponent();
            ChargerReservation();
            cbMethode_Paiment.Items.AddRange(new String[] { "espèces", "mobil money", "carte bancaire" });
            cbMethode_Paiment.SelectedIndex = 0;
        }

        private void ChargerReservation()
        {
            try
            {
                cnx.Open();
                cmd = new SqlCommand("Select id_Reservation from Reservation", cnx);
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cbid_Reservation.Items.Add(dr["id_Reservation"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des Reservation: " + ex.Message);
            }
            finally
            {
                dr.Close();
                cnx.Close();
            }
        }

        private void Paiment_Load(object sender, EventArgs e)
        {
            cnx.Open();
            cmd = new SqlCommand("select*from Paiment", cnx);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0].ToString());
            }
            dr.Dispose();
            cnx.Close();
            chagerTounsPaiment();
        }

        private void chagerTounsPaiment()
        {
            try
            {
                cnx.Open();
                string sql = "Select * From Paiment";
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
            cnx.Open();
            cmd = new SqlCommand("Select * from Paiment where id_Paiment = @id_Paiment", cnx);
            cmd.Parameters.AddWithValue("@id_Paiment", comboBox1.Text);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                id_Paiment.Text = dr[0].ToString();
                cbid_Reservation.Text = dr[1].ToString();
                Montant.Text = dr[2].ToString();
                cbMethode_Paiment.Text = dr[3].ToString();
                Date_Paiment.Text = dr[4].ToString();
            }
            dr.Close();
            cnx.Close();
        }

        private void btAjouter_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(id_Paiment.Text) || String.IsNullOrWhiteSpace(Montant.Text) || String.IsNullOrWhiteSpace(Date_Paiment.Text) || cbid_Reservation.SelectedItem == null || cbMethode_Paiment.SelectedItem == null)
            {
                MessageBox.Show("Veullez remplir tous les chaps !");
                return;
            }
            try
            {
                cnx.Open();
                int idPaiment = 1;
                cmd = new SqlCommand("Select Max(id_Paiment) from Paiment", cnx);
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                {
                    idPaiment = Convert.ToInt32(result) + 1;
                }
                string cbmeth = cbMethode_Paiment.Text.Trim();
                decimal montant = decimal.Parse(Montant.Text.Trim());
                DateTime date = DateTime.Parse(Date_Paiment.Text.Trim());
                int idreservation = int.Parse(cbid_Reservation.SelectedItem.ToString());

                cmd = new SqlCommand("Insert into Paiment (id_Paiment,id_Reservation,Montant,Methode_Paiment,Date_Paiment) values (@Id,@id_Reservation,@Montant,@Methode_Paiment,@Date_Paiment)", cnx);
                cmd.Parameters.AddWithValue("@Id", idPaiment);
                cmd.Parameters.AddWithValue("@id_Reservation", idreservation);
                cmd.Parameters.AddWithValue("@Montant", montant);
                cmd.Parameters.AddWithValue("@Methode_Paiment", cbmeth);
                cmd.Parameters.AddWithValue("@Date_Paiment", date);


                cmd.ExecuteNonQuery();
                MessageBox.Show("Paiment ajouté avec succes ! Id " + idPaiment);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout du Paiment : " + ex.Message);
            }
            finally
            {
                cnx.Close();
            }
        }

        private void btSuppmer_Click(object sender, EventArgs e)
        {
            try
            {
                cnx.Open();
                string sql = "Delete From Paiment Where id_Paiment = '" + id_Paiment.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, cnx);
                cmd.ExecuteNonQuery();
                cnx.Close();
                id_Paiment.Text = "";
                cbid_Reservation.Text = "";
                Montant.Text = "";
                cbMethode_Paiment.Text = "";
                Date_Paiment.Text = "";
                MessageBox.Show("Suppression reussie");
                cnx.Open();
                cmd = new SqlCommand("Select *From Paiment", cnx);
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

        private void btAfficher_Click(object sender, EventArgs e)
        {
            ViderChoampsTrajet();
        }

        private void ViderChoampsTrajet()
        {
            cnx.Close();
            id_Paiment.Text = "";
            cbid_Reservation.Text = "";
            Montant.Text = "";
            cbMethode_Paiment.Text = "";
            Date_Paiment.Text = "";
            dataGridView1.ClearSelection();
        }

        private void btModifier_Click(object sender, EventArgs e)
        {
            try
            {
                cnx.Open();
                string sql = "update Paiment set id_Reservation=@id_Reservation, Montant=@Montant, Methode_Paiment=@Methode_Paiment, Date_Paiment=@Date_Paiment where id_Paiment=@Id";
                using (SqlCommand cmd = new SqlCommand(sql, cnx))
                {
                    cmd.Parameters.AddWithValue("@Id", id_Paiment.Text);
                    cmd.Parameters.AddWithValue("@id_Reservation", cbid_Reservation.Text);
                    // Convertir explicitement le montant en decimal
                    decimal montantValue;
                    if (decimal.TryParse(Montant.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out montantValue))
                    {
                        cmd.Parameters.AddWithValue("@Montant", montantValue);
                    }
                    else
                    {
                        throw new Exception("Format de montant invalide. Veuillez entrer un nombre valide (ex: 100.50)");
                    }
                    cmd.Parameters.AddWithValue("@Methode_Paiment", cbMethode_Paiment.Text);
                    // Accepter les formats avec tirets (-) ou barres obliques (/)
                    DateTime dateValue;
                    string dateText = Date_Paiment.Text.Trim();

                    // Essayer plusieurs formats de date courants
                    string[] formats = { "dd/MM/yyyy", "dd-MM-yyyy", "d/M/yyyy", "d-M-yyyy" };

                    if (DateTime.TryParseExact(dateText, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateValue))
                    {
                        cmd.Parameters.AddWithValue("@Date_Paiment", dateValue);
                    }
                    else
                    {
                        throw new Exception("Format de date invalide. Formats acceptés: jj/mm/aaaa ou jj-mm-aaaa");
                    }
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Modification réussie");
                // Réinitialiser les champs après la mise à jour
                id_Paiment.Text = "";
                cbid_Reservation.Text = "";
                Montant.Text = "";
                cbMethode_Paiment.Text = "";
                Date_Paiment.Text = "";
                // Mettre à jour les éléments de comboBox1
                comboBox1.Items.Clear();
                using (SqlCommand cmd = new SqlCommand("SELECT id_Paiment FROM Paiment", cnx))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        comboBox1.Items.Add(dr["id_Paiment"].ToString());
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

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtRecherche.Text.Trim() == "")
                {
                    MessageBox.Show("Veuillez entrer un identifiant paiment.");
                    return;
                }
                int idRecherche = int.Parse(txtRecherche.Text.Trim());
                string sql = "Select * From Paiment where id_Paiment = @id_Paiment";
                SqlCommand cmd = new SqlCommand(sql, cnx);
                cmd.Parameters.AddWithValue("@id_Paiment", idRecherche);

                cnx.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    id_Paiment.Text = reader["id_Paiment"].ToString();
                    cbid_Reservation.Text = reader["id_Reservation"].ToString();
                    Montant.Text = reader["Montant"].ToString();
                    cbMethode_Paiment.Text = reader["Methode_Paiment"].ToString();
                    Date_Paiment.Text = reader["Date_Paiment"].ToString();
                }
                else
                {
                    MessageBox.Show("Aucun paiment trouvé avec cet id.");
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
