namespace todoProject.Models
{
    public class TodoResponse
    {
        public int TodoId { get; set; }
        public string TodoName { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
