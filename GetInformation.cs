using Newtonsoft.Json;
using System;
using System.Net;

namespace WeatherViewer
{
    /// <summary>
    /// This class holds the methods that get information from the API
    /// </summary>
    public static class GetInformation
    {

        static string APIKey = "47fc5083580c584ec83bff187e51401b";
        static string units = "imperial";

        /// <summary>
        /// This method gets the weather data from the place given and converts it to fit into the DataWeather class
        /// </summary>
        /// <param name="latitude">The latitude of desired location.</param>
        /// <param name="longitude">The longitude of desired location.</param>
        /// <returns>The weather data of the location</returns>
        public static DataWeather getWeather(double latitude, double longitude)
        {
            using (WebClient theWeb = new WebClient())
            {
                string url = String.Format("https://api.openweathermap.org/data/2.5/weather?lat={0}&lon={1}&appid={2}&units={3}", latitude, longitude, APIKey, units);
                Console.WriteLine(url);
                var json = theWeb.DownloadString(url);
                DataWeather Info = JsonConvert.DeserializeObject<DataWeather>(json);
                return Info;
            }
        }

        /// <summary>
        /// This method gets the coordinate data from the location given and converts it to fit into the CoordinateData class.
        /// </summary>
        /// <param name="location"></param>
        /// <returns>The coordinate data of the location which includes the longitude and latitude.</returns>
        public static CoordinateData[] getCoordinates(string location)
        {
            using (WebClient theWeb = new WebClient())
            {
                string url = String.Format("http://api.openweathermap.org/geo/1.0/direct?q={0}&appid={1}", location, APIKey);
                Console.WriteLine(url);
                string json = theWeb.DownloadString(url);
                CoordinateData[] Info = JsonConvert.DeserializeObject<CoordinateData[]>(json);
                return Info;
            }

        }
    }
}
