using WebApp.Models;

namespace WebApp.Models.ViewModels
{
    public class PublicHomeVM
    {
        public List<VrstaDjelatnosti> Vrste { get; set; } = new();
        public List<Podrucje> Podrucja { get; set; } = new();
        public List<Mentor> Mentori { get; set; } = new();

        // "O nama" tekst – možeš ga kasnije prebaciti u bazu ili config, ali za sada je tu
        public string AboutTitle { get; set; } = "O nama";
        public string AboutText { get; set; } =
            "Pružamo online konzultacije i mentorstvo kroz više djelatnosti i područja. " +
            "Pregledajte naše vrste djelatnosti, područja i mentore te pronađite odgovarajuću podršku.";
    }
}
