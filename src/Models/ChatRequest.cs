using System.ComponentModel.DataAnnotations;

public class ChatRequest
{
    [Required(ErrorMessage = "Query is required")]
    [StringLength(5000, ErrorMessage = "Query cannot exceed 5000 characters")]
    public string Query { get; set; }

    [Required(ErrorMessage = "API key is required")]
    public string Key { get; set; }

    [StringLength(50)]
    public string Type { get; set; }
}