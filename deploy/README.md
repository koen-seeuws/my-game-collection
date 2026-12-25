# Deploying with Docker and Portainer

GitHub Actions builds the image and publishes it to the GitHub Container Registry. The home server runs two
environments from it, each its own Portainer stack with its own database, and pulls the images from there, so
GitHub never needs access to your network.

```
pull request  ──► CI (build + tests) and a test build of the image (not published)
merge to main ──► ghcr.io/koen-seeuws/my-game-collection:test    (and :sha-<commit>)  ──► test
manual run    ──► ghcr.io/koen-seeuws/my-game-collection:test    (and :sha-<commit>)  ──► test
tag v1.2.3    ──► ghcr.io/koen-seeuws/my-game-collection:latest  (and :1.2.3, :1.2)   ──► production
```

The image runs on amd64 and arm64 (e.g. a Raspberry Pi).

## Trying a pull request on test

To try a pull request on the test environment before merging it, run the *Docker image* workflow by hand on the
pull request's branch: *Actions* → *Docker image* → *Run workflow* → pick the branch. Or from the command line:

```bash
gh workflow run docker.yml --ref feature/my-branch
```

That publishes the branch as `:test`. The next merge to `main` overwrites it again.

## Releasing to production

Every merge to `main` updates the `:test` image. When test looks good, tag that commit and push the tag:

```bash
git checkout main && git pull
git tag v1.0.0
git push origin v1.0.0
```

Or create a release on GitHub with a new `v1.0.0` tag. The *Docker image* workflow then publishes `:latest`.

## One-time setup

1. **Make the image public**, so the server can pull it without credentials: after the first image is
   published, open the package on GitHub (repository → *Packages* → *my-game-collection* → *Package settings*) and
   change its visibility to *Public*. Or keep it private and add `ghcr.io` as a registry in Portainer with a
   personal access token that has the `read:packages` scope.
2. **Create two stacks** in Portainer from the same compose file: *Stacks* → *Add stack* → *Repository*, this
   repository, reference `refs/heads/main`, compose path `deploy/docker-compose.yml`. Name them
   `my-game-collection` (production) and `my-game-collection-test` (test); the name keeps their containers and
   networks apart.
3. **Set each stack's environment variables** (see the top of `docker-compose.yml`):

   | Variable            | production                          | test                                     |
   |---------------------|-------------------------------------|------------------------------------------|
   | `STACK_NAME`        | `my-game-collection` (or leave out) | `my-game-collection-test`                |
   | `IMAGE_TAG`         | `latest` (or leave it out)          | `test`                                   |
   | `DATA_DIR`          | `/opt/stacks/my-game-collection`    | `/opt/stacks/my-game-collection-test`    |
   | `TUNNEL_ALIAS`      | `my-game-collection` (or leave out) | `my-game-collection-test`                |
   | `PUBLIC_BASE_URL`   | `https://games.example.com`         | `https://games-test.example.com`         |
   | `POSTGRES_PASSWORD` | its own (letters and digits only)   | its own (letters and digits only)        |

   Both stacks must have a different `STACK_NAME`, `DATA_DIR` and `TUNNEL_ALIAS`: they'd otherwise replace each
   other's containers, share a database folder, or the tunnel couldn't tell them apart. Keep `STACK_NAME` the same
   as the Portainer stack's name. The IGDB/ScanDex keys can be the same.

   The pictures people add of their items are kept on the server, in `<DATA_DIR>/pictures`. To keep them in Azure
   Blob Storage instead, set `PICTURE_STORAGE_PROVIDER` to `AzureBlobStorage` and `AZURE_STORAGE_CONNECTION_STRING` to
   the storage account's connection string (Azure portal → the storage account → *Access keys*). The app creates a
   private container named `pictures` in it; give each environment its own storage account. Changing the provider
   later doesn't move the pictures that are there already: copy them yourself. Both providers use the same folder
   structure, `{collection id}/{games|consoles|accessories}/{item id}/{picture id}`.
4. **Deploy each stack.** On first start the app creates the database tables and, as long as there is no
   administrator, logs a one-time link to create the administrator account. Find it in the logs of the stack's
   `app` container (Portainer → *Containers* → *my-game-collection-app-1* or *my-game-collection-test-app-1* →
   *Logs*); it's valid for 24 hours and a new one is logged on every restart until it's used.

