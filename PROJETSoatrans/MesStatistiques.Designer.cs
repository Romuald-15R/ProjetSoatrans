using System;
namespace PROJETSoatrans
{
    partial class MesStatistiques
    {
        private System.ComponentModel.IContainer components = null;

        // Charts
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTrajets;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMois;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartClients;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTaux;

        // DataGridViews
        private System.Windows.Forms.DataGridView dgvTrajets;
        private System.Windows.Forms.DataGridView dgvMois;
        private System.Windows.Forms.DataGridView dgvClients;
        private System.Windows.Forms.DataGridView dgvTaux;

        // Scroll Panel
        private System.Windows.Forms.Panel panelScroll;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ---------------- Charts ----------------
            this.chartTrajets = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartMois = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartClients = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTaux = new System.Windows.Forms.DataVisualization.Charting.Chart();

            // ---------------- DataGridViews ----------------
            this.dgvTrajets = new System.Windows.Forms.DataGridView();
            this.dgvMois = new System.Windows.Forms.DataGridView();
            this.dgvClients = new System.Windows.Forms.DataGridView();
            this.dgvTaux = new System.Windows.Forms.DataGridView();

            // ---------------- Panel Scroll ----------------
            this.panelScroll = new System.Windows.Forms.Panel();
            this.panelScroll.AutoScroll = true;
            this.panelScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelScroll.BackColor = System.Drawing.Color.White;

            ((System.ComponentModel.ISupportInitialize)(this.chartTrajets)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMois)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartClients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTaux)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrajets)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMois)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaux)).BeginInit();

            this.SuspendLayout();

            // ---------------- Styles DataGrid modern ----------------
            System.Windows.Forms.DataGridView[] dgvArray = { dgvTrajets, dgvMois, dgvClients, dgvTaux };
            foreach (var dgv in dgvArray)
            {
                dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
                dgv.RowHeadersVisible = false;
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToDeleteRows = false;
                dgv.ReadOnly = true;
                dgv.BackgroundColor = System.Drawing.Color.WhiteSmoke;
                dgv.GridColor = System.Drawing.Color.LightGray;
            }

            // ---------------- Couple Chart + DataGrid Layout avec espace ----------------
            int chartWidth = 450, chartHeight = 250;
            int dgvWidth = 450, dgvHeight = 200;
            int spacingX = 30; // ✅ espace horizontal entre chart et datagrid
            int spacingY = 20;
            int startY = 20;

            // 1️⃣ Trajets
            this.chartTrajets.Location = new System.Drawing.Point(20, startY);
            this.chartTrajets.Size = new System.Drawing.Size(chartWidth, chartHeight);
            this.dgvTrajets.Location = new System.Drawing.Point(20 + chartWidth + spacingX, startY);
            this.dgvTrajets.Size = new System.Drawing.Size(dgvWidth, dgvHeight);

            // 2️⃣ Mois
            int y2 = startY + Math.Max(chartHeight, dgvHeight) + spacingY;
            this.chartMois.Location = new System.Drawing.Point(20, y2);
            this.chartMois.Size = new System.Drawing.Size(chartWidth, chartHeight);
            this.dgvMois.Location = new System.Drawing.Point(20 + chartWidth + spacingX, y2);
            this.dgvMois.Size = new System.Drawing.Size(dgvWidth, dgvHeight);

            // 3️⃣ Clients
            int y3 = y2 + Math.Max(chartHeight, dgvHeight) + spacingY;
            this.chartClients.Location = new System.Drawing.Point(20, y3);
            this.chartClients.Size = new System.Drawing.Size(chartWidth, chartHeight);
            this.dgvClients.Location = new System.Drawing.Point(20 + chartWidth + spacingX, y3);
            this.dgvClients.Size = new System.Drawing.Size(dgvWidth, dgvHeight);

            // 4️⃣ Taux
            int y4 = y3 + Math.Max(chartHeight, dgvHeight) + spacingY;
            this.chartTaux.Location = new System.Drawing.Point(20, y4);
            this.chartTaux.Size = new System.Drawing.Size(chartWidth, chartHeight);
            this.dgvTaux.Location = new System.Drawing.Point(20 + chartWidth + spacingX, y4);
            this.dgvTaux.Size = new System.Drawing.Size(dgvWidth, dgvHeight);

            // ---------------- Add Controls to Panel Scroll ----------------
            this.panelScroll.Controls.AddRange(new System.Windows.Forms.Control[] {
                chartTrajets, dgvTrajets,
                chartMois, dgvMois,
                chartClients, dgvClients,
                chartTaux, dgvTaux
            });

            // ---------------- Form Properties ----------------
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 1600); // ✅ plus large pour tenir l'espace
            this.Text = "Mes Statistiques - Soatrans";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;

            // ---------------- Add Panel Scroll to Form ----------------
            this.Controls.Add(this.panelScroll);

            ((System.ComponentModel.ISupportInitialize)(this.chartTrajets)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMois)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartClients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTaux)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrajets)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMois)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaux)).EndInit();

            this.ResumeLayout(false);
        }
    }
}
