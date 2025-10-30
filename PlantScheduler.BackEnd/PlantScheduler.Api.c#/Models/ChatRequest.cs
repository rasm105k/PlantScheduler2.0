using System.ComponentModel.DataAnnotations;

public class ChatRequest
{
    [Required]
    public string Message { get; set; } = string.Empty;
}
