using System.ComponentModel.DataAnnotations;

namespace Tools
{
    public abstract class EntityBase
    {
        [Key]
        public int Id { get; set; }
    }
}
