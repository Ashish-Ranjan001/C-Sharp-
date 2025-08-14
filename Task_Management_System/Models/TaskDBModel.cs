namespace Task_Management_System.Models
{
    public class TaskDBModel
    {


        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public int AssignedToUserId { get; set; }
        public int ProjectId { get; set; }
        
       
    }
    }
