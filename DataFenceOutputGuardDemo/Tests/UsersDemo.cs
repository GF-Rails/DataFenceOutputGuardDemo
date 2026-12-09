// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.OutputGuard;
namespace Demo.Tests
{
	public static class UsersDemo
	{
		// This demo shows how the signed-in user of your application (a ClaimsPrincipal) is passed to
		// OutputGuard. Approved examples come first, blocked examples after.
		public static void StartDemo()
		{
			Console.WriteLine("1. (approved) A signed-in user receives a clean answer");
			// API: OutputContext.FromPrincipal, OutputGuardOptions.Policy, PolicyDecision.Block, PolicyDecision.Allow, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText
			// Converts the signed-in user to a context and sets a policy that blocks anyone who is not signed in.
			// Approved: the user ann is signed in, so the policy allows the answer and it passes.

			var options1 = new OutputGuardOptions
			{
				Policy = ctx => ctx.UserId is null
					? PolicyDecision.Block("Sign in first")
					: PolicyDecision.Allow()
			};
			var guard1 = new OutputGuard(options1);

			var context1 = OutputContext.FromPrincipal(DemoOnly.GetUser("ann"), "users-1");
			var result1 = guard1.Evaluate("Your order shipped yesterday.", context1);
			Console.WriteLine("   Decision: " + result1.Decision);
			Console.WriteLine("   Text:     " + result1.SanitizedText);
			Console.WriteLine();

			Console.WriteLine("2. (approved) A user created with DataFenceUser receives a clean answer");
			// API: DataFenceUser.Create, OutputContext.FromPrincipal, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText
			// Creates the signed-in user from a plain user id when your application has no ClaimsPrincipal yet.
			// Approved: the answer has no finding, so it passes unchanged.

			var guard2 = new OutputGuard();

			var context2 = OutputContext.FromPrincipal(DataFenceUser.Create("bob", "acme"));
			var result2 = guard2.Evaluate("Your order shipped yesterday.", context2);
			Console.WriteLine("   Decision: " + result2.Decision);
			Console.WriteLine("   Text:     " + result2.SanitizedText);
			Console.WriteLine();

			Console.WriteLine("3. (blocked) A user who is not signed in");
			// API: DataFenceUser.Create, OutputContext.FromPrincipal, OutputGuardOptions.Policy, PolicyDecision.Block, PolicyDecision.Allow, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText
			// Converts an anonymous user to a context, which has no user id, with the same policy.
			// Blocked: the policy blocks any answer when there is no signed-in user.

			var options3 = new OutputGuardOptions
			{
				Policy = ctx => ctx.UserId is null
					? PolicyDecision.Block("Sign in first")
					: PolicyDecision.Allow()
			};
			var guard3 = new OutputGuard(options3);

			var context3 = OutputContext.FromPrincipal(DataFenceUser.Create());
			var result3 = guard3.Evaluate("Your order shipped yesterday.", context3);
			Console.WriteLine("   Decision: " + result3.Decision);
			Console.WriteLine("   Text:     " + result3.SanitizedText);
			foreach (OutputFinding f in result3.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();
		}
	}
}
