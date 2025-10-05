using System.Text.Json.Serialization;

namespace TodoAPI.Model
{
   
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
      
        public bool IsCompleted { get; set; }


        [JsonIgnore]// this tag is inlcuded so that it would not be included in the jason document
        public int UserId { get; set; }
        [JsonIgnore]
        public User? User { get; set; }
    }
}
