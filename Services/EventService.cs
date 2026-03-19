using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class EventService
    {
        public List<Event> GetAll() => InMemoryDatabase.Events.OrderBy(e => e.Date).ToList();
        public Event? GetById(int id) => InMemoryDatabase.Events.FirstOrDefault(e => e.EventId == id);
        public List<Event> GetUpcoming(int count = 5) => InMemoryDatabase.Events.Where(e => e.Date >= DateTime.Today).OrderBy(e => e.Date).Take(count).ToList();

        public void Create(Event ev)
        {
            ev.EventId = InMemoryDatabase.Events.Any() ? InMemoryDatabase.Events.Max(e => e.EventId) + 1 : 1;
            InMemoryDatabase.Events.Add(ev);
        }

        public void Update(Event ev)
        {
            var existing = InMemoryDatabase.Events.FirstOrDefault(e => e.EventId == ev.EventId);
            if (existing != null)
            {
                existing.Title = ev.Title;
                existing.Description = ev.Description;
                existing.Date = ev.Date;
                existing.Location = ev.Location;
            }
        }

        public void Delete(int id)
        {
            var ev = InMemoryDatabase.Events.FirstOrDefault(e => e.EventId == id);
            if (ev != null) InMemoryDatabase.Events.Remove(ev);
        }
    }
}
