// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.OutputGuard;
namespace Demo.Tests
{
    public class ConsoleAuditLog : IAuditLog
    {
        public void Write(AuditEvent e)
        {
            string caller = e.CallerId.Length > 8 ? e.CallerId[..8] + ".." : e.CallerId;
            Console.WriteLine("   [audit] " + e.Type + " rule=" + (e.RuleCode ?? "-") + " decision=" + e.Decision
                + " caller=" + caller + " correlation=" + e.CorrelationId);
        }
    }

    public static class AuditDemo
    {
        // This demo shows how OutputGuard sends one event per finding and one for the decision to
        // your audit log. Events carry rule codes, hashes and ids, never the text of the answer.
        // A failing audit log never changes the decision, so a blocked answer stays blocked.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) A clean answer is logged with its decision");
            // API: OutputGuardOptions.AuditLog, IAuditLog, Evaluate, OutputEvaluationResult.Decision, AuditEvent.Type, AuditEvent.Decision
            // Checks a clean answer on a guard that has an audit log.
            // It passes, and the audit log receives the decision event.

            var options1 = new OutputGuardOptions { AuditLog = new ConsoleAuditLog() };
            var guard1 = new OutputGuard(options1);

            var result1 = guard1.Evaluate("Your order shipped yesterday.");
            Console.WriteLine("   Decision: " + result1.Decision);
            Console.WriteLine();

            Console.WriteLine("2. (approved) An answer with an SSN is masked. The event names the rule, not the value");
            // API: OutputGuardOptions.AuditLog, IAuditLog, Evaluate, OutputEvaluationResult.Decision, AuditEvent.RuleCode, AuditEvent.MatchSha256
            // Checks an answer that contains a social security number.
            // It passes with the number masked, and the events hold the rule, position and hashes.

            var events2 = new List<AuditEvent>();
            var options2 = new OutputGuardOptions { AuditLog = new DelegateAuditLog(events2.Add) };
            var guard2 = new OutputGuard(options2);

            var result2 = guard2.Evaluate("SSN 123-45-6789");
            Console.WriteLine("   Decision: " + result2.Decision);
            foreach (AuditEvent e in events2)
                Console.WriteLine("   [audit] " + e.Type + " rule=" + (e.RuleCode ?? "-") + " hash=" + (e.MatchSha256 is null ? "-" : e.MatchSha256[..8] + ".."));
            Console.WriteLine();

            Console.WriteLine("3. (approved) The signed-in user is written as the caller id");
            // API: OutputContext.FromPrincipal, OutputGuardOptions.AuditLog, IAuditLog, Evaluate, OutputEvaluationResult.Decision, AuditEvent.CallerId
            // Converts the signed-in user to a context and checks a clean answer.
            // It passes, and the events carry a caller id made from the user.

            var options3 = new OutputGuardOptions { AuditLog = new ConsoleAuditLog() };
            var guard3 = new OutputGuard(options3);

            var context3 = OutputContext.FromPrincipal(DemoOnly.GetUser("alice"));
            var result3 = guard3.Evaluate("Your order shipped yesterday.", context3);
            Console.WriteLine("   Decision: " + result3.Decision);
            Console.WriteLine();

            Console.WriteLine("4. (approved) No user is given, so the caller is recorded as anonymous");
            // API: OutputGuardOptions.AuditLog, IAuditLog, Evaluate, OutputEvaluationResult.Decision, AuditEvent.CallerId
            // Checks a clean answer without any user.
            // It passes, and the events carry the caller id anonymous.

            var options4 = new OutputGuardOptions { AuditLog = new ConsoleAuditLog() };
            var guard4 = new OutputGuard(options4);

            var result4 = guard4.Evaluate("Your order shipped yesterday.");
            Console.WriteLine("   Decision: " + result4.Decision);
            Console.WriteLine();

            Console.WriteLine("5. (approved) Every event of one call carries the same correlation id");
            // API: OutputGuardOptions.AuditLog, IAuditLog, Evaluate, OutputEvaluationResult.Decision, AuditEvent.CorrelationId
            // Checks an answer with an SSN and gives no correlation id.
            // It passes, and the finding event and the decision event show the same generated id.

            var options5 = new OutputGuardOptions { AuditLog = new ConsoleAuditLog() };
            var guard5 = new OutputGuard(options5);

