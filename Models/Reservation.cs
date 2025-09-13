using System;
using System.ComponentModel.DataAnnotations;

namespace ReservationApp.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        public string OrganizationName { get; set; }

        [Required]
        public string ActivityTitle { get; set; }

        [Required]
        public string Venue { get; set; }

        [Required]
        public string Participants { get; set; }

        [Required]
        public string NatureOfActivity { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateNeeded { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan TimeFrom { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan TimeTo { get; set; }

        public string Speaker { get; set; }

        [Required]
        public string Purpose { get; set; }

        [Required]
        public string EquipmentNeeded { get; set; }

        [Required]
        public string SourceOfFunds { get; set; }

        [DataType(DataType.Date)]
        public DateTime SubmissionDate { get; set; } = DateTime.Now;
    }
}
