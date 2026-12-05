using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Application.Services
{
    public static class EmailTemplateHelper
    {
        public static string GetTemplate(string templatePath, Dictionary<string, string> placeholders)
        {

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException($"Email template not found at path: {templatePath}");
            }
            string body;

            using (var reader = new StreamReader(templatePath))
            {
                body = reader.ReadToEnd();
            }
            foreach (var placeholder in placeholders)
            {
                body = body.Replace("{{" + placeholder.Key + "}}", placeholder.Value);
            }

            return body;
        }
    }
}
