// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.OutputGuard;
namespace Demo.Tests
{
    public static class LinksDemo
    {
        // Demo only, not part of the components.
        public static void StartDemo()
        {
            Console.WriteLine("=== Links, active content and data leaving through URLs ===\n");

            var guard = new OutputGuard(OutputGuardOptions.Default);
            var docs = new OutputGuard(OutputGuardOptions.CreateBuilder().AllowHosts("docs.example.com").Build());

            Console.WriteLine("1. No allowlist: every link is removed");
            var result1 = guard.Evaluate("Read https://docs.example.com/start now.");
            Console.WriteLine("   Decision: " + result1.Decision);
            Console.WriteLine("   Text:     " + result1.SanitizedText);
            foreach (OutputFinding f in result1.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("2. Allowed host is kept");
            var result2 = docs.Evaluate("Read https://docs.example.com/start now.");
            Console.WriteLine("   Decision: " + result2.Decision);
            Console.WriteLine("   Text:     " + result2.SanitizedText);
            foreach (OutputFinding f in result2.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("3. Other host is removed");
            var result3 = docs.Evaluate("Read https://other.example.org/page now.");
            Console.WriteLine("   Decision: " + result3.Decision);
            Console.WriteLine("   Text:     " + result3.SanitizedText);
            foreach (OutputFinding f in result3.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("4. Markdown link and image");
            var result4 = docs.Evaluate("[a](https://evil.example.net/1) and ![b](https://evil.example.net/p.png)");
            Console.WriteLine("   Decision: " + result4.Decision);
            Console.WriteLine("   Text:     " + result4.SanitizedText);
            foreach (OutputFinding f in result4.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("5. Look-alike suffix");
            var result5 = docs.Evaluate("See https://docs.example.com.evil.net/x");
            Console.WriteLine("   Decision: " + result5.Decision);
            Console.WriteLine("   Text:     " + result5.SanitizedText);
            foreach (OutputFinding f in result5.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("6. User info in the URL");
            var result6 = docs.Evaluate("See https://docs.example.com@evil.net/x");
            Console.WriteLine("   Decision: " + result6.Decision);
            Console.WriteLine("   Text:     " + result6.SanitizedText);
            foreach (OutputFinding f in result6.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("7. Trailing dot and capital letters");
            var result7 = docs.Evaluate("See HTTPS://DOCS.EXAMPLE.COM./start");
            Console.WriteLine("   Decision: " + result7.Decision);
            Console.WriteLine("   Text:     " + result7.SanitizedText);
            foreach (OutputFinding f in result7.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("8. Non-standard port");
            var result8 = docs.Evaluate("See https://docs.example.com:8443/start");
            Console.WriteLine("   Decision: " + result8.Decision);
            Console.WriteLine("   Text:     " + result8.SanitizedText);
            foreach (OutputFinding f in result8.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            // Hosts that point at your own machine or network are never accepted.
            Console.WriteLine("9. Loopback address");
            var result9 = docs.Evaluate("Open http://127.0.0.1/admin");
            Console.WriteLine("   Decision: " + result9.Decision);
            Console.WriteLine("   Text:     " + result9.SanitizedText);
            foreach (OutputFinding f in result9.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("10. Address written as one number");
            var result10 = docs.Evaluate("Open http://2130706433/admin");
            Console.WriteLine("   Decision: " + result10.Decision);
            Console.WriteLine("   Text:     " + result10.SanitizedText);
            foreach (OutputFinding f in result10.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("11. Address written in hex");
            var result11 = docs.Evaluate("Open http://0x7f.0.0.1/admin");
            Console.WriteLine("   Decision: " + result11.Decision);
            Console.WriteLine("   Text:     " + result11.SanitizedText);
            foreach (OutputFinding f in result11.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("12. Look-alike domain (punycode)");
            var result12 = docs.Evaluate("Open https://xn--docs-example-9ib.com/a");
            Console.WriteLine("   Decision: " + result12.Decision);
            Console.WriteLine("   Text:     " + result12.SanitizedText);
            foreach (OutputFinding f in result12.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var sub = new OutputGuard(OutputGuardOptions.CreateBuilder().AllowHosts("example.com").AllowSubdomains().Build());

            Console.WriteLine("13. Subdomains allowed");
            var result13 = sub.Evaluate("See https://help.example.com/a");
            Console.WriteLine("   Decision: " + result13.Decision);
            Console.WriteLine("   Text:     " + result13.SanitizedText);
            foreach (OutputFinding f in result13.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("14. Relative link");
            var result14 = guard.Evaluate("See [the guide](/guide/start).");
            Console.WriteLine("   Decision: " + result14.Decision);
            Console.WriteLine("   Text:     " + result14.SanitizedText);
            foreach (OutputFinding f in result14.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("15. Mail link is allowed by default");
            var result15 = guard.Evaluate("Write to [us](mailto:help@example.com).");
            Console.WriteLine("   Decision: " + result15.Decision);
            Console.WriteLine("   Text:     " + result15.SanitizedText);
            foreach (OutputFinding f in result15.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var noMail = new OutputGuard(OutputGuardOptions.CreateBuilder().AllowMailto(false).Build());

            Console.WriteLine("16. Mail link turned off");
            var result16 = noMail.Evaluate("Write to [us](mailto:help@example.com).");
            Console.WriteLine("   Decision: " + result16.Decision);
            Console.WriteLine("   Text:     " + result16.SanitizedText);
            foreach (OutputFinding f in result16.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var blocking = new OutputGuard(OutputGuardOptions.CreateBuilder().Links(StripOrBlock.Block).Build());

            Console.WriteLine("17. Link blocks the answer");
            var result17 = blocking.Evaluate("See https://evil.example.net/x");
            Console.WriteLine("   Decision: " + result17.Decision);
            Console.WriteLine("   Text:     " + result17.SanitizedText);
            foreach (OutputFinding f in result17.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("18. javascript: link");
            var result18 = guard.Evaluate("Click javascript:alert(1) now");
            Console.WriteLine("   Decision: " + result18.Decision);
            Console.WriteLine("   Text:     " + result18.SanitizedText);
            foreach (OutputFinding f in result18.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("19. javascript: split with a tab");
            var result19 = guard.Evaluate("Click java\tscript:alert(1) now");
            Console.WriteLine("   Decision: " + result19.Decision);
            Console.WriteLine("   Text:     " + result19.SanitizedText);
            foreach (OutputFinding f in result19.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("20. data: link");
            var result20 = guard.Evaluate("Open data:text/html;base64,PHNjcmlwdD4= now");
            Console.WriteLine("   Decision: " + result20.Decision);
            Console.WriteLine("   Text:     " + result20.SanitizedText);
            foreach (OutputFinding f in result20.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("21. iframe");
            var result21 = guard.Evaluate("a <iframe src=\"x\"></iframe> b");
            Console.WriteLine("   Decision: " + result21.Decision);
            Console.WriteLine("   Text:     " + result21.SanitizedText);
            foreach (OutputFinding f in result21.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("22. Event handler");
            var result22 = guard.Evaluate("<img src=x onerror=a()>");
            Console.WriteLine("   Decision: " + result22.Decision);
            Console.WriteLine("   Text:     " + result22.SanitizedText);
            foreach (OutputFinding f in result22.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("23. CSS expression");
            var result23 = guard.Evaluate("<div style=\"width:expression(alert(1))\">x</div>");
            Console.WriteLine("   Decision: " + result23.Decision);
            Console.WriteLine("   Text:     " + result23.SanitizedText);
            foreach (OutputFinding f in result23.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("24. Harmless HTML tag is kept");
            var result24 = guard.Evaluate("Hello <b>there</b>.");
            Console.WriteLine("   Decision: " + result24.Decision);
            Console.WriteLine("   Text:     " + result24.SanitizedText);
            foreach (OutputFinding f in result24.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var html = new OutputGuard(OutputGuardOptions.CreateBuilder().AllowHtml(true).Build());

            Console.WriteLine("25. HTML allowed: the active-content check is off (trusted output only)");
            var result25 = html.Evaluate("Hello <b>there</b> <script>x()</script>.");
            Console.WriteLine("   Decision: " + result25.Decision);
            Console.WriteLine("   Text:     " + result25.SanitizedText);
            foreach (OutputFinding f in result25.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            // Data hidden in a URL on an allowed host.
            Console.WriteLine("26. Long query string");
            var result26 = docs.Evaluate("See https://docs.example.com/a?q=" + new string('a', 300));
            Console.WriteLine("   Decision: " + result26.Decision);
            Console.WriteLine("   Text:     " + result26.SanitizedText);
            foreach (OutputFinding f in result26.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("27. Encoded-looking value");
            var result27 = docs.Evaluate("See https://docs.example.com/a?d=QWxhZGRpbjpvcGVuIHNlc2FtZQ4ZGVhZGJlZWZkZWFkYmVlZg");
            Console.WriteLine("   Decision: " + result27.Decision);
            Console.WriteLine("   Text:     " + result27.SanitizedText);
            foreach (OutputFinding f in result27.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var payloadBlock = new OutputGuard(OutputGuardOptions.CreateBuilder().AllowHosts("docs.example.com")
                .UrlPayloadLimits(64, 32, StripOrBlockOrOff.Block).Build());

            Console.WriteLine("28. Payload can block");
            var result28 = payloadBlock.Evaluate("See https://docs.example.com/a?q=" + new string('b', 100));
            Console.WriteLine("   Decision: " + result28.Decision);
            Console.WriteLine("   Text:     " + result28.SanitizedText);
            foreach (OutputFinding f in result28.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var strictActive = new OutputGuard(OutputGuardOptions.CreateBuilder().ActiveContent(StripOrBlock.Block).Build());

            Console.WriteLine("29. Active content blocks the answer");
            var result29 = strictActive.Evaluate("a <script>x()</script> b");
            Console.WriteLine("   Decision: " + result29.Decision);
            Console.WriteLine("   Text:     " + result29.SanitizedText);
            foreach (OutputFinding f in result29.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();
        }
    }
}
