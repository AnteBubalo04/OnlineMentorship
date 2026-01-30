using DAL.Models;

namespace DAL.Services.MentorPodrucjeService;

public interface IMentorPodrucjeService
{
    IEnumerable<MentorPodrucje> GetAll();
    MentorPodrucje? GetById(int mentorId, int podrucjeId);
    void Add(MentorPodrucje item);
    void Delete(int mentorId, int podrucjeId);

    IEnumerable<Podrucje> GetPodrucjaByMentorId(int mentorId);
    IEnumerable<Mentor> GetMentoriByPodrucjeId(int podrucjeId);
}
