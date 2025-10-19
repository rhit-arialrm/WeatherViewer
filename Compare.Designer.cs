namespace WeatherViewer
{
    partial class Compare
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
            this.textboxLocation1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.textboxLocation2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.labelLocation1 = new System.Windows.Forms.Label();
            this.labelLocation2 = new System.Windows.Forms.Label();
            this.pictureWeather1 = new System.Windows.Forms.PictureBox();
            this.labelTemp1 = new System.Windows.Forms.Label();
            this.pictureWeather2 = new System.Windows.Forms.PictureBox();
            this.labelTemp2 = new System.Windows.Forms.Label();
            this.buttonCompare = new System.Windows.Forms.Button();
            this.labelHumidity1 = new System.Windows.Forms.Label();
            this.labelFeels1 = new System.Windows.Forms.Label();
            this.labelWind1 = new System.Windows.Forms.Label();
            this.labelWind2 = new System.Windows.Forms.Label();
            this.labelFeels2 = new System.Windows.Forms.Label();
            this.labelHumidity2 = new System.Windows.Forms.Label();
            this.labelError1 = new System.Windows.Forms.Label();
            this.labelError2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureWeather1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureWeather2)).BeginInit();
            this.SuspendLayout();
            // 
            // textboxLocation1
            // 
            this.textboxLocation1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textboxLocation1.Location = new System.Drawing.Point(474, 7);
            this.textboxLocation1.Name = "textboxLocation1";
            this.textboxLocation1.Size = new System.Drawing.Size(352, 45);
            this.textboxLocation1.TabIndex = 7;
            this.textboxLocation1.TextChanged += new System.EventHandler(this.textboxLocation_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(456, 46);
            this.label3.TabIndex = 6;
            this.label3.Text = "What\'s the first location?";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // buttonSearch
            // 
            this.buttonSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSearch.Location = new System.Drawing.Point(902, 79);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(80, 50);
            this.buttonSearch.TabIndex = 11;
            this.buttonSearch.Text = "GO!";
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click_1);
            // 
            // textboxLocation2
            // 
            this.textboxLocation2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textboxLocation2.Location = new System.Drawing.Point(530, 79);
            this.textboxLocation2.Name = "textboxLocation2";
            this.textboxLocation2.Size = new System.Drawing.Size(352, 45);
            this.textboxLocation2.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(522, 46);
            this.label1.TabIndex = 9;
            this.label1.Text = "What\'s the second location?";
            // 
            // labelLocation1
            // 
            this.labelLocation1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelLocation1.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.labelLocation1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLocation1.Location = new System.Drawing.Point(7, 160);
            this.labelLocation1.Name = "labelLocation1";
            this.labelLocation1.Size = new System.Drawing.Size(478, 39);
            this.labelLocation1.TabIndex = 12;
            this.labelLocation1.Text = "label2";
            this.labelLocation1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelLocation1.Visible = false;
            // 
            // labelLocation2
            // 
            this.labelLocation2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelLocation2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLocation2.Location = new System.Drawing.Point(481, 160);
            this.labelLocation2.Name = "labelLocation2";
            this.labelLocation2.Size = new System.Drawing.Size(478, 39);
            this.labelLocation2.TabIndex = 13;
            this.labelLocation2.Text = "label4";
            this.labelLocation2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelLocation2.Visible = false;
            // 
            // pictureWeather1
            // 
            this.pictureWeather1.Location = new System.Drawing.Point(7, 200);
            this.pictureWeather1.Name = "pictureWeather1";
            this.pictureWeather1.Size = new System.Drawing.Size(115, 106);
            this.pictureWeather1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureWeather1.TabIndex = 15;
            this.pictureWeather1.TabStop = false;
            // 
            // labelTemp1
            // 
            this.labelTemp1.AutoSize = true;
            this.labelTemp1.Font = new System.Drawing.Font("Microsoft Sans Serif", 40F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTemp1.Location = new System.Drawing.Point(5, 309);
            this.labelTemp1.Name = "labelTemp1";
            this.labelTemp1.Size = new System.Drawing.Size(117, 63);
            this.labelTemp1.TabIndex = 14;
            this.labelTemp1.Text = "N/A";
            this.labelTemp1.Visible = false;
            this.labelTemp1.Click += new System.EventHandler(this.labelTemp1_Click);
            // 
            // pictureWeather2
            // 
            this.pictureWeather2.Location = new System.Drawing.Point(481, 200);
            this.pictureWeather2.Name = "pictureWeather2";
            this.pictureWeather2.Size = new System.Drawing.Size(115, 106);
            this.pictureWeather2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureWeather2.TabIndex = 17;
            this.pictureWeather2.TabStop = false;
            // 
            // labelTemp2
            // 
            this.labelTemp2.AutoSize = true;
            this.labelTemp2.Font = new System.Drawing.Font("Microsoft Sans Serif", 40F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTemp2.Location = new System.Drawing.Point(479, 309);
            this.labelTemp2.Name = "labelTemp2";
            this.labelTemp2.Size = new System.Drawing.Size(117, 63);
            this.labelTemp2.TabIndex = 16;
            this.labelTemp2.Text = "N/A";
            this.labelTemp2.Visible = false;
            // 
            // buttonCompare
            // 
            this.buttonCompare.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCompare.Location = new System.Drawing.Point(20, 539);
            this.buttonCompare.Name = "buttonCompare";
            this.buttonCompare.Size = new System.Drawing.Size(205, 46);
            this.buttonCompare.TabIndex = 18;
            this.buttonCompare.Text = "Specific Weather";
            this.buttonCompare.UseVisualStyleBackColor = true;
            this.buttonCompare.Click += new System.EventHandler(this.buttonCompare_Click);
            // 
            // labelHumidity1
            // 
            this.labelHumidity1.AutoSize = true;
            this.labelHumidity1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHumidity1.Location = new System.Drawing.Point(119, 200);
            this.labelHumidity1.Name = "labelHumidity1";
            this.labelHumidity1.Size = new System.Drawing.Size(135, 31);
            this.labelHumidity1.TabIndex = 19;
            this.labelHumidity1.Text = "Humidity: ";
            this.labelHumidity1.Visible = false;
            // 
            // labelFeels1
            // 
            this.labelFeels1.AutoSize = true;
            this.labelFeels1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFeels1.Location = new System.Drawing.Point(119, 264);
            this.labelFeels1.Name = "labelFeels1";
            this.labelFeels1.Size = new System.Drawing.Size(146, 31);
            this.labelFeels1.TabIndex = 20;
            this.labelFeels1.Text = "Feels Like:";
            this.labelFeels1.Visible = false;
            // 
            // labelWind1
            // 
            this.labelWind1.AutoSize = true;
            this.labelWind1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWind1.Location = new System.Drawing.Point(119, 332);
            this.labelWind1.Name = "labelWind1";
            this.labelWind1.Size = new System.Drawing.Size(168, 31);
            this.labelWind1.TabIndex = 21;
            this.labelWind1.Text = "Wind Speed:";
            this.labelWind1.Visible = false;
            // 
            // labelWind2
            // 
            this.labelWind2.AutoSize = true;
            this.labelWind2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWind2.Location = new System.Drawing.Point(592, 332);
            this.labelWind2.Name = "labelWind2";
            this.labelWind2.Size = new System.Drawing.Size(168, 31);
            this.labelWind2.TabIndex = 24;
            this.labelWind2.Text = "Wind Speed:";
            this.labelWind2.Visible = false;
            // 
            // labelFeels2
            // 
            this.labelFeels2.AutoSize = true;
            this.labelFeels2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFeels2.Location = new System.Drawing.Point(592, 264);
            this.labelFeels2.Name = "labelFeels2";
            this.labelFeels2.Size = new System.Drawing.Size(146, 31);
            this.labelFeels2.TabIndex = 23;
            this.labelFeels2.Text = "Feels Like:";
            this.labelFeels2.Visible = false;
            // 
            // labelHumidity2
            // 
            this.labelHumidity2.AutoSize = true;
            this.labelHumidity2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHumidity2.Location = new System.Drawing.Point(592, 200);
            this.labelHumidity2.Name = "labelHumidity2";
            this.labelHumidity2.Size = new System.Drawing.Size(135, 31);
            this.labelHumidity2.TabIndex = 22;
            this.labelHumidity2.Text = "Humidity: ";
            this.labelHumidity2.Visible = false;
            // 
            // labelError1
            // 
            this.labelError1.AutoSize = true;
            this.labelError1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelError1.ForeColor = System.Drawing.Color.Red;
            this.labelError1.Location = new System.Drawing.Point(474, 55);
            this.labelError1.Name = "labelError1";
            this.labelError1.Size = new System.Drawing.Size(73, 17);
            this.labelError1.TabIndex = 25;
            this.labelError1.Text = "ERROR: ";
            this.labelError1.Visible = false;
            // 
            // labelError2
            // 
            this.labelError2.AutoSize = true;
            this.labelError2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelError2.ForeColor = System.Drawing.Color.Red;
            this.labelError2.Location = new System.Drawing.Point(527, 127);
            this.labelError2.Name = "labelError2";
            this.labelError2.Size = new System.Drawing.Size(73, 17);
            this.labelError2.TabIndex = 26;
            this.labelError2.Text = "ERROR: ";
            this.labelError2.Visible = false;
            // 
            // Compare
            // 
            this.AcceptButton = this.buttonSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(994, 597);
            this.Controls.Add(this.labelError2);
            this.Controls.Add(this.labelError1);
            this.Controls.Add(this.labelWind2);
            this.Controls.Add(this.labelFeels2);
            this.Controls.Add(this.labelHumidity2);
            this.Controls.Add(this.labelWind1);
            this.Controls.Add(this.labelFeels1);
            this.Controls.Add(this.labelHumidity1);
            this.Controls.Add(this.buttonCompare);
            this.Controls.Add(this.pictureWeather2);
            this.Controls.Add(this.labelTemp2);
            this.Controls.Add(this.pictureWeather1);
            this.Controls.Add(this.labelTemp1);
            this.Controls.Add(this.labelLocation2);
            this.Controls.Add(this.labelLocation1);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.textboxLocation2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textboxLocation1);
            this.Controls.Add(this.label3);
            this.Name = "Compare";
            this.Text = "Start";
            ((System.ComponentModel.ISupportInitialize)(this.pictureWeather1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureWeather2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textboxLocation1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.TextBox textboxLocation2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelLocation1;
        private System.Windows.Forms.Label labelLocation2;
        private System.Windows.Forms.PictureBox pictureWeather1;
        private System.Windows.Forms.Label labelTemp1;
        private System.Windows.Forms.PictureBox pictureWeather2;
        private System.Windows.Forms.Label labelTemp2;
        private System.Windows.Forms.Button buttonCompare;
        private System.Windows.Forms.Label labelHumidity1;
        private System.Windows.Forms.Label labelFeels1;
        private System.Windows.Forms.Label labelWind1;
        private System.Windows.Forms.Label labelWind2;
        private System.Windows.Forms.Label labelFeels2;
        private System.Windows.Forms.Label labelHumidity2;
        private System.Windows.Forms.Label labelError1;
        private System.Windows.Forms.Label labelError2;
    }
}