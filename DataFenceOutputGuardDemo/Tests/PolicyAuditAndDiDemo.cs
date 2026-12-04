// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.OutputGuard;
using DataFence.OutputGuard.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
namespace Demo.Tests
{
    public static class PolicyAuditAndDiDemo
    {
        // Demo only, not part of the components.
        public static void StartDemo()
        {
            Console.WriteLine("=== Your own policy, audit log and dependency injection ===\n");

            // A policy runs last, on the cleaned text.
            // Read as: "if the answer mentions the word 'internal', block it."
            var block = new OutputGuard(OutputGuardOptions.CreateBuilder()
                .WithPolicy(ctx => ctx.Text.Contains("internal", StringComparison.OrdinalIgnoreCase)
                    ? PolicyDecision.Block("Internal wording")
                    : PolicyDecision.Allow())
                .Build());

            Console.WriteLine("1. Policy allows");
            var result1 = block.Evaluate("This is a public note.");
            Console.WriteLine("   Decision: " + result1.Decision);
            Console.WriteLine("   Text:     " + result1.SanitizedText);
            foreach (OutputFinding f in result1.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("2. Policy blocks");
            var result2 = block.Evaluate("This is an internal memo.");
            Console.WriteLine("   Decision: " + result2.Decision);
            Console.WriteLine("   Text:     " + result2.SanitizedText);
            foreach (OutputFinding f in result2.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            // Read as: "replace the word 'foo' with 'bar'."
            var replace = new OutputGuard(OutputGuardOptions.CreateBuilder()
                .WithPolicy(ctx => ctx.Text.Contains("foo")
                    ? PolicyDecision.Redact(ctx.Text.Replace("foo", "bar"), "Wording")
                    : PolicyDecision.Allow())
                .Build());

            Console.WriteLine("3. Policy replaces text");
            var result3 = replace.Evaluate("The foo is ready.");
            Console.WriteLine("   Decision: " + result3.Decision);
            Console.WriteLine("   Text:     " + result3.SanitizedText);
            foreach (OutputFinding f in result3.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            // The policy sees who asked and what was found so far.
            // Read as: "block everything for the user 'guest' that already had a finding."
            var context = new OutputGuard(OutputGuardOptions.CreateBuilder()
                .WithPolicy(ctx => ctx.UserId == "guest" && ctx.Findings.Count > 0
                    ? PolicyDecision.Block("Guests may not receive redacted answers")
                    : PolicyDecision.Allow())
                .Build());

            Console.WriteLine("4. Guest, clean answer");
            var result4 = context.Evaluate("Hello.", new OutputContext { UserId = "guest" });
            Console.WriteLine("   Decision: " + result4.Decision);
            Console.WriteLine("   Text:     " + result4.SanitizedText);
            foreach (OutputFinding f in result4.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("5. Guest, answer with a finding");
            var result5 = context.Evaluate("SSN 123-45-6789", new OutputContext { UserId = "guest" });
            Console.WriteLine("   Decision: " + result5.Decision);
            Console.WriteLine("   Text:     " + result5.SanitizedText);
            foreach (OutputFinding f in result5.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("6. Policy does not run after a block");
            var result6 = block.Evaluate("Key AKIAIOSFODNN7EXAMPLE is internal");
            Console.WriteLine("   Decision: " + result6.Decision);
            Console.WriteLine("   Text:     " + result6.SanitizedText);
            foreach (OutputFinding f in result6.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            // A slow or failing policy blocks the answer (fails closed).
            var slow = new OutputGuard(OutputGuardOptions.CreateBuilder()
                .WithPolicyTimeout(TimeSpan.FromMilliseconds(100))
                .WithPolicy(ctx => { Thread.Sleep(1000); return PolicyDecision.Allow(); })
                .Build());

            Console.WriteLine("7. Policy too slow");
            var result7 = slow.Evaluate("Hello.");
            Console.WriteLine("   Decision: " + result7.Decision);
            Console.WriteLine("   Text:     " + result7.SanitizedText);
            foreach (OutputFinding f in result7.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            var broken = new OutputGuard(OutputGuardOptions.CreateBuilder()
                .WithPolicy(ctx => throw new InvalidOperationException("boom"))
                .Build());

            Console.WriteLine("8. Policy throws");
            var result8 = broken.Evaluate("Hello.");
            Console.WriteLine("   Decision: " + result8.Decision);
            Console.WriteLine("   Text:     " + result8.SanitizedText);
            foreach (OutputFinding f in result8.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            // Audit events never carry the matched text.
            var events = new List<OutputAuditEvent>();
            var audited = new OutputGuard(OutputGuardOptions.CreateBuilder()
                .WithAuditLog(new DelegateOutputAuditLog(events.Add))
                .Build());

            Console.WriteLine("9. Audited answer");
            var result9 = audited.Evaluate("SSN 123-45-6789", new OutputContext { UserId = "ann", CorrelationId = "demo-1" });
            Console.WriteLine("   Decision: " + result9.Decision);
            Console.WriteLine("   Text:     " + result9.SanitizedText);
            foreach (OutputFinding f in result9.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("10. The audit events of the previous example");
            foreach (OutputAuditEvent e in events)
                Console.WriteLine("   " + e.Kind + " " + e.RuleCode + " " + e.Decision + " user=" + e.UserIdHash?[..8] + " hash=" + e.MatchSha256?[..8]);
            Console.WriteLine();

            // A failing audit log never changes the decision.
            var errors = new List<string>();
            var failingAudit = new OutputGuard(OutputGuardOptions.CreateBuilder()
                .WithAuditLog(new DelegateOutputAuditLog(_ => throw new IOException("disk full")))
                .OnAuditError(ex => errors.Add(ex.Message))
                .Build());

            Console.WriteLine("11. Audit log fails");
            var result11 = failingAudit.Evaluate("SSN 123-45-6789");
            Console.WriteLine("   Decision: " + result11.Decision);
            Console.WriteLine("   Text:     " + result11.SanitizedText);
            foreach (OutputFinding f in result11.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine("   Audit errors reported: " + errors.Count);
            Console.WriteLine();

            var services = new ServiceCollection();
            services.AddOutputGuard(b => b.AllowHosts("docs.example.com"));
            using ServiceProvider provider = services.BuildServiceProvider();
            var injected = provider.GetRequiredService<OutputGuard>();

            Console.WriteLine("12. Guard from dependency injection");
            var result12 = injected.Evaluate("See https://docs.example.com/a and https://evil.example.net/b");
            Console.WriteLine("   Decision: " + result12.Decision);
            Console.WriteLine("   Text:     " + result12.SanitizedText);
            foreach (OutputFinding f in result12.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("13. One shared instance");
            Console.WriteLine("   Same instance: " + ReferenceEquals(injected, provider.GetRequiredService<OutputGuard>()));
            Console.WriteLine();

            // The async version is for web servers.
            Console.WriteLine("14. Async version for web servers");
            var result14 = injected.EvaluateAsync("SSN 123-45-6789").GetAwaiter().GetResult();
            Console.WriteLine("   Decision: " + result14.Decision);
            Console.WriteLine("   Text:     " + result14.SanitizedText);
            foreach (OutputFinding f in result14.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();
        }
    }
}
