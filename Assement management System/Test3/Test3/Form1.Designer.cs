namespace Test3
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
            this.DeleteFile = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.StreamReaderBtn = new System.Windows.Forms.Button();
            this.WriteAllTextBtn = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.Itemtxt = new System.Windows.Forms.TextBox();
            this.BtnaddItem = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // DeleteFile
            // 
            this.DeleteFile.BackColor = System.Drawing.Color.Lime;
            this.DeleteFile.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteFile.Location = new System.Drawing.Point(299, 402);
            this.DeleteFile.Name = "DeleteFile";
            this.DeleteFile.Size = new System.Drawing.Size(170, 72);
            this.DeleteFile.TabIndex = 0;
            this.DeleteFile.Text = "Delete File";
            this.DeleteFile.UseVisualStyleBackColor = false;
            this.DeleteFile.Click += new System.EventHandler(this.DeleteFile_Click);
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.BackColor = System.Drawing.Color.Red;
            this.DeleteBtn.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteBtn.Location = new System.Drawing.Point(119, 402);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(159, 72);
            this.DeleteBtn.TabIndex = 0;
            this.DeleteBtn.Text = "Delete item";
            this.DeleteBtn.UseVisualStyleBackColor = false;
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
            // 
            // StreamReaderBtn
            // 
            this.StreamReaderBtn.BackColor = System.Drawing.Color.Fuchsia;
            this.StreamReaderBtn.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StreamReaderBtn.Location = new System.Drawing.Point(672, 402);
            this.StreamReaderBtn.Name = "StreamReaderBtn";
            this.StreamReaderBtn.Size = new System.Drawing.Size(171, 72);
            this.StreamReaderBtn.TabIndex = 0;
            this.StreamReaderBtn.Text = "Stream Reader";
            this.StreamReaderBtn.UseVisualStyleBackColor = false;
            this.StreamReaderBtn.Click += new System.EventHandler(this.StreamReaderBtn_Click);
            // 
            // WriteAllTextBtn
            // 
            this.WriteAllTextBtn.BackColor = System.Drawing.Color.Cyan;
            this.WriteAllTextBtn.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.WriteAllTextBtn.Location = new System.Drawing.Point(487, 402);
            this.WriteAllTextBtn.Name = "WriteAllTextBtn";
            this.WriteAllTextBtn.Size = new System.Drawing.Size(162, 72);
            this.WriteAllTextBtn.TabIndex = 0;
            this.WriteAllTextBtn.Text = "Write All Text";
            this.WriteAllTextBtn.UseVisualStyleBackColor = false;
            this.WriteAllTextBtn.Click += new System.EventHandler(this.WriteAllTextBtn_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(122, 23);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(724, 260);
            this.listBox1.TabIndex = 1;
            // 
            // Itemtxt
            // 
            this.Itemtxt.Location = new System.Drawing.Point(122, 307);
            this.Itemtxt.Multiline = true;
            this.Itemtxt.Name = "Itemtxt";
            this.Itemtxt.Size = new System.Drawing.Size(724, 61);
            this.Itemtxt.TabIndex = 2;
            // 
            // BtnaddItem
            // 
            this.BtnaddItem.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnaddItem.Location = new System.Drawing.Point(312, 515);
            this.BtnaddItem.Name = "BtnaddItem";
            this.BtnaddItem.Size = new System.Drawing.Size(295, 66);
            this.BtnaddItem.TabIndex = 3;
            this.BtnaddItem.Text = "Add Item";
            this.BtnaddItem.UseVisualStyleBackColor = true;
            this.BtnaddItem.Click += new System.EventHandler(this.BtnaddItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(967, 635);
            this.Controls.Add(this.BtnaddItem);
            this.Controls.Add(this.Itemtxt);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.WriteAllTextBtn);
            this.Controls.Add(this.StreamReaderBtn);
            this.Controls.Add(this.DeleteBtn);
            this.Controls.Add(this.DeleteFile);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button DeleteFile;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.Button StreamReaderBtn;
        private System.Windows.Forms.Button WriteAllTextBtn;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.TextBox Itemtxt;
        private System.Windows.Forms.Button BtnaddItem;
    }
}

