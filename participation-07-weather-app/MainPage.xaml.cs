//Name: Cayden Eastman
//Class: INFO 2200
//Section: x01
//Professor: Say
//Date: 
//Participation or Assignment #: Insert participation or assignment number

//By submitting this assignment, I declare that the source code contained in this assignment was written solely by me,
//unless specifically provided in the assignment. I attest that no part of this assignment, in whole or in part,
//was directly created by Generative AI, unless explicitly stated in the assignment instructions,
//nor obtained from a subscription service. I understand that copying any source code, in whole or in part,
//unless specifically provided in the assignment, constitutes cheating,
//and that I will receive a zero on this project if I am found in violation of this policy.
using Newtonsoft.Json;

namespace Part7EastmanCayden
{
    public partial class MainPage : ContentPage
    {
        // Create a variable to hold your API key
        const string API_KEY = "YOUR_OPENWEATHER_API_KEY";

        public MainPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Make an asynchronous method to call the OpenWeatherMap API
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void ButtonShowTemperature_Clicked(object sender, EventArgs e)
        {
            // Check if the zip code is valid
            if (string.IsNullOrWhiteSpace(EntryZipCode.Text) == false)
            {
                // Send a request to the API server
                // Create a new HttpClient to send the request, this object handles all the network stuff for us
                using (HttpClient hc = new HttpClient())
                {
                    try
                    {
                        // Create a variable to hold our deserialized JSON data later
                        WeatherJSONDetails? jsonDetails = null;

                        // Send out a web request to the API and wait for a response
                        HttpResponseMessage response = await hc.GetAsync($"https://api.openweathermap.org/data/2.5/weather?zip={EntryZipCode.Text}&appid={API_KEY}&units=imperial");

                        // Makes sure we get a good response back before continuing
                        response.EnsureSuccessStatusCode();

                        // Grab the JSON data of the response
                        string jsonResponse = await response.Content.ReadAsStringAsync();

                        // Deserialize the JSON data into a C# class, this is where we convert the JSON data into C# friendly data
                        jsonDetails = JsonConvert.DeserializeObject<WeatherJSONDetails>(jsonResponse);

                        if (jsonDetails != null)
                        {
                            WeatherGlobalValues.City = jsonDetails.name;
                            WeatherGlobalValues.CurrentTemperature = Math.Round(jsonDetails.main.temp, 2);
                            WeatherGlobalValues.HighTemperature = Math.Round(jsonDetails.main.temp_max, 2);
                            WeatherGlobalValues.LowTemperature = Math.Round(jsonDetails.main.temp_min, 2);                     
                        }
                        else
                        {
                            // Error message
                            await DisplayAlert("Error!", "Request failed", "Close");
                        }

                        // Open the weather details page with all the weather information
                        await Navigation.PushAsync(new WeatherPage());
                    }
                    catch (Exception ex)
                    {
                        // Error message
                        await DisplayAlert("Error!", ex.Message, "Close");
                    }
                }
            }
        }
    }
}

