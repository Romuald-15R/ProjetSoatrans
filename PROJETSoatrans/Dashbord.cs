using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PROJETSoatrans
{
    public partial class Dashbord : Form
    {
        private readonly string connectionString =
            @"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\USER\Documents\Visual Studio 2012\Projects\PROJETSoatrans\PROJETSoatrans\SoatransPlus.mdf;Initial Catalog=SoatransDB;Integrated Security=True";

        private Timer _timer;

        public Dashbord()
        {
            InitializeComponent();
            this.Load += Dashbord_Load;
        }

        private void Dashbord_Load(object sender, EventArgs e)
        {
            try
            {
                RefreshAll();

                // Timer pour afficher l'heure
                _timer = new Timer();
                _timer.Interval = 1000;
                _timer.Tick += Timer_Tick;
                _timer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur au chargement du tableau de bord : " + ex.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            labelDateHeure.Text = "Date et heure : " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void RefreshAll()
        {
            ChargerStatistiques();          // 7. Stat Cards
            ChargerDernieresReservations();  // 1. Recherche & filtre
            ChargerPaiementsRecents();      // Historique
            ChargerResumeFinancier();        // 3. Résumé financier
            ChargerStatutChauffeurs();      // 4. Statut chauffeurs
            ChargerTopTrajets();             // 5. Top trajets
            ChargerAnomalies();              // 6. Anomalies
        }

        // -------------------- 1. Recherche & Filtre --------------------
        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT TOP 50 R.id_Reservation, (C.Nom + ' ' + C.Prenom) AS Client,
                                      (T.VilleDep + '-' + T.VilleArr) AS Trajet,
                                      R.Nombre_Place, R.Date_Reservation, R.Statut
                               FROM Reservation R
                               INNER JOIN Client C ON C.id_Client = R.id_Client
                               INNER JOIN Trajets T ON T.id_Trajet = R.id_Trajet
                               WHERE C.Nom LIKE @rech OR C.Prenom LIKE @rech OR R.id_Reservation LIKE @rech
                               ORDER BY R.Date_Reservation DESC";

                var da = new SqlDataAdapter(sql, conn);
                //da.SelectCommand.Parameters.AddWithValue("@rech", "%" + txtRecherche.Text + "%");

                var dt = new DataTable();
                da.Fill(dt);
                dgvDernieresReservations.DataSource = dt;
            }
        }

        // -------------------- 2. Filtre par Date --------------------
        private void btnFiltrer_Click(object sender, EventArgs e)
        {
           // DateTime debut = dateDebut.Value.Date;
            //DateTime fin = dateFin.Value.Date;

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT R.id_Reservation, (C.Nom + ' ' + C.Prenom) AS Client,
                                      (T.VilleDep + '-' + T.VilleArr) AS Trajet,
                                      R.Nombre_Place, R.Date_Reservation, R.Statut
                               FROM Reservation R
                               INNER JOIN Client C ON C.id_Client = R.id_Client
                               INNER JOIN Trajets T ON T.id_Trajet = R.id_Trajet
                               WHERE R.Date_Reservation BETWEEN @d1 AND @d2
                               ORDER BY R.Date_Reservation DESC";

                var da = new SqlDataAdapter(sql, conn);
                //da.SelectCommand.Parameters.AddWithValue("@d1", debut);
                //da.SelectCommand.Parameters.AddWithValue("@d2", fin);

                var dt = new DataTable();
                da.Fill(dt);
                dgvDernieresReservations.DataSource = dt;
            }
        }

        // -------------------- 3. Résumé Financier --------------------
        private void ChargerResumeFinancier()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                labelTotalJour.Text = "Total jour : " + GetScalarDecimal(conn,
                    "SELECT ISNULL(SUM(Montant),0) FROM Paiment WHERE CONVERT(date, Date_Paiment) = CONVERT(date, GETDATE())"
                ).ToString("N0") + " Ar";

                labelTotalMois.Text = "Total mois : " + GetScalarDecimal(conn,
                    "SELECT ISNULL(SUM(Montant),0) FROM Paiment WHERE MONTH(Date_Paiment) = MONTH(GETDATE()) AND YEAR(Date_Paiment)=YEAR(GETDATE())"
                ).ToString("N0") + " Ar";
            }
        }

        // -------------------- 4. Statut Chauffeurs --------------------
        private void ChargerStatutChauffeurs()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                int dispo = GetScalarInt(conn, "SELECT COUNT(*) FROM Chauffeur WHERE Statut='Disponible'");
                int mission = GetScalarInt(conn, "SELECT COUNT(*) FROM Chauffeur WHERE Statut='En service'");

                labelChauffeursDispo.Text = "Chauffeurs dispo : " + dispo;
                labelChauffeursMission.Text = " Chauffeur en mission : " + mission;
            }
        }

        // -------------------- 5. Top trajets --------------------
        private void ChargerTopTrajets()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT TOP 5 (T.VilleDep + '-' + T.VilleArr) AS Trajet, COUNT(*) AS NbResa
                               FROM Reservation R
                               INNER JOIN Trajets T ON R.id_Trajet = T.id_Trajet
                               GROUP BY T.VilleDep, T.VilleArr
                               ORDER BY NbResa DESC";

                var da = new SqlDataAdapter(sql, conn);
                var dt = new DataTable();
                da.Fill(dt);
                //dgvTopTrajets.DataSource = dt;
            }
        }

        // -------------------- 6. Anomalies --------------------
        private void ChargerAnomalies()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Reservation WHERE Statut='Annulé' OR Statut='Retardé'";
                var da = new SqlDataAdapter(sql, conn);
                var dt = new DataTable();
                da.Fill(dt);
                //dgvAnomalies.DataSource = dt;
            }
        }

        // -------------------- 7. Stat Cards --------------------
        private void ChargerStatistiques()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                labelNbClients.Text = "Clients : " + GetScalarInt(conn, "SELECT COUNT(*) FROM Client");
                labelNbChauffeurs.Text = "Chauffeurs : " + GetScalarInt(conn, "SELECT COUNT(*) FROM Chauffeur");
                labelNbReservations.Text = "Réservations : " + GetScalarInt(conn, "SELECT COUNT(*) FROM Reservation");
                labelNbPaiements.Text = "Paiements : " + GetScalarInt(conn, "SELECT COUNT(*) FROM Paiment");
                labelNbTrajets.Text = "Trajets : " + GetScalarInt(conn, "SELECT COUNT(*) FROM Trajets");

                var totalAr = GetScalarDecimal(conn, "SELECT ISNULL(SUM(Montant),0) FROM Paiment");
                labelChiffreAffaires.Text = "Chiffre d’affaires : " + string.Format("{0:N0} Ar", totalAr);
            }
        }

        // -------------------- Historique & Tableau --------------------
        private void ChargerDernieresReservations()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT TOP 8 R.id_Reservation AS ReservationId,
                                      (C.Nom + ' ' + C.Prenom) AS Client,
                                      (T.VilleDep + '-' + T.VilleArr) AS Trajet,
                                      R.Nombre_Place,
                                      CONVERT(varchar(16), R.Date_Reservation, 103) AS Date_Reservation,
                                      R.Statut
                               FROM Reservation R
                               INNER JOIN Client C ON C.id_Client = R.id_Client
                               INNER JOIN Trajets T ON T.id_Trajet = R.id_Trajet
                               ORDER BY R.Date_Reservation DESC";

                var da = new SqlDataAdapter(sql, conn);
                var dt = new DataTable();
                da.Fill(dt);
                dgvDernieresReservations.DataSource = dt;
            }
        }

        private void ChargerPaiementsRecents()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT TOP 8 P.id_Paiment AS PaiementId,
                                      P.id_Reservation AS Reservation,
                                      P.Montant,
                                      P.Methode_Paiment,
                                      CONVERT(varchar(16), P.Date_Paiment, 103) AS Date_Paiment
                               FROM Paiment P
                               INNER JOIN Reservation R ON R.id_Reservation = P.id_Reservation
                               ORDER BY P.Date_Paiment DESC";

                var da = new SqlDataAdapter(sql, conn);
                var dt = new DataTable();
                da.Fill(dt);
                dgvPaiementsRecents.DataSource = dt;

                if (dgvPaiementsRecents.Columns.Count > 0)
                {
                    dgvPaiementsRecents.Columns["Montant"].DefaultCellStyle.Format = "N0";
                }
            }
        }

        // -------------------- Helpers --------------------
        private static int GetScalarInt(SqlConnection conn, string sql)
        {
            using (var cmd = new SqlCommand(sql, conn))
            {
                object o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
            }
        }

        private static decimal GetScalarDecimal(SqlConnection conn, string sql)
        {
            using (var cmd = new SqlCommand(sql, conn))
            {
                object o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? 0m : Convert.ToDecimal(o);
            }
        }
    }
}
