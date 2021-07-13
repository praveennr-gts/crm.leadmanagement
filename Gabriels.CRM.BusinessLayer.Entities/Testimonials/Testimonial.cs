using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Testimonials
{
    public class Testimonial : IBusinessEntity
    {
        public int IdTestimonial { get; set; }
        public int IdDeal { get; set; }
        public int ProcessStatus { get; set; }
        public string DateCreated { get; set; }
        public int Rating { get; set; }
        public string Message { get; set; }
        public string DateSubmitted { get; set; }
    }
}
