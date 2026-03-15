using LearnMe.DefineMe;
using LearnMe.PersistMe;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnMe.InformMe
{
    public class ConfigIM
    {
        private static OperationConfig _OperationConfiguration { get; set; }
        public static OperationConfig GetSystemConfigurationSettings()
        {
            if (_OperationConfiguration == null)
            {
                _OperationConfiguration = new OperationConfig() { AlertDefinitionList = AlertIM.GetGeneralAlertList(PopulationSchemeEnum.Deep) };
            }

            return _OperationConfiguration;
        }

        public static List<VerificationType> GetVerificationTypeList()
        {
            return new ConfigPM().GetVerificationTypeList();
        }
    }
}
