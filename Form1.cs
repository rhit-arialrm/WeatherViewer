using System;
using System.Windows.Forms;

namespace WeatherViewer
{
    public partial class Form1 : Form
    {
        string location;
        bool everythingOnscreen = false;

        public Form1()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Whenever the search button labeled "GO!" is clicked the form displays the weather data for the location put into the location textbox.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonSearch_Click(object sender, EventArgs e)
        {
            location = textboxLocation.Text;
            if (location == "") //If textbox is empty, let the user know
            {
                labelError.Text = "Error: Textbox left blank";
                labelError.Visible = true;
            }
            else
            {
                try //Updating all the information for the location given
                {
                    CoordinateData[] coordInfo = GetInformation.getCoordinates(location);
                    if (coordInfo[0].state == null) labelLocation.Text = coordInfo[0].name + ", " + coordInfo[0].country;
                    else labelLocation.Text = coordInfo[0].name + ", " + coordInfo[0].state + ", " + coordInfo[0].country;
                    DataWeather weatherInfo = GetInformation.getWeather(coordInfo[0].lat, coordInfo[0].lon);
                    labelTemp.Text = ((float)Math.Round(weatherInfo.main.temp)).ToString() + "°F";
                    pictureWeather.ImageLocation = "https://openweathermap.org/img/wn/" + weatherInfo.weather[0].icon + "@2x.png";

                    if (!everythingOnscreen) //After the first use of the program, everything will be displayed
                    {
                        labelLocation.Visible = true;
                        labelTemp.Visible = true;
                        labelWeather.Visible = true;
                        labelCurrently.Visible = true;
                        labelError.Visible = false;
                        everythingOnscreen = true;
                    }
                }
                catch //If the API does not understand the input given it will let the user know
                {
                    labelError.Text = "Error: Input not valid";
                    labelError.Visible = true;
                }
            }
        }

        private void textboxLocation_TextChanged(object sender, EventArgs e)
        {
        }

        private void labelTemp_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Whenever the compare button is clicked this form will disappear and show the compare form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonLearnMore_Click(object sender, EventArgs e)
        {
            Compare formStart = new Compare(this);
            formStart.Show();
            this.Hide();
        }
    }
}
