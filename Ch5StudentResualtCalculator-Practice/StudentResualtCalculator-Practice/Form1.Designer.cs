namespace StudentResualtCalculator_Practice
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
            this.lblSname = new System.Windows.Forms.Label();
            this.lblPMarks = new System.Windows.Forms.Label();
            this.lblDMarks = new System.Windows.Forms.Label();
            this.lblNMarks = new System.Windows.Forms.Label();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.txtProgramming = new System.Windows.Forms.TextBox();
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.txtNetworking = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.lblTotalMarks = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblSname
            // 
            this.lblSname.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSname.Location = new System.Drawing.Point(251, 115);
            this.lblSname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSname.Name = "lblSname";
            this.lblSname.Size = new System.Drawing.Size(212, 41);
            this.lblSname.TabIndex = 0;
            this.lblSname.Text = "Student Name";
            // 
            // lblPMarks
            // 
            this.lblPMarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPMarks.Location = new System.Drawing.Point(219, 177);
            this.lblPMarks.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPMarks.Name = "lblPMarks";
            this.lblPMarks.Size = new System.Drawing.Size(230, 37);
            this.lblPMarks.TabIndex = 1;
            this.lblPMarks.Text = "Programming Marks";
            // 
            // lblDMarks
            // 
            this.lblDMarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDMarks.Location = new System.Drawing.Point(232, 242);
            this.lblDMarks.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDMarks.Name = "lblDMarks";
            this.lblDMarks.Size = new System.Drawing.Size(194, 35);
            this.lblDMarks.TabIndex = 2;
            this.lblDMarks.Text = "Database Marks";
            // 
            // lblNMarks
            // 
            this.lblNMarks.AutoSize = true;
            this.lblNMarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNMarks.Location = new System.Drawing.Point(219, 332);
            this.lblNMarks.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNMarks.Name = "lblNMarks";
            this.lblNMarks.Size = new System.Drawing.Size(207, 29);
            this.lblNMarks.TabIndex = 3;
            this.lblNMarks.Text = "Networking Marks";
            this.lblNMarks.Click += new System.EventHandler(this.lblNMarks_Click);
            // 
            // txtStudentName
            // 
            this.txtStudentName.Location = new System.Drawing.Point(535, 115);
            this.txtStudentName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtStudentName.Multiline = true;
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(247, 31);
            this.txtStudentName.TabIndex = 4;
            // 
            // txtProgramming
            // 
            this.txtProgramming.Location = new System.Drawing.Point(535, 177);
            this.txtProgramming.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtProgramming.Multiline = true;
            this.txtProgramming.Name = "txtProgramming";
            this.txtProgramming.Size = new System.Drawing.Size(247, 33);
            this.txtProgramming.TabIndex = 5;
            // 
            // txtDatabase
            // 
            this.txtDatabase.Location = new System.Drawing.Point(535, 242);
            this.txtDatabase.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtDatabase.Multiline = true;
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(247, 32);
            this.txtDatabase.TabIndex = 6;
            // 
            // txtNetworking
            // 
            this.txtNetworking.Location = new System.Drawing.Point(535, 324);
            this.txtNetworking.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNetworking.Multiline = true;
            this.txtNetworking.Name = "txtNetworking";
            this.txtNetworking.Size = new System.Drawing.Size(247, 37);
            this.txtNetworking.TabIndex = 7;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.btnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.Location = new System.Drawing.Point(521, 408);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(242, 62);
            this.btnCalculate.TabIndex = 9;
            this.btnCalculate.Text = "Calculate Result";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(300, 31);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(528, 37);
            this.label1.TabIndex = 10;
            this.label1.Text = "STUDENT RESULT CALCULATOR";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // listBox1
            // 
            this.listBox1.BackColor = System.Drawing.Color.SlateGray;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 20;
            this.listBox1.Location = new System.Drawing.Point(224, 495);
            this.listBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(694, 304);
            this.listBox1.TabIndex = 11;
            // 
            // lblTotalMarks
            // 
            this.lblTotalMarks.Location = new System.Drawing.Point(502, 583);
            this.lblTotalMarks.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalMarks.Name = "lblTotalMarks";
            this.lblTotalMarks.Size = new System.Drawing.Size(159, 29);
            this.lblTotalMarks.TabIndex = 12;
            // 
            // lblAverage
            // 
            this.lblAverage.Location = new System.Drawing.Point(502, 633);
            this.lblAverage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(159, 29);
            this.lblAverage.TabIndex = 13;
            // 
            // lblGrade
            // 
            this.lblGrade.Location = new System.Drawing.Point(502, 693);
            this.lblGrade.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(159, 31);
            this.lblGrade.TabIndex = 14;
            // 
            // lblResult
            // 
            this.lblResult.Location = new System.Drawing.Point(502, 750);
            this.lblResult.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(159, 28);
            this.lblResult.TabIndex = 15;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(239, 583);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 29);
            this.label2.TabIndex = 16;
            this.label2.Text = "Total Marks:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(255, 633);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 29);
            this.label3.TabIndex = 17;
            this.label3.Text = "Average:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(268, 695);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 29);
            this.label4.TabIndex = 18;
            this.label4.Text = "Grade:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(253, 750);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(173, 29);
            this.label5.TabIndex = 19;
            this.label5.Text = "Result Status:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1065, 854);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblGrade);
            this.Controls.Add(this.lblAverage);
            this.Controls.Add(this.lblTotalMarks);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtNetworking);
            this.Controls.Add(this.txtDatabase);
            this.Controls.Add(this.txtProgramming);
            this.Controls.Add(this.txtStudentName);
            this.Controls.Add(this.lblNMarks);
            this.Controls.Add(this.lblDMarks);
            this.Controls.Add(this.lblPMarks);
            this.Controls.Add(this.lblSname);
            this.ForeColor = System.Drawing.SystemColors.MenuText;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSname;
        private System.Windows.Forms.Label lblPMarks;
        private System.Windows.Forms.Label lblDMarks;
        private System.Windows.Forms.Label lblNMarks;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.TextBox txtProgramming;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.TextBox txtNetworking;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label lblTotalMarks;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}

