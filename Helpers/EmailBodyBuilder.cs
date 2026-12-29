namespace SurveyBasket.Helpers
{
    public static class EmailBodyBuilder
    {
        public static String GenerateEmailBody(string template, Dictionary<string, string> templateModels)
        {
            var templatePath = $"{Directory.GetCurrentDirectory()}/Templates/{template}.html";
            var streamrReader = new StreamReader(templatePath);
            var body = streamrReader.ReadToEnd();
            streamrReader.Close();
            foreach (var item in templateModels)
                body = body.Replace(item.Key, item.Value);
            return body;
        }
    }
}
