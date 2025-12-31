<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminLogin.aspx.cs" Inherits="AdminSide_AdminLogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
  <meta charset="UTF-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1" />
  <title>Login</title>
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet">
  <style>
    :root {
      --bg: #0b1220;
      --bg-soft: #0f172a;
      --card: rgba(255,255,255,0.06);
      --card-strong: rgba(255,255,255,0.12);
      --text: #e5e7eb;
      --muted: #9ca3af;
      --primary: #6366f1;
      --primary-strong: #4f46e5;
      --ring: rgba(99,102,241,0.35);
      --success: #22c55e;
      --error: #ef4444;
      --shadow: 0 20px 45px rgba(0,0,0,0.45);
    }

    @media (prefers-color-scheme: light) {
      :root {
        --bg: #eef2ff;
        --bg-soft: #e0e7ff;
        --card: rgba(255,255,255,0.9);
        --card-strong: rgba(255,255,255,1);
        --text: #0f172a;
        --muted: #475569;
        --primary: #4f46e5;
        --primary-strong: #4338ca;
        --ring: rgba(79,70,229,0.35);
        --shadow: 0 20px 45px rgba(15,23,42,0.15);
      }
    }

    * { box-sizing: border-box; }
    html, body { height: 100%; }
    body {
      margin: 0;
      font-family: 'Inter', system-ui, -apple-system, Segoe UI, Roboto, Arial, sans-serif;
      color: var(--text);
      background:
        radial-gradient(1200px 600px at 100% -10%, rgba(99,102,241,0.20), transparent 60%),
        radial-gradient(1000px 500px at -10% 0%, rgba(34,197,94,0.18), transparent 60%),
        linear-gradient(180deg, var(--bg) 0%, var(--bg-soft) 100%);
      display: grid;
      place-items: center;
      padding: 24px;
    }

    .container {
      width: 100%;
      max-width: 980px;
      display: grid;
      grid-template-columns: 1fr;
      gap: 24px;
      align-items: center;
    }

    @media (min-width: 900px) {
      .container { grid-template-columns: 1.1fr 0.9fr; }
    }

    .hero {
      position: relative;
      padding: 28px;
      border-radius: 28px;
      background: linear-gradient(180deg, var(--card) 0%, rgba(255,255,255,0.03) 100%);
      border: 1px solid rgba(255,255,255,0.12);
      backdrop-filter: blur(14px);
      box-shadow: var(--shadow);
      overflow: hidden;
      isolation: isolate;
      min-height: 360px;
    }
    .hero::after {
      content: "";
      position: absolute; inset: 0;
      background: radial-gradient(600px 220px at 20% 0%, rgba(99,102,241,0.18), transparent 60%),
                  radial-gradient(600px 220px at 80% 100%, rgba(34,197,94,0.14), transparent 60%);
      z-index: -1;
    }
    .badge {
      display: inline-flex; align-items: center; gap: 8px;
      padding: 6px 12px; border-radius: 999px;
      background: rgba(99,102,241,0.15);
      border: 1px solid rgba(99,102,241,0.35);
      font-weight: 600; font-size: 12px; letter-spacing: 0.3px;
    }
    .hero h1 { margin: 16px 0 10px; font-size: 38px; line-height: 1.2; }
    .hero p { margin: 0; color: var(--muted); max-width: 55ch; font-size: 15px; }

    .card {
      width: 100%; max-width: 440px; justify-self: center;
      background: var(--card);
      border: 1px solid rgba(255,255,255,0.14);
      backdrop-filter: blur(14px);
      box-shadow: var(--shadow);
      border-radius: 24px; padding: 28px;
    }

    .brand {
      display: flex; align-items: center; gap: 12px; margin-bottom: 8px;
      font-weight: 700; letter-spacing: 0.2px;
    }
    .brand .logo {
      width: 40px; height: 40px; border-radius: 12px;
      background: linear-gradient(135deg, var(--primary) 0%, var(--primary-strong) 100%);
      display: grid; place-items: center; color: white; font-weight: 800;
      box-shadow: 0 10px 20px rgba(79,70,229,0.45);
    }

    .title { font-size: 22px; margin: 6px 0 2px; }
    .subtitle { color: var(--muted); margin-bottom: 18px; font-size: 14px; }

    form { display: grid; gap: 14px; }

    .field { position: relative; }
    .field label { display: block; font-size: 13px; margin-bottom: 8px; color: var(--muted); }
    .input {
      width: 100%;
      padding: 14px 44px 14px 44px;
      border-radius: 14px;
      border: 1px solid rgba(255,255,255,0.18);
      background: var(--card-strong);
      color: var(--text);
      outline: none;
      transition: border-color .2s, box-shadow .2s, transform .05s;
    }
    .input:focus {
      border-color: var(--primary);
      box-shadow: 0 0 0 6px var(--ring);
    }
    .icon-left {
      position: absolute; left: 12px; top: 36px; width: 20px; height: 20px; opacity: .85;
    }
    .icon-right {
      position: absolute; right: 12px; top: 36px; width: 20px; height: 20px; opacity: .85; cursor: pointer;
    }

    .row { display: flex; align-items: center; justify-content: space-between; gap: 12px; }
    .row label.inline { display: inline-flex; align-items: center; gap: 8px; font-size: 13px; color: var(--muted); cursor: pointer; }
    .row input[type="checkbox"] { width: 16px; height: 16px; }

    .btn {
      width: 100%; padding: 14px 16px; border: none; border-radius: 14px;
      background: linear-gradient(135deg, var(--primary) 0%, var(--primary-strong) 100%);
      color: white; font-weight: 700; letter-spacing: 0.2px; cursor: pointer;
      box-shadow: 0 10px 22px rgba(79,70,229,0.45);
      transition: transform .06s ease, box-shadow .2s ease, filter .2s ease;
    }
    .btn:hover { filter: brightness(1.03); box-shadow: 0 14px 28px rgba(79,70,229,0.5); }
    .btn:active { transform: translateY(1px); }

    .hint { text-align: center; font-size: 13px; color: var(--muted); margin-top: 10px; }
    .hint a { color: var(--primary); text-decoration: none; font-weight: 600; }

    .divider { display: grid; grid-template-columns: 1fr auto 1fr; align-items: center; gap: 12px; margin: 12px 0; color: var(--muted); font-size: 12px; }
    .divider::before, .divider::after { content: ""; height: 1px; background: rgba(255,255,255,0.18); }

    .socials { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; }
    .social-btn { padding: 12px; border-radius: 12px; border: 1px solid rgba(255,255,255,0.18); background: var(--card-strong); cursor: pointer; font-weight: 600; }

    .footer { text-align: center; margin-top: 16px; font-size: 12px; color: var(--muted); }
  </style>
