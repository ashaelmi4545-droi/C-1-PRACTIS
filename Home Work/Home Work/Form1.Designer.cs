namespace Home_Work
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
            this.lblHourDay = new System.Windows.Forms.Label();
            this.lblRateperhour = new System.Windows.Forms.Label();
            this.lblNodayWork = new System.Windows.Forms.Label();
            this.lblEmpName = new System.Windows.Forms.Label();
            this.txtNoDayWork = new System.Windows.Forms.TextBox();
            this.txtHourDay = new System.Windows.Forms.TextBox();
            this.txtEmpName = new System.Windows.Forms.TextBox();
            this.txtRateHour = new System.Windows.Forms.TextBox();
            this.lblCopute = new System.Windows.Forms.Button();
            this.lblSimpleSystem = new System.Windows.Forms.Label();
            this.lblDeducationSalery = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblGrossSalery = new System.Windows.Forms.Label();
            this.la = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblNetSalery = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblDeducation = new System.Windows.Forms.Label();
            this.lblGSITax = new System.Windows.Forms.Label();
            this.lblApartementRate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblHourDay
            // 
            this.lblHourDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHourDay.Location = new System.Drawing.Point(22, 257);
            this.lblHourDay.Name = "lblHourDay";
            this.lblHourDay.Size = new System.Drawing.Size(136, 24);
            this.lblHourDay.TabIndex = 0;
            this.lblHourDay.Text = "Hour Per Day:";
            // 
            // lblRateperhour
            // 
            this.lblRateperhour.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRateperhour.Location = new System.Drawing.Point(22, 182);
            this.lblRateperhour.Name = "lblRateperhour";
            this.lblRateperhour.Size = new System.Drawing.Size(146, 31);
            this.lblRateperhour.TabIndex = 1;
            this.lblRateperhour.Text = "Rate Per Hour:";
            // 
            // lblNodayWork
            // 
            this.lblNodayWork.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNodayWork.Location = new System.Drawing.Point(7, 335);
            this.lblNodayWork.Name = "lblNodayWork";
            this.lblNodayWork.Size = new System.Drawing.Size(163, 40);
            this.lblNodayWork.TabIndex = 2;
            this.lblNodayWork.Text = "No of Day Work:";
            // 
            // lblEmpName
            // 
            this.lblEmpName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpName.Location = new System.Drawing.Point(2, 96);
            this.lblEmpName.Name = "lblEmpName";
            this.lblEmpName.Size = new System.Drawing.Size(168, 39);
            this.lblEmpName.TabIndex = 3;
            this.lblEmpName.Text = "Enter Emp Name:";
            // 
            // txtNoDayWork
            // 
            this.txtNoDayWork.Location = new System.Drawing.Point(177, 335);
            this.txtNoDayWork.Multiline = true;
            this.txtNoDayWork.Name = "txtNoDayWork";
            this.txtNoDayWork.Size = new System.Drawing.Size(198, 40);
            this.txtNoDayWork.TabIndex = 4;
            // 
            // txtHourDay
            // 
            this.txtHourDay.Location = new System.Drawing.Point(177, 248);
            this.txtHourDay.Multiline = true;
            this.txtHourDay.Name = "txtHourDay";
            this.txtHourDay.Size = new System.Drawing.Size(189, 38);
            this.txtHourDay.TabIndex = 5;
            // 
            // txtEmpName
            // 
            this.txtEmpName.Location = new System.Drawing.Point(177, 97);
            this.txtEmpName.Multiline = true;
            this.txtEmpName.Name = "txtEmpName";
            this.txtEmpName.Size = new System.Drawing.Size(189, 38);
            this.txtEmpName.TabIndex = 6;
            // 
            // txtRateHour
            // 
            this.txtRateHour.Location = new System.Drawing.Point(186, 172);
            this.txtRateHour.Multiline = true;
            this.txtRateHour.Name = "txtRateHour";
            this.txtRateHour.Size = new System.Drawing.Size(189, 41);
            this.txtRateHour.TabIndex = 7;
            this.txtRateHour.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // lblCopute
            // 
            this.lblCopute.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblCopute.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCopute.ForeColor = System.Drawing.SystemColors.InfoText;
            this.lblCopute.Location = new System.Drawing.Point(525, 532);
            this.lblCopute.Name = "lblCopute";
            this.lblCopute.Size = new System.Drawing.Size(219, 65);
            this.lblCopute.TabIndex = 8;
            this.lblCopute.Text = "Compute";
            this.lblCopute.UseVisualStyleBackColor = false;
            this.lblCopute.Click += new System.EventHandler(this.lblCopute_Click);
            // 
            // lblSimpleSystem
            // 
            this.lblSimpleSystem.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSimpleSystem.ForeColor = System.Drawing.Color.Salmon;
            this.lblSimpleSystem.Location = new System.Drawing.Point(290, 9);
            this.lblSimpleSystem.Name = "lblSimpleSystem";
            this.lblSimpleSystem.Size = new System.Drawing.Size(354, 41);
            this.lblSimpleSystem.TabIndex = 9;
            this.lblSimpleSystem.Text = "Simple Payroll System";
            // 
            // lblDeducationSalery
            // 
            this.lblDeducationSalery.Font = new System.Drawing.Font("MV Boli", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeducationSalery.ForeColor = System.Drawing.Color.MediumAquamarine;
            this.lblDeducationSalery.Location = new System.Drawing.Point(445, 107);
            this.lblDeducationSalery.Name = "lblDeducationSalery";
            this.lblDeducationSalery.Size = new System.Drawing.Size(299, 38);
            this.lblDeducationSalery.TabIndex = 10;
            this.lblDeducationSalery.Text = "Deducation of Salery";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("MS Gothic", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(466, 185);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 33);
            this.label1.TabIndex = 11;
            this.label1.Text = "GSI 18% Tax";
            // 
            // lblGrossSalery
            // 
            this.lblGrossSalery.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblGrossSalery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrossSalery.Location = new System.Drawing.Point(184, 462);
            this.lblGrossSalery.Name = "lblGrossSalery";
            this.lblGrossSalery.Size = new System.Drawing.Size(203, 40);
            this.lblGrossSalery.TabIndex = 18;
            // 
            // la
            // 
            this.la.Font = new System.Drawing.Font("MingLiU-ExtB", 11F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.la.Location = new System.Drawing.Point(3, 460);
            this.la.Name = "la";
            this.la.Size = new System.Drawing.Size(175, 30);
            this.la.TabIndex = 19;
            this.la.Text = "Gaross Salery";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("MingLiU-ExtB", 11F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(401, 252);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(212, 29);
            this.label2.TabIndex = 20;
            this.label2.Text = "Apartement Rate 5%";
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("MingLiU-ExtB", 11F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(878, 456);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(142, 34);
            this.label9.TabIndex = 24;
            this.label9.Text = "Net Salery";
            // 
            // lblNetSalery
            // 
            this.lblNetSalery.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblNetSalery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNetSalery.Location = new System.Drawing.Point(1026, 450);
            this.lblNetSalery.Name = "lblNetSalery";
            this.lblNetSalery.Size = new System.Drawing.Size(220, 40);
            this.lblNetSalery.TabIndex = 25;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("MingLiU-ExtB", 11F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(407, 462);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(206, 28);
            this.label10.TabIndex = 26;
            this.label10.Text = "Total Deducation";
            // 
            // lblDeducation
            // 
            this.lblDeducation.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblDeducation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDeducation.Location = new System.Drawing.Point(606, 456);
            this.lblDeducation.Name = "lblDeducation";
            this.lblDeducation.Size = new System.Drawing.Size(203, 40);
            this.lblDeducation.TabIndex = 27;
            this.lblDeducation.Click += new System.EventHandler(this.label11_Click);
            // 
            // lblGSITax
            // 
            this.lblGSITax.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblGSITax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGSITax.Location = new System.Drawing.Point(629, 174);
            this.lblGSITax.Name = "lblGSITax";
            this.lblGSITax.Size = new System.Drawing.Size(180, 33);
            this.lblGSITax.TabIndex = 14;
            // 
            // lblApartementRate
            // 
            this.lblApartementRate.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblApartementRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblApartementRate.Location = new System.Drawing.Point(629, 248);
            this.lblApartementRate.Name = "lblApartementRate";
            this.lblApartementRate.Size = new System.Drawing.Size(180, 33);
            this.lblApartementRate.TabIndex = 21;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1269, 800);
            this.Controls.Add(this.lblDeducation);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lblNetSalery);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lblApartementRate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.la);
            this.Controls.Add(this.lblGrossSalery);
            this.Controls.Add(this.lblGSITax);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblDeducationSalery);
            this.Controls.Add(this.lblSimpleSystem);
            this.Controls.Add(this.lblCopute);
            this.Controls.Add(this.txtRateHour);
            this.Controls.Add(this.txtEmpName);
            this.Controls.Add(this.txtHourDay);
            this.Controls.Add(this.txtNoDayWork);
            this.Controls.Add(this.lblEmpName);
            this.Controls.Add(this.lblNodayWork);
            this.Controls.Add(this.lblRateperhour);
            this.Controls.Add(this.lblHourDay);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHourDay;
        private System.Windows.Forms.Label lblRateperhour;
        private System.Windows.Forms.Label lblNodayWork;
        private System.Windows.Forms.Label lblEmpName;
        private System.Windows.Forms.TextBox txtNoDayWork;
        private System.Windows.Forms.TextBox txtHourDay;
        private System.Windows.Forms.TextBox txtEmpName;
        private System.Windows.Forms.TextBox txtRateHour;
        private System.Windows.Forms.Button lblCopute;
        private System.Windows.Forms.Label lblSimpleSystem;
        private System.Windows.Forms.Label lblDeducationSalery;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblGrossSalery;
        private System.Windows.Forms.Label la;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblNetSalery;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblDeducation;
        private System.Windows.Forms.Label lblGSITax;
        private System.Windows.Forms.Label lblApartementRate;
    }
}

