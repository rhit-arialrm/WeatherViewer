namespace WeatherViewer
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
            this.labelCurrently = new System.Windows.Forms.Label();
            this.labelTemp = new System.Windows.Forms.Label();
            this.pictureWeather = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textboxLocation = new System.Windows.Forms.TextBox();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.labelLocation = new System.Windows.Forms.Label();
            this.labelWeather = new System.Windows.Forms.Label();
            this.buttonCompare = new System.Windows.Forms.Button();
            this.labelError = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureWeather)).BeginInit();
            this.SuspendLayout();
            // 
            // labelCurrently
            // 
            this.labelCurrently.AutoSize = true;
            this.labelCurrently.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCurrently.Location = new System.Drawing.Point(12, 147);
            this.labelCurrently.Name = "labelCurrently";
            this.labelCurrently.Size = new System.Drawing.Size(166, 29);
            this.labelCurrently.TabIndex = 0;
            this.labelCurrently.Text = "Currently is...";
            this.labelCurrently.Visible = false;
            this.labelCurrently.Click += new System.EventHandler(this.label1_Click);
            // 
            // labelTemp
            // 
            this.labelTemp.AutoSize = true;
            this.labelTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 40F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTemp.Location = new System.Drawing.Point(368, 262);
            this.labelTemp.Name = "labelTemp";
            this.labelTemp.Size = new System.Drawing.Size(117, 63);
            this.labelTemp.TabIndex = 1;
            this.labelTemp.Text = "N/A";
            this.labelTemp.Visible = false;
            this.labelTemp.Click += new System.EventHandler(this.labelTemp_Click);
            // 
            // pictureWeather
            // 
            this.pictureWeather.Location = new System.Drawing.Point(370, 153);
            this.pictureWeather.Name = "pictureWeather";
            this.pictureWeather.Size = new System.Drawing.Size(115, 106);
            this.pictureWeather.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureWeather.TabIndex = 2;
            this.pictureWeather.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(404, 46);
            this.label3.TabIndex = 3;
            this.label3.Text = "What\'s your location?";
            // 
            // textboxLocation
            // 
            this.textboxLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textboxLocation.Location = new System.Drawing.Point(422, 36);
            this.textboxLocation.Name = "textboxLocation";
            this.textboxLocation.Size = new System.Drawing.Size(352, 45);
            this.textboxLocation.TabIndex = 4;
            this.textboxLocation.TextChanged += new System.EventHandler(this.textboxLocation_TextChanged);
            // 
            // buttonSearch
            // 
            this.buttonSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSearch.Location = new System.Drawing.Point(780, 34);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(80, 50);
            this.buttonSearch.TabIndex = 5;
            this.buttonSearch.Text = "GO!";
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // labelLocation
            // 
            this.labelLocation.AutoSize = true;
            this.labelLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLocation.Location = new System.Drawing.Point(12, 118);
            this.labelLocation.Name = "labelLocation";
            this.labelLocation.Size = new System.Drawing.Size(56, 29);
            this.labelLocation.TabIndex = 6;
            this.labelLocation.Text = "N/A";
            this.labelLocation.Visible = false;
            // 
            // labelWeather
            // 
            this.labelWeather.AutoSize = true;
            this.labelWeather.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWeather.Location = new System.Drawing.Point(10, 88);
            this.labelWeather.Name = "labelWeather";
            this.labelWeather.Size = new System.Drawing.Size(191, 29);
            this.labelWeather.TabIndex = 7;
            this.labelWeather.Text = "The Weather in";
            this.labelWeather.Visible = false;
            // 
            // buttonCompare
            // 
            this.buttonCompare.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCompare.Location = new System.Drawing.Point(20, 433);
            this.buttonCompare.Name = "buttonCompare";
            this.buttonCompare.Size = new System.Drawing.Size(205, 46);
            this.buttonCompare.TabIndex = 8;
            this.buttonCompare.Text = "Compare Weather";
            this.buttonCompare.UseVisualStyleBackColor = true;
            this.buttonCompare.Click += new System.EventHandler(this.buttonLearnMore_Click);
            // 
            // labelError
            // 
            this.labelError.AutoSize = true;
            this.labelError.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelError.ForeColor = System.Drawing.Color.Red;
            this.labelError.Location = new System.Drawing.Point(419, 84);
            this.labelError.Name = "labelError";
            this.labelError.Size = new System.Drawing.Size(73, 17);
            this.labelError.TabIndex = 9;
            this.labelError.Text = "ERROR: ";
            this.labelError.Visible = false;
            // 
            // Form1
            // 
            this.AcceptButton = this.buttonSearch;
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(872, 509);
            this.Controls.Add(this.labelError);
            this.Controls.Add(this.buttonCompare);
            this.Controls.Add(this.labelWeather);
            this.Controls.Add(this.labelLocation);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.textboxLocation);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureWeather);
            this.Controls.Add(this.labelTemp);
            this.Controls.Add(this.labelCurrently);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureWeather)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCurrently;
        private System.Windows.Forms.Label labelTemp;
        private System.Windows.Forms.PictureBox pictureWeather;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textboxLocation;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.Label labelLocation;
        private System.Windows.Forms.Label labelWeather;
        private System.Windows.Forms.Button buttonCompare;
        private System.Windows.Forms.Label labelError;
    }
}

