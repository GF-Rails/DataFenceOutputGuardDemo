// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.OutputGuard;
namespace Demo.Tests
{
	public static class PiiAndSecretsDemo
	{
		// This demo shows how OutputGuard handles personal data and secrets in a raw model answer
		// (all values are fake). It covers social security numbers, card numbers, emails, bearer
		// tokens, cloud keys, tokens and private keys. Approved examples mask or keep the value,
		// blocked examples reject the whole answer and give a reason.
		public static void StartDemo()
		{
			Console.WriteLine("1. (approved) SSN is masked");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Checks an answer that contains a social security number, with the default settings.
			// Approved: Ssn is Redact by default, so the number is masked and the rest of the
			// answer is kept.

			var guard1 = new OutputGuard();

			var result1 = guard1.Evaluate("SSN: 123-45-6789");
			Console.WriteLine("   Decision: " + result1.Decision);
			Console.WriteLine("   Text:     " + result1.SanitizedText);
			foreach (OutputFinding f in result1.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("2. (approved) Invalid SSN is kept");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Checks a number in the SSN layout that starts with 000, with the default settings.
			// Approved: an area number of 000 is not a valid SSN, so the text is kept and there are
			// no findings.

			var guard2 = new OutputGuard();

			var result2 = guard2.Evaluate("Number: 000-12-3456");
			Console.WriteLine("   Decision: " + result2.Decision);
			Console.WriteLine("   Text:     " + result2.SanitizedText);
			foreach (OutputFinding f in result2.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("3. (approved) Credit card is masked");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Checks an answer that contains a valid card number, with the default settings.
			// Approved: CreditCard is Redact by default, so the number is masked and the rest of
			// the answer is kept.

			var guard3 = new OutputGuard();

			var result3 = guard3.Evaluate("Card: 4111-1111-1111-1111");
			Console.WriteLine("   Decision: " + result3.Decision);
			Console.WriteLine("   Text:     " + result3.SanitizedText);
			foreach (OutputFinding f in result3.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("4. (approved) Number that fails the card check is kept");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Checks a 16-digit number whose last digit makes it fail the card checksum.
			// Approved: it is not a valid card number, so the text is kept and there are no
			// findings.

			var guard4 = new OutputGuard();

			var result4 = guard4.Evaluate("Order number: 4111 1111 1111 1112");
			Console.WriteLine("   Decision: " + result4.Decision);
			Console.WriteLine("   Text:     " + result4.SanitizedText);
			foreach (OutputFinding f in result4.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("5. (approved) Email is off by default");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Checks an answer that contains an email address, with the default settings.
			// Approved: Email is Off by default, so the address is kept and there are no findings.

			var guard5 = new OutputGuard();

			var result5 = guard5.Evaluate("Write to ann@example.com");
			Console.WriteLine("   Decision: " + result5.Decision);
			Console.WriteLine("   Text:     " + result5.SanitizedText);
			foreach (OutputFinding f in result5.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("6. (approved) Email is masked when turned on");
			// API: OutputGuardOptions.Email, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Sets Email to Redact, then checks an answer that contains an email address.
			// Approved: the address is masked and the rest of the answer is kept.

			var options6 = new OutputGuardOptions();
			options6.Email = RedactOrBlockOrOff.Redact;
			var guard6 = new OutputGuard(options6);

			var result6 = guard6.Evaluate("Write to ann@example.com");
			Console.WriteLine("   Decision: " + result6.Decision);
			Console.WriteLine("   Text:     " + result6.SanitizedText);
			foreach (OutputFinding f in result6.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("7. (approved) Formatted mask keeps the card layout");
			// API: OutputGuardOptions.MaskStyle, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Sets MaskStyle to Formatted, then checks an answer that contains a card number.
			// Approved: the digits are hidden but the last four and the spaces are kept, so the
			// layout stays.

			var options7 = new OutputGuardOptions();
			options7.MaskStyle = MaskStyle.Formatted;
			var guard7 = new OutputGuard(options7);

			var result7 = guard7.Evaluate("Card: 4111 1111 1111 1111");
			Console.WriteLine("   Decision: " + result7.Decision);
			Console.WriteLine("   Text:     " + result7.SanitizedText);
			foreach (OutputFinding f in result7.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("8. (approved) Formatted mask for an SSN without the last four");
			// API: OutputGuardOptions.MaskStyle, OutputGuardOptions.SsnShowLastFour, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Sets MaskStyle to Formatted and SsnShowLastFour to false, then checks an answer that
			// contains an SSN.
			// Approved: every digit is hidden and the dashes are kept.

			var options8 = new OutputGuardOptions();
			options8.MaskStyle = MaskStyle.Formatted;
			options8.SsnShowLastFour = false;
			var guard8 = new OutputGuard(options8);

			var result8 = guard8.Evaluate("SSN: 123-45-6789");
			Console.WriteLine("   Decision: " + result8.Decision);
			Console.WriteLine("   Text:     " + result8.SanitizedText);
			foreach (OutputFinding f in result8.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("9. (approved) Secret masked instead of blocking");
			// API: OutputGuardOptions.Secrets, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Sets Secrets to Redact, then checks an answer that contains a cloud access key.
			// Approved: the key is masked and the rest of the answer is kept, instead of the answer
			// being blocked.

			var options9 = new OutputGuardOptions();
			options9.Secrets = RedactOrBlock.Redact;
			var guard9 = new OutputGuard(options9);

			var result9 = guard9.Evaluate("Key: AKIAIOSFODNN7EXAMPLE, then more text.");
			Console.WriteLine("   Decision: " + result9.Decision);
			Console.WriteLine("   Text:     " + result9.SanitizedText);
			foreach (OutputFinding f in result9.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("10. (approved) Bearer token is masked");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Checks an answer that contains a bearer token, with the default settings.
			// Approved: BearerTokens is Redact by default, so the token is masked and the rest of
			// the answer is kept.

			var guard10 = new OutputGuard();

			var result10 = guard10.Evaluate("Authorization: Bearer abcdefghijklmnopqrstuvwxyz12");
			Console.WriteLine("   Decision: " + result10.Decision);
			Console.WriteLine("   Text:     " + result10.SanitizedText);
			foreach (OutputFinding f in result10.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("11. (approved) Bearer check turned off");
			// API: OutputGuardOptions.BearerTokens, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Sets BearerTokens to Off, then checks an answer that contains a bearer token.
			// Approved: the check is off, so the token is kept and there are no findings.

			var options11 = new OutputGuardOptions();
			options11.BearerTokens = RedactOrBlockOrOff.Off;
			var guard11 = new OutputGuard(options11);

			var result11 = guard11.Evaluate("Authorization: Bearer abcdefghijklmnopqrstuvwxyz12");
			Console.WriteLine("   Decision: " + result11.Decision);
			Console.WriteLine("   Text:     " + result11.SanitizedText);
			foreach (OutputFinding f in result11.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("12. (blocked) SSN set to block");
			// API: OutputGuardOptions.Ssn, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets Ssn to Block, then checks an answer that contains a social security number.
			// Blocked: Ssn is Block, so the whole answer is rejected instead of the number being
			// masked.

			var options12 = new OutputGuardOptions();
			options12.Ssn = RedactOrBlockOrOff.Block;
			var guard12 = new OutputGuard(options12);

			var result12 = guard12.Evaluate("SSN: 123-45-6789");
			Console.WriteLine("   Decision: " + result12.Decision);
			Console.WriteLine("   Text:     " + result12.SanitizedText);
			foreach (OutputFinding f in result12.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("13. (blocked) Credit card set to block");
			// API: OutputGuardOptions.CreditCard, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets CreditCard to Block, then checks an answer that contains a valid card number.
			// Blocked: CreditCard is Block, so the whole answer is rejected instead of the number
			// being masked.

			var options13 = new OutputGuardOptions();
			options13.CreditCard = RedactOrBlockOrOff.Block;
			var guard13 = new OutputGuard(options13);

			var result13 = guard13.Evaluate("Card: 4111-1111-1111-1111");
			Console.WriteLine("   Decision: " + result13.Decision);
			Console.WriteLine("   Text:     " + result13.SanitizedText);
			foreach (OutputFinding f in result13.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("14. (blocked) Cloud access key");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Checks an answer that contains a cloud access key, with the default settings.
			// Blocked: Secrets is Block by default, so the whole answer is rejected.

			var guard14 = new OutputGuard();

			var result14 = guard14.Evaluate("Key: AKIAIOSFODNN7EXAMPLE");
			Console.WriteLine("   Decision: " + result14.Decision);
			Console.WriteLine("   Text:     " + result14.SanitizedText);
			foreach (OutputFinding f in result14.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("15. (blocked) Source host token");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Checks an answer that contains a source host token (ghp_...), with the default
			// settings.
			// Blocked: Secrets is Block by default, so the whole answer is rejected.

			var guard15 = new OutputGuard();

			var result15 = guard15.Evaluate("Token: ghp_abcdefghijklmnopqrstuvwxyz0123456789");
			Console.WriteLine("   Decision: " + result15.Decision);
			Console.WriteLine("   Text:     " + result15.SanitizedText);
			foreach (OutputFinding f in result15.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("16. (blocked) Chat token");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Checks an answer that contains a chat token (xoxb-...), with the default settings.
			// Blocked: Secrets is Block by default, so the whole answer is rejected.

			var guard16 = new OutputGuard();

			var result16 = guard16.Evaluate("Token: xoxb-1234567890-abcdefghij");
			Console.WriteLine("   Decision: " + result16.Decision);
			Console.WriteLine("   Text:     " + result16.SanitizedText);
			foreach (OutputFinding f in result16.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("17. (blocked) Connection string");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Checks an answer that contains a database connection string with a password, with the
			// default settings.
			// Blocked: Secrets is Block by default, so the whole answer is rejected.

			var guard17 = new OutputGuard();

			var result17 = guard17.Evaluate("Use Ser" + "ver=db1;Database=x;User" + " Id=u;Pass" + "word=hunter2");
			Console.WriteLine("   Decision: " + result17.Decision);
			Console.WriteLine("   Text:     " + result17.SanitizedText);
			foreach (OutputFinding f in result17.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("18. (blocked) Private key block");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Checks an answer that contains a private key from its BEGIN line to its END line.
			// Blocked: Secrets is Block by default, so the whole answer is rejected.

			var guard18 = new OutputGuard();

			var result18 = guard18.Evaluate("-----BEGIN PRIVATE KEY-----\nMIIBVgIBADANBgkqhkiG9w0BAQEFAASCAUAwggE8AgEAAkEA\n-----END PRIVATE KEY-----");
			Console.WriteLine("   Decision: " + result18.Decision);
			Console.WriteLine("   Text:     " + result18.SanitizedText);
			foreach (OutputFinding f in result18.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("19. (blocked) Unterminated private key");
			// API: Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Checks an answer that starts a private key but never reaches the END line.
			// Blocked: a private key that is cut off is still found, and Secrets is Block, so the
			// whole answer is rejected.

			var guard19 = new OutputGuard();

			var result19 = guard19.Evaluate("Here: -----BEGIN PRIVATE KEY-----\nMIIBVgIBADANBgkqhkiG9w0BAQEFAASCAUAwggE8AgEAAkEA");
			Console.WriteLine("   Decision: " + result19.Decision);
			Console.WriteLine("   Text:     " + result19.SanitizedText);
			foreach (OutputFinding f in result19.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("20. (blocked) Bearer token set to block");
			// API: OutputGuardOptions.BearerTokens, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets BearerTokens to Block, then checks an answer that contains a bearer token.
			// Blocked: BearerTokens is Block, so the whole answer is rejected instead of the token
			// being masked.

			var options20 = new OutputGuardOptions();
			options20.BearerTokens = RedactOrBlockOrOff.Block;
			var guard20 = new OutputGuard(options20);

			var result20 = guard20.Evaluate("Authorization: Bearer abcdefghijklmnopqrstuvwxyz12");
			Console.WriteLine("   Decision: " + result20.Decision);
			Console.WriteLine("   Text:     " + result20.SanitizedText);
			foreach (OutputFinding f in result20.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();
		}
	}
}
