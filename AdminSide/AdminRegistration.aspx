<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminRegistration.aspx.cs" Inherits="AdminSide_AdminRegistration" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
 
  <title>Responsive Registration Form</title>
  <style>
    :root{
      --bg: #0f172a;          /* slate-900 */
      --card: #111827;        /* gray-900 */
      --muted: #94a3b8;       /* slate-400 */
      --text: #e5e7eb;        /* gray-200 */
      --brand: #2563eb;       /* blue-600 */
      --brand-2: #1d4ed8;     /* blue-700 */
      --danger: #ef4444;      /* red-500 */
      --ring: rgba(37, 99, 235, 0.45);
    }

    * { box-sizing: border-box; }
    html, body { height: 100%; }
    body{
      margin:0; font-family: system-ui, -apple-system, Segoe UI, Roboto, Ubuntu, Cantarell, Noto Sans, Arial, "Apple Color Emoji", "Segoe UI Emoji";
      background: radial-gradient(1200px 600px at 10% 10%, #0b1229 0%, var(--bg) 50%, #0b1229 100%);
      color: var(--text);
      display: grid; place-items: center; padding: 24px;
    }

    .wrapper{
      width: 100%;
      max-width: 680px;
    }

    .card{
      background: linear-gradient(180deg, rgba(255,255,255,0.04), rgba(255,255,255,0.02)), var(--card);
      border: 1px solid rgba(148,163,184,0.15);
      backdrop-filter: blur(6px);
      border-radius: 20px;
      padding: clamp(18px, 3.5vw, 32px);
      box-shadow: 0 30px 60px rgba(0,0,0,0.35);
    }

    h1{
      margin: 0 0 14px; font-weight: 700; font-size: clamp(22px, 3.5vw, 30px);
      letter-spacing: 0.2px;
    }
    p.subtitle{ margin: 0 0 24px; color: var(--muted); font-size: 14px; }

    form{ display:grid; gap: 16px; }

    .grid{
      display: grid; gap: 16px;
      grid-template-columns: 1fr 1fr;
    }
    @media (max-width: 640px){
      .grid{ grid-template-columns: 1fr; }
    }

    label{ display:block; font-size: 13px; color: var(--muted); margin-bottom: 6px; }

    .input{
      width: 100%;
      border: 1px solid rgba(148,163,184,0.25);
      background: rgba(2,6,23,0.35);
      color: var(--text);
      padding: 12px 14px;
      border-radius: 12px;
      outline: none;
      transition: box-shadow .2s, border-color .2s, transform .06s ease;
    }
    .input:focus{
      border-color: var(--brand);
      box-shadow: 0 0 0 4px var(--ring);
    }
    .input::placeholder{ color: #94a3b8; opacity: .7; }

    .field{ display: grid; }

    .gender-group{
      display: flex; flex-wrap: wrap; gap: 12px; align-items: center;
      padding: 10px; border: 1px solid rgba(148,163,184,0.25); border-radius: 12px;
      background: rgba(2,6,23,0.35);
    }
    .gender-option{ display: inline-flex; gap: 8px; align-items: center; }
    .gender-option input{ accent-color: var(--brand); }

    .actions{ display:flex; gap:12px; align-items:center; justify-content:flex-end; margin-top: 6px; }

    button{
      appearance: none; border: none; cursor: pointer;
      background: linear-gradient(180deg, var(--brand), var(--brand-2));
      color: white; font-weight: 600;
      padding: 12px 18px; border-radius: 12px; letter-spacing: .3px;
      box-shadow: 0 10px 20px rgba(37,99,235,.35);
      transition: transform .06s ease, filter .2s ease;
    }
    button:active{ transform: translateY(1px); }
    button:disabled{ filter: grayscale(.3) brightness(.8); cursor: not-allowed; }

    .helper{ font-size: 12px; color: var(--muted); margin-top: 6px; }
    .error{ color: var(--danger); font-size: 12px; margin-top: 6px; display:none; }

    .inline{
      display:flex; gap:10px; align-items:center; justify-content:space-between;
    }
    .toggle{ font-size: 12px; cursor: pointer; user-select: none; color: var(--muted); }
    .toggle:hover{ color: var(--text); }

    footer{ margin-top: 18px; text-align: center; color: var(--muted); font-size: 12px; }
  </style>
</head>
<body>
  <main class="wrapper">
    <section class="card" aria-labelledby="title">
      <h1 id="title">Create an Account</h1>
     

      <form id="regForm" novalidate>
        <div class="grid">
          <div class="field">
            <label for="username">Username</label>
            <input class="input" id="txtUserName" name="username" type="text" placeholder="Enter username" minlength="3" maxlength="30" required />
            <div class="helper">3–30 characters (letters/numbers/._-)</div>
            <div class="error" id="err-username">Please enter a valid username (3–30 chars).</div>
          </div>

          <div class="field">
            <label for="email">Email</label>
            <input class="input" id="txtEmail" name="email" type="email" placeholder="you@example.com" inputmode="email" autocomplete="email" required />
            <div class="error" id="err-email">Please enter a valid email.</div>
          </div>
        </div>

        <div class="grid">
          <div class="field">
            <label for="password">Password</label>
            <div class="inline">
              <input class="input" id="txtpassword" name="password" type="password" placeholder="Minimum 6 characters" minlength="6" required />
              <span id="togglePass" class="toggle" role="button" aria-controls="password" aria-pressed="false">Show</span>
            </div>
            <div class="error" id="err-password">Password must be at least 6 characters.</div>
          </div>

          <div class="field">
            <label for="mobile">Mobile</label>
            <input class="input" id="txtMobile" name="mobile" type="tel" placeholder="10-digit mobile" inputmode="numeric" pattern="^[0-9]{10}$" maxlength="10" required />
            <div class="helper">Numbers only, no spaces or +91.</div>
            <div class="error" id="err-mobile">Enter a valid 10-digit mobile number.</div>
          </div>
        </div>

        <div class="field">
          <label>Gender</label>
          <div class="gender-group" role="radiogroup" aria-label="Gender">
            <label class="gender-option"><input type="radio" id="RdoMale" name="gender" value="Male" required /> Male</label>
            <label class="gender-option"><input type="radio" name="gender" id="RdoFemale" value="Female" /> Female</label>
           
          <div class="error" id="err-gender">Please select a gender option.</div>
        </div>

        <div class="actions">
          <button type="submit" onclick="AddAdminRegistration()" id="submitBtn">Submit</button>
        </div>
      </form>

    </section>
  </main>

  <script>
      // Simple client-side validation + UX
      const form = document.getElementById('regForm');
      const toggle = document.getElementById('togglePass');
      const password = document.getElementById('password');

      toggle.addEventListener('click', () => {
          const isText = password.type === 'text';
      password.type = isText ? 'password' : 'text';
      toggle.textContent = isText ? 'Show' : 'Hide';
      toggle.setAttribute('aria-pressed', String(!isText));
      });

      function show(id, cond){
          const el = document.getElementById(id);
          el.style.display = cond ? 'block' : 'none';
      }

      form.addEventListener('submit', (e) => {
          e.preventDefault();
      let ok = true;

      const username = document.getElementById('username');
      const email = document.getElementById('email');
      const mobile = document.getElementById('mobile');

      // Username: 3–30 chars
      const userValid = username.value.trim().length >= 3 && username.value.trim().length <= 30;
      show('err-username', !userValid); if(!userValid) ok = false;

      // Email: built-in validity
      show('err-email', !email.checkValidity()); if(!email.checkValidity()) ok = false;

      // Password: min length 6
      show('err-password', password.value.length < 6); if(password.value.length < 6) ok = false;

      // Mobile: 10 digits
      const mobValid = /^[0-9]{10}$/.test(mobile.value);
      show('err-mobile', !mobValid); if(!mobValid) ok = false;

      // Gender
      const genderChecked = !!form.querySelector('input[name="gender"]:checked');
      show('err-gender', !genderChecked); if(!genderChecked) ok = false;

      if(ok){
          // In a real app, send data via fetch() or form submit
          alert('Registration successful!\n\n' +
            'Username: ' + username.value + '\n' +
            'Email: ' + email.value + '\n' +
            'Mobile: ' + mobile.value + '\n' +
            'Gender: ' + (form.querySelector('input[name="gender"]:checked')?.value || ''));
          form.reset();
          password.type = 'password';
          toggle.textContent = 'Show';
          toggle.setAttribute('aria-pressed', 'false');
      }
      });
  </script>
<script src="../JS/jquery-3.7.1.min.js"></script>
<script src="AjaxCall/Adminlogin.js"></script>
    

</body>
</html>
