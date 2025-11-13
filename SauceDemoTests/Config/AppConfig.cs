using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SauceDemoTests.Config
{
    public class AppConfig
    {
        // Base URL for the app
        public const string BaseUrl = "https://www.saucedemo.com/";

        // Default credentials (if needed)
        public const string DefaultUsername = "standard_user";
        public const string ProblemUsername = "problem_user";
        public const string PerformanceGlUsername = "performance_glitch_user";

        public const string DefaultPassword = "secret_sauce";

        // Timeouts
        public static readonly TimeSpan DefaultWait = TimeSpan.FromSeconds(10);
    }
}