## Sending emails with Resend

The app emails invites and links to choose a new password with [Resend](https://resend.com). Without it everything else
works: administrators then send invite links themselves, but nobody can choose a new password when they forgot theirs,
or change their email address.

Whoever signs up with an invite link that you sent yourself first gets an email to confirm their address, and can sign in
after that. That goes for the first administrator too. They don't have to when the app emailed the invite to that address,
or when Resend isn't set up.

Whoever changes their email address on their profile page confirms the new one in the same way, and signs in with the old
one until then. After that the old address gets an email, so people find out when somebody else changed it. If somebody
once confirmed that old address, the email also has a link to put it back, together with a new password. It works for 7
days. Without a link, only an administrator with access to the database can put it back.

1. In Resend, add your domain (*Domains* → *Add domain*) and create the DNS records it shows, in Cloudflare if that's
   where your DNS is. Sending works once the domain is *Verified*.
2. Create an API key (*API keys* → *Create API key*) with only *Sending access*; give each environment its own.
3. Set each stack's `RESEND_API_KEY` to its key and `RESEND_FROM` to a sender on that domain, e.g.
   `My Game Collection <games@example.com>`.
4. Check that `PUBLIC_BASE_URL` is set: the links in the emails start with it.

To try it on your own computer, keep the settings in the user secrets of the server project:

```bash
dotnet user-secrets --project Presentation/MyGameCollection.Presentation.Server set Resend:ApiKey re_...
dotnet user-secrets --project Presentation/MyGameCollection.Presentation.Server set Resend:From "My Game Collection <games@example.com>"
```

Until your domain is verified, Resend's own sender `onboarding@resend.dev` can only send to the email address of your
Resend account.

## HTTPS through the Cloudflare Tunnel

The apps have no port open on the server: they join the Docker network of your cloudflared tunnel, `cloudflared`
(set `TUNNEL_NETWORK` only if yours is named differently; check Portainer → *Networks*), each under its
`TUNNEL_ALIAS`. The databases stay on their stack's own network, out of reach of the tunnel and other stacks.

1. Deploy the cloudflared stack first: these stacks only join its network and won't deploy without it.
2. In the Cloudflare dashboard, add a public hostname to the tunnel for each environment:
   - `games.example.com` → `http://my-game-collection:8080`
   - `games-test.example.com` → `http://my-game-collection-test:8080`
3. Set each stack's `PUBLIC_BASE_URL` to its address.

cloudflared terminates HTTPS and sends `X-Forwarded-Proto`, which the app trusts, so redirects and the sign-in
cookie use https. Consider putting the test hostname behind Cloudflare Access, so only you can open it.

## Updating

Once a new image is published, open the stack in Portainer and choose *Pull and redeploy* with *Re-pull image*
switched on: the test stack after a merge, the production stack after a tag. The app brings the database schema
up to date on startup. To pin production to a version instead of `latest`, set its `IMAGE_TAG` (e.g. `1.2.0`) and
update the stack; to roll back, set it to the previous version.

## Data and backups

Each environment keeps its data in PostgreSQL, in a folder on the server: `<DATA_DIR>/postgres`, e.g.
`/opt/stacks/my-game-collection/postgres` and `/opt/stacks/my-game-collection-test/postgres` (`DATA_DIR` has to be
an absolute path, because Portainer resolves relative paths inside its own copy of the repository). Docker creates
the folder on first start and PostgreSQL makes it its own (user 999), so you may need `sudo` to look inside.
Redeploying, updating or even removing the stack leaves it alone.

Back up with a dump, which is safe while the app runs (production; use `my-game-collection-test-db-1` for test):

```bash
docker exec my-game-collection-db-1 pg_dump -U mygamecollection mygamecollection > my-game-collection.sql
```

Copying the folder itself is only safe while the stack is stopped.

The pictures people add are plain files in `<DATA_DIR>/pictures` (unless they're in Azure Blob Storage), which the dump
doesn't include. Copy that folder too, any time; make the dump first, so every picture in it has its file.
