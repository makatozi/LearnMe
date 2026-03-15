using LearnMe.DefineMe;
using LearnMe.DefineMe.Rule;
using LearnMe.PersistMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.InformMe
{
    public class AlertIM
    {
        public static List<GeneralAlert> GetGeneralAlertList(PopulationSchemeEnum copyScheme = PopulationSchemeEnum.Shallow)
        {
            return new AlertPM().GetGeneralAlertList(copyScheme);
        }

        public static GeneralAlert GetGeneralAlert(int? p_alertId)
        {
            return new AlertPM().GetGeneralAlert(p_alertId);
        }


        public static void UpdateAlert(GeneralAlert p_alert)
        {
            if (p_alert.AlertId.HasValue)
            {
                new AlertPM().UpdateAlert(p_alert);
            }
            else
            {
                new AlertPM().CreateAlert(p_alert);

            }
        }

        public static void UpdateAlertResponse(int? p_alertId, AlertResponse p_alertResponse)
        {
            new AlertPM().UpdateAlertResponse(p_alertId, p_alertResponse);
        }
    }
}
