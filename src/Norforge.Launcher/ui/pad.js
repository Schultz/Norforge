// The controller in the launcher. The cross or the left stick moves to the nearest control that way, the bottom button presses it,
// the right one goes back, the shoulders turn the pages, the right stick scrolls; a field to fill opens a keyboard on the screen.
// Nothing is listened to while a game is played, nor while another program is in front.
'use strict';
const pad = (() => {
  const holds = 400, again = 90;   // milliseconds: before a way held repeats, then between two
  const ways = { up: [0, -1], down: [0, 1], left: [-1, 0], right: [1, 0] };
  let on = false, ready = false, before = {}, way = null, moveAt = 0, last = null, lastTab = '';

  const scope = () => $('keys').open ? $('keys') : $('ask').open ? $('ask') : document.body;
  const controls = () => [...scope().querySelectorAll('button, input, select')].filter(e => !e.disabled && e.offsetParent !== null);
  const box = e => e.getBoundingClientRect();
  const current = () => { const e = document.activeElement; return scope().contains(e) && controls().includes(e) ? e : null; };

  function focus(e) {
    if (!e) return;
    e.focus({ preventScroll: true });
    e.scrollIntoView({ block: 'nearest' });
    last = box(e);
  }

  // The nearest that way: how far it is, and three times how far aside. To the side only at about the same height
  function nearest(from, [x, y]) {
    let best = null, least = Infinity;
    const page = $('page'), inPage = page.contains(document.activeElement);
    for (const e of controls()) {
      if (y && scope() === document.body && page.contains(e) !== inPage) continue;   // up and down stay in the tabs, or in the page
      const b = box(e), far = x > 0 ? b.left - from.right : x < 0 ? from.left - b.right : y > 0 ? b.top - from.bottom : from.top - b.bottom;
      if (e === document.activeElement || far < -6) continue;
      const aside = x ? Math.max(0, b.top - from.bottom, from.top - b.bottom) : Math.max(0, b.left - from.right, from.left - b.right);
      if (x && aside > 150) continue;
      const off = x ? Math.abs(b.top + b.bottom - from.top - from.bottom) / 2 : Math.abs(b.left + b.right - from.left - from.right) / 2;
      const score = Math.max(0, far) + aside * 3 + off * .2;
      if (score < least) [best, least] = [e, score];
    }
    return best;
  }

  // One always has the focus: the page may have been drawn again without it
  function keep() {
    const has = current();
    if (has) { last = box(has); lastTab = tab; return has; }
    const all = controls(), away = e => { const b = box(e); return Math.hypot(b.left + b.right - last.left - last.right, b.top + b.bottom - last.top - last.bottom); };
    const page = all.filter(e => $('page').contains(e));
    focus(scope() !== document.body ? all.find(e => e.dataset.first) ?? all.find(e => e.type === 'text') ?? all.at(-1)
      : last && lastTab === tab ? all.reduce((m, e) => m && away(m) <= away(e) ? m : e, null) : page[0] ?? all[0]);
    lastTab = tab;
    return current();
  }

  function move(name) {
    const from = keep(), [x, y] = ways[name];
    if (!from) return;
    if (x && from.type === 'range') {
      const value = from.value;
      if (x > 0) from.stepUp(); else from.stepDown();
      if (from.value !== value) from.dispatchEvent(new Event('change'));
      return;
    }
    // A mod's choices are on the way to the next card, and from it
    let start = from;
    if (y) {
      const card = from.closest('.card'), choices = card ? [...card.querySelectorAll('select')] : [], at = choices.indexOf(from);
      const next = at < 0 ? y > 0 && choices[0] : choices[at + y] ?? (y < 0 && card.querySelector('.switch'));
      if (next) return focus(next);
      if (at >= 0) start = card.querySelector('.switch') ?? from;
    }
    // From the page to its own tab, not to the one that happens to be beside
    const to = nearest(box(start), ways[name]), tabs = $('tabs');
    if (x < 0 && to && tabs.contains(to) && !tabs.contains(from)) return focus(tabs.querySelector('[aria-selected=true]'));
    // What is far below is come to little by little: what is between can be read
    const page = $('page'), seen = box(page), inPage = page.contains(from), b = to && page.contains(to) ? box(to) : null;
    if (y && inPage && (!b || (y > 0 ? b.top - seen.bottom : seen.top - b.bottom) > seen.height * .4)) {
      const was = page.scrollTop;
      page.scrollTop += y * seen.height * .3;
      if (Math.abs(page.scrollTop - was) > 1) { last = box(from); return; }
    }
    focus(to);
  }

  function press() {
    const had = current(), e = keep();
    if (!e || !had) return;   // it is shown first
    if (e.tagName === 'SELECT') { e.selectedIndex = (e.selectedIndex + 1) % e.options.length; e.dispatchEvent(new Event('change')); }
    else if (e.type === 'text' || e.type === 'password') write(e);
    else if (e.type !== 'range') e.click();
  }

  function back() {
    if ($('keys').open) $('keys').close();
    else if ($('ask').open) $('ask').close('');
    else if (tab !== 'play') go('play');
  }

  function turn(by) {
    if (scope() !== document.body) return;
    const all = Object.keys(tabs);
    go(all[(all.indexOf(tab) + by + all.length) % all.length]);
    last = null;
    focus($('page').querySelector('button:not(:disabled), input, select') ?? $('tabs').querySelector('[aria-selected=true]'));
  }

  // ---- The keyboard on the screen

  function write(field) {
    const secret = field.type === 'password', most = field.maxLength > 0 ? field.maxLength : 200, key = field.dataset.key;
    let text = field.value, set = text || secret ? 0 : 1;
    const sets = [['1234567890', 'qwertyuiop', 'asdfghjkl', 'zxcvbnm'], ['1234567890', 'QWERTYUIOP', 'ASDFGHJKL', 'ZXCVBNM'], ['!@#$%^&*()', '-_=+[]{}\\|', ';:\'",.<>/?', '`~']];
    const line = el('div.typed', {}), rows = el('div', {});
    const put = c => { if (text.length < most) text += c; if (set === 1 && !secret) { set = 0; drawKeys(); } show(); };
    const show = () => line.textContent = (secret ? '\u2022'.repeat(text.length) : text) || '\u00a0';
    const button = (name, does, more = {}) => el('button.quiet', { type: 'button', onclick: does, ...more }, name);
    const drawKeys = () => {
      const at = [...rows.querySelectorAll('button')].indexOf(document.activeElement);
      rows.replaceChildren(...sets[set].map((r, y) => el('div.keys', {}, [...r].map((c, x) => button(c, () => put(c), { 'data-first': y === 1 && x === 0 })))));
      if (at >= 0) (rows.querySelectorAll('button')[at] ?? rows.querySelector('button')).focus();
    };
    const change = to => { set = set === to ? 0 : to; drawKeys(); };
    $('keys').replaceChildren(el('h2', {}, field.getAttribute('aria-label')), line, rows, el('div.keys', {},
      button('Capitals', () => change(1)), button('Signs', () => change(2)), button('Space', () => put(' ')), button('Erase', () => { text = text.slice(0, -1); show(); }), button('Done', () => $('keys').close())));
    drawKeys();
    show();
    $('keys').onkeydown = e => {   // a real keyboard writes in it too
      if (e.key === 'Backspace') text = text.slice(0, -1);
      else if (e.key.length === 1 && e.key !== ' ' && !e.ctrlKey && !e.altKey) { if (text.length < most) text += e.key; }
      else return;
      e.preventDefault();
      show();
    };
    $('keys').onclose = () => {
      const now = field.isConnected ? field : document.querySelector(`[data-key="${key}"]`);
      if (!now) return;
      now.value = text;
      focus(now);
    };
    $('keys').showModal();
    focus(rows.querySelector('[data-first]'));
  }

  // ---- Reading it

  function names(id) {
    return /054c|sony|dualshock|dualsense|playstation/i.test(id) ? ['\u2715', '\u25cb', 'L1', 'R1'] : /057e|nintendo|joy-con/i.test(id) ? ['B', 'A', 'L', 'R'] : ['A', 'B', 'LB', 'RB'];
  }

  function use(yes, id = '') {
    if (yes === on) return;
    on = yes;
    document.documentElement.classList.toggle('pad', on);
    if (on) { const [a, b, l, r] = names(id); $('hints').replaceChildren(el('b', {}, a), 'Choose', el('b', {}, b), 'Back', el('b', {}, l), el('b', {}, r), 'Page'); }
  }

  function read(p) {
    const down = i => !!p.buttons[i] && (p.buttons[i].pressed || p.buttons[i].value > .5), [x = 0, y = 0, , scroll = 0] = p.axes, side = Math.abs(x) > Math.abs(y);
    const way = down(12) || !side && y < -.6 ? 'up' : down(13) || !side && y > .6 ? 'down' : down(14) || side && x < -.6 ? 'left' : down(15) || side && x > .6 ? 'right' : null;
    return { press: down(0), back: down(1), left: down(4), right: down(5), way, scroll: Math.abs(scroll) > .25 ? scroll : 0, any: !!way || p.buttons.some((_, i) => down(i)), id: p.id };
  }

  function look(now) {
    requestAnimationFrame(look);
    const all = [...navigator.getGamepads()].filter(p => p?.connected && p.mapping === 'standard').map(read);
    if (!all.length) { use(false); return; }
    if (!state || state.playing || padChoosing || !document.hasFocus()) { ready = false; return; }
    // What is still held from the game, or was just chosen in Controls, is not for here
    if (!ready) { ready = !all.some(p => p.any); before = {}; way = null; return; }
    const p = all.find(p => p.any || p.scroll) ?? all[0], was = before;
    before = p;
    if (!on) {
      if (!p.any) return;
      use(true, p.id);   // the first only shows where it is
      keep();
      [way, moveAt] = [p.way, now + holds];
      return;
    }
    if (p.scroll) ($('ask').open ? $('ask').querySelector('pre') ?? $('ask') : $('page')).scrollTop += p.scroll * 16;
    if (p.way !== way) { way = p.way; moveAt = now + holds; if (way) move(way); }
    else if (way && now > moveAt) { moveAt = now + again; move(way); }
    if (p.press && !was.press) press();
    else if (p.back && !was.back) back();
    else if (p.left && !was.left) turn(-1);
    else if (p.right && !was.right) turn(1);
    keep();
  }
  requestAnimationFrame(look);

  addEventListener('pointermove', e => { if (e.movementX || e.movementY) use(false); }, true);
  addEventListener('pointerdown', () => use(false), true);
  addEventListener('keydown', () => use(false), true);
})();
