using System;
using System.ComponentModel.DataAnnotations;

namespace FitZone.Web.Models
{
    public class ReviewViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }

        [Required(ErrorMessage = "التقييم مطلوب")]
        [Range(1, 5, ErrorMessage = "يجب أن يكون التقييم بين 1 و 5 نجوم")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "التعليق مطلوب")]
        [StringLength(500, ErrorMessage = "يجب أن يكون التعليق بين {2} و {1} حرف", MinimumLength = 3)]
        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}