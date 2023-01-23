namespace code25I
{
    partial class code25
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.text1 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.TextBox();
            this.command2 = new System.Windows.Forms.Button();
            this.cokey = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.TextBox();
            this.command1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Tapez votre code ici :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(1, 14);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(111, 13);
            this.label9.TabIndex = 1;
            this.label9.Text = "Type your code here :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(263, 1);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(124, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Voici la chaine de code :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(263, 14);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(119, 13);
            this.label10.TabIndex = 3;
            this.label10.Text = "Here is the code string :";
            // 
            // text1
            // 
            this.text1.Location = new System.Drawing.Point(4, 33);
            this.text1.Name = "text1";
            this.text1.Size = new System.Drawing.Size(211, 20);
            this.text1.TabIndex = 4;
            this.text1.TextChanged += new System.EventHandler(this.text1_TextChanged);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(266, 33);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(198, 20);
            this.label5.TabIndex = 5;
            // 
            // command2
            // 
            this.command2.Location = new System.Drawing.Point(471, 26);
            this.command2.Name = "command2";
            this.command2.Size = new System.Drawing.Size(95, 23);
            this.command2.TabIndex = 6;
            this.command2.Text = "&Copier / Copy";
            this.command2.UseVisualStyleBackColor = true;
            // 
            // cokey
            // 
            this.cokey.AutoSize = true;
            this.cokey.Location = new System.Drawing.Point(4, 57);
            this.cokey.Name = "cokey";
            this.cokey.Size = new System.Drawing.Size(188, 17);
            this.cokey.TabIndex = 7;
            this.cokey.Text = "Ajouter une clé / Add a checksum";
            this.cokey.UseVisualStyleBackColor = true;
            this.cokey.CheckedChanged += new System.EventHandler(this.cokey_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(174, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Voici le résultat / Here is the result :";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(7, 97);
            this.label1.Multiline = true;
            this.label1.Name = "label1";
            this.label1.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.label1.Size = new System.Drawing.Size(553, 150);
            this.label1.TabIndex = 9;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            this.label1.TextChanged += new System.EventHandler(this.label1_TextChanged);
            // 
            // command1
            // 
            this.command1.Location = new System.Drawing.Point(7, 268);
            this.command1.Name = "command1";
            this.command1.Size = new System.Drawing.Size(95, 23);
            this.command1.TabIndex = 10;
            this.command1.Text = "&Fermer / Close";
            this.command1.UseVisualStyleBackColor = true;
            this.command1.Click += new System.EventHandler(this.command1_Click);
            // 
            // code25
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(578, 303);
            this.Controls.Add(this.command1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cokey);
            this.Controls.Add(this.command2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.text1);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label2);
            this.Name = "code25";
            this.Text = "Codes barre 2 de 5 entrelacé / 2 of 5 interleaved barcodes";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox text1;
        private System.Windows.Forms.TextBox label5;
        private System.Windows.Forms.Button command2;
        private System.Windows.Forms.CheckBox cokey;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox label1;
        private System.Windows.Forms.Button command1;
    }
}

