using System.Windows.Forms;
using System.Drawing;

namespace PROJETSoatrans
{
    partial class Dashbord
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelBienvenue;
        private System.Windows.Forms.Label labelDateHeure;
        private System.Windows.Forms.Label labelNbClients;
        private System.Windows.Forms.Label labelNbChauffeurs;
        private System.Windows.Forms.Label labelNbReservations;
        private System.Windows.Forms.Label labelNbPaiements;
        private System.Windows.Forms.Label labelNbTrajets;
        private System.Windows.Forms.Label labelChiffreAffaires;
        private System.Windows.Forms.DataGridView dgvDernieresReservations;
        private System.Windows.Forms.DataGridView dgvPaiementsRecents;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelBienvenue = new System.Windows.Forms.Label();
            this.labelDateHeure = new System.Windows.Forms.Label();
            this.labelNbClients = new System.Windows.Forms.Label();
            this.labelNbChauffeurs = new System.Windows.Forms.Label();
            this.labelNbReservations = new System.Windows.Forms.Label();
            this.labelNbPaiements = new System.Windows.Forms.Label();
            this.labelNbTrajets = new System.Windows.Forms.Label();
            this.labelChiffreAffaires = new System.Windows.Forms.Label();
            this.dgvDernieresReservations = new System.Windows.Forms.DataGridView();
            this.dgvPaiementsRecents = new System.Windows.Forms.DataGridView();
            this.labelTotalMois = new System.Windows.Forms.Label();
            this.labelChauffeursDispo = new System.Windows.Forms.Label();
            this.labelChauffeursMission = new System.Windows.Forms.Label();
            this.labelTotalJour = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDernieresReservations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaiementsRecents)).BeginInit();
            this.SuspendLayout();
            // 
            // labelBienvenue
            // 
            this.labelBienvenue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelBienvenue.Location = new System.Drawing.Point(147, 9);
            this.labelBienvenue.Name = "labelBienvenue";
            this.labelBienvenue.Size = new System.Drawing.Size(697, 45);
            this.labelBienvenue.TabIndex = 0;
            this.labelBienvenue.Text = "Bienvenue sur le tableau de bord Soatrans";
            // 
            // labelDateHeure
            // 
            this.labelDateHeure.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDateHeure.Location = new System.Drawing.Point(40, 73);
            this.labelDateHeure.Name = "labelDateHeure";
            this.labelDateHeure.Size = new System.Drawing.Size(400, 25);
            this.labelDateHeure.TabIndex = 1;
            this.labelDateHeure.Text = "Date et heure : ";
            // 
            // labelNbClients
            // 
            this.labelNbClients.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNbClients.Location = new System.Drawing.Point(40, 115);
            this.labelNbClients.Name = "labelNbClients";
            this.labelNbClients.Size = new System.Drawing.Size(300, 25);
            this.labelNbClients.TabIndex = 2;
            this.labelNbClients.Text = "Clients : 0";
            // 
            // labelNbChauffeurs
            // 
            this.labelNbChauffeurs.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNbChauffeurs.Location = new System.Drawing.Point(40, 140);
            this.labelNbChauffeurs.Name = "labelNbChauffeurs";
            this.labelNbChauffeurs.Size = new System.Drawing.Size(300, 25);
            this.labelNbChauffeurs.TabIndex = 3;
            this.labelNbChauffeurs.Text = "Chauffeurs : 0";
            // 
            // labelNbReservations
            // 
            this.labelNbReservations.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNbReservations.Location = new System.Drawing.Point(40, 170);
            this.labelNbReservations.Name = "labelNbReservations";
            this.labelNbReservations.Size = new System.Drawing.Size(300, 25);
            this.labelNbReservations.TabIndex = 4;
            this.labelNbReservations.Text = "Réservations : 0";
            // 
            // labelNbPaiements
            // 
            this.labelNbPaiements.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNbPaiements.Location = new System.Drawing.Point(40, 200);
            this.labelNbPaiements.Name = "labelNbPaiements";
            this.labelNbPaiements.Size = new System.Drawing.Size(300, 25);
            this.labelNbPaiements.TabIndex = 5;
            this.labelNbPaiements.Text = "Paiements : 0";
            // 
            // labelNbTrajets
            // 
            this.labelNbTrajets.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNbTrajets.Location = new System.Drawing.Point(40, 230);
            this.labelNbTrajets.Name = "labelNbTrajets";
            this.labelNbTrajets.Size = new System.Drawing.Size(300, 25);
            this.labelNbTrajets.TabIndex = 6;
            this.labelNbTrajets.Text = "Trajets : 0";
            // 
            // labelChiffreAffaires
            // 
            this.labelChiffreAffaires.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelChiffreAffaires.Location = new System.Drawing.Point(40, 260);
            this.labelChiffreAffaires.Name = "labelChiffreAffaires";
            this.labelChiffreAffaires.Size = new System.Drawing.Size(400, 25);
            this.labelChiffreAffaires.TabIndex = 7;
            this.labelChiffreAffaires.Text = "Chiffre d’affaires : 0 Ar";
            // 
            // dgvDernieresReservations
            // 
            this.dgvDernieresReservations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDernieresReservations.BackgroundColor = System.Drawing.Color.White;
            this.dgvDernieresReservations.GridColor = System.Drawing.Color.Silver;
            this.dgvDernieresReservations.Location = new System.Drawing.Point(24, 298);
            this.dgvDernieresReservations.MultiSelect = false;
            this.dgvDernieresReservations.Name = "dgvDernieresReservations";
            this.dgvDernieresReservations.ReadOnly = true;
            this.dgvDernieresReservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDernieresReservations.Size = new System.Drawing.Size(431, 116);
            this.dgvDernieresReservations.TabIndex = 8;
            // 
            // dgvPaiementsRecents
            // 
            this.dgvPaiementsRecents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPaiementsRecents.BackgroundColor = System.Drawing.Color.White;
            this.dgvPaiementsRecents.GridColor = System.Drawing.Color.Silver;
            this.dgvPaiementsRecents.Location = new System.Drawing.Point(459, 298);
            this.dgvPaiementsRecents.MultiSelect = false;
            this.dgvPaiementsRecents.Name = "dgvPaiementsRecents";
            this.dgvPaiementsRecents.ReadOnly = true;
            this.dgvPaiementsRecents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaiementsRecents.Size = new System.Drawing.Size(413, 116);
            this.dgvPaiementsRecents.TabIndex = 9;
            // 
            // labelTotalMois
            // 
            this.labelTotalMois.AutoSize = true;
            this.labelTotalMois.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalMois.Location = new System.Drawing.Point(476, 127);
            this.labelTotalMois.Name = "labelTotalMois";
            this.labelTotalMois.Size = new System.Drawing.Size(63, 20);
            this.labelTotalMois.TabIndex = 12;
            this.labelTotalMois.Text = "Par jour";
            // 
            // labelChauffeursDispo
            // 
            this.labelChauffeursDispo.AutoSize = true;
            this.labelChauffeursDispo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelChauffeursDispo.Location = new System.Drawing.Point(476, 205);
            this.labelChauffeursDispo.Name = "labelChauffeursDispo";
            this.labelChauffeursDispo.Size = new System.Drawing.Size(50, 20);
            this.labelChauffeursDispo.TabIndex = 13;
            this.labelChauffeursDispo.Text = "Dispo";
            // 
            // labelChauffeursMission
            // 
            this.labelChauffeursMission.AutoSize = true;
            this.labelChauffeursMission.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelChauffeursMission.Location = new System.Drawing.Point(476, 242);
            this.labelChauffeursMission.Name = "labelChauffeursMission";
            this.labelChauffeursMission.Size = new System.Drawing.Size(86, 20);
            this.labelChauffeursMission.TabIndex = 18;
            this.labelChauffeursMission.Text = "En mission";
            // 
            // labelTotalJour
            // 
            this.labelTotalJour.AutoSize = true;
            this.labelTotalJour.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalJour.Location = new System.Drawing.Point(476, 170);
            this.labelTotalJour.Name = "labelTotalJour";
            this.labelTotalJour.Size = new System.Drawing.Size(70, 20);
            this.labelTotalJour.TabIndex = 19;
            this.labelTotalJour.Text = "Par mois";
            // 
            // Dashbord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 500);
            this.Controls.Add(this.labelTotalJour);
            this.Controls.Add(this.labelChauffeursMission);
            this.Controls.Add(this.labelChauffeursDispo);
            this.Controls.Add(this.labelTotalMois);
            this.Controls.Add(this.labelBienvenue);
            this.Controls.Add(this.labelDateHeure);
            this.Controls.Add(this.labelNbClients);
            this.Controls.Add(this.labelNbChauffeurs);
            this.Controls.Add(this.labelNbReservations);
            this.Controls.Add(this.labelNbPaiements);
            this.Controls.Add(this.labelNbTrajets);
            this.Controls.Add(this.labelChiffreAffaires);
            this.Controls.Add(this.dgvDernieresReservations);
            this.Controls.Add(this.dgvPaiementsRecents);
            this.Name = "Dashbord";
            this.Text = "Tableau de bord Soatrans";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDernieresReservations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaiementsRecents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private Label labelTotalMois;
        private Label labelChauffeursDispo;
        private Label labelChauffeursMission;
        private Label labelTotalJour;
    }
}

