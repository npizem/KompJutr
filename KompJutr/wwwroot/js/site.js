const themeButton = document.getElementById('theme-toggle');

function updateThemeButton() {
  if (!themeButton) {
    return;
  }

  const darkTheme = document.documentElement.dataset.bsTheme === 'dark';
  const icon = themeButton.querySelector('i');
  icon?.classList.toggle('bi-moon-stars', !darkTheme);
  icon?.classList.toggle('bi-sun', darkTheme);
  themeButton.setAttribute(
    'aria-label',
    darkTheme ? 'Vklopi svetlo temo' : 'Vklopi temno temo');
}

if (themeButton) {
  updateThemeButton();
  themeButton.addEventListener('click', () => {
    const currentTheme = document.documentElement.dataset.bsTheme;
    const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
    document.documentElement.dataset.bsTheme = newTheme;
    localStorage.setItem('kompjutr-theme', newTheme);
    updateThemeButton();
  });
}

document.querySelectorAll('[data-password-toggle]').forEach(button => {
  const inputGroup = button.closest('.input-group');
  const passwordInput = inputGroup?.querySelector('input');
  const icon = button.querySelector('i');

  if (!(passwordInput instanceof HTMLInputElement)) {
    return;
  }

  button.addEventListener('click', () => {
    const showPassword = passwordInput.type === 'password';
    passwordInput.type = showPassword ? 'text' : 'password';
    icon?.classList.toggle('bi-eye', !showPassword);
    icon?.classList.toggle('bi-eye-slash', showPassword);
    button.setAttribute('aria-label', showPassword ? 'Skrij geslo' : 'Prikaži geslo');
    button.setAttribute('aria-pressed', showPassword.toString());
  });
});

document.querySelectorAll('[data-quantity-control]').forEach(control => {
  const input = control.querySelector('[data-quantity-input]');
  const decreaseButton = control.querySelector('[data-quantity-decrease]');
  const increaseButton = control.querySelector('[data-quantity-increase]');

  if (!(input instanceof HTMLInputElement)) {
    return;
  }

  const changeQuantity = amount => {
    const minimum = Number.parseInt(input.min, 10) || 1;
    const maximum = Number.parseInt(input.max, 10) || Number.MAX_SAFE_INTEGER;
    const current = Number.parseInt(input.value, 10) || minimum;
    input.value = Math.min(maximum, Math.max(minimum, current + amount)).toString();
  };

  decreaseButton?.addEventListener('click', () => changeQuantity(-1));
  increaseButton?.addEventListener('click', () => changeQuantity(1));
});

const printOrderButton = document.getElementById('print-order');
printOrderButton?.addEventListener('click', () => window.print());

document.addEventListener('submit', event => {
  const form = event.target;
  if (form instanceof HTMLFormElement &&
      form.dataset.confirm &&
      !window.confirm(form.dataset.confirm)) {
    event.preventDefault();
  }
});
