namespace MsunduziCitizenPortal.ViewModel
{
    public class AIassistanceViewModel
    {
        public string Question { get; set; }
        public string Answer { get; set; }
        public List<ChatMessageViewModel> ChatHistory { get; set; } = new List<ChatMessageViewModel>();
    }

   
}
