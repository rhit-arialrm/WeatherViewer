using System;
using System.Windows.Forms;

namespace WeatherViewer
{
    public partial class Compare : Form
    {
        bool everythingOnscreen = false;
        Form1 originalForm;
        bool nothingBroke1 = true;
        bool nothingBroke2 = true;

        public Compare(Form1 originalForm)
        {
            InitializeComponent();
            //Stores the form that called this one so that when the user is ready to go back to the old one they can
            this.originalForm = originalForm;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textboxLocation_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// This method is here just to help keep stuff organized, it updates all of the first locations weather data
        /// </summary>
        private void setDataOne()
        {
            if (textboxLocation1.Text == "")
            {
                labelError1.Text = "Error: Textbox left blank";
                labelError1.Visible = true;
                nothingBroke1 = false;
            }
            else
            {
                try
                {
                    CoordinateData[] coordInfo1 = GetInformation.getCoordinates(textboxLocation1.Text);
                    if (coordInfo1[0].state == null) labelLocation1.Text = coordInfo1[0].name + ", " + coordInfo1[0].country;
                    else labelLocation1.Text = coordInfo1[0].name + ", " + coordInfo1[0].state + ", " + coordInfo1[0].country;
                    DataWeather weatherInfo1 = GetInformation.getWeather(coordInfo1[0].lat, coordInfo1[0].lon);
                    labelTemp1.Text = ((float)Math.Round(weatherInfo1.main.temp)).ToString() + "°F";
                    pictureWeather1.ImageLocation = "https://openweathermap.org/img/wn/" + weatherInfo1.weather[0].icon + "@2x.png";
                    labelHumidity1.Text = "Humidity: " + weatherInfo1.main.humidity.ToString() + "%";
                    labelFeels1.Text = "Feels Like: " + weatherInfo1.main.feels_like.ToString() + "°F";
                    labelWind1.Text = "Wind Speed: " + weatherInfo1.main.feels_like.ToString() + " MPH";
                    labelError1.Visible = false;
                    nothingBroke1 = true;
                }
                catch
                {
                    labelError1.Text = "Error: Input not valid";
                    labelError1.Visible = true;
                    nothingBroke1 = false;
                }
            }
        }

        /// <summary>
        /// This method is here just to help keep stuff organized, it updates all of the second locations weather data
        /// </summary>
        private void setDataTwo()
        {
            if (textboxLocation2.Text == "")
            {
                labelError2.Text = "Error: Textbox left blank";
                labelError2.Visible = true;
                nothingBroke2 = false;
            }
            else
            {
                try
                {
                    CoordinateData[] coordInfo2 = GetInformation.getCoordinates(textboxLocation2.Text);
                    if (coordInfo2[0].state == null) labelLocation2.Text = coordInfo2[0].name + ", " + coordInfo2[0].country;
                    else labelLocation2.Text = coordInfo2[0].name + ", " + coordInfo2[0].state + ", " + coordInfo2[0].country;
                    DataWeather weatherInfo2 = GetInformation.getWeather(coordInfo2[0].lat, coordInfo2[0].lon);
                    labelTemp2.Text = ((float)Math.Round(weatherInfo2.main.temp)).ToString() + "°F";
                    pictureWeather2.ImageLocation = "https://openweathermap.org/img/wn/" + weatherInfo2.weather[0].icon + "@2x.png";
                    labelHumidity2.Text = "Humidity: " + weatherInfo2.main.humidity.ToString() + "%";
                    labelFeels2.Text = "Feels Like: " + weatherInfo2.main.feels_like.ToString() + "°F";
                    labelWind2.Text = "Wind Speed: " + weatherInfo2.main.feels_like.ToString() + " MPH";
                    labelError2.Visible = false;
                    nothingBroke2 = true;
                }
                catch
                {
                    labelError2.Text = "Error: Input not valid";
                    labelError2.Visible = true;
                    nothingBroke2 = false;
                }
            }
        }
        /// <summary>
        /// Does the same kind of thing as the method Form1.buttonSearch_Clk() with added information (humidity, wind speed, and the feels like temperature)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSearch_Click_1(object sender, EventArgs e)
        {
            setDataOne();
            setDataTwo();

            if (!everythingOnscreen && nothingBroke1 && nothingBroke2)
            {
                labelLocation1.Visible = true;
                labelTemp1.Visible = true;
                labelHumidity1.Visible = true;
                labelFeels1.Visible = true;
                labelWind1.Visible = true;

                labelLocation2.Visible = true;
                labelTemp2.Visible = true;
                labelHumidity2.Visible = true;
                labelFeels2.Visible = true;
                labelWind2.Visible = true;

                everythingOnscreen = true;
            }
        }
        /// <summary>
        /// Hides this form and goes back to the original form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonCompare_Click(object sender, EventArgs e)
        {
            originalForm.Show();
            this.Hide();
        }

        private void labelTemp1_Click(object sender, EventArgs e)
        {

        }
    }
}
