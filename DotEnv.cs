namespace ChatterinoNightlyUpdateChecker
{
    using System;
    using System.IO;

    public static class DotEnv
    {
        public static void Load(string filePath)
        {
            if (!File.Exists(filePath))
                return;

            foreach (var line in File.ReadAllLines(filePath))
            {
                // Only split on the first '=' because values may contain it as well (e.g. URL query strings)
                var parts = line.Split('=', 2);

                if (parts.Length != 2 || parts[0].Length == 0 || parts[1].Length == 0)
                    continue;

                Environment.SetEnvironmentVariable(parts[0], parts[1]);
            }
        }
    }
}
