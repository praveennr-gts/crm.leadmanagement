namespace Gabriels.CRM.BusinessLayer.Entities.Campaigns
{
    public class Campaign
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DateCreated { get; set; }
        public string CreatedBy { get; set; }
        public string CreatorName { get; set; }
        public int Type { get; set; }
        public string Active { get; set; }

        public int EmailSent { get; set; }
        public int EmailOpened { get; set; }

        public int EmailClicked { get; set; }
        public int EmailUnsubscribed { get; set; }
    }
}
