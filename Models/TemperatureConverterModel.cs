using System.ComponentModel.DataAnnotations;

namespace MetricSystem.Models
{
    public class TemperatureConverterModel
    {
        [Required(ErrorMessage = "Please provide a Fahrenheit value to convert")]
        [RegularExpression(@"^-?\d+(\.\d+)?$", ErrorMessage = "Please enter a valid number for Fahrenheit value.")]
        public double? FahrenheitValue { get; set; }
        
        public double? CelsiusValue { get; set; }
        
        public void Convert()
        {
            if (FahrenheitValue.HasValue)
            {
                CelsiusValue = (FahrenheitValue.Value - 32) * 5 / 9;
            }
        }
    }
}