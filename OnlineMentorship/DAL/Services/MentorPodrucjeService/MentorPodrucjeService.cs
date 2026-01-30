using DAL.Models;
using DAL.Repositories.MentorPodrucja;

namespace DAL.Services.MentorPodrucjeService;

public class MentorPodrucjeService : IMentorPodrucjeService
{
    private readonly IMentorPodrucjeRepository _repository;

    public MentorPodrucjeService(IMentorPodrucjeRepository repository)
    {
        _repository = repository;
    }

    public void Add(MentorPodrucje item) => _repository.Add(item);

    public void Delete(int mentorId, int podrucjeId) => _repository.Delete(mentorId, podrucjeId);

    public IEnumerable<MentorPodrucje> GetAll() => _repository.GetAll();

    public MentorPodrucje? GetById(int mentorId, int podrucjeId) => _repository.GetById(mentorId, podrucjeId);

    public IEnumerable<Mentor> GetMentoriByPodrucjeId(int podrucjeId) => _repository.GetMentoriByPodrucjeId(podrucjeId);

    public IEnumerable<Podrucje> GetPodrucjaByMentorId(int mentorId) => _repository.GetPodrucjaByMentorId(mentorId);
}
