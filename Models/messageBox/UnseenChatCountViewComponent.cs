using Microsoft.AspNetCore.Mvc;
using Vision_2025__GigHire_.Models;
using System.Linq;
using Newtonsoft.Json;

namespace Vision_2025__GigHire_.Models.messageBox
{
    public class UnseenChatCountViewComponent : ViewComponent
    {
        private readonly GigHireContext _db;

        public UnseenChatCountViewComponent(GigHireContext db)
        {
            _db = db;
        }

        public IViewComponentResult Invoke()
        {
            var client = HttpContext.Session.GetString("user");
            if (client == null)
            {
                return View(0);
            }

            var data = JsonConvert.DeserializeObject<dynamic>(client);
            int userid = (int)data.Id;

            var count = _db.chatMessages
                .Where(x => x.seen == "unseen" && x.ReceiverId == userid && x.SenderId != userid)
                .Count();

            return View(count);
        }
    }
}
