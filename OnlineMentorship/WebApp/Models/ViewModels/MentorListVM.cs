using WebApp.Models;
using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.ViewModels
{
    public class MentorListVM
    {
        public List<Mentor> Items { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }

        [Display(Name = "Traži")]
        public string? Search { get; set; }

        [Display(Name = "Područje")]
        public int? PodrucjeId { get; set; }

        public List<Podrucje> Podrucja { get; set; } = new();

        public bool HasPrev => Page > 1;
        public bool HasNext => Page * PageSize < Total;
    }
}