</head>
<body>
  <div class="container">
 

    <section class="card ">
      <div class="brand">
        <div class="logo">B</div>
        <div>
          <div class="title">Bike Rantal</div>
          <div class="subtitle">Login to continue</div>
        </div>
      </div>

      <form id="loginForm" novalidate>
        <div class="field">
          <label for="email">Email</label>
          <svg class="icon-left" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg"><path d="M4 6h16a2 2 0 0 1 2 2v8a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2zm0 0l8 6 8-6" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/></svg>
          <input class="input" id="txtemail" name="email" type="email" placeholder="you@example.com" autocomplete="email" required />
        </div>

        <div class="field">
          <label for="password">Password</label>
          <svg class="icon-left" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg"><path d="M17 11V8a5 5 0 0 0-10 0v3" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"/><rect x="5" y="11" width="14" height="10" rx="2" ry="2" fill="none" stroke="currentColor" stroke-width="2"/><path d="M12 15v2" stroke="currentColor" stroke-width="2" stroke-linecap="round"/></svg>
          <input class="input" id="txtpassword" name="password" type="password" placeholder="••••••••" minlength="6" autocomplete="current-password" required />
          <svg id="togglePwd" class="icon-right" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg" aria-label="Show password" role="button" tabindex="0"><path d="M1 12s4-7 11-7 11 7 11 7-4 7-11 7S1 12 1 12Z" fill="none" stroke="currentColor" stroke-width="2"/><circle cx="12" cy="12" r="3" fill="none" stroke="currentColor" stroke-width="2"/></svg>
        </div>

        <div class="row">
          <label class="inline"><input type="checkbox" id="remember" /> Remember me</label>
          <a class="inline" href="#" style="color:var(--primary); font-weight:600; text-decoration:none;">Forgot password?</a>
        </div>

        <button class="btn" type="submit">Sign In</button>

        <div class="divider">or continue with</div>
        <div class="socials">
          <button type="button" class="social-btn">Google</button>
          <button type="button" class="social-btn">GitHub</button>
        </div>

        <div class="hint">Don't have an account? <a href="AdminRegistration.aspx">Create one</a></div>
      </form>

      <div class="footer">By continuing, you agree to our Terms & Privacy Policy.</div>
    </section>
  </div>

  <script>
      // Show/Hide password
      const toggle = document.getElementById('togglePwd');
      const pwd = document.getElementById('password');
      const email = document.getElementById('email');

      function togglePassword(){
          const isHidden = pwd.type === 'password';
          pwd.type = isHidden ? 'text' : 'password';
          toggle.setAttribute('aria-label', isHidden ? 'Hide password' : 'Show password');
      }
      toggle.addEventListener('click', togglePassword);
      toggle.addEventListener('keydown', (e)=>{ if(e.key==='Enter' || e.key===' '){ e.preventDefault(); togglePassword(); } });

      // Example submit handler
      const form = document.getElementById('loginForm');
      form.addEventListener('submit', (e) => {
          e.preventDefault();
      if (!form.checkValidity()) {
          form.reportValidity();
          return;
      }
      const payload = {
          email: email.value.trim(),
          password: pwd.value,
          remember: document.getElementById('remember').checked
      };

      // TODO: Replace with your API call
      console.log('Submitting', payload);

      // Visual feedback
      const btn = form.querySelector('.btn');
      const original = btn.textContent;
      btn.disabled = true; btn.textContent = 'Signing in...';
      setTimeout(()=>{ btn.disabled = false; btn.textContent = original; alert('Demo: form submitted to console.'); }, 900);
      });
  </script>
</body>
</html>
