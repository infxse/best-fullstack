# Local addresses and the hosts file

## Addresses

Start both servers (`just dev`), then open:

| Page | Address | Who can open it |
|------|---------|-----------------|
| Landing page | <http://localhost:4321/> | Everyone |
| Login | <http://localhost:4321/login> | Everyone |
| Admin panel: products | <http://localhost:4321/admin/products> | Admins |
| Admin panel: categories | <http://localhost:4321/admin/categories> | Admins |
| Admin panel: images | <http://localhost:4321/admin/images> | Admins |
| API | <http://localhost:5000/api/health> | Everyone |

- Visitors who open the admin panel are sent to the login. Customers get `403`.
- There is no default admin. Set `Admin__Email` and `Admin__Password` before the API starts, see
  [Accounts and admin](../README.md#accounts-and-admin).
- There is no Django admin. The backend is .NET, and the admin panel is part of the Astro frontend.

## Use a name instead of localhost

This is optional. With the entry below, the same pages also open under `volt.localhost`:

- Landing page: `http://volt.localhost:4321/`
- Admin panel: `http://volt.localhost:4321/admin/products`
- API: `http://volt.localhost:5000/api/health`

Add these two lines to the hosts file:

```
127.0.0.1 volt.localhost
::1       volt.localhost
```

- **Both lines are needed.** Depending on the system, the dev server listens only on IPv4 or only on IPv6.
- **Keep the ending `.localhost`.** The dev server answers other names, such as `volt.test`, with `403`. To use one
  anyway, add it to `server.allowedHosts` in `web/astro.config.mjs`.
- **No ports or paths.** The hosts file only maps names to IP addresses, so `:4321` and `/admin` stay in the address.
- Many browsers open `*.localhost` names without any entry. Try it first.
- The login belongs to one name. After switching from `localhost` to `volt.localhost`, log in again.

### Windows

The file is `C:\Windows\System32\drivers\etc\hosts`.

1. Open the Start menu, type `Notepad`, right-click it and choose **Run as administrator**.
2. Choose **File > Open**, set the file type to **All files** and open the file above.
3. Add the two lines at the end and save. The file must not get the ending `.txt`.
4. Clear the DNS cache in a terminal:

```powershell
ipconfig /flushdns
```

### macOS

```bash
sudo nano /etc/hosts
```

Add the two lines at the end. Save with `Ctrl+O` and `Enter`, close with `Ctrl+X`. Then clear the DNS cache:

```bash
sudo dscacheutil -flushcache; sudo killall -HUP mDNSResponder
```

### Linux

```bash
sudo nano /etc/hosts
```

Add the two lines at the end. Save with `Ctrl+O` and `Enter`, close with `Ctrl+X`. The change works at once. Only if the
old result stays and the system uses systemd-resolved:

```bash
sudo resolvectl flush-caches
```

**WSL:** the browser runs on Windows, so change the Windows file. WSL has its own `/etc/hosts`, which it creates from the
Windows file at start by default.

### Check it

```bash
ping volt.localhost
```

The answer must come from `127.0.0.1` or `::1`. To undo it, delete the two lines.
