using System;
using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models
{
    public class FitnessActivity
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string ActivityName { get; set; }

        [Required]
        [Range(1, 300)]
        public int Duration { get; set; }

        [Required]
        [Range(1, 5000)]
        public int CaloriesBurned { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [Range(1, 10)]
        public int Sets { get; set; }

        [Required]
        [Range(1, 100)]
        public int Reps { get; set; }
    }
}
