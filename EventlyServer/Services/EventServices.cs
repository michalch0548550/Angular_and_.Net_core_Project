using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository;

namespace Services
{
    public class EventServices
    {
        private readonly EventRepository _repository = new EventRepository();

        // קבלת כל הרעיונות
        public List<EventIdea> GetAllIdeas()
        {
            return _repository.GetAll();
        }

        // קבלת רעיון לפי ID
        public EventIdea GetIdeaById(int id)
        {
            return _repository.GetById(id);
        }

        // יצירת רעיון חדש (כולל בדיקת תקינות בסיסית)
        public EventIdea CreateIdea(EventIdea newIdea)
        {
            if (string.IsNullOrEmpty(newIdea.Name)) return null;
            return _repository.Insert(newIdea);
        }

        // עדכון רעיון
        public bool UpdateIdea(int id, EventIdea updatedIdea)
        {
            return _repository.Update(id, updatedIdea);
        }

        // מחיקת רעיון
        public bool DeleteIdea(int id)
        {
            return _repository.Delete(id);
        }
    }
}
