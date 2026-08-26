namespace ButtaLoveMVC.Data
{
    public static class DotEnv
    {
        public static void Load(string filePath)
        {
            if (!File.Exists(filePath)) return;

            foreach (var line in File.ReadAllLines(filePath))
            {
                // Use 2 as the limit so it only splits at the FIRST '='
                var parts = line.Split('=', 2);

                if (parts.Length != 2) continue;

                var key = parts[0].Trim();
                var value = parts[1].Trim().Trim('"'); // Remove surrounding quotes if present

                Environment.SetEnvironmentVariable(key, value);
            }
        }

    }
}