[Download LazBisPatcher.exe for Windows](https://github.com/ThatSolo/LazBisPatcher/releases/latest/download/LazBisPatcher.exe)

Installs, updates, or repairs [LazBis](https://github.com/ThatSolo/lazbis) in your MacroQuest folder.

## Download for Windows

1. Save `LazBisPatcher.exe` in a writable folder of your choice.
2. Run it. Click **Browse** and select the MacroQuest folder that contains `lua` and `config`.
3. Follow the install or update prompt and review the changes before confirming.

No ZIP extraction or separate helper download is needed. The EXE is not digitally signed.

## Install or update LazBis

The patcher checks for updates when it opens. You can also click **Check for Updates** at any time.

- **Install LazBis** sets up a new copy.
- **Update LazBis** installs a newer LazBis version.
- **Review existing LazBis** checks a copy you installed by hand. Files from any official LazBis release upgrade directly. Files that differ from every official release are listed for review.
- **Verify / repair LazBis** checks your installed copy and can restore missing files.

MacroQuest can stay open. Before applying an update or moving an old script folder:

- Run `/lua stop lazbis` on every character running it.
- If that copy runs the background helper, also run `/lua stop lazbis/bg` on those characters.

Review the summary, then confirm. Expand **File details** to see what will change.

Once LazBis is installed, start it in MacroQuest with `/lua run lazbis`.

## Files that need review

If some LazBis files differ from every official release, for example because you edited them or used another copy, the patcher lists them as **Review** and changes nothing until you choose.

- **Back up and replace** saves those files to `lazbis-backups\<date and time>` in your MacroQuest folder, then installs ThatSolo's LazBis.
- **Cancel** leaves everything as it is.

Your character data in `resources\lazbis.db` and `config` is never touched. If you were running a fork with its own database format, try it in a separate MacroQuest test copy first.

If the check times out, open https://raw.githubusercontent.com/ThatSolo/lazbis/main/init.lua in your browser. If it doesn't load, a firewall, antivirus, VPN or network filter is blocking GitHub.

## Update the patcher

When a new LazBisPatcher version is available, **Update Patcher** appears near the top. Follow the prompt and let the patcher close and reopen.
