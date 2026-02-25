namespace PROJETSoatrans
{
    partial class Trajet
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.Distance = new System.Windows.Forms.TextBox();
            this.Tarif = new System.Windows.Forms.TextBox();
            this.VilleArr = new System.Windows.Forms.TextBox();
            this.VilleDep = new System.Windows.Forms.TextBox();
            this.id_Trajet = new System.Windows.Forms.TextBox();
            this.cbHeureDep = new System.Windows.Forms.ComboBox();
            this.cbid_Chauffeur = new System.Windows.Forms.ComboBox();
            this.btAjouter = new System.Windows.Forms.Button();
            this.btModifier = new System.Windows.Forms.Button();
            this.Supprimer = new System.Windows.Forms.Button();
            this.btAfficher = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(99, 203);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "id_Trajet";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(102, 239);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "VilleDep";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(102, 274);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "VilleArr";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(102, 311);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Distance_Km";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(102, 351);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(28, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Tarif";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(102, 393);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "HeureDep";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(102, 435);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "id_Chauffeur";
            // 
            // Distance
            // 
            this.Distance.Location = new System.Drawing.Point(212, 303);
            this.Distance.Name = "Distance";
            this.Distance.Size = new System.Drawing.Size(535, 20);
            this.Distance.TabIndex = 7;
            // 
            // Tarif
            // 
            this.Tarif.Location = new System.Drawing.Point(212, 343);
            this.Tarif.Name = "Tarif";
            this.Tarif.Size = new System.Drawing.Size(535, 20);
            this.Tarif.TabIndex = 8;
            // 
            // VilleArr
            // 
            this.VilleArr.Location = new System.Drawing.Point(214, 266);
            this.VilleArr.Name = "VilleArr";
            this.VilleArr.Size = new System.Drawing.Size(535, 20);
            this.VilleArr.TabIndex = 9;
            // 
            // VilleDep
            // 
            this.VilleDep.Location = new System.Drawing.Point(212, 231);
            this.VilleDep.Name = "VilleDep";
            this.VilleDep.Size = new System.Drawing.Size(535, 20);
            this.VilleDep.TabIndex = 10;
            // 
            // id_Trajet
            // 
            this.id_Trajet.Location = new System.Drawing.Point(212, 195);
            this.id_Trajet.Name = "id_Trajet";
            this.id_Trajet.Size = new System.Drawing.Size(535, 20);
            this.id_Trajet.TabIndex = 11;
            // 
            // cbHeureDep
            // 
            this.cbHeureDep.FormattingEnabled = true;
            this.cbHeureDep.Location = new System.Drawing.Point(212, 385);
            this.cbHeureDep.Name = "cbHeureDep";
            this.cbHeureDep.Size = new System.Drawing.Size(535, 21);
            this.cbHeureDep.TabIndex = 12;
            // 
            // cbid_Chauffeur
            // 
            this.cbid_Chauffeur.FormattingEnabled = true;
            this.cbid_Chauffeur.Location = new System.Drawing.Point(212, 427);
            this.cbid_Chauffeur.Name = "cbid_Chauffeur";
            this.cbid_Chauffeur.Size = new System.Drawing.Size(535, 21);
            this.cbid_Chauffeur.TabIndex = 13;
            // 
            // btAjouter
            // 
            this.btAjouter.BackColor = System.Drawing.Color.ForestGreen;
            this.btAjouter.Location = new System.Drawing.Point(249, 472);
            this.btAjouter.Name = "btAjouter";
            this.btAjouter.Size = new System.Drawing.Size(57, 29);
            this.btAjouter.TabIndex = 14;
            this.btAjouter.Text = "Ajouter";
            this.btAjouter.UseVisualStyleBackColor = false;
            this.btAjouter.Click += new System.EventHandler(this.btAjouter_Click);
            // 
            // btModifier
            // 
            this.btModifier.BackColor = System.Drawing.SystemColors.Highlight;
            this.btModifier.Location = new System.Drawing.Point(356, 472);
            this.btModifier.Name = "btModifier";
            this.btModifier.Size = new System.Drawing.Size(60, 29);
            this.btModifier.TabIndex = 15;
            this.btModifier.Text = "Modifier";
            this.btModifier.UseVisualStyleBackColor = false;
            this.btModifier.Click += new System.EventHandler(this.btModifier_Click);
            // 
            // Supprimer
            // 
            this.Supprimer.BackColor = System.Drawing.Color.Crimson;
            this.Supprimer.Location = new System.Drawing.Point(486, 472);
            this.Supprimer.Name = "Supprimer";
            this.Supprimer.Size = new System.Drawing.Size(63, 29);
            this.Supprimer.TabIndex = 16;
            this.Supprimer.Text = "Supprimer";
            this.Supprimer.UseVisualStyleBackColor = false;
            this.Supprimer.Click += new System.EventHandler(this.Supprimer_Click);
            // 
            // btAfficher
            // 
            this.btAfficher.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btAfficher.Location = new System.Drawing.Point(610, 472);
            this.btAfficher.Name = "btAfficher";
            this.btAfficher.Size = new System.Drawing.Size(61, 29);
            this.btAfficher.TabIndex = 17;
            this.btAfficher.Text = "Annuler";
            this.btAfficher.UseVisualStyleBackColor = false;
            this.btAfficher.Click += new System.EventHandler(this.btAfficher_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(766, 38);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(25, 21);
            this.comboBox1.TabIndex = 18;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(727, 41);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(38, 15);
            this.label8.TabIndex = 19;
            this.label8.Text = "Choix";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(128, 41);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(593, 97);
            this.dataGridView1.TabIndex = 20;
            // 
            // button1
            // 
            this.button1.Image = global::PROJETSoatrans.Properties.Resources.search_16;
            this.button1.Location = new System.Drawing.Point(766, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(27, 23);
            this.button1.TabIndex = 21;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(554, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(74, 16);
            this.label9.TabIndex = 22;
            this.label9.Text = "Recherche";
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(634, 5);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(127, 20);
            this.txtRecherche.TabIndex = 23;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(184, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(145, 24);
            this.label10.TabIndex = 24;
            this.label10.Text = "Liste des Trajets";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(208, 153);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(237, 24);
            this.label11.TabIndex = 25;
            this.label11.Text = "Ajouter une nouvelle Trajet";
            // 
            // Trajet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(914, 504);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.btAfficher);
            this.Controls.Add(this.Supprimer);
            this.Controls.Add(this.btModifier);
            this.Controls.Add(this.btAjouter);
            this.Controls.Add(this.cbid_Chauffeur);
            this.Controls.Add(this.cbHeureDep);
            this.Controls.Add(this.id_Trajet);
            this.Controls.Add(this.VilleDep);
            this.Controls.Add(this.VilleArr);
            this.Controls.Add(this.Tarif);
            this.Controls.Add(this.Distance);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Trajet";
            this.Text = "Trajet";
            this.Load += new System.EventHandler(this.Trajet_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox Distance;
        private System.Windows.Forms.TextBox Tarif;
        private System.Windows.Forms.TextBox VilleArr;
        private System.Windows.Forms.TextBox VilleDep;
        private System.Windows.Forms.TextBox id_Trajet;
        private System.Windows.Forms.ComboBox cbHeureDep;
        private System.Windows.Forms.ComboBox cbid_Chauffeur;
        private System.Windows.Forms.Button btAjouter;
        private System.Windows.Forms.Button btModifier;
        private System.Windows.Forms.Button Supprimer;
        private System.Windows.Forms.Button btAfficher;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
    }
}