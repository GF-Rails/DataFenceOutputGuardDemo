// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.OutputGuard;
namespace Demo.Tests
{
    public static class JsonDemo
    {
        // Demo only, not part of the components.
        public static void StartDemo()
        {
            Console.WriteLine("=== JSON answers: parsed strictly, checked, then turned into your C# object ===\n");

            var guard = new OutputGuard(OutputGuardOptions.Default);

            Console.WriteLine("1. Valid JSON");
            var result1 = guard.EvaluateJson<Ticket>("{\"title\":\"Printer jam\",\"priority\":2}");
            Console.WriteLine("   Decision: " + result1.Decision);
            Console.WriteLine("   Text:     " + result1.SanitizedText);
            foreach (OutputFinding f in result1.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine("   Value.Title: " + result1.Value?.Title);
            Console.WriteLine();

            Console.WriteLine("2. JSON inside a code fence");
            var result2 = guard.EvaluateJson<Ticket>("```json\n{\"title\":\"Printer jam\",\"priority\":2}\n```");
            Console.WriteLine("   Decision: " + result2.Decision);
            Console.WriteLine("   Text:     " + result2.SanitizedText);
            foreach (OutputFinding f in result2.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("3. Code fence without a language");
            var result3 = guard.EvaluateJson<Ticket>("```\n{\"title\":\"Printer jam\",\"priority\":2}\n```");
            Console.WriteLine("   Decision: " + result3.Decision);
            Console.WriteLine("   Text:     " + result3.SanitizedText);
            foreach (OutputFinding f in result3.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("4. Text before the JSON");
            var result4 = guard.EvaluateJson<Ticket>("Here you go: {\"title\":\"x\",\"priority\":1}");
            Console.WriteLine("   Decision: " + result4.Decision);
            Console.WriteLine("   Text:     " + result4.SanitizedText);
            foreach (OutputFinding f in result4.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("5. Two code fences are not valid JSON");
            var result5 = guard.EvaluateJson<Ticket>("```json\n{\"priority\":1}\n```\n```json\n{\"priority\":2}\n```");
            Console.WriteLine("   Decision: " + result5.Decision);
            Console.WriteLine("   Text:     " + result5.SanitizedText);
            foreach (OutputFinding f in result5.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("6. Empty answer");
            var result6 = guard.EvaluateJson<Ticket>("   ");
            Console.WriteLine("   Decision: " + result6.Decision);
            Console.WriteLine("   Text:     " + result6.SanitizedText);
            foreach (OutputFinding f in result6.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("7. Plain number");
            var result7 = guard.EvaluateJson<Ticket>("42");
            Console.WriteLine("   Decision: " + result7.Decision);
            Console.WriteLine("   Text:     " + result7.SanitizedText);
            foreach (OutputFinding f in result7.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("8. Trailing comma");
            var result8 = guard.EvaluateJson<Ticket>("{\"title\":\"x\",\"priority\":1,}");
            Console.WriteLine("   Decision: " + result8.Decision);
            Console.WriteLine("   Text:     " + result8.SanitizedText);
            foreach (OutputFinding f in result8.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("9. Comment");
            var result9 = guard.EvaluateJson<Ticket>("{\"title\":\"x\", /* note */ \"priority\":1}");
            Console.WriteLine("   Decision: " + result9.Decision);
            Console.WriteLine("   Text:     " + result9.SanitizedText);
            foreach (OutputFinding f in result9.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("10. Broken JSON");
            var result10 = guard.EvaluateJson<Ticket>("{\"title\":\"x\"");
            Console.WriteLine("   Decision: " + result10.Decision);
            Console.WriteLine("   Text:     " + result10.SanitizedText);
            foreach (OutputFinding f in result10.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("11. Duplicate key");
            var result11 = guard.EvaluateJson<Ticket>("{\"priority\":1,\"priority\":5}");
            Console.WriteLine("   Decision: " + result11.Decision);
            Console.WriteLine("   Text:     " + result11.SanitizedText);
            foreach (OutputFinding f in result11.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("12. Duplicate key hidden by escaping");
            var result12 = guard.EvaluateJson<Ticket>("{\"priority\":1,\"prior\\u0069ty\":5}");
            Console.WriteLine("   Decision: " + result12.Decision);
            Console.WriteLine("   Text:     " + result12.SanitizedText);
            foreach (OutputFinding f in result12.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            var shallow = new OutputGuard(OutputGuardOptions.CreateBuilder().MaxJsonDepth(3).Build());

            Console.WriteLine("13. Within the depth limit");
            var result13 = shallow.EvaluateJson<Ticket>("{\"title\":\"x\",\"priority\":1}");
            Console.WriteLine("   Decision: " + result13.Decision);
            Console.WriteLine("   Text:     " + result13.SanitizedText);
            foreach (OutputFinding f in result13.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("14. Too deep");
            var result14 = shallow.EvaluateJson<object>("{\"a\":{\"b\":{\"c\":{\"d\":1}}}}");
            Console.WriteLine("   Decision: " + result14.Decision);
            Console.WriteLine("   Text:     " + result14.SanitizedText);
            foreach (OutputFinding f in result14.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            // Every string is checked, and the location of a finding is reported.
            Console.WriteLine("15. SSN inside a string");
            var result15 = guard.EvaluateJson<Ticket>("{\"title\":\"Call 123-45-6789\",\"priority\":2}");
            Console.WriteLine("   Decision: " + result15.Decision);
            Console.WriteLine("   Text:     " + result15.SanitizedText);
            foreach (OutputFinding f in result15.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine("   Value.Title: " + result15.Value?.Title);
            Console.WriteLine();

            Console.WriteLine("16. SSN written with an escape");
            var result16 = guard.EvaluateJson<Ticket>("{\"title\":\"Call 123\\u002D45\\u002D6789\",\"priority\":2}");
            Console.WriteLine("   Decision: " + result16.Decision);
            Console.WriteLine("   Text:     " + result16.SanitizedText);
            foreach (OutputFinding f in result16.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("17. SSN in a list");
            var result17 = guard.EvaluateJson<Order>("{\"customer\":\"Ann\",\"notes\":[\"ok\",\"SSN 123-45-6789\"],\"qty\":1}");
            Console.WriteLine("   Decision: " + result17.Decision);
            Console.WriteLine("   Text:     " + result17.SanitizedText);
            foreach (OutputFinding f in result17.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("18. Secret in a string");
            var result18 = guard.EvaluateJson<Order>("{\"customer\":\"AKIAIOSFODNN7EXAMPLE\",\"notes\":[],\"qty\":1}");
            Console.WriteLine("   Decision: " + result18.Decision);
            Console.WriteLine("   Text:     " + result18.SanitizedText);
            foreach (OutputFinding f in result18.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("19. Link in a string");
            var result19 = guard.EvaluateJson<Order>("{\"customer\":\"Ann\",\"notes\":[\"see https://evil.example.net/x\"],\"qty\":1}");
            Console.WriteLine("   Decision: " + result19.Decision);
            Console.WriteLine("   Text:     " + result19.SanitizedText);
            foreach (OutputFinding f in result19.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            // Schema rules from attributes on the classes at the bottom of this file.
            Console.WriteLine("20. Priority out of range");
            var result20 = guard.EvaluateJson<Ticket>("{\"title\":\"x\",\"priority\":9}");
            Console.WriteLine("   Decision: " + result20.Decision);
            Console.WriteLine("   Text:     " + result20.SanitizedText);
            foreach (OutputFinding f in result20.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("21. Too many notes");
            var result21 = guard.EvaluateJson<Order>("{\"customer\":\"Ann\",\"notes\":[\"1\",\"2\",\"3\",\"4\"],\"qty\":1}");
            Console.WriteLine("   Decision: " + result21.Decision);
            Console.WriteLine("   Text:     " + result21.SanitizedText);
            foreach (OutputFinding f in result21.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("22. Quantity out of range");
            var result22 = guard.EvaluateJson<Order>("{\"customer\":\"Ann\",\"notes\":[],\"qty\":0}");
            Console.WriteLine("   Decision: " + result22.Decision);
            Console.WriteLine("   Text:     " + result22.SanitizedText);
            foreach (OutputFinding f in result22.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            // Schema rules from the builder.
            var schema = new OutputGuard(OutputGuardOptions.CreateBuilder()
                .WithSchema<Profile>(r => r
                    .Required(p => p.Name)
                    .StringLength(p => p.Name, 1, 10)
                    .Range(p => p.Age, 0, 120)
                    .AllowedValues(p => p.Role, "admin", "user"))
                .Build());

            Console.WriteLine("23. Profile is fine");
            var result23 = schema.EvaluateJson<Profile>("{\"name\":\"Ann\",\"age\":30,\"role\":\"user\"}");
            Console.WriteLine("   Decision: " + result23.Decision);
            Console.WriteLine("   Text:     " + result23.SanitizedText);
            foreach (OutputFinding f in result23.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("24. Name missing");
            var result24 = schema.EvaluateJson<Profile>("{\"age\":30,\"role\":\"user\"}");
            Console.WriteLine("   Decision: " + result24.Decision);
            Console.WriteLine("   Text:     " + result24.SanitizedText);
            foreach (OutputFinding f in result24.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("25. Name too long");
            var result25 = schema.EvaluateJson<Profile>("{\"name\":\"Annabelle Longname\",\"age\":30,\"role\":\"user\"}");
            Console.WriteLine("   Decision: " + result25.Decision);
            Console.WriteLine("   Text:     " + result25.SanitizedText);
            foreach (OutputFinding f in result25.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("26. Age out of range");
            var result26 = schema.EvaluateJson<Profile>("{\"name\":\"Ann\",\"age\":200,\"role\":\"user\"}");
            Console.WriteLine("   Decision: " + result26.Decision);
            Console.WriteLine("   Text:     " + result26.SanitizedText);
            foreach (OutputFinding f in result26.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("27. Role not allowed");
            var result27 = schema.EvaluateJson<Profile>("{\"name\":\"Ann\",\"age\":30,\"role\":\"root\"}");
            Console.WriteLine("   Decision: " + result27.Decision);
            Console.WriteLine("   Text:     " + result27.SanitizedText);
            foreach (OutputFinding f in result27.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            Console.WriteLine("28. Unknown property is allowed by default");
            var result28 = guard.EvaluateJson<Profile>("{\"name\":\"Ann\",\"age\":30,\"role\":\"user\",\"extra\":1}");
            Console.WriteLine("   Decision: " + result28.Decision);
            Console.WriteLine("   Text:     " + result28.SanitizedText);
            foreach (OutputFinding f in result28.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            var strict = new OutputGuard(OutputGuardOptions.CreateBuilder().RejectUnknownProperties().Build());

            Console.WriteLine("29. Unknown property rejected on request");
            var result29 = strict.EvaluateJson<Profile>("{\"name\":\"Ann\",\"age\":30,\"role\":\"user\",\"extra\":1}");
            Console.WriteLine("   Decision: " + result29.Decision);
            Console.WriteLine("   Text:     " + result29.SanitizedText);
            foreach (OutputFinding f in result29.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();

            // The async version is for web servers.
            Console.WriteLine("30. Async version for web servers");
            var result30 = guard.EvaluateJsonAsync<Ticket>("{\"title\":\"x\",\"priority\":1}").GetAwaiter().GetResult();
            Console.WriteLine("   Decision: " + result30.Decision);
            Console.WriteLine("   Text:     " + result30.SanitizedText);
            foreach (OutputFinding f in result30.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
            Console.WriteLine();
        }

        public sealed class Ticket
        {
            public string? Title { get; set; }
            [OutputRange(1, 5)] public int Priority { get; set; }
        }

        public sealed class Order
        {
            public string? Customer { get; set; }
            [OutputCollectionSize(0, 3)] public List<string>? Notes { get; set; }
            [OutputRange(1, 100)] public int Qty { get; set; }
        }

        public sealed class Profile
        {
            public string? Name { get; set; }
            public int Age { get; set; }
            public string? Role { get; set; }
        }
    }
}
