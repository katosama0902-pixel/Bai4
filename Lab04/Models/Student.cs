namespace Lab04.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Student")]
    public partial class Student
    {
        [StringLength(20)]
        public string StudentID { get; set; }

        [Required]
        [StringLength(200)]
        public string FullName { get; set; }

        private double _averageScore;

        public double AverageScore 
        {
            get => _averageScore;
            set
            {
                _averageScore = value;
                UpdateRanking(); // Tự động cập nhật khi set điểm
            }
        }

        public int FacultyID { get; set; }

        public virtual Faculty Faculty { get; set; }

        public string Ranking { get; set; }


        public void UpdateRanking()
        {
                if (AverageScore >= 8.0)
                {
                    Ranking = "Giỏi";
                }
                else if (AverageScore >= 6.5)
                {
                    Ranking = "Khá";
            }
                else if (AverageScore >= 5.0)
                {
                    Ranking = "Trung Bình";
            }
                else
                {
                    Ranking = "Yếu";
            }
        }
    }
}
