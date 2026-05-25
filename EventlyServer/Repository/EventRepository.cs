using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class EventRepository
    {
        // רשימה סטטית ששומרת את הרעיונות בזיכרון של השרת
        private static readonly List<EventIdea> _ideasDatabase = new List<EventIdea>();
        private static int _nextId = 1;

        // 1. getAll - שליפת כל הרעיונות
        public List<EventIdea> GetAll()
        {
            return _ideasDatabase;
        }

        // 2. getById - שליפת רעיון לפי מזהה ייחודי
        public EventIdea GetById(int id)
        {
            return _ideasDatabase.FirstOrDefault(x => x.Id == id);
        }

        // 3. insert - הוספת רעיון חדש
        public EventIdea Insert(EventIdea newIdea)
        {
            newIdea.Id = _nextId++;
            _ideasDatabase.Add(newIdea);
            return newIdea;
        }

        // 4. update - עדכון רעיון קיים
        public bool Update(int id, EventIdea updatedIdea)
        {
            var existingIdea = GetById(id);
            if (existingIdea == null) return false;

            existingIdea.Name = updatedIdea.Name;
            existingIdea.TargetAudience = updatedIdea.TargetAudience;
            existingIdea.ActivityType = updatedIdea.ActivityType;
            existingIdea.Duration = updatedIdea.Duration;
            existingIdea.Status = updatedIdea.Status;

            return true;
        }

        // 5. delete - מחיקת רעיון
        public bool Delete(int id)
        {
            var idea = GetById(id);
            if (idea == null) return false;

            _ideasDatabase.Remove(idea);
            return true;
        }
    }
}
