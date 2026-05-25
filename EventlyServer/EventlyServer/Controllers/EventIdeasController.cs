using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repository;
using Services;

namespace EventlyServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventIdeasController : ControllerBase
    {
        private readonly EventServices _IdeaService;

        public EventIdeasController(EventServices ideaService)
        {
            _IdeaService = ideaService;
        }

        // 1. GET: api/EventIdeas (שליפת כל הרעיונות)
        [HttpGet]
        public ActionResult<List<EventIdea>> GetAll()
        {
            var ideas = _IdeaService.GetAllIdeas();
            return Ok(ideas);
        }

        // 2. GET: api/EventIdeas/{id} (שליפת רעיון לפי מזהה)
        [HttpGet("{id}")]
        public ActionResult<EventIdea> GetById(int id)
        {
            var idea = _IdeaService.GetIdeaById(id);
            if (idea == null)
            {
                return NotFound($"הרעיון עם מזהה {id} לא נמצא.");
            }
            return Ok(idea);
        }

        // 3. POST: api/EventIdeas (יצירת רעיון חדש)
        [HttpPost]
        public ActionResult<EventIdea> Create([FromBody] EventIdea newIdea)
        {
            var createdIdea = _IdeaService.CreateIdea(newIdea);
            if (createdIdea == null)
            {
                return BadRequest("נתוני הרעיון אינם תקינים.");
            }

            // מחזיר סטטוס 201 Created עם נתיב לקבלת האובייקט החדש שנוצר
            return CreatedAtAction(nameof(GetById), new { id = createdIdea.Id }, createdIdea);
        }

        // 4. PUT: api/EventIdeas/{id} (עדכון רעיון קיים)
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] EventIdea updatedIdea)
        {
            var isUpdated = _IdeaService.UpdateIdea(id, updatedIdea);
            if (!isUpdated)
            {
                return NotFound($"לא ניתן לעדכן. הרעיון עם מזהה {id} לא נמצא.");
            }

            return NoContent(); // מחזיר סטטוס 204 בהצלחה ללא תוכן
        }

        // 5. DELETE: api/EventIdeas/{id} (מחיקת רעיון)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var isDeleted = _IdeaService.DeleteIdea(id);
            if (!isDeleted)
            {
                return NotFound($"לא ניתן למחוק. הרעיון עם מזהה {id} לא נמצא.");
            }

            return NoContent(); // מחזיר סטטוס 204 בהצלחה ללא תוכן
        }
    }
}

