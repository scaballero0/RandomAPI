using System.ComponentModel.DataAnnotations.Schema;

namespace RandomAPI.Models
{
    [Table("MyTableTest")]
    public class MyTableTestModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
