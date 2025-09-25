namespace TodoProject.UI.Models.ViewModels
{
    public class TodoViewModel
    {
        // serarch ---- Paste JSON as class and i twill automaticly create the properties
        public int todoId { get; set; }
        public string todoName { get; set; }
        public bool isCompleted { get; set; }
        public DateTime createdDate { get; set; }

    }
}
