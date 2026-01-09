using PAP.Web.Models.RedCap;

namespace PAP.Web.Helper
{
    public static class RedCapHelper
    {
        public static List<string> ToPropertiesJsonArray()
        {
            var liste = new List<string>();

            // Nutze Reflection, um alle Properties dynamisch zu lesen
            var properties = typeof(ProjectRecord).GetProperties();
            foreach (var prop in properties)
            {
                liste.Add(prop.Name);
            }

            return liste;
        }
    }
}