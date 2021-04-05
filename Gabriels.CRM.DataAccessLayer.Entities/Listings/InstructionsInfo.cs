namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
    public class InstructionsInfo
	{
		public string IdListing { get; set; }
		public string IfActive { get; set; }
		public string IfVacant { get; set; }
		public string ShowingInstruct { get; set; }
		public string EntryInstruct { get; set; }
		public string InstructDetails { get; set; }
		public string Note { get; set; }
		public char ActivelyShown { get; set; }
		public char Vacant { get; set; }
		public string IdShowingInstructionOption { get; set; }
		public string IdEntryInstructionOption { get; set; }
		public string InstructionDetail { get; set; }
		public string SpecialNotes { get; set; }
	}
}
