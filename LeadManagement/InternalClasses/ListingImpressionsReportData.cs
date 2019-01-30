using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public static class ListingImpressionsHelper
    {
        
        public static List<string> GetReportDates(DataTable ImpressionsData)
        {
            List<string> reportDates = new List<string>();
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
            try
            {
               reportDates = ImpressionsData.AsEnumerable().
					 Select(R => new { formatted = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(R["ReportDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes)), date = Convert.ToDateTime(R["ReportDate"]) }).
                     Distinct().
                     OrderBy(R => R.date).
                     Select(R => R.formatted).
                     ToList();

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ListingImpressionsReportData:GetLeadData error [ {0} ]", "Error"), ex));
            }
            return reportDates;
        }
        public static List<string> GetSites(DataTable ImpressionsData)
        {
            List<string> Sites = new List<string>();
            try
            {
                Sites = ImpressionsData.AsEnumerable().
                         Select(R => Convert.ToString(R["WebsiteName"])).
                         Distinct().
                         ToList();

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ListingImpressionsReportData:GetSites error [ {0} ]", "Error"), ex));
            }
            return Sites;
        }
        public static List<ListingLead> GetLeadData(DataTable Leads)
        {
            List<ListingLead>  LeadData = new List<ListingLead>();
            try
            {
                LeadData = new List<ListingLead>();               
                LeadData.AddRange(from DataRow record in Leads.Rows select new ListingLead(record));
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ListingImpressionsReportData:GetLeadData error [ {0} ]", "Error"), ex));
            }
            return LeadData;
        }
        public static List<Impressions> GetListingImpressions(DataTable ImpressionsData, int Mode)
        {
            List<Impressions>  Impressions = new List<Impressions>();
            try
                {

					//ImpressionsData.AsEnumerable().Where(R => !String.IsNullOrEmpty(Convert.ToString(R["WebsiteURL"]))).AsEnumerable();
					ImpressionsData = ImpressionsData.AsEnumerable()
					  .Where(r => (Convert.ToDateTime(r.Field<string>("ReportDate"))) > DateTime.Now.AddYears(-1))
					  .CopyToDataTable();
					List<string> reportDates = new List<string>();

					reportDates = ImpressionsData.AsEnumerable().
						 Select(R => new { formatted = Convert.ToString(R["ReportDate"]), date = Convert.ToDateTime(R["ReportDate"]) }).
						 Distinct().
						 OrderBy(R => R.date).
						 Select(R => R.formatted).
						 ToList();

					if (Mode > 1)
                    {
                        for (int ind = 0; ind < reportDates.Count; ind++)
                        {
                            string lastPeriodDate = reportDates[ind];
                            string periodToCompareDate = reportDates[(ind == 0) ? ind : (ind - 1)];

                            List<SiteReport> lastPeriodReports = ImpressionsData.AsEnumerable()
								.Where(R => Convert.ToString(R["ReportDate"]) == lastPeriodDate)
                                .Select(W => new SiteReport(
                                    Convert.ToInt32(W["ResultPageViews"]),
                                     Convert.ToInt32(W["DetailsPageViews"]),
                                     Convert.ToInt32(W["ClickThroughs"]),
                                     new Website(Convert.ToInt32(W["IdWebsite"]),
                                                 Convert.ToString(W["WebsiteURL"]),
                                                 Convert.ToString(W["WebsiteName"])),
                                    lastPeriodDate)).ToList();

                            List<SiteReport> periodToCompareReports = ImpressionsData.AsEnumerable()
								.Where(R => Convert.ToString(R["ReportDate"]) == periodToCompareDate)
                                .Select(W => new SiteReport(
                                    Convert.ToInt32(W["ResultPageViews"]),
                                     Convert.ToInt32(W["DetailsPageViews"]),
                                     Convert.ToInt32(W["ClickThroughs"]),
                                     new Website(Convert.ToInt32(W["IdWebsite"]),
                                                 Convert.ToString(W["WebsiteURL"]),
                                                 Convert.ToString(W["WebsiteName"])),
                                    periodToCompareDate)).ToList();


                            Impressions imp = new Impressions(lastPeriodReports, periodToCompareReports, lastPeriodDate);
                            Impressions.Add(imp);

                        }
                    }
                    else
                    {
                        foreach (string date in reportDates)
                        {
                            List<SiteReport> reports = ImpressionsData.AsEnumerable()
								.Where(R => Convert.ToString(R["ReportDate"]) == date)
                                .Select(W => new SiteReport(
                                    Convert.ToInt32(W["ResultPageViews"]),
                                     Convert.ToInt32(W["DetailsPageViews"]),
                                     Convert.ToInt32(W["ClickThroughs"]),
                                     new Website(Convert.ToInt32(W["IdWebsite"]),
                                                 Convert.ToString(W["WebsiteURL"]),
                                                 Convert.ToString(W["WebsiteName"])),
                                    date)).ToList();

                            Impressions imp = new Impressions(reports, date);
                            Impressions.Add(imp);

                        }

                    }
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("ListingImpressions error [ {0} ]", "Error"), ex));
                }
             return Impressions;


            }
        
    }

    
    public class SiteReport
    {
        public int ResultPageImpressions { get; set; }
        public int DetailPageImpressions { get; set; }
        public int ClickThroughsCount { get; set; }
        public double ClickThroughs { get; set; }
       
        public Website Website { get; set; }
        public string Date { get; set; }
        public SiteReport(int ResultImpressions, int DetailImpressions, int ClckThroughs, Website Site, string ReportDate)
        {
            ResultPageImpressions = ResultImpressions;
            DetailPageImpressions = DetailImpressions;
            ClickThroughsCount = ClckThroughs;
            ClickThroughs = Math.Round(ResultImpressions != 0 ? (ClckThroughs * 100.0) / ResultImpressions : 0, 2);
            Website = Site;
            Date = ReportDate;
        }
        public SiteReport()
        {
        }
    }
    public class Impressions
    {
        public string ResultPageImpressionsTotal { get; set; }
        public string DetailPageImpressionsTotal { get; set; }
        public string ClickThroughsImpressionsTotal { get; set; }
        
        public double ClickThroughsTotal { get; set; }

        public double ResultPageImpTotalRate { get; set; }
        public double DetailPageImpTotalRate { get; set; }
        public double ClickThroughsTotalRate { get; set; }

        public List<KeyValuePair<Website, int>> SitesResultPageImpressions { get; set; }
        public List<KeyValuePair<Website, int>> SitesDetailPageImpressions { get; set; }
        public List<KeyValuePair<Website, double>> SitesClickTroughs { get; set; }
        public String Date { get; set; }
        //public String DisplayDate { get; set; }
        public Impressions(List<SiteReport> SiteReports, string ReportDate)
        {
            int resultImpressionsTotal = 0;
            int detailsImpressionsTotal = 0;
            int clickTotalCount = 0;
            ClickThroughsTotal = 0;

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			Date = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(ReportDate, AuthenticationManager.CurrentUser.UTCOffsetMinutes));
            //DateTime d = Convert.ToDateTime(Date);
            //DisplayDate = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(d.Month) + ", " + d.Year;

            SitesResultPageImpressions = new List<KeyValuePair<Website, int>>();
            SitesDetailPageImpressions = new List<KeyValuePair<Website, int>>();
            SitesClickTroughs = new List<KeyValuePair<Website, double>>();
            foreach(SiteReport R in SiteReports)
            {
                resultImpressionsTotal += R.ResultPageImpressions;
                detailsImpressionsTotal += R.DetailPageImpressions;
                clickTotalCount += R.ClickThroughsCount;
                    //ClickThroughsTotal += R.ClickThroughs;
                    
                KeyValuePair<Website, int> siteResultPageImpressions = new KeyValuePair<Website, int>(R.Website,R.ResultPageImpressions);
                KeyValuePair<Website, int> siteDetailPageImpressions = new KeyValuePair<Website, int>(R.Website,R.DetailPageImpressions);
                KeyValuePair<Website, double> siteClickThroughs = new KeyValuePair<Website, double>(R.Website,R.ClickThroughs);
                SitesResultPageImpressions.Add(siteResultPageImpressions);
                SitesDetailPageImpressions.Add(siteDetailPageImpressions);
                SitesClickTroughs.Add(siteClickThroughs);
            }
            ResultPageImpressionsTotal = String.Format("{0:n0}",resultImpressionsTotal);
            DetailPageImpressionsTotal = String.Format("{0:n0}", detailsImpressionsTotal);
            //ClickThroughsImpressionsTotal = String.Format("{0:0.00}", ClickThroughsTotal);

            ClickThroughsImpressionsTotal = String.Format("{0:0.00}", Math.Round(resultImpressionsTotal != 0 ? (clickTotalCount * 100.0) / resultImpressionsTotal : 0, 2));
        }
        public Impressions(List<SiteReport> SiteReports, List<SiteReport> PreviousPeriodSiteReports, string ReportDate)
        {
            int resultImpressionsTotal = 0;
            int detailsImpressionsTotal = 0;
            int clickTotalCount = 0;

            ClickThroughsTotal = 0;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			Date = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(ReportDate, AuthenticationManager.CurrentUser.UTCOffsetMinutes));

            SitesResultPageImpressions = new List<KeyValuePair<Website, int>>();
            SitesDetailPageImpressions = new List<KeyValuePair<Website, int>>();
            SitesClickTroughs = new List<KeyValuePair<Website, double>>();
            
            foreach (SiteReport R in SiteReports)
            {
                resultImpressionsTotal += R.ResultPageImpressions;
                detailsImpressionsTotal += R.DetailPageImpressions;
                //ClickThroughsTotal += R.ClickThroughs;
                clickTotalCount += R.ClickThroughsCount;
                KeyValuePair<Website, int> siteResultPageImpressions = new KeyValuePair<Website, int>(R.Website, R.ResultPageImpressions);
                KeyValuePair<Website, int> siteDetailPageImpressions = new KeyValuePair<Website, int>(R.Website, R.DetailPageImpressions);
                KeyValuePair<Website, double> siteClickThroughs = new KeyValuePair<Website, double>(R.Website, R.ClickThroughs);
                SitesResultPageImpressions.Add(siteResultPageImpressions);
                SitesDetailPageImpressions.Add(siteDetailPageImpressions);
                SitesClickTroughs.Add(siteClickThroughs);
            }
            ClickThroughsTotal =
                Math.Round(resultImpressionsTotal != 0 ? (clickTotalCount*100.0)/resultImpressionsTotal : 0, 2);

            int prevResultImpressionsTotal = 0;
            int prevDetailsImpressionsTotal = 0;
            double prevClickThroughsTotal = 0;

            int prevClickTotalCount = 0;
            foreach (SiteReport R in PreviousPeriodSiteReports)
            {
                prevResultImpressionsTotal += R.ResultPageImpressions;
                prevDetailsImpressionsTotal += R.DetailPageImpressions;
                //prevClickThroughsTotal += R.ClickThroughs;
                prevClickTotalCount += R.ClickThroughsCount;
            }
            prevClickThroughsTotal = Math.Round(prevResultImpressionsTotal != 0 ? (prevClickTotalCount * 100.0) / prevResultImpressionsTotal : 0, 2);
            
            ResultPageImpTotalRate = prevResultImpressionsTotal !=0  ?
                ((resultImpressionsTotal - prevResultImpressionsTotal) * 100.0) / prevResultImpressionsTotal
                :100.0;
            ResultPageImpTotalRate =
                Math.Round(ResultPageImpTotalRate, 2);

            DetailPageImpTotalRate = (prevDetailsImpressionsTotal != 0)?
                ((detailsImpressionsTotal - prevDetailsImpressionsTotal) * 100.0) / prevDetailsImpressionsTotal :
                100.0;
            DetailPageImpTotalRate = Math.Round(DetailPageImpTotalRate, 2);
            

            ClickThroughsTotalRate = Math.Round(ClickThroughsTotal - prevClickThroughsTotal,2);

            ResultPageImpressionsTotal = String.Format("{0:n0}", resultImpressionsTotal);
            DetailPageImpressionsTotal = String.Format("{0:n0}", detailsImpressionsTotal);
            ClickThroughsImpressionsTotal = String.Format("{0:0.00}", ClickThroughsTotal);

        }
        public Impressions ()
        {
        }
    }
    public class ListingLead
    {
        #region Fields and Properties

        public Website Website { get; set; }
        public int IdContact { get; set;}
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int LeadStatus { get; set; }
        public string InquiryDate { get; set; }
        public string InquiryMessage { get; set; }
        public string RequestDateTime { get; set; }
        public string ReferrerURL { get; set; }
        #endregion

        #region Constructor
        public ListingLead (DataRow LeadRecord)
        {
            Website = new Website(Convert.ToInt32(LeadRecord["IdWebsite"]),
                                  Convert.ToString(LeadRecord["WebsiteUrl"]),
                                  Convert.ToString(LeadRecord["WebsiteName"]));
            IdContact = Convert.ToInt32(LeadRecord["IdContact"]);
            Name = Convert.ToString(LeadRecord["Name"]);
            Phone = Convert.ToString(LeadRecord["Phone"]);
            Email = Convert.ToString(LeadRecord["Email"]);
            LeadStatus = Convert.ToInt32(LeadRecord["LeadStatus"]);
            InquiryDate = Convert.ToString(LeadRecord["InquiryDate"]);
            InquiryMessage = Convert.ToString(LeadRecord["InquiryMessage"]);
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			RequestDateTime = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(LeadRecord["RequestDateTime"], AuthenticationManager.CurrentUser.UTCOffsetMinutes));
            ReferrerURL = Convert.ToString(LeadRecord["ReferrerURL"]);
        }
        public ListingLead()
        {
            
        }
        #endregion
    }


    public class ListingImpressionsReportData {
        public List<string> reportDates { get; set; }
        public List<string> Sites { get; set; }
        public List<ListingLead> LeadData { get; set; }
        public List<Impressions> Impressions { get; set; }
        public ListingImpressionsReportData() {
            reportDates = new List<string>();
            Sites = new List<string>();
            LeadData = new List<ListingLead>();
            Impressions = new List<Impressions>();
        }
        
    }
}

