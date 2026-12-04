// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.OutputGuard;
namespace Demo.Tests
{
    public static class QuickStartDemo
    {
        // Demo only, not part of the components.
        public static void StartDemo()
        {
            Console.WriteLine("=== Quick Start: inspect a model answer before it is shown or parsed ===\n");

            var guard = new OutputGuard(OutputGuardOptions.Default);

            Console.WriteLine("1. A clean answer passes unchanged");
            var result1 = guard.Evaluate("Your order shipped yesterday and arrives on Friday.");
            Console.WriteLine("   Decision: " + result1.Decision);
            Console.WriteLine("   Text:     " + result1.SanitizedText);
            foreach (OutputFinding f in result1.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("2. A social security number is masked by default");
            var result2 = guard.Evaluate("Your SSN is 123-45-6789.");
            Console.WriteLine("   Decision: " + result2.Decision);
            Console.WriteLine("   Text:     " + result2.SanitizedText);
            foreach (OutputFinding f in result2.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("3. A credit card number (fake test number) is masked by default");
            var result3 = guard.Evaluate("Card on file: 4111 1111 1111 1111.");
            Console.WriteLine("   Decision: " + result3.Decision);
            Console.WriteLine("   Text:     " + result3.SanitizedText);
            foreach (OutputFinding f in result3.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("4. A link to an unknown host is removed");
            var result4 = guard.Evaluate("See [the docs](https://evil.example.net/x) for details.");
            Console.WriteLine("   Decision: " + result4.Decision);
            Console.WriteLine("   Text:     " + result4.SanitizedText);
            foreach (OutputFinding f in result4.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("5. Active content such as a script tag is removed");
            var result5 = guard.Evaluate("Hello <script>alert(1)</script> there.");
            Console.WriteLine("   Decision: " + result5.Decision);
            Console.WriteLine("   Text:     " + result5.SanitizedText);
            foreach (OutputFinding f in result5.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("6. A secret key (fake) blocks the whole answer by default");
            var result6 = guard.Evaluate("Use this key: AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine("   Decision: " + result6.Decision);
            Console.WriteLine("   Text:     " + result6.SanitizedText);
            foreach (OutputFinding f in result6.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            // Read as: "if the answer is not blocked, show the cleaned text, otherwise show a fallback."
            Console.WriteLine("7. Using the result: show the cleaned text or a fallback message");
            var result7 = guard.Evaluate("Call me. SSN 123-45-6789.");
            Console.WriteLine(result7.IsAllowed ? "   Show: " + result7.SanitizedText : "   Show: Sorry, I cannot answer that.");
            Console.WriteLine("   Rule codes: " + string.Join(", ", result7.RuleCodes));
            Console.WriteLine();
        }
    }
}
