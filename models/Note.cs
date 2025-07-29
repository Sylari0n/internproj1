using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using System.Linq;

namespace api.Models
{
    public class Note
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = String.Empty;
        public string Content { get; set; } = String.Empty;
        public DateTime DateCreated { get; set; }
        public User User { get; set; } = null!;
    }
}