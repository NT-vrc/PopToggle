const url = document.getElementById('listingUrl').value;
document.querySelectorAll('.js-add').forEach(b =>
  b.addEventListener('click', () => location.assign('vcc://vpm/addRepo?url=' + encodeURIComponent(url))));
const copy = document.getElementById('copyUrl');
copy.addEventListener('click', async () => {
  try { await navigator.clipboard.writeText(url); } catch { document.getElementById('listingUrl').select(); document.execCommand('copy'); }
  copy.textContent = '복사됨'; setTimeout(() => copy.textContent = '복사', 1500);
});
