using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PROJETSoatrans
{
    public partial class MesStatistiques : Form
    {
        private readonly string connectionString =
            @"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\USER\Documents\Visual Studio 2012\Projects\PROJETSoatrans\PROJETSoatrans\SoatransPlus.mdf;Integrated Security=True;Connect Timeout=30";

        public MesStatistiques()
        {
            InitializeComponent();
            this.Load += MesStatistiques_Load;
        }

        private void MesStatistiques_Load(object sender, EventArgs e)
        {
            try
            {
                //ChargerStatistiques();
                ChargerGraphiques();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur au chargement des statistiques : " + ex.Message);
            }
        }

        // ---------------- Stat Cards ----------------
       /* private void ChargerStatistiques()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                lblNbClients.Text = "Clients : " + GetScalarInt(conn, "SELECT COUNT(*) FROM Client");
                lblNbChauffeurs.Text = "Chauffeurs : " + GetScalarInt(conn, "SELECT COUNT(*) FROM Chauffeur");
                lblNbReservations.Text = "Réservations : " + GetScalarInt(conn, "SELECT COUNT(*) FROM Reservation");
                lblNbPaiements.Text = "Paiements : " + GetScalarInt(conn, "SELECT COUNT(*) FROM Paiment");
                lblNbTrajets.Text = "Trajets : " + GetScalarInt(conn, "SELECT COUNT(*) FROM Trajets");

                decimal totalAr = GetScalarDecimal(conn, "SELECT ISNULL(SUM(Montant),0) FROM Paiment");
                lblChiffreAffaires.Text = "Chiffre d’affaires : " + string.Format("{0:N0} Ar", totalAr);
            }
        }
        */
        // ---------------- Graphiques ----------------
        private void ChargerGraphiques()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 1️⃣ Histogramme : Revenus par Trajet
                DataTable dtTrajets = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT (T.VilleDep + ' - ' + T.VilleArr) AS Trajet, SUM(P.Montant) AS Revenu
                      FROM Paiment P
                      INNER JOIN Reservation R ON R.id_Reservation = P.id_Reservation
                      INNER JOIN Trajets T ON T.id_Trajet = R.id_Trajet
                      GROUP BY T.VilleDep, T.VilleArr
                      ORDER BY Revenu DESC", conn))
                {
                    da.Fill(dtTrajets);
                }
                RemplirChartHistogramme(chartTrajets, "Trajet", "Revenu", dtTrajets);
                RemplirDataGrid(dgvTrajets, dtTrajets);

                // 2️⃣ Courbe : Revenus par Mois
                DataTable dtMois = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT MONTH(Date_Paiment) AS Mois, YEAR(Date_Paiment) AS Annee, SUM(Montant) AS Chiffre_Affaires
                      FROM Paiment
                      GROUP BY YEAR(Date_Paiment), MONTH(Date_Paiment)
                      ORDER BY Annee, Mois", conn))
                {
                    da.Fill(dtMois);
                }
                RemplirChartCourbe(chartMois, "Mois", "Chiffre_Affaires", dtMois);
               RemplirDataGrid(dgvMois, dtMois);

                // 3️⃣ Histogramme : Clients fidèles
                DataTable dtClients = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT (C.Nom + ' ' + C.Prenom) AS Client, COUNT(R.id_Reservation) AS Nb_Reservations
                      FROM Reservation R
                      INNER JOIN Client C ON C.id_Client = R.id_Client
                      GROUP BY C.Nom, C.Prenom
                      ORDER BY Nb_Reservations DESC", conn))
                {
                    da.Fill(dtClients);
                }
                RemplirChartHistogramme(chartClients, "Client", "Nb_Reservations", dtClients);
                RemplirDataGrid(dgvClients, dtClients);

                // 4️⃣ Pie : Taux de réservation par Trajet
                DataTable dtTaux = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT (T.VilleDep + ' - ' + T.VilleArr) AS Trajet,
                             COUNT(R.id_Reservation) * 100.0 / (SELECT COUNT(*) FROM Reservation) AS Taux
                      FROM Reservation R
                      INNER JOIN Trajets T ON T.id_Trajet = R.id_Trajet
                      GROUP BY T.VilleDep, T.VilleArr
                      ORDER BY Taux DESC", conn))
                {
                    da.Fill(dtTaux);
                }
                RemplirChartPie(chartTaux, "Trajet", "Taux", dtTaux);
                RemplirDataGrid(dgvTaux, dtTaux);
            }
        }

        // ---------------- Méthodes Génériques ----------------
        private void RemplirChartHistogramme(Chart chart, string colX, string colY, DataTable dt)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.ChartAreas.Add(new ChartArea());
            Series series = new Series(colY)
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };
            chart.Series.Add(series);

            foreach (DataRow row in dt.Rows)
                series.Points.AddXY(row[colX], row[colY]);
        }

        private void RemplirChartCourbe(Chart chart, string colX, string colY, DataTable dt)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.ChartAreas.Add(new ChartArea());
            Series series = new Series(colY)
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                IsValueShownAsLabel = true
            };
            chart.Series.Add(series);

            foreach (DataRow row in dt.Rows)
                series.Points.AddXY(row[colX], row[colY]);
        }

        private void RemplirChartPie(Chart chart, string colX, string colY, DataTable dt)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.ChartAreas.Add(new ChartArea());
            Series series = new Series(colY)
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true
            };
            chart.Series.Add(series);

            foreach (DataRow row in dt.Rows)
                series.Points.AddXY(row[colX], row[colY]);
        }

        private void RemplirDataGrid(DataGridView dgv, DataTable dt)
        {
            dgv.Columns.Clear();
            dgv.Rows.Clear();
            foreach (DataColumn col in dt.Columns)
                dgv.Columns.Add(col.ColumnName, col.ColumnName);

            foreach (DataRow row in dt.Rows)
            {
                int index = dgv.Rows.Add();
                for (int i = 0; i < dt.Columns.Count; i++)
                    dgv.Rows[index].Cells[i].Value = row[i];
            }
        }
        
        // ---------------- Helpers ----------------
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
