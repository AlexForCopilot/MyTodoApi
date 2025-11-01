namespace MyTodoApi.Models
{
    public class TodoItem
    {
        static private int id_ = 0;
        public int ID { get; set; } = id_++;
        public string Title { get; set; } = string.Empty;
        public bool IsDone { get; set; }
    }
}
