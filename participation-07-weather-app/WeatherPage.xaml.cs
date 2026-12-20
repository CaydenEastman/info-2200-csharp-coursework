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

namespace Part7EastmanCayden;

public partial class WeatherPage : ContentPage
{
    public WeatherPage()
    {
        InitializeComponent();

        LabelCity.Text = $"City: {WeatherGlobalValues.City}";
        LabelCurrentTemperature.Text = $"Current Temperature: {WeatherGlobalValues.CurrentTemperature}°F";
        LabelHighTemperature.Text = $"High: {WeatherGlobalValues.HighTemperature}°F";
        LabelLowTemperature.Text = $"Low: {WeatherGlobalValues.LowTemperature}°F";
    }
}