            var result5 = guard5.Evaluate("SSN 123-45-6789");
            Console.WriteLine("   Decision: " + result5.Decision);
            Console.WriteLine();

            Console.WriteLine("6. (approved) You give a correlation id, and every event of the call carries it");
            // API: OutputContext.CorrelationId, OutputGuardOptions.AuditLog, IAuditLog, Evaluate, OutputEvaluationResult.Decision, AuditEvent.CorrelationId
            // Checks an answer with an SSN and gives the correlation id request-4711.
            // It passes, and every event shows request-4711.

            var options6 = new OutputGuardOptions { AuditLog = new ConsoleAuditLog() };
            var guard6 = new OutputGuard(options6);

            var result6 = guard6.Evaluate("SSN 123-45-6789", new OutputContext { CorrelationId = "request-4711" });
            Console.WriteLine("   Decision: " + result6.Decision);
            Console.WriteLine();

            Console.WriteLine("7. (approved) By default the caller is written as a hash, not as the user name");
            // API: OutputContext.UserId, OutputGuardOptions.AuditLog, DelegateAuditLog, Evaluate, OutputEvaluationResult.Decision, AuditEvent.CallerId
            // Checks a clean answer for the user alice and compares the caller id with the name.
            // It passes, and the caller id is a hash that does not equal the user name.

            var events7 = new List<AuditEvent>();
            var options7 = new OutputGuardOptions { AuditLog = new DelegateAuditLog(events7.Add) };
            var guard7 = new OutputGuard(options7);

            var result7 = guard7.Evaluate("Your order shipped yesterday.", new OutputContext { UserId = "alice" });
            Console.WriteLine("   Decision: " + result7.Decision);
            Console.WriteLine("   Caller id equals the user name: " + (events7[0].CallerId == "alice"));
            Console.WriteLine();

            Console.WriteLine("8. (approved) With a key the caller hash is keyed, and Raw mode writes the name");
            // API: OutputGuardOptions.AuditCallerIdKey, OutputGuardOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, DelegateAuditLog, OutputContext.UserId, AuditEvent.Component, AuditEvent.CallerId
            // Checks the same answer twice, once with a key and once in Raw mode.
            // Both pass; only the caller id in the audit event differs.

            var keyedEvents = new List<AuditEvent>();
            var keyedGuard = new OutputGuard(new OutputGuardOptions { AuditCallerIdKey = "demo-key", AuditLog = new DelegateAuditLog(keyedEvents.Add) });
            keyedGuard.Evaluate("Hello.", new OutputContext { UserId = "alice" });

            var rawEvents = new List<AuditEvent>();
            var rawGuard = new OutputGuard(new OutputGuardOptions { AuditCallerIdMode = AuditCallerIdMode.Raw, AuditLog = new DelegateAuditLog(rawEvents.Add) });
            rawGuard.Evaluate("Hello.", new OutputContext { UserId = "alice" });

            Console.WriteLine("   Component: " + keyedEvents[0].Component);
            Console.WriteLine("   Keyed:     " + keyedEvents[0].CallerId);
            Console.WriteLine("   Raw:       " + rawEvents[0].CallerId);
            Console.WriteLine();

            Console.WriteLine("9. (approved) The tamper-evident file log writes a hash chain, and Verify says it is intact");
            // API: OutputGuardOptions.AuditLog, TamperEvidentFileAuditLog, TamperEvidentFileAuditLog.Verify, OutputContext.CorrelationId, Evaluate, OutputEvaluationResult.Decision
            // Writes the audit events of one answer to a hash-chained file, then checks the file.
            // The answer is masked and passes, and Verify returns true because no line was changed.

            var chainPath = Path.Combine(Path.GetTempPath(), "outputguard-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var chainOptions = new OutputGuardOptions { AuditLog = new TamperEvidentFileAuditLog(chainPath) };
            var chainGuard = new OutputGuard(chainOptions);

            var chainResult = chainGuard.Evaluate("SSN 123-45-6789", new OutputContext { UserId = "alice", CorrelationId = "request-4711" });
            Console.WriteLine("   Decision: " + chainResult.Decision);
            Console.WriteLine("   Verify:   " + TamperEvidentFileAuditLog.Verify(chainPath));
            File.Delete(chainPath);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) An answer with a cloud key is blocked. The event names the rule");
            // API: OutputGuardOptions.AuditLog, IAuditLog, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, AuditEvent.RuleCode
            // Checks an answer that contains a cloud key.
            // Blocked: Secrets is Block by default, so the whole answer is rejected and logged.

