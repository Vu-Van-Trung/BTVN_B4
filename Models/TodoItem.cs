using System.ComponentModel.DataAnnotations;

namespace TodoList.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên công việc")]
        [Display(Name = "Tên công việc")]
        public string TenCongViec { get; set; } = string.Empty;

        [Display(Name = "Hoàn thành")]
        public bool HoanThanh { get; set; }
    }
}
