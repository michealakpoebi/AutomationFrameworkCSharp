using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Automation_Framework.Src.Library.Utility
{
    public class AllureEnvironmentUtil
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(AllureEnvironmentUtil));

        public void SetAllureEnvironment(Dictionary<string, string> environmentValuesSet, string customResultsPath)
        {
            try
            {
                var settings = new XmlWriterSettings
                {
                    OmitXmlDeclaration = true,
                    Indent = true
                };

                using (var writer = XmlWriter.Create(Path.Combine(customResultsPath, "environment.xml"), settings))
                {
                    writer.WriteStartElement("environment");

                    foreach (var (key, value) in environmentValuesSet)
                    {
                        writer.WriteStartElement("parameter");

                        writer.WriteStartElement("key");
                        writer.WriteString(key);
                        writer.WriteEndElement();

                        writer.WriteStartElement("value");
                        writer.WriteString(value);
                        writer.WriteEndElement();

                        writer.WriteEndElement();
                    }

                    writer.WriteEndElement();
                }

                log.Info("Allure environment data saved.");
            }
            catch (Exception ex)
            {
                log.Error("Exception...", ex);
            }
        }
    }
}
