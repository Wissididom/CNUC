# Chatterino Nightly Update Checker

Posts a message to a Discord webhook for every new commit in the
[Chatterino nightly build](https://github.com/Chatterino/chatterino2/releases/tag/nightly-build).
Commits by dependabot are skipped.

The program checks once and exits, so it needs to be run regularly, for example by cron.

## Setup

1. Download the archive for your system from the
   [nightly release](https://github.com/Wissididom/CNUC/releases/tag/nightly-build) and extract it.
   .NET doesn't need to be installed.
2. Create a file named `.env` in the same folder (see [example.env](example.env)):

   ```
   DISCORD_WEBHOOK_URL=https://discord.com/api/webhooks/<webhookId>/<webhookToken>
   ```

   To post into a thread, append `?thread_id=<threadId>` to the URL. You can also set `DISCORD_WEBHOOK_URL` as an
   environment variable instead; if both exist, `.env` wins.
3. Run the program from that folder. The first run only remembers the latest commit and doesn't post anything.

`.env` and `lastUpdatedValue` are looked up in the current working directory, so change into the folder first when
scheduling it. Example crontab entry that checks every 15 minutes:

```
*/15 * * * * cd /path/to/folder && ./Chatterino-Nightly-Update-Checker
```

## Behavior

- `lastUpdatedValue` contains the SHA of the last handled commit. Delete it to start over with a silent first run.
- If Discord rejects a message, the program stops and tries the same commit again on the next run.
- If the last handled commit isn't among the newest 100, only the latest commit is announced.
- The exit code is 0 on success, including when there is nothing new, and non-zero on failure.

## Building

Requires the .NET 10 SDK or newer.

```
dotnet build
```

`build-linux.sh`, `build-macos.sh` and `build-windows.sh` create the self-contained executables for all supported
platforms.

## License

[MIT](LICENSE)
