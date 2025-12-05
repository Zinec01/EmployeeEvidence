using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EmployeeEvidence.Shared.Dto
{
    public class EmployeeDto
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "This field is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "This field is required")]
        public string Surname { get; set; } = string.Empty;

        [Required(ErrorMessage = "This field is required")]
        public DateTime BirthDate { get; set; }

        [JsonIgnore]
        [Required(ErrorMessage = "This field is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid position.")]
        public int PositionID { get; set; }

        private PositionDto? _position = null;
        public PositionDto? Position
        {
            get => _position;
            set
            {
                _position = value;
                if (_position != null)
                    PositionID = _position.ID;
            }
        }

        [Required(ErrorMessage = "This field is required")]
        [RegularExpression(@"^(\d{1,3}\.){3}\d{1,3}$", ErrorMessage = "Invalid IP Address format.")]
        public string IPAddress { get; set; } = string.Empty;

        public string IPCountryCode { get; set; } = string.Empty;

        [JsonIgnore]
        public string FullName => $"{Name} {Surname}";
    }
}
