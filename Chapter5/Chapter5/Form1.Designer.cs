namespace Chapter5
{
    partial class Form1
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
            this.lblstudentname = new System.Windows.Forms.Label();
            this.lblprogramingmarks = new System.Windows.Forms.Label();
            this.lbldatabasemarks = new System.Windows.Forms.Label();
            this.lblnetworkingmarks = new System.Windows.Forms.Label();
            this.lblstudentresult = new System.Windows.Forms.Label();
            this.txtstudentname = new System.Windows.Forms.TextBox();
            this.txtprogramingmarks = new System.Windows.Forms.TextBox();
            this.txtdatabasemarks = new System.Windows.Forms.TextBox();
            this.txtnetworkingmarks = new System.Windows.Forms.TextBox();
            this.btncaculateresult = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl5 = new System.Windows.Forms.Label();
            this.lbl6 = new System.Windows.Forms.Label();
            this.lbl = new System.Windows.Forms.Label();
            this.lbltotalmarks = new System.Windows.Forms.Label();
            this.lblresultmarks = new System.Windows.Forms.Label();
            this.lblgrade = new System.Windows.Forms.Label();
            this.lblaverage = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblstudentname
            // 
            this.lblstudentname.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstudentname.Location = new System.Drawing.Point(110, 133);
            this.lblstudentname.Name = "lblstudentname";
            this.lblstudentname.Size = new System.Drawing.Size(180, 41);
            this.lblstudentname.TabIndex = 0;
            this.lblstudentname.Text = "Student Name:";
            this.lblstudentname.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblprogramingmarks
            // 
            this.lblprogramingmarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprogramingmarks.Location = new System.Drawing.Point(106, 199);
            this.lblprogramingmarks.Name = "lblprogramingmarks";
            this.lblprogramingmarks.Size = new System.Drawing.Size(193, 36);
            this.lblprogramingmarks.TabIndex = 1;
            this.lblprogramingmarks.Text = "Programing Marks:";
            // 
            // lbldatabasemarks
            // 
            this.lbldatabasemarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldatabasemarks.Location = new System.Drawing.Point(106, 267);
            this.lbldatabasemarks.Name = "lbldatabasemarks";
            this.lbldatabasemarks.Size = new System.Drawing.Size(171, 30);
            this.lbldatabasemarks.TabIndex = 2;
            this.lbldatabasemarks.Text = "Database Marks:";
            // 
            // lblnetworkingmarks
            // 
            this.lblnetworkingmarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnetworkingmarks.Location = new System.Drawing.Point(97, 323);
            this.lblnetworkingmarks.Name = "lblnetworkingmarks";
            this.lblnetworkingmarks.Size = new System.Drawing.Size(193, 50);
            this.lblnetworkingmarks.TabIndex = 3;
            this.lblnetworkingmarks.Text = "Networking Marks:";
            // 
            // lblstudentresult
            // 
            this.lblstudentresult.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstudentresult.ForeColor = System.Drawing.Color.Blue;
            this.lblstudentresult.Location = new System.Drawing.Point(364, 43);
            this.lblstudentresult.Name = "lblstudentresult";
            this.lblstudentresult.Size = new System.Drawing.Size(562, 52);
            this.lblstudentresult.TabIndex = 4;
            this.lblstudentresult.Text = "STUDENT  RESULT CALCULATOR";
            // 
            // txtstudentname
            // 
            this.txtstudentname.Location = new System.Drawing.Point(419, 134);
            this.txtstudentname.Multiline = true;
            this.txtstudentname.Name = "txtstudentname";
            this.txtstudentname.Size = new System.Drawing.Size(440, 42);
            this.txtstudentname.TabIndex = 5;
            // 
            // txtprogramingmarks
            // 
            this.txtprogramingmarks.Location = new System.Drawing.Point(419, 199);
            this.txtprogramingmarks.Multiline = true;
            this.txtprogramingmarks.Name = "txtprogramingmarks";
            this.txtprogramingmarks.Size = new System.Drawing.Size(440, 36);
            this.txtprogramingmarks.TabIndex = 8;
            // 
            // txtdatabasemarks
            // 
            this.txtdatabasemarks.Location = new System.Drawing.Point(419, 259);
            this.txtdatabasemarks.Multiline = true;
            this.txtdatabasemarks.Name = "txtdatabasemarks";
            this.txtdatabasemarks.Size = new System.Drawing.Size(440, 38);
            this.txtdatabasemarks.TabIndex = 9;
            // 
            // txtnetworkingmarks
            // 
            this.txtnetworkingmarks.Location = new System.Drawing.Point(410, 323);
            this.txtnetworkingmarks.Multiline = true;
            this.txtnetworkingmarks.Name = "txtnetworkingmarks";
            this.txtnetworkingmarks.Size = new System.Drawing.Size(440, 33);
            this.txtnetworkingmarks.TabIndex = 10;
            // 
            // btncaculateresult
            // 
            this.btncaculateresult.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btncaculateresult.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncaculateresult.Location = new System.Drawing.Point(518, 362);
            this.btncaculateresult.Name = "btncaculateresult";
            this.btncaculateresult.Size = new System.Drawing.Size(264, 60);
            this.btncaculateresult.TabIndex = 11;
            this.btncaculateresult.Text = "Calculate Result";
            this.btncaculateresult.UseVisualStyleBackColor = false;
            this.btncaculateresult.Click += new System.EventHandler(this.btncaculateresult_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(82, 471);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 20);
            this.label1.TabIndex = 13;
            // 
            // lbl5
            // 
            this.lbl5.BackColor = System.Drawing.Color.Gainsboro;
            this.lbl5.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl5.Location = new System.Drawing.Point(126, 531);
            this.lbl5.Name = "lbl5";
            this.lbl5.Size = new System.Drawing.Size(135, 42);
            this.lbl5.TabIndex = 15;
            this.lbl5.Text = "Grade:";
            // 
            // lbl6
            // 
            this.lbl6.BackColor = System.Drawing.Color.Gainsboro;
            this.lbl6.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl6.Location = new System.Drawing.Point(98, 573);
            this.lbl6.Name = "lbl6";
            this.lbl6.Size = new System.Drawing.Size(212, 44);
            this.lbl6.TabIndex = 16;
            this.lbl6.Text = "Result Marks:";
            // 
            // lbl
            // 
            this.lbl.BackColor = System.Drawing.Color.Gainsboro;
            this.lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.Location = new System.Drawing.Point(109, 435);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(179, 32);
            this.lbl.TabIndex = 21;
            this.lbl.Text = "Total Marks:";
            // 
            // lbltotalmarks
            // 
            this.lbltotalmarks.BackColor = System.Drawing.Color.Gainsboro;
            this.lbltotalmarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotalmarks.Location = new System.Drawing.Point(316, 417);
            this.lbltotalmarks.Name = "lbltotalmarks";
            this.lbltotalmarks.Size = new System.Drawing.Size(171, 32);
            this.lbltotalmarks.TabIndex = 22;
            // 
            // lblresultmarks
            // 
            this.lblresultmarks.BackColor = System.Drawing.Color.Gainsboro;
            this.lblresultmarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblresultmarks.Location = new System.Drawing.Point(316, 583);
            this.lblresultmarks.Name = "lblresultmarks";
            this.lblresultmarks.Size = new System.Drawing.Size(171, 34);
            this.lblresultmarks.TabIndex = 23;
            // 
            // lblgrade
            // 
            this.lblgrade.BackColor = System.Drawing.Color.Gainsboro;
            this.lblgrade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblgrade.Location = new System.Drawing.Point(316, 531);
            this.lblgrade.Name = "lblgrade";
            this.lblgrade.Size = new System.Drawing.Size(171, 34);
            this.lblgrade.TabIndex = 24;
            // 
            // lblaverage
            // 
            this.lblaverage.BackColor = System.Drawing.Color.Gainsboro;
            this.lblaverage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblaverage.Location = new System.Drawing.Point(316, 471);
            this.lblaverage.Name = "lblaverage";
            this.lblaverage.Size = new System.Drawing.Size(171, 32);
            this.lblaverage.TabIndex = 25;
            // 
            // lbl3
            // 
            this.lbl3.BackColor = System.Drawing.Color.Gainsboro;
            this.lbl3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.Location = new System.Drawing.Point(126, 477);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(151, 44);
            this.lbl3.TabIndex = 14;
            this.lbl3.Text = "Average:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(1254, 671);
            this.Controls.Add(this.lblaverage);
            this.Controls.Add(this.lblgrade);
            this.Controls.Add(this.lblresultmarks);
            this.Controls.Add(this.lbltotalmarks);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.lbl6);
            this.Controls.Add(this.lbl5);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btncaculateresult);
            this.Controls.Add(this.txtnetworkingmarks);
            this.Controls.Add(this.txtdatabasemarks);
            this.Controls.Add(this.txtprogramingmarks);
            this.Controls.Add(this.txtstudentname);
            this.Controls.Add(this.lblstudentresult);
            this.Controls.Add(this.lblnetworkingmarks);
            this.Controls.Add(this.lbldatabasemarks);
            this.Controls.Add(this.lblprogramingmarks);
            this.Controls.Add(this.lblstudentname);
            this.Name = "Form1";
            this.Text = "Student Result Calculater";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblstudentname;
        private System.Windows.Forms.Label lblprogramingmarks;
        private System.Windows.Forms.Label lbldatabasemarks;
        private System.Windows.Forms.Label lblnetworkingmarks;
        private System.Windows.Forms.Label lblstudentresult;
        private System.Windows.Forms.TextBox txtstudentname;
        private System.Windows.Forms.TextBox txtprogramingmarks;
        private System.Windows.Forms.TextBox txtdatabasemarks;
        private System.Windows.Forms.TextBox txtnetworkingmarks;
        private System.Windows.Forms.Button btncaculateresult;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.Label lbl6;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label lbltotalmarks;
        private System.Windows.Forms.Label lblresultmarks;
        private System.Windows.Forms.Label lblgrade;
        private System.Windows.Forms.Label lblaverage;
        private System.Windows.Forms.Label lbl3;
    }
}

