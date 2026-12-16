namespace Extra_Challenge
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
            this.lblEmployeeName = new System.Windows.Forms.Label();
            this.lblOvertimeHours = new System.Windows.Forms.Label();
            this.lblBasicSalary = new System.Windows.Forms.Label();
            this.lblBonus = new System.Windows.Forms.Label();
            this.txtEmpName = new System.Windows.Forms.TextBox();
            this.txtBasicSalary = new System.Windows.Forms.TextBox();
            this.txtOvertimeHours = new System.Windows.Forms.TextBox();
            this.txtBonus = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.l = new System.Windows.Forms.Label();
            this.lblNetSalary = new System.Windows.Forms.Label();
            this.lblTax = new System.Windows.Forms.Label();
            this.lblGarossSalary = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblEmployeeName
            // 
            this.lblEmployeeName.Font = new System.Drawing.Font("Myanmar Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmployeeName.Location = new System.Drawing.Point(34, 38);
            this.lblEmployeeName.Name = "lblEmployeeName";
            this.lblEmployeeName.Size = new System.Drawing.Size(190, 31);
            this.lblEmployeeName.TabIndex = 0;
            this.lblEmployeeName.Text = "Employee Name:";
            // 
            // lblOvertimeHours
            // 
            this.lblOvertimeHours.Font = new System.Drawing.Font("Myanmar Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOvertimeHours.Location = new System.Drawing.Point(16, 166);
            this.lblOvertimeHours.Name = "lblOvertimeHours";
            this.lblOvertimeHours.Size = new System.Drawing.Size(190, 36);
            this.lblOvertimeHours.TabIndex = 1;
            this.lblOvertimeHours.Text = "Overtime Hours:";
            // 
            // lblBasicSalary
            // 
            this.lblBasicSalary.Font = new System.Drawing.Font("Myanmar Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBasicSalary.Location = new System.Drawing.Point(34, 116);
            this.lblBasicSalary.Name = "lblBasicSalary";
            this.lblBasicSalary.Size = new System.Drawing.Size(172, 37);
            this.lblBasicSalary.TabIndex = 2;
            this.lblBasicSalary.Text = "Basic Salary:";
            // 
            // lblBonus
            // 
            this.lblBonus.Font = new System.Drawing.Font("Myanmar Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBonus.Location = new System.Drawing.Point(34, 219);
            this.lblBonus.Name = "lblBonus";
            this.lblBonus.Size = new System.Drawing.Size(100, 34);
            this.lblBonus.TabIndex = 3;
            this.lblBonus.Text = "Bonus:";
            // 
            // txtEmpName
            // 
            this.txtEmpName.Location = new System.Drawing.Point(241, 42);
            this.txtEmpName.Multiline = true;
            this.txtEmpName.Name = "txtEmpName";
            this.txtEmpName.Size = new System.Drawing.Size(190, 34);
            this.txtEmpName.TabIndex = 4;
            // 
            // txtBasicSalary
            // 
            this.txtBasicSalary.Location = new System.Drawing.Point(241, 102);
            this.txtBasicSalary.Multiline = true;
            this.txtBasicSalary.Name = "txtBasicSalary";
            this.txtBasicSalary.Size = new System.Drawing.Size(190, 34);
            this.txtBasicSalary.TabIndex = 5;
            // 
            // txtOvertimeHours
            // 
            this.txtOvertimeHours.Location = new System.Drawing.Point(241, 166);
            this.txtOvertimeHours.Multiline = true;
            this.txtOvertimeHours.Name = "txtOvertimeHours";
            this.txtOvertimeHours.Size = new System.Drawing.Size(190, 34);
            this.txtOvertimeHours.TabIndex = 6;
            // 
            // txtBonus
            // 
            this.txtBonus.Location = new System.Drawing.Point(241, 223);
            this.txtBonus.Multiline = true;
            this.txtBonus.Name = "txtBonus";
            this.txtBonus.Size = new System.Drawing.Size(190, 34);
            this.txtBonus.TabIndex = 7;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnCalculate.Location = new System.Drawing.Point(488, 270);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(207, 67);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Yi Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.LightSeaGreen;
            this.label1.Location = new System.Drawing.Point(371, 441);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 27);
            this.label1.TabIndex = 9;
            this.label1.Text = "Gaross Salary:";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Yi Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.LightSeaGreen;
            this.label2.Location = new System.Drawing.Point(371, 509);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 38);
            this.label2.TabIndex = 10;
            this.label2.Text = "Tax:";
            // 
            // l
            // 
            this.l.Font = new System.Drawing.Font("Microsoft Yi Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l.ForeColor = System.Drawing.Color.MediumBlue;
            this.l.Location = new System.Drawing.Point(371, 567);
            this.l.Name = "l";
            this.l.Size = new System.Drawing.Size(142, 35);
            this.l.TabIndex = 11;
            this.l.Text = "Net Salary:";
            // 
            // lblNetSalary
            // 
            this.lblNetSalary.BackColor = System.Drawing.Color.LightGray;
            this.lblNetSalary.Location = new System.Drawing.Point(579, 575);
            this.lblNetSalary.Name = "lblNetSalary";
            this.lblNetSalary.Size = new System.Drawing.Size(274, 40);
            this.lblNetSalary.TabIndex = 12;
            // 
            // lblTax
            // 
            this.lblTax.BackColor = System.Drawing.Color.LightGray;
            this.lblTax.Location = new System.Drawing.Point(579, 509);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(274, 38);
            this.lblTax.TabIndex = 13;
            // 
            // lblGarossSalary
            // 
            this.lblGarossSalary.BackColor = System.Drawing.Color.LightGray;
            this.lblGarossSalary.Location = new System.Drawing.Point(579, 441);
            this.lblGarossSalary.Name = "lblGarossSalary";
            this.lblGarossSalary.Size = new System.Drawing.Size(274, 40);
            this.lblGarossSalary.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1263, 684);
            this.Controls.Add(this.lblGarossSalary);
            this.Controls.Add(this.lblTax);
            this.Controls.Add(this.lblNetSalary);
            this.Controls.Add(this.l);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtBonus);
            this.Controls.Add(this.txtOvertimeHours);
            this.Controls.Add(this.txtBasicSalary);
            this.Controls.Add(this.txtEmpName);
            this.Controls.Add(this.lblBonus);
            this.Controls.Add(this.lblBasicSalary);
            this.Controls.Add(this.lblOvertimeHours);
            this.Controls.Add(this.lblEmployeeName);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEmployeeName;
        private System.Windows.Forms.Label lblOvertimeHours;
        private System.Windows.Forms.Label lblBasicSalary;
        private System.Windows.Forms.Label lblBonus;
        private System.Windows.Forms.TextBox txtEmpName;
        private System.Windows.Forms.TextBox txtBasicSalary;
        private System.Windows.Forms.TextBox txtOvertimeHours;
        private System.Windows.Forms.TextBox txtBonus;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label l;
        private System.Windows.Forms.Label lblNetSalary;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.Label lblGarossSalary;
    }
}

