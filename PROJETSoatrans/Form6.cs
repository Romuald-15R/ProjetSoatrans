using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace PROJETSoatrans
{
    public partial class Form6 : Form
    {
        // ⭐ Atsoina eto ilay connectionString anao
        private readonly string connectionString =
            @"Data Source=(LocalDB)\v11.0;
              AttachDbFilename=C:\Users\USER\Documents\Visual Studio 2012\Projects\PROJETSoatrans\PROJETSoatrans\SoatransPlus.mdf;
              Integrated Security=True; Connect Timeout=30";

        private PrintDocument printDocument;
        private string recuContent = "";

        public Form6()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Fonction pour charger un formulaire enfant dans le panel central.
        /// </summary>
        private void LoadForm(Form form)
        {
            panelContrainer.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContrainer.Controls.Add(form);
            form.Show();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // Raha manana Dashbord.cs ianao
            LoadForm(new Dashbord());
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            LoadForm(new Client()); // mila classe Client.cs
        }

        private void btnChauffeur_Click(object sender, EventArgs e)
        {
            LoadForm(new Chauffeur()); // mila classe Chauffeur.cs
        }

        private void btnTrajet_Click(object sender, EventArgs e)
        {
            LoadForm(new Trajet()); // mila classe Trajet.cs
        }

        private void btnPaiment_Click(object sender, EventArgs e)
        {
            LoadForm(new Paiment()); // mila classe Paiment.cs
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            LoadForm(new Reservation()); // mila classe Reservation.cs
        }

        private void btnAccueil_Click_1(object sender, EventArgs e)
        {
            LoadForm(new Dashbord()); // mila classe Dashbord.cs
        }

        // === BOUTON IMPRIMER RECU ===
        private void btnImprimerRecu_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Maka ny dernier paiement avy amin'ny base
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"SELECT TOP 1
                                      P.id_Paiment, 
                                      (C.Nom + ' ' + C.Prenom) AS Client, 
                                      (T.VilleDep + ' - ' + T.VilleArr) AS Trajet,
                                      R.Nombre_Place, 
                                      P.Montant, 
                                      P.Methode_Paiment, 
                                      P.Date_Paiment
                                   FROM Paiment P
                                   INNER JOIN Reservation R ON R.id_Reservation = P.id_Reservation
                                   INNER JOIN Client C ON C.id_Client = R.id_Client
                                   INNER JOIN Trajets T ON T.id_Trajet = R.id_Trajet
                                   ORDER BY P.Date_Paiment DESC";

                    using (var cmd = new SqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            recuContent =
                                "===== REÇU DE PAIEMENT =====\n\n" +
                                "Réf. Paiement : " + reader["id_Paiment"].ToString() + "\n" +
                                "Client        : " + reader["Client"].ToString() + "\n" +
                                "Trajet        : " + reader["Trajet"].ToString() + "\n" +
                                "Nombre places : " + reader["Nombre_Place"].ToString() + "\n" +
                                "Montant       : " + string.Format("{0:N0} Ar", reader["Montant"]) + "\n" +
                                "Méthode       : " + reader["Methode_Paiment"].ToString() + "\n" +
                                "Date paiement : " + Convert.ToDateTime(reader["Date_Paiment"]).ToString("dd/MM/yyyy HH:mm") + "\n\n" +
                                "Merci pour votre confiance !\n" +
                                "============================";
                        }
                        else
                        {
                            MessageBox.Show("Aucun paiement trouvé !");
                            return;
                        }
                    }
                }

                // 2. Impression (Preview)
                printDocument = new PrintDocument();
                printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);

                PrintPreviewDialog preview = new PrintPreviewDialog();
                preview.Document = printDocument;
                preview.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur impression reçu : " + ex.Message);
            }
        }

        // === Impression reçu ===
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font font = new Font("Consolas", 18);
            e.Graphics.DrawString(recuContent, font, Brushes.Black, 50, 50);
        }

        private void btnStatistiques_Click(object sender, EventArgs e)
        {
            LoadForm(new MesStatistiques());
        }
    }
}
