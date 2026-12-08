namespace MYAcademy_IdentityEmail.Models
{
    public class DashboardViewModel
    {
        public int InboxCount { get; set; }
        public int SentCount { get; set; }
        public int UnreadCount { get; set; }
        public int StarredCount { get; set; }
        public int TrashCount { get; set; }

        public List<string> Days { get; set; } = new();
        public List<int> IncomingPerDay { get; set; } = new();
        public List<int> OutgoingPerDay { get; set; } = new();
    }
}
