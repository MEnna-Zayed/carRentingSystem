namespace SW_project
{
    partial class Form2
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
            this.carid = new System.Windows.Forms.TextBox();
            this.MODEL = new System.Windows.Forms.TextBox();
            this.TYPE = new System.Windows.Forms.TextBox();
            this.YEAR = new System.Windows.Forms.TextBox();
            this.DAILYRATE = new System.Windows.Forms.TextBox();
            this.STATUS = new System.Windows.Forms.TextBox();
            this.insert = new System.Windows.Forms.Button();
            this.ID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.TYPE2 = new System.Windows.Forms.TextBox();
            this.STATUS2 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.STATUS3 = new System.Windows.Forms.TextBox();
            this.DAILYRENT3 = new System.Windows.Forms.TextBox();
            this.YEAR3 = new System.Windows.Forms.TextBox();
            this.TYPE3 = new System.Windows.Forms.TextBox();
            this.MODEL3 = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.carid3 = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.IDcombo = new System.Windows.Forms.ComboBox();
            this.button3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // carid
            // 
            this.carid.Location = new System.Drawing.Point(277, 349);
            this.carid.Name = "carid";
            this.carid.Size = new System.Drawing.Size(131, 22);
            this.carid.TabIndex = 0;
            this.carid.TextChanged += new System.EventHandler(this.carid_TextChanged);
            // 
            // MODEL
            // 
            this.MODEL.Location = new System.Drawing.Point(544, 346);
            this.MODEL.Name = "MODEL";
            this.MODEL.Size = new System.Drawing.Size(130, 22);
            this.MODEL.TabIndex = 1;
            this.MODEL.TextChanged += new System.EventHandler(this.MODEL_TextChanged);
            // 
            // TYPE
            // 
            this.TYPE.Location = new System.Drawing.Point(278, 377);
            this.TYPE.Name = "TYPE";
            this.TYPE.Size = new System.Drawing.Size(130, 22);
            this.TYPE.TabIndex = 2;
            this.TYPE.TextChanged += new System.EventHandler(this.TYPE_TextChanged);
            // 
            // YEAR
            // 
            this.YEAR.Location = new System.Drawing.Point(544, 377);
            this.YEAR.Name = "YEAR";
            this.YEAR.Size = new System.Drawing.Size(130, 22);
            this.YEAR.TabIndex = 3;
            this.YEAR.TextChanged += new System.EventHandler(this.YEAR_TextChanged);
            // 
            // DAILYRATE
            // 
            this.DAILYRATE.Location = new System.Drawing.Point(277, 405);
            this.DAILYRATE.Name = "DAILYRATE";
            this.DAILYRATE.Size = new System.Drawing.Size(130, 22);
            this.DAILYRATE.TabIndex = 4;
            this.DAILYRATE.TextChanged += new System.EventHandler(this.DAILYRATE_TextChanged);
            // 
            // STATUS
            // 
            this.STATUS.Location = new System.Drawing.Point(544, 408);
            this.STATUS.Name = "STATUS";
            this.STATUS.Size = new System.Drawing.Size(130, 22);
            this.STATUS.TabIndex = 5;
            this.STATUS.TextChanged += new System.EventHandler(this.STATUS_TextChanged);
            // 
            // insert
            // 
            this.insert.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.insert.ForeColor = System.Drawing.Color.MidnightBlue;
            this.insert.Location = new System.Drawing.Point(277, 449);
            this.insert.Name = "insert";
            this.insert.Size = new System.Drawing.Size(397, 23);
            this.insert.TabIndex = 6;
            this.insert.Text = "INSERT";
            this.insert.UseVisualStyleBackColor = true;
            this.insert.Click += new System.EventHandler(this.car_form2);
            // 
            // ID
            // 
            this.ID.AutoSize = true;
            this.ID.ForeColor = System.Drawing.Color.MidnightBlue;
            this.ID.Location = new System.Drawing.Point(170, 352);
            this.ID.Name = "ID";
            this.ID.Size = new System.Drawing.Size(20, 16);
            this.ID.TabIndex = 7;
            this.ID.Text = "ID";
            this.ID.Click += new System.EventHandler(this.ID_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label1.Location = new System.Drawing.Point(437, 352);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "MODEL";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label2.Location = new System.Drawing.Point(171, 383);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "TYPE";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label3.Location = new System.Drawing.Point(436, 383);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "YEAR";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label4.Location = new System.Drawing.Point(170, 408);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "DAILYRATE";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label5.Location = new System.Drawing.Point(437, 408);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 16);
            this.label5.TabIndex = 12;
            this.label5.Text = "STATUS";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label6.Location = new System.Drawing.Point(162, 313);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(167, 20);
            this.label6.TabIndex = 13;
            this.label6.Text = "INSERT NEW CAR";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // TYPE2
            // 
            this.TYPE2.Location = new System.Drawing.Point(369, 42);
            this.TYPE2.Name = "TYPE2";
            this.TYPE2.Size = new System.Drawing.Size(207, 22);
            this.TYPE2.TabIndex = 14;
            // 
            // STATUS2
            // 
            this.STATUS2.Location = new System.Drawing.Point(369, 73);
            this.STATUS2.Name = "STATUS2";
            this.STATUS2.Size = new System.Drawing.Size(207, 22);
            this.STATUS2.TabIndex = 15;
            this.STATUS2.TextChanged += new System.EventHandler(this.STATUS2_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.Control;
            this.label7.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label7.Location = new System.Drawing.Point(242, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 16);
            this.label7.TabIndex = 16;
            this.label7.Text = "STATUS";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.SystemColors.Control;
            this.label8.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label8.Location = new System.Drawing.Point(242, 45);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 16);
            this.label8.TabIndex = 17;
            this.label8.Text = "TYPE";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.button1.Location = new System.Drawing.Point(276, 116);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(396, 23);
            this.button1.TabIndex = 18;
            this.button1.Text = "SHOW\r\n";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(279, 145);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(393, 143);
            this.dataGridView1.TabIndex = 19;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label9.Location = new System.Drawing.Point(385, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(173, 20);
            this.label9.TabIndex = 20;
            this.label9.Text = "SEARCH FOR CAR";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label10.Location = new System.Drawing.Point(165, 512);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(127, 20);
            this.label10.TabIndex = 34;
            this.label10.Text = "UPDATE CAR";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label11.Location = new System.Drawing.Point(437, 604);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(62, 16);
            this.label11.TabIndex = 33;
            this.label11.Text = "STATUS";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label12.Location = new System.Drawing.Point(437, 579);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(83, 16);
            this.label12.TabIndex = 32;
            this.label12.Text = "DAILYRENT";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label13.Location = new System.Drawing.Point(436, 554);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(44, 16);
            this.label13.TabIndex = 31;
            this.label13.Text = "YEAR";
            this.label13.Click += new System.EventHandler(this.label13_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label14.Location = new System.Drawing.Point(171, 619);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(43, 16);
            this.label14.TabIndex = 30;
            this.label14.Text = "TYPE";
            this.label14.Click += new System.EventHandler(this.label14_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label15.Location = new System.Drawing.Point(170, 585);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(54, 16);
            this.label15.TabIndex = 29;
            this.label15.Text = "MODEL";
            this.label15.Click += new System.EventHandler(this.label15_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(170, 613);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(0, 16);
            this.label16.TabIndex = 28;
            this.label16.Click += new System.EventHandler(this.label16_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.MidnightBlue;
            this.button2.Location = new System.Drawing.Point(277, 649);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(395, 23);
            this.button2.TabIndex = 27;
            this.button2.Text = "UPDATE";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            this.button2.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // STATUS3
            // 
            this.STATUS3.Location = new System.Drawing.Point(544, 604);
            this.STATUS3.Name = "STATUS3";
            this.STATUS3.Size = new System.Drawing.Size(130, 22);
            this.STATUS3.TabIndex = 26;
            this.STATUS3.TextChanged += new System.EventHandler(this.STATUS3_TextChanged);
            // 
            // DAILYRENT3
            // 
            this.DAILYRENT3.Location = new System.Drawing.Point(544, 576);
            this.DAILYRENT3.Name = "DAILYRENT3";
            this.DAILYRENT3.Size = new System.Drawing.Size(130, 22);
            this.DAILYRENT3.TabIndex = 25;
            this.DAILYRENT3.TextChanged += new System.EventHandler(this.DAILYRENT3_TextChanged);
            // 
            // YEAR3
            // 
            this.YEAR3.Location = new System.Drawing.Point(544, 548);
            this.YEAR3.Name = "YEAR3";
            this.YEAR3.Size = new System.Drawing.Size(130, 22);
            this.YEAR3.TabIndex = 24;
            this.YEAR3.TextChanged += new System.EventHandler(this.YEAR3_TextChanged);
            // 
            // TYPE3
            // 
            this.TYPE3.Location = new System.Drawing.Point(279, 604);
            this.TYPE3.Name = "TYPE3";
            this.TYPE3.Size = new System.Drawing.Size(130, 22);
            this.TYPE3.TabIndex = 23;
            this.TYPE3.TextChanged += new System.EventHandler(this.TYPE3_TextChanged);
            // 
            // MODEL3
            // 
            this.MODEL3.Location = new System.Drawing.Point(279, 576);
            this.MODEL3.Name = "MODEL3";
            this.MODEL3.Size = new System.Drawing.Size(130, 22);
            this.MODEL3.TabIndex = 22;
            this.MODEL3.TextChanged += new System.EventHandler(this.MODEL3_TextChanged);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label17.Location = new System.Drawing.Point(171, 554);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(20, 16);
            this.label17.TabIndex = 36;
            this.label17.Text = "ID";
            this.label17.Click += new System.EventHandler(this.label17_Click);
            // 
            // carid3
            // 
            this.carid3.Location = new System.Drawing.Point(278, 551);
            this.carid3.Name = "carid3";
            this.carid3.Size = new System.Drawing.Size(131, 22);
            this.carid3.TabIndex = 35;
            this.carid3.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label18.Location = new System.Drawing.Point(162, 698);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(125, 20);
            this.label18.TabIndex = 37;
            this.label18.Text = "DELETE CAR";
            this.label18.Click += new System.EventHandler(this.label18_Click);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label19.Location = new System.Drawing.Point(166, 734);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(20, 16);
            this.label19.TabIndex = 39;
            this.label19.Text = "ID";
            this.label19.Click += new System.EventHandler(this.label19_Click);
            // 
            // IDcombo
            // 
            this.IDcombo.FormattingEnabled = true;
            this.IDcombo.Location = new System.Drawing.Point(277, 731);
            this.IDcombo.Name = "IDcombo";
            this.IDcombo.Size = new System.Drawing.Size(395, 24);
            this.IDcombo.TabIndex = 40;
            this.IDcombo.SelectedIndexChanged += new System.EventHandler(this.IDcombo_SelectedIndexChanged);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.MidnightBlue;
            this.button3.Location = new System.Drawing.Point(279, 772);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(395, 23);
            this.button3.TabIndex = 41;
            this.button3.Text = "DELETE";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 856);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.IDcombo);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.carid3);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.STATUS3);
            this.Controls.Add(this.DAILYRENT3);
            this.Controls.Add(this.YEAR3);
            this.Controls.Add(this.TYPE3);
            this.Controls.Add(this.MODEL3);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.STATUS2);
            this.Controls.Add(this.TYPE2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ID);
            this.Controls.Add(this.insert);
            this.Controls.Add(this.STATUS);
            this.Controls.Add(this.DAILYRATE);
            this.Controls.Add(this.YEAR);
            this.Controls.Add(this.TYPE);
            this.Controls.Add(this.MODEL);
            this.Controls.Add(this.carid);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox carid;
        private System.Windows.Forms.TextBox MODEL;
        private System.Windows.Forms.TextBox TYPE;
        private System.Windows.Forms.TextBox YEAR;
        private System.Windows.Forms.TextBox DAILYRATE;
        private System.Windows.Forms.TextBox STATUS;
        private System.Windows.Forms.Button insert;
        private System.Windows.Forms.Label ID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox TYPE2;
        private System.Windows.Forms.TextBox STATUS2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox STATUS3;
        private System.Windows.Forms.TextBox DAILYRENT3;
        private System.Windows.Forms.TextBox YEAR3;
        private System.Windows.Forms.TextBox TYPE3;
        private System.Windows.Forms.TextBox MODEL3;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox carid3;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.ComboBox IDcombo;
        private System.Windows.Forms.Button button3;
    }
}