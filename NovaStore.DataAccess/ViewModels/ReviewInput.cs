using System.ComponentModel.DataAnnotations;

namespace NovaStore.DataAccess.ViewModels;

public class ReviewInput
{
    [Range(1, 5, ErrorMessage = "Choose a rating from 1 to 5 stars.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Write a review before submitting.")]
    [StringLength(2000, MinimumLength = 3, ErrorMessage = "Review text must be between 3 and 2,000 characters.")]
    public string Text { get; set; } = "";
}