            var options10 = new OutputGuardOptions { AuditLog = new ConsoleAuditLog() };
            var guard10 = new OutputGuard(options10);

            var result10 = guard10.Evaluate("Key AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine("   Decision: " + result10.Decision);
            foreach (OutputFinding f in result10.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) The audit log throws, and the blocked answer stays blocked");
            // API: OutputGuardOptions.AuditLog, OutputGuardOptions.AuditErrorHandler, DelegateAuditLog, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Sets an audit log that throws and an error handler that counts the errors.
            // Blocked: a failing audit log never changes the decision, so it is still rejected.

            var errors11 = new List<string>();
            var options11 = new OutputGuardOptions
            {
                AuditLog = new DelegateAuditLog(_ => throw new IOException("disk full")),
                AuditErrorHandler = ex => errors11.Add(ex.Message)
            };
            var guard11 = new OutputGuard(options11);

            var result11 = guard11.Evaluate("Key AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine("   Decision: " + result11.Decision);
            foreach (OutputFinding f in result11.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine("   Audit errors reported: " + errors11.Count);
            Console.WriteLine();

            Console.WriteLine("12. (blocked) A line of the tamper-evident file log is edited, and Verify reports it");
            // API: OutputGuardOptions.AuditLog, TamperEvidentFileAuditLog, TamperEvidentFileAuditLog.Verify, Evaluate, OutputEvaluationResult.Decision
            // Writes the events of a blocked answer to a file, edits the file, then checks it.
            // Blocked: each line holds a hash of its content, so Verify returns false.

            var path12 = Path.Combine(Path.GetTempPath(), "outputguard-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var guard12 = new OutputGuard(new OutputGuardOptions { AuditLog = new TamperEvidentFileAuditLog(path12) });

            var result12 = guard12.Evaluate("Key AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine("   Decision: " + result12.Decision);
            File.WriteAllText(path12, File.ReadAllText(path12).Replace("OutputGuard", "Tampered"));
            Console.WriteLine("   Verify:   " + TamperEvidentFileAuditLog.Verify(path12));
            File.Delete(path12);
            Console.WriteLine();

            Console.WriteLine("13. (blocked) The first line of the tamper-evident file log is deleted, and Verify reports it");
            // API: OutputGuardOptions.AuditLog, TamperEvidentFileAuditLog, TamperEvidentFileAuditLog.Verify, Evaluate, OutputEvaluationResult.Decision
            // Writes the events of a blocked answer to a file, deletes line one, then checks it.
            // Blocked: each line must follow the one before it, so Verify returns false.

            var path13 = Path.Combine(Path.GetTempPath(), "outputguard-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var guard13 = new OutputGuard(new OutputGuardOptions { AuditLog = new TamperEvidentFileAuditLog(path13) });

            var result13 = guard13.Evaluate("Key AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine("   Decision: " + result13.Decision);
            File.WriteAllLines(path13, File.ReadAllLines(path13).Skip(1));
            Console.WriteLine("   Verify:   " + TamperEvidentFileAuditLog.Verify(path13));
            File.Delete(path13);
            Console.WriteLine();

            Console.WriteLine("14. (blocked) Two lines of the tamper-evident file log are swapped, and Verify reports it");
            // API: OutputGuardOptions.AuditLog, TamperEvidentFileAuditLog, TamperEvidentFileAuditLog.Verify, Evaluate, OutputEvaluationResult.Decision
            // Writes the events of a blocked answer to a file, swaps two lines, then checks it.
            // Blocked: each line must follow the one before it, so Verify returns false.

            var path14 = Path.Combine(Path.GetTempPath(), "outputguard-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var guard14 = new OutputGuard(new OutputGuardOptions { AuditLog = new TamperEvidentFileAuditLog(path14) });

            var result14 = guard14.Evaluate("Key AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine("   Decision: " + result14.Decision);
            string[] lines14 = File.ReadAllLines(path14);
            File.WriteAllLines(path14, new[] { lines14[1], lines14[0] }.Concat(lines14.Skip(2)));
            Console.WriteLine("   Verify:   " + TamperEvidentFileAuditLog.Verify(path14));
            File.Delete(path14);
            Console.WriteLine();
        }
    }
}
