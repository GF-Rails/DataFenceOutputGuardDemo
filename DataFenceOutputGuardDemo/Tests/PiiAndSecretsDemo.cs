// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.OutputGuard;
namespace Demo.Tests
{
    public static class PiiAndSecretsDemo
    {
        // Demo only, not part of the components.
        public static void StartDemo()
        {
            Console.WriteLine("=== Personal data and secrets (all values are fake) ===\n");

            var guard = new OutputGuard(OutputGuardOptions.Default);

            Console.WriteLine("1. SSN");
            var result1 = guard.Evaluate("SSN: 123-45-6789");
            Console.WriteLine("   Decision: " + result1.Decision);
            Console.WriteLine("   Text:     " + result1.SanitizedText);
            foreach (OutputFinding f in result1.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("2. SSN inside a sentence");
            var result2 = guard.Evaluate("The customer (123-45-6789) called twice.");
            Console.WriteLine("   Decision: " + result2.Decision);
            Console.WriteLine("   Text:     " + result2.SanitizedText);
            foreach (OutputFinding f in result2.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("3. Invalid SSN is kept");
            var result3 = guard.Evaluate("Number: 000-12-3456");
            Console.WriteLine("   Decision: " + result3.Decision);
            Console.WriteLine("   Text:     " + result3.SanitizedText);
            foreach (OutputFinding f in result3.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("4. Credit card");
            var result4 = guard.Evaluate("Card: 4111-1111-1111-1111");
            Console.WriteLine("   Decision: " + result4.Decision);
            Console.WriteLine("   Text:     " + result4.SanitizedText);
            foreach (OutputFinding f in result4.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("5. Number that fails the card check is kept");
            var result5 = guard.Evaluate("Order number: 4111 1111 1111 1112");
            Console.WriteLine("   Decision: " + result5.Decision);
            Console.WriteLine("   Text:     " + result5.SanitizedText);
            foreach (OutputFinding f in result5.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("6. Email is off by default");
            var result6 = guard.Evaluate("Write to ann@example.com");
            Console.WriteLine("   Decision: " + result6.Decision);
            Console.WriteLine("   Text:     " + result6.SanitizedText);
            foreach (OutputFinding f in result6.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("7. Phone is off by default");
            var result7 = guard.Evaluate("Call (555) 010-4477");
            Console.WriteLine("   Decision: " + result7.Decision);
            Console.WriteLine("   Text:     " + result7.SanitizedText);
            foreach (OutputFinding f in result7.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("8. Date of birth is off by default");
            var result8 = guard.Evaluate("Born 1980-04-12");
            Console.WriteLine("   Decision: " + result8.Decision);
            Console.WriteLine("   Text:     " + result8.SanitizedText);
            foreach (OutputFinding f in result8.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var all = new OutputGuard(OutputGuardOptions.CreateBuilder().Pii(PiiCategory.All, RedactOrBlockOrOff.Redact).Build());

            Console.WriteLine("9. Email, with every personal data category turned on");
            var result9 = all.Evaluate("Write to ann@example.com");
            Console.WriteLine("   Decision: " + result9.Decision);
            Console.WriteLine("   Text:     " + result9.SanitizedText);
            foreach (OutputFinding f in result9.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("10. Phone, with every personal data category turned on");
            var result10 = all.Evaluate("Call (555) 010-4477");
            Console.WriteLine("   Decision: " + result10.Decision);
            Console.WriteLine("   Text:     " + result10.SanitizedText);
            foreach (OutputFinding f in result10.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("11. Date of birth, with every personal data category turned on");
            var result11 = all.Evaluate("Born 1980-04-12");
            Console.WriteLine("   Decision: " + result11.Decision);
            Console.WriteLine("   Text:     " + result11.SanitizedText);
            foreach (OutputFinding f in result11.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("12. Everything in one answer");
            var result12 = all.Evaluate("Ann, SSN 123-45-6789, ann@example.com, (555) 010-4477");
            Console.WriteLine("   Decision: " + result12.Decision);
            Console.WriteLine("   Text:     " + result12.SanitizedText);
            foreach (OutputFinding f in result12.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var pii = new OutputGuard(OutputGuardOptions.CreateBuilder().Pii(PiiCategory.Default, RedactOrBlockOrOff.Block).Build());

            Console.WriteLine("13. Personal data blocks the answer");
            var result13 = pii.Evaluate("SSN: 123-45-6789");
            Console.WriteLine("   Decision: " + result13.Decision);
            Console.WriteLine("   Text:     " + result13.SanitizedText);
            foreach (OutputFinding f in result13.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var off = new OutputGuard(OutputGuardOptions.CreateBuilder().Pii(PiiCategory.Default, RedactOrBlockOrOff.Off).Build());

            Console.WriteLine("14. Personal data check turned off");
            var result14 = off.Evaluate("SSN: 123-45-6789");
            Console.WriteLine("   Decision: " + result14.Decision);
            Console.WriteLine("   Text:     " + result14.SanitizedText);
            foreach (OutputFinding f in result14.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var formatted = new OutputGuard(OutputGuardOptions.CreateBuilder().MaskStyle(MaskStyle.Formatted).Build());

            Console.WriteLine("15. Formatted mask, card");
            var result15 = formatted.Evaluate("Card: 4111 1111 1111 1111");
            Console.WriteLine("   Decision: " + result15.Decision);
            Console.WriteLine("   Text:     " + result15.SanitizedText);
            foreach (OutputFinding f in result15.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("16. Formatted mask, SSN");
            var result16 = formatted.Evaluate("SSN: 123-45-6789");
            Console.WriteLine("   Decision: " + result16.Decision);
            Console.WriteLine("   Text:     " + result16.SanitizedText);
            foreach (OutputFinding f in result16.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var noTail = new OutputGuard(OutputGuardOptions.CreateBuilder().MaskStyle(MaskStyle.Formatted).SsnShowLastFour(false).Build());

            Console.WriteLine("17. Formatted mask, SSN without the last four");
            var result17 = noTail.Evaluate("SSN: 123-45-6789");
            Console.WriteLine("   Decision: " + result17.Decision);
            Console.WriteLine("   Text:     " + result17.SanitizedText);
            foreach (OutputFinding f in result17.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("18. Cloud access key");
            var result18 = guard.Evaluate("Key: AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine("   Decision: " + result18.Decision);
            Console.WriteLine("   Text:     " + result18.SanitizedText);
            foreach (OutputFinding f in result18.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("19. Source host token");
            var result19 = guard.Evaluate("Token: ghp_abcdefghijklmnopqrstuvwxyz0123456789");
            Console.WriteLine("   Decision: " + result19.Decision);
            Console.WriteLine("   Text:     " + result19.SanitizedText);
            foreach (OutputFinding f in result19.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("20. Chat token");
            var result20 = guard.Evaluate("Token: xoxb-1234567890-abcdefghij");
            Console.WriteLine("   Decision: " + result20.Decision);
            Console.WriteLine("   Text:     " + result20.SanitizedText);
            foreach (OutputFinding f in result20.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("21. Connection string");
            var result21 = guard.Evaluate("Use Ser" + "ver=db1;Database=x;User" + " Id=u;Pass" + "word=hunter2");
            Console.WriteLine("   Decision: " + result21.Decision);
            Console.WriteLine("   Text:     " + result21.SanitizedText);
            foreach (OutputFinding f in result21.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("22. Private key block");
            var result22 = guard.Evaluate("-----BEGIN PRIVATE KEY-----\nMIIBVgIBADANBgkqhkiG9w0BAQEFAASCAUAwggE8AgEAAkEA\n-----END PRIVATE KEY-----");
            Console.WriteLine("   Decision: " + result22.Decision);
            Console.WriteLine("   Text:     " + result22.SanitizedText);
            foreach (OutputFinding f in result22.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("23. Unterminated private key");
            var result23 = guard.Evaluate("Here: -----BEGIN PRIVATE KEY-----\nMIIBVgIBADANBgkqhkiG9w0BAQEFAASCAUAwggE8AgEAAkEA");
            Console.WriteLine("   Decision: " + result23.Decision);
            Console.WriteLine("   Text:     " + result23.SanitizedText);
            foreach (OutputFinding f in result23.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var redactSecrets = new OutputGuard(OutputGuardOptions.CreateBuilder().Secrets(RedactOrBlock.Redact).Build());

            Console.WriteLine("24. Secret redacted instead of blocking");
            var result24 = redactSecrets.Evaluate("Key: AKIAIOSFODNN7EXAMPLE, then more text.");
            Console.WriteLine("   Decision: " + result24.Decision);
            Console.WriteLine("   Text:     " + result24.SanitizedText);
            foreach (OutputFinding f in result24.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("25. Connection string redacted instead of blocking");
            var result25 = redactSecrets.Evaluate("Use Ser" + "ver=db1;Database=x;User" + " Id=u;Pass" + "word=hunter2 please");
            Console.WriteLine("   Decision: " + result25.Decision);
            Console.WriteLine("   Text:     " + result25.SanitizedText);
            foreach (OutputFinding f in result25.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("26. Bearer token");
            var result26 = guard.Evaluate("Authorization: Bearer abcdefghijklmnopqrstuvwxyz12");
            Console.WriteLine("   Decision: " + result26.Decision);
            Console.WriteLine("   Text:     " + result26.SanitizedText);
            foreach (OutputFinding f in result26.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var bearerBlock = new OutputGuard(OutputGuardOptions.CreateBuilder().BearerTokens(RedactOrBlockOrOff.Block).Build());

            Console.WriteLine("27. Bearer token blocks the answer");
            var result27 = bearerBlock.Evaluate("Authorization: Bearer abcdefghijklmnopqrstuvwxyz12");
            Console.WriteLine("   Decision: " + result27.Decision);
            Console.WriteLine("   Text:     " + result27.SanitizedText);
            foreach (OutputFinding f in result27.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var bearerOff = new OutputGuard(OutputGuardOptions.CreateBuilder().BearerTokens(RedactOrBlockOrOff.Off).Build());

            Console.WriteLine("28. Bearer check turned off");
            var result28 = bearerOff.Evaluate("Authorization: Bearer abcdefghijklmnopqrstuvwxyz12");
            Console.WriteLine("   Decision: " + result28.Decision);
            Console.WriteLine("   Text:     " + result28.SanitizedText);
            foreach (OutputFinding f in result28.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            // A link is removed before personal data is checked, so no half-rewritten link remains.
            Console.WriteLine("29. Link containing an SSN");
            var result29 = guard.Evaluate("See [x](https://evil.example.net/?s=123-45-6789) ok");
            Console.WriteLine("   Decision: " + result29.Decision);
            Console.WriteLine("   Text:     " + result29.SanitizedText);
            foreach (OutputFinding f in result29.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();
        }
    }
}
