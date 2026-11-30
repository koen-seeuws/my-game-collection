# Deploying with Docker and Portainer

GitHub Actions builds the image and publishes it to the GitHub Container Registry when you tag a version. The
home server pulls it from there, so GitHub never needs access to your network.

```
pull request  ──► CI (build + tests) and a test build of the image (not published)
merge to main ──► CI (build + tests)
tag v1.2.3    ──► ghcr.io/koen-seeuws/my-game-collection:1.2.3  (and :1.2 and :latest)
```

The image runs on amd64 and arm64 (e.g. a Raspberry Pi).

## Releasing a version

Tag the commit on `main` you want to release and push the tag:

```bash
git checkout main && git pull
git tag v1.0.0
git push origin v1.0.0
```

Or create a release on GitHub with a new `v1.0.0` tag. The *Docker image* workflow then publishes the image.

## One-time setup

1. **Make the image public**, so the server can pull it without credentials: after the first version tag is
   published, open the package on GitHub (repository → *Packages* → *my-game-collection* → *Package settings*) and
   change its visibility to *Public*. Or keep it private and add `ghcr.io` as a registry in Portainer with a
   personal access token that has the `read:packages` scope.
2. **Create the stack** in Portainer: *Stacks* → *Add stack*, either
   - *Repository*: this repository, compose path `deploy/docker-compose.yml`; or
   - *Web editor*: paste the contents of [`docker-compose.yml`](docker-compose.yml).
3. **Set the environment variables** of the stack (see the top of `docker-compose.yml`). At least
   `POSTGRES_PASSWORD` (letters and digits only) and `PUBLIC_BASE_URL`.
4. **Deploy the stack.** On first start the app creates the database tables and, as long as there is no
   administrator, logs a one-time link to create the administrator account. Find it in the logs of the
   `app` container (Portainer → *Containers* → *my-game-collection-app-1* → *Logs*); it's valid for 24 hours and
   a new one is logged on every restart until it's used.

## HTTPS through the Cloudflare Tunnel

The app has no port open on the server: it joins the Docker network of your cloudflared tunnel (`cloudflared` by
default, set `TUNNEL_NETWORK` if yours is named differently; check Portainer → *Networks*), where it's known as
`my-game-collection`. The database stays on the stack's own network, out of reach of the tunnel and other stacks.

1. Deploy the cloudflared stack first: this stack only joins its network and won't deploy without it.
2. In the Cloudflare dashboard, add a public hostname to the tunnel (e.g. `games.example.com`) with service
   `http://my-game-collection:8080`.
3. Set `PUBLIC_BASE_URL` to that address (`https://games.example.com`).

cloudflared terminates HTTPS and sends `X-Forwarded-Proto`, which the app trusts, so redirects and the sign-in
cookie use https.

## Updating

When a new version is published, in Portainer open the stack and choose *Update the stack* with *Re-pull image and
redeploy* switched on (for a repository stack: *Pull and redeploy*). The app brings the database schema up to date
on startup. `latest` is always the newest version tag. To pin a version instead, set `IMAGE_TAG` (e.g. `1.2.0`) and
update the stack; to roll back, set it to the previous version.

## Data and backups

All data lives in PostgreSQL, in a folder on the server: `/opt/stacks/my-game-collection/postgres` (set
`DATA_DIR` to put it elsewhere; it has to be an absolute path, because Portainer resolves relative paths inside its
own copy of the repository). Docker creates the folder on first start and PostgreSQL makes it its own (user 999),
so you may need `sudo` to look inside. Redeploying, updating or even removing the stack leaves it alone.

Back up with a dump, which is safe while the app runs:

```bash
docker exec my-game-collection-db-1 pg_dump -U mygamecollection mygamecollection > my-game-collection.sql
```

Copying the folder itself is only safe while the stack is stopped.
