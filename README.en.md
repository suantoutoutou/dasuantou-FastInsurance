# Fast Insurance 1.0.1

**1.0.1** supports SPT 5.0.0 and 5.0.1. This patch changes the version check only. Stop the server and replace the old DLL. Keep any existing custom settings. Gameplay and defaults are unchanged.

A server mod for SPT 5.0.x, tested with and without Fika Server 3.0.0. By suantoutoutou. [Downloads](https://github.com/suantoutoutou/dasuantou-FastInsurance/releases/tag/v1.0.1) · [Source for v1.0.1](https://github.com/suantoutoutou/dasuantou-FastInsurance/tree/v1.0.1) [中文](README.md) · [Testing](TESTING.md) · [License](LICENSE.md) · [Third-party notices](THIRD_PARTY_NOTICES.md)

Insure equipment as usual. New eligible losses are scheduled for trader mail after 30 seconds, with a 10-second scan interval. The first search message has no attachments. Insured gear left on the ground can qualify even if you survive. SPT still decides eligibility, map restrictions, prices and claim deadlines. Uninsured contents do not inherit a bag’s coverage. Claim and reinsure returned gear yourself.

The default disables simulated theft. Fika delivery waits for the recipient’s raid and insurance settlement. The mod asks Fika to recheck missed exclusions across multiple traders using the item IDs Fika identified as extracted by other players. Unrelated groups can keep playing. A new raid by the same player can delay mail further. Missing extraction reports cannot be reconstructed.

## Install

1. Stop the server and back up profiles and mod settings. For SpecialServer 1.4.0, set only its nested `DeathProtection.Enabled` to `false`. If its insurance feature is enabled, Fast Insurance skips activation.
2. Extract `dasuantou-FastInsurance-1.0.1.zip` into the game root. Expect `SPT_Runtime/user/mods/Suantou.FastInsurance/Suantou.FastInsurance.dll` and `config.json`. Install only on the SPT server.
3. Check the server log for `[Suantou.FastInsurance] Active.` and `Fika guard=True` on Fika, or `False` on plain SPT. Check configuration and versions if activation fails.

Keep all four keys in config.json. Restart after editing.

| Key | Default | Effect |
| --- | --- | --- |
| Enabled | true | Master switch |
| ReturnDelaySeconds | 30 | New package delay, 30–86400 seconds |
| CheckIntervalSeconds | 10 | Scan every 1–600 seconds, at most the delay |
| DisableSimulatedTheft | true | Set false to keep the server’s existing theft setting |

Scan and theft settings apply to all packages, including pending returns. Existing due times remain unchanged. Avoid stacking insurance or death-retention mods. To uninstall, stop the server and move the mod folder out of user/mods. Restore the old insurance switch if desired. Test with disposable profiles before live co-op. The matching source archive is `dasuantou-FastInsurance-1.0.1-Source.zip`. Public releases of modified versions must include free access to their full corresponding source under the same license.

## Two-player check

In one live Fika raid, a player insured a pistol and a scope, then died. The teammate extracted with the scope. Only the pistol came back by trader mail. Reconnects and unexpected shutdowns still need live testing.
