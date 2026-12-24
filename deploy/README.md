# HighFiive API

.NET 10 API for the `_highfiive` PostgreSQL database on rpi5. It listens on
`127.0.0.1:5001` and is intended to be reached through the rpi5 Cloudflare Tunnel
at `api.highfive.cards`. Do not expose port 5001 directly.

## One-time app/database setup (already applied on this Pi)

- `_highfiive` was backed up before the migration.
- `board.board_id`, `post.post_id`, and `"user".user_id` are identity columns;
  their sequences were set past the existing max IDs.
- A restricted role `highfiive_api` has SELECT/INSERT/UPDATE/DELETE on public
  tables and USAGE/SELECT on sequences.
- The app reads `/var/www/highfiive-api/appsettings.json` (mode 600).
- The systemd unit in `deploy/highfiive-api-dotnet.service` is installed as
  `highfiive-api-dotnet.service` and enabled.

## GitHub Actions deploy

1. Create a repository secret named `APPSETTINGS_JSON` containing the appsettings
   JSON. Replace the placeholder Pexels/Giphy keys and set
   `SiteSettings:SiteUrl` to the real frontend URL.
2. Register a self-hosted runner for `ianhd/highfiive-api`. The existing
   `urlme-api-rpi5` runner is scoped to `ianhd/urlme-api`, so it will not pick up
   this workflow. The runner user needs passwordless sudo for
   `systemctl restart highfiive-api-dotnet`.
3. Push to `master`. The workflow builds, injects the secret as
   `publish/appsettings.json`, rsyncs to `/var/www/highfiive-api`, and restarts
   the service.

The app uses Pexels/Giphy for images and Google/JWT for auth; those settings must
be present in the appsettings JSON for those features to work.