using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.LeadCore.Exceptions;
using LeadManagement.InternalClasses;

namespace LeadManagement.ajax
{
    public class DealManager : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String returnValue = "";
            bool result = false;
            ProcessActionResult actionResult;
            switch (Action)
            {
                case PageAction.GetLeadDeals: {
                        int idlead = ActionParameters.GetInt("IdLead");
                        List<Deal> deals = DealController.GetLeadDeals(idlead, curLoginUser.Website.WebsiteUrl);
                        actionResult = new ProcessActionResult { Status = (deals!= null), Data = new { deals = deals } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.ResendTestimonial:
                    {
                        int iddeal = ActionParameters.GetInt("IdDeal");
                        int idTestimonial = ActionParameters.GetInt("IdTestimonial");
                        bool status = TestimonialController.ResendTestimonial(idTestimonial);
                        Testimonial t = new Testimonial();
                        if (status)
                        {
                            List<Testimonial> testimonials = TestimonialController.GetTestimonials(iddeal);
                            
                            if (testimonials.Count > 0)
                            {
                                t = testimonials.Where(T => T.IdTestimonial == idTestimonial).FirstOrDefault();
                            }
                        }else
                        {
                            t.ProcessStatus = -1;
                        }
                       
                        actionResult = new ProcessActionResult { Status = status, Data = new { testimonial = t } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.RequestTestimonial:
                    {
                        int iddeal = ActionParameters.GetInt("IdDeal"); 
                        int idTestimonial = TestimonialController.RequestTestimonial(iddeal);
                        Testimonial t = new Testimonial();
                        if (idTestimonial > 0)
                        {
                            List<Testimonial> testimonials = TestimonialController.GetTestimonials(iddeal);
                            if (testimonials.Count > 0)
                            {
                                t = testimonials.Where(T => T.IdTestimonial == idTestimonial).FirstOrDefault();
                            }
                        }
                        else
                        {
                            t.ProcessStatus = -1;
                        }                       
                        
                        actionResult = new ProcessActionResult { Status = (idTestimonial > 0), Data = new { testimonial = t } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.GetTestimonial:
                    {
                        List<Testimonial> testimonials = TestimonialController.GetTestimonials(ActionParameters.GetInt("IdDeal"));
                        Testimonial t = new Testimonial();
                        if (testimonials.Count > 0)
                        {
                            t = testimonials.OrderByDescending(T => T.DateCreated).FirstOrDefault();
                        }else
                        {
                            t.ProcessStatus = -10;
                        }
                        
                        actionResult = new ProcessActionResult { Status = (testimonials != null), Data = new { testimonial = t } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.ViewAll:
                    {
                        ExceptionLogger.LogException(new CRMException("start getting deals " ));
                        List<Deal> deals = DealController.GetDeals();
                        //populate the names
                        ExceptionLogger.LogException(new CRMException("end getting deals "));
                        ExceptionLogger.LogException(new CRMException("start getting NameAgentBuy, NameAgentList and lead name for each deal"));
                        foreach (Deal d in deals)
                        {
                            d.NameAgentBuy = "";
                            if(!String.IsNullOrEmpty(d.IdAgentBuy))
                            {
                                
                                AgentInfo agentInfo =
                                   LeadManagementHelper.AgentLookupById(UserController.GetAgents(), d.IdAgentBuy);
                                d.NameAgentBuy = agentInfo.AgentName;
                            }
                            d.NameAgentList = "";
                            if (!String.IsNullOrEmpty(d.IdAgentList))
                            {
                                AgentInfo agentInfo =
                                   LeadManagementHelper.AgentLookupById(UserController.GetAgents(), d.IdAgentList);
                                d.NameAgentList = agentInfo.AgentName;
                            }
                            //Lead lead = curLoginUser.GetLead(d.IdLead);
                            //if(lead!=null)
                            //{
                            //    d.LeadName = lead.Name;                               
                            //}                           

                        }
                        ExceptionLogger.LogException(new CRMException("start getting NameAgentBuy, NameAgentList and lead name for each deal"));
                        actionResult = new ProcessActionResult {Status = true, Data = new {deals = deals}};
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.Detail:
                    {
                        //TODO: refactor to return ProcessActionResult
                        Deal d = DealController.GetDeal(ActionParameters.GetInt("idDeal"));
                        if (d != null)
                        {
                            d.NameAgentBuy = "";
                            if (!String.IsNullOrEmpty(d.IdAgentBuy))
                            {
                                AgentInfo agentInfo =
                                   LeadManagementHelper.AgentLookupById(UserController.GetAgents(), d.IdAgentBuy);
                                d.NameAgentBuy = agentInfo.AgentName;
                            }
                            d.NameAgentList = "";
                            if (!String.IsNullOrEmpty(d.IdAgentList))
                            {
                                AgentInfo agentInfo =
                                   LeadManagementHelper.AgentLookupById(UserController.GetAgents(), d.IdAgentList);
                                d.NameAgentList = agentInfo.AgentName;
                            }

                            Lead lead = LeadController.GetLead(d.IdLead);
                            if (lead != null)
                            {
                                d.LeadContactData = ContactController.GetContact(lead.IdContact);
                            }

                            actionResult = new ProcessActionResult { Status = true, Data = new { deal = d } };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                        }
                        break;
                    }
                
                case PageAction.AddDeal:
                case PageAction.UpdateDeal:
                case PageAction.DeleteDeal:
                    {
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
              
            }

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}