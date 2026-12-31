// The page draws the state that the program sends, and asks the program for everything (Shell/Bridge.cs).
'use strict';
const $ = id => document.getElementById(id);
let state = null, tab = 'play', asked = 0;
const waiting = new Map();

// ---- The program

function ask(what, more = {}) {
  return new Promise(done => {
    const id = ++asked;
    waiting.set(id, done);
    window.external.sendMessage(JSON.stringify({ id, do: what, ...more }));
  });
}

async function act(what, more, said) {
  const answer = await ask(what, more);
  if (!answer.ok) say(answer.error, true);
  else if (said) say(said);
  return answer.ok;
}

function receive(text) {
  const message = JSON.parse(text);
  if (message.state) {
    const other = state && (state.chosen !== message.state.chosen || state.playing && !message.state.playing);
    state = message.state;
    draw();
    if (other && tab === 'achievements') showAchievements();
  }
  if (message.progress != null) updating?.(message.progress);
  if (message.problem) showCrash(message.problem);
  const done = waiting.get(message.id);
  if (done) { waiting.delete(message.id); done(message); }
}

// ---- Drawing: el('button.quiet', { onclick }, children...)

function el(kind, more = {}, ...children) {
  const [tag, ...classes] = kind.split('.'), e = document.createElement(tag);
  if (classes.length) e.className = classes.join(' ');
  for (const [name, value] of Object.entries(more))
    if (name.startsWith('on')) e[name] = value;
    else if (value === true) e.setAttribute(name, '');
    else if (value !== false && value != null) e.setAttribute(name, value);
  e.append(...children.flat(Infinity).filter(c => c != null && c !== false));
  return e;
}

const tabs = { play: ['Play', drawPlay], mods: ['Mods', drawMods], options: ['Options', drawOptions], controls: ['Controls', drawControls], achievements: ['Achievements', drawAchievements], profiles: ['Profiles', drawProfiles], about: ['About', drawAbout] };
const chosen = () => state.profiles.find(p => p.id === state.chosen);

let heldFocus;   // what had the focus, while it cannot have it: the launcher is busy
function draw() {
  const focused = document.activeElement?.dataset?.key ?? heldFocus, scrolled = $('page').scrollTop;
  document.body.className = tab === 'play' ? 'home' : '';
  $('tabs').replaceChildren(...Object.entries(tabs).map(([id, [name]]) =>
    el('button', { role: 'tab', 'aria-selected': String(id === tab), 'data-key': 'tab-' + id, onclick: () => go(id) }, name)));
  $('newer').replaceChildren(...state.update?.newer ? [el('button.quiet', { 'data-key': 'newer', onclick: update }, `Update to ${state.update.newer}`)] : []);
  $('who').replaceChildren(el('small', {}, 'Profile'), el('button', { 'data-key': 'who', title: 'Choose another profile', onclick: () => go('profiles') }, chosen().name));
  $('page').replaceChildren(...tabs[tab][1]());
  $('page').scrollTop = scrolled;
  const again = focused && document.querySelector(`[data-key="${CSS.escape(focused)}"]`);
  heldFocus = state.busy && again?.disabled ? focused : undefined;
  again?.focus();
}

function go(id) { tab = id; $('page').scrollTop = 0; draw(); if (id === 'achievements') showAchievements(); }

function drawPlay() {
  if (!state.ready)
    return [el('div.setup', {},
      el('h2', {}, state.busy ? 'Reading your ROM' : 'Norforge needs your Super Metroid ROM'),
      el('p', {}, 'Once only: it makes the game\'s data from it, on this computer, and does not need the ROM after. It has to be the original Japan/USA version, a .sfc or .smc file.'),
      el('button.go', { disabled: state.busy, onclick: () => act('chooseRom').then(ok => ok && showPicture()) }, state.busy ? 'One moment' : 'Choose the ROM'))];
  const p = chosen(), here = state.playing === p.id;
  return [
    el('div.row', {}, el('button.go', { 'data-key': 'play', disabled: !!state.playing, onclick: () => act('play') }, state.playing ? 'Playing' : 'Play'),
      el('span', {}, here ? 'The game is running.' : p.lastPlayed ? `Last played ${day(p.lastPlayed)}, ${long(p.secondsPlayed)} in all` : 'Not played yet', p.patch && el('br'), p.patch && `With ${p.patch}`)),
    el('div', { id: 'saves' }, p.saves.map((s, i) => drawSave(s, i)))];
}

function drawSave(s, i) {
  const name = 'Samus ' + 'ABC'[i];
  if (!s) return el('div.save.empty', {}, el('h3', {}, name), el('p', {}, 'Empty'));
  const tanks = Math.floor(s.maxEnergy / 100), full = Math.floor(s.energy / 100);
  return el('div.save', {},
    el('h3', {}, name, el('b', {}, s.percent + '%')),
    el('div.tanks', { title: `Energy ${s.energy} of ${s.maxEnergy}` }, Array.from({ length: tanks }, (_, t) => el(t < full ? 'i' : 'i.used'))),
    el('p', {}, `${s.area}, ${String(s.hours).padStart(2, '0')}:${String(s.minutes).padStart(2, '0')}`));
}

function drawMods() {
  return [
    el('div.row', {}, el('h2', {}, 'Mods'), el('button.quiet.push', { onclick: addMod }, 'Add a mod'), el('button.quiet', { onclick: () => act('open', { what: 'mods' }) }, 'Open folder')),
    el('p.lead', {}, `On or off for ${chosen().name}. Changes take effect the next time the game starts.`),
    el('div.list', {}, state.mods.length ? state.mods.map(drawMod) : el('p', {}, 'There are no mods yet. Add one, or drop its .zip on this window.')),
    drawPatches()];
}

// ---- Fans' patches on the profile's game

const parts = {
  Rooms: 'rooms', RoomLook: 'the look of the rooms', SamusLook: 'the look of Samus', SamusMoves: 'how Samus moves', Weapons: 'weapons', Items: 'items, doors and blocks', Enemies: 'enemies',
  Music: 'music and sounds', Texts: 'menus and texts', Map: 'the map', Story: 'the story', Rules: 'some of the game\'s rules',
};
const listed = all => all.length < 2 ? all.join('') : all.slice(0, -1).join(', ') + ' and ' + all.at(-1);

function aboutPatch(p) {
  const counts = [p.roomsChanged && `${p.roomsChanged} changed`, p.roomsNew && `${p.roomsNew} new`].filter(Boolean).join(', ');
  const rooms = p.roomsLacking === 1 ? 'one room has' : `${p.roomsLacking} of its ${p.rooms} rooms have`;
  return [
    p.changed.length > 0 && el('p', {}, `It changes ${listed(p.changed.map(c => c === 'Rooms' && counts ? `rooms (${counts})` : parts[c]))}.`),
    p.roomsLacking * 5 > p.rooms || p.program > 1000
      ? el('p.bad', {}, `It also changes a lot of the game's program, which Norforge cannot play. ${p.roomsLacking ? `${rooms[0].toUpperCase() + rooms.slice(1)} something that will be missing or do nothing. ` : ''}You may get stuck.`)
      : p.roomsLacking ? el('p', {}, `It also changes some of the game's program, which Norforge cannot play: ${rooms} something that may be missing or do nothing.`)
      : p.program > 0 && el('p', {}, 'It also changes a little of the game\'s program. Norforge does not play that part.')];
}

// What a patch and one before it both change
const aboutClashes = over => over.map(o => el('p', {}, o.parts.length
  ? `It and ${o.name} both change ${listed(o.parts.map(c => parts[c]))}: where they change the same, this one is played.`
  : `It has something of its own where ${o.name} has too: one of them may not be complete.`));

function drawPatches() {
  const all = state.patches;
  const last = all.length - 1;
  return el('section', {},
    el('div.row', {}, el('h3', {}, 'Patches'), el('button.quiet.push', { 'data-key': 'patch', disabled: state.busy, onclick: () => choosePatch() }, 'Add a patch')),
    el('p.lead', {}, 'Fans change Super Metroid with patches (.ips, .ups or .bps files): other rooms, another look, a translation. Norforge puts them on your own copy of the game, for this profile only.'
      + (last > 0 ? ' They go on in this order. Where two change the same, the lower one is played.' : '')),
    last >= 0 && el('div.list', {}, all.map((p, i) => el('div.card', {},
      el('div', {}, el('h3', {}, p.name), p.about && aboutPatch(p.about), aboutClashes(p.over)),
      last > 0 && el('div.row', { role: 'group', 'aria-label': `Order of ${p.name}` },
        el('button.quiet', { 'aria-label': `Move ${p.name} up`, title: 'Up', 'data-key': 'patchUp-' + p.name, disabled: state.busy || i === 0, onclick: () => act('movePatch', { name: p.name, by: -1 }) }, '↑'),
        el('button.quiet', { 'aria-label': `Move ${p.name} down`, title: 'Down', 'data-key': 'patchDown-' + p.name, disabled: state.busy || i === last, onclick: () => act('movePatch', { name: p.name, by: 1 }) }, '↓')),
      el('button.quiet.danger', { disabled: state.busy, onclick: () => removePatch(p) }, 'Remove'),
      toggle('patch-' + p.name, p.name, p.on, on => act('turnPatch', { name: p.name, on }))))));
}

async function choosePatch() {
  const answer = await ask('choosePatch');
  if (!answer.ok) say(answer.error, true);
  else if (answer.patches) await putPatch(answer.patches);
}

// One of those in the player's file; on this profile, or on a new one
async function putPatch(names) {
  const which = names.length > 1 && el('select', { 'aria-label': 'Patch' }, names.map(n => el('option', { value: n }, n)));
  const saves = chosen().saves.some(Boolean);
  const where = await dialog(el('form', { method: 'dialog' }, el('h2', {}, names.length > 1 ? 'Which patch?' : `Play with ${names[0]}?`), which && el('p', {}, which),
    el('p', {}, saves ? `Take a new profile to start from the beginning. On ${chosen().name}, the game goes on from its saves, which may not fit another adventure. They are backed up first.` : 'Your ROM and your other profiles stay as they are.'),
    el('div.row', {}, el('button.quiet', { type: 'button', onclick: () => $('ask').close('') }, 'Cancel'), el('button.quiet', { value: 'this' }, `On ${chosen().name}`), el('button.quiet', { value: 'new', autofocus: saves }, 'On a new profile'))));
  if (!where) return;
  const name = which ? which.value : names[0];
  const answer = await ask('patch', { name, fresh: where === 'new' });
  if (!answer.ok) return dialog(el('form', { method: 'dialog' }, el('h2', {}, 'This patch cannot be played'), el('p', {}, answer.error), el('div.row', {}, el('button.quiet', { value: 'yes' }, 'Close'))));
  const its = state.patches.find(p => p.name === name);
  dialog(el('form', { method: 'dialog' }, el('h2', {}, `${name} is ready`), its.about && aboutPatch(its.about), aboutClashes(its.over), el('p', {}, 'RetroAchievements is off with a patch. Norforge\'s own achievements go on.'), el('div.row', {}, el('button.quiet', { value: 'yes' }, 'Close'))));
}

async function removePatch(p) {
  const others = state.patches.some(o => o.on && o !== p);
  if (await confirmed(`Remove ${p.name}?`, `${chosen().name} plays ${others ? 'on with the other patches' : 'the original game again'}, with the saves it has now. They are backed up first.`, 'Remove'))
    act('removePatch', { name: p.name }, 'Removed.');
}

function drawMod(m) {
  return el('div.card', {},
    el('div', {},
      el('h3', {}, m.name ?? m.folder, m.version && el('small', {}, `${m.version} by ${m.author}`)),
      m.description && el('p', {}, m.description),
      m.needs.length > 0 && el('p', {}, 'Needs ' + m.needs.join(', ')),
      m.on && m.options.map(o => el('label.choice', {}, o.title, choices(`mod-${m.folder}-${o.name}`, o.choices, o.value, value => act('modOption', { folder: m.folder, name: o.name, value })))),
      m.problem && el('p.bad', {}, 'Cannot run: ' + m.problem.split('\n')[0])),
    !m.ofTheGame && el('button.quiet.danger', { onclick: () => removeMod(m) }, 'Remove'),
    toggle('mod-' + m.folder, m.name ?? m.folder, m.on, on => act('mod', { folder: m.folder, on })));
}

function choices(key, all, value, change) {
  const e = el('select', { 'data-key': key }, all.map(c => el('option', { value: c, selected: c === value }, c)));
  e.onchange = () => change(e.value);
  return e;
}

function toggle(key, label, on, change) {
  return el('button.switch', { role: 'switch', 'aria-checked': String(on), 'aria-label': label, 'data-key': key, onclick: () => change(!on) });
}

async function addMod() {
  if (await confirmed('Add a mod', 'A mod is a program and can do anything on this computer that you can. Only add mods from people you trust.', 'Choose the file'))
    act('chooseMod');
}

async function removeMod(m) {
  if (await confirmed(`Remove ${m.name ?? m.folder}?`, 'It is removed for every profile, and kept in the launcher\'s deleted folder.', 'Remove'))
    act('removeMod', { folder: m.folder }, 'Removed.');
}

const options = [
  ['widescreen', 'Widescreen', 'Shows the room beside the original picture, up to 21:9.'],
  ['hd', 'HD', 'Four times the resolution, with smooth edges. What asks most of the computer.'],
  ['wideGame', 'Enemies move across the wide picture', 'Off: only near the original screen, as on the console.'],
  ['fullscreen', 'Start in full screen', 'Off: in a window.'],
];

const qualities = [
  ['fast', 'Fast', 'The original pixels, no added lights. For slower computers.'],
  ['balanced', 'Balanced', 'Dark rooms with lights and shadows, in the original pixels.'],
  ['beautiful', 'Beautiful', 'The lights, and HD with smooth edges.'],
];

function drawQuality() {
  const help = qualities.find(q => q[0] === state.quality)?.[2] ?? 'Your own mix of HD and the Dynamic Lights mod. Choose one to replace it.';
  return el('div.card', {}, el('div', {}, el('h3', {}, 'Picture quality'), el('p', {}, help)),
    el('div.row', { role: 'group', 'aria-label': 'Picture quality' }, qualities.map(([value, name]) =>
      el('button.quiet', { 'aria-pressed': String(value === state.quality), 'data-key': 'quality-' + value, onclick: () => act('quality', { value }) }, name))));
}

function drawOptions() {
  const volume = el('input', { type: 'range', min: 0, max: 100, step: 5, value: state.options.volume, 'aria-label': 'Volume', 'data-key': 'volume' });
  volume.onchange = () => act('option', { name: 'volume', value: Number(volume.value) });
  return [
    el('h2', {}, 'Options'), el('p.lead', {}, `For ${chosen().name}. Changes take effect the next time the game starts.`),
    el('div.list', {}, drawQuality(), options.map(([name, title, help]) =>
      el('div.card', {}, el('div', {}, el('h3', {}, title), el('p', {}, help)), toggle('option-' + name, title, state.options[name], value => act('option', { name, value })))),
      el('div.card', {}, el('div', {}, el('h3', {}, 'Volume')), volume))];
}

// ---- Controls. The game's names for keys and buttons are MonoGame's

const controls = [
  ['Moving', [['Up', 'Up'], ['Down', 'Down'], ['Left', 'Left'], ['Right', 'Right']]],
  ['Samus', [['A', 'Jump', 'A'], ['X', 'Shoot', 'X'], ['B', 'Run', 'B'], ['Select', 'Next item', 'Select'], ['Y', 'Put the item away', 'Y'], ['L', 'Aim down', 'L'], ['R', 'Aim up', 'R'], ['Start', 'Map and equipment', 'Start']]],
  ['Norforge', [['FastForward', 'Fast forward, held'], ['Widescreen', 'Widescreen on or off'], ['Hd', 'HD on or off'], ['FullScreen', 'Full screen'], ['Achievements', 'List of achievements'], ['Screenshot', 'Save a screenshot'], ['Report', 'Report a problem']]],
];
const signs = { "'": 'OemQuotes', ',': 'OemComma', '-': 'OemMinus', '.': 'OemPeriod', '/': 'OemQuestion', ';': 'OemSemicolon', '=': 'OemPlus', '[': 'OemOpenBrackets', '\\': 'OemPipe', ']': 'OemCloseBrackets', '`': 'OemTilde' };
const places = {
  Backspace: 'Back', Tab: 'Tab', Enter: 'Enter', NumpadEnter: 'Enter', Space: 'Space', Delete: 'Delete', Insert: 'Insert', Home: 'Home', End: 'End', PageUp: 'PageUp', PageDown: 'PageDown',
  ArrowUp: 'Up', ArrowDown: 'Down', ArrowLeft: 'Left', ArrowRight: 'Right', CapsLock: 'CapsLock', ShiftLeft: 'LeftShift', ShiftRight: 'RightShift', ControlLeft: 'LeftControl', ControlRight: 'RightControl',
  AltLeft: 'LeftAlt', AltRight: 'RightAlt', Pause: 'Pause', ScrollLock: 'Scroll', NumLock: 'NumLock', ContextMenu: 'Apps',
  NumpadDivide: 'Divide', NumpadMultiply: 'Multiply', NumpadSubtract: 'Subtract', NumpadAdd: 'Add', NumpadDecimal: 'Decimal',
};
const padButtons = ['A', 'B', 'X', 'Y', 'LeftShoulder', 'RightShoulder', 'LeftTrigger', 'RightTrigger', 'Back', 'Start', 'LeftStick', 'RightStick', 'DPadUp', 'DPadDown', 'DPadLeft', 'DPadRight', 'BigButton'];
const shown = {
  Back: 'Backspace', LeftShift: 'Left Shift', RightShift: 'Right Shift', LeftControl: 'Left Ctrl', RightControl: 'Right Ctrl', LeftAlt: 'Left Alt', RightAlt: 'Right Alt', PageUp: 'Page Up', PageDown: 'Page Down',
  Scroll: 'Scroll Lock', NumLock: 'Num Lock', CapsLock: 'Caps Lock', Apps: 'Menu', Divide: 'Num /', Multiply: 'Num *', Subtract: 'Num -', Add: 'Num +', Decimal: 'Num .',
  ...Object.fromEntries(Object.entries(signs).map(([sign, name]) => [name, sign])),
};
const shownPad = {
  LeftShoulder: 'LB', RightShoulder: 'RB', LeftTrigger: 'LT', RightTrigger: 'RT', LeftStick: 'Left stick, pressed', RightStick: 'Right stick, pressed', BigButton: 'Guide',
  DPadUp: 'D-pad up', DPadDown: 'D-pad down', DPadLeft: 'D-pad left', DPadRight: 'D-pad right',
};
const labelOf = (value, pad) => value === '' ? 'None' : (pad ? shownPad : shown)[value] ?? value.replace(/^NumPad/, 'Num ').replace(/^D(\d)$/, '$1');

// As the game sees it: letters and signs by what the keyboard writes, the others by their place. Null: one that it cannot see
function keyOf(e) {
  if (places[e.code]) return places[e.code];
  if (/^Numpad\d$/.test(e.code)) return 'NumPad' + e.code.slice(6);
  if (/^F\d+$/.test(e.key)) return e.key;
  if (/^[a-z]$/i.test(e.key)) return e.key.toUpperCase();
  if (/^\d$/.test(e.key)) return 'D' + e.key;
  return signs[e.key] ?? null;
}

function drawControls() {
  const set = Object.fromEntries(state.controls.map(c => [c.name, c]));
  const choice = (name, title, pad) => el('button.quiet', { 'data-key': `control-${name}-${pad}`, 'aria-label': `${title}, ${pad ? 'controller' : 'keyboard'}: ${labelOf(set[name][pad ? 'pad' : 'key'], pad)}`, onclick: () => listen(name, title, pad) },
    labelOf(set[name][pad ? 'pad' : 'key'], pad));
  return [
    el('div.row', {}, el('h2', {}, 'Controls'), el('button.quiet.push', { onclick: resetControls }, 'Reset to defaults')),
    el('p.lead', {}, `For ${chosen().name}. Click one to change it. Changes take effect the next time the game starts.`),
    el('div.controls', {}, controls.map(([group, lines]) => [
      el('h3', {}, group), el('span', {}, 'Keyboard'), el('span', {}, 'Controller'),
      lines.map(([name, title, snes]) => [el('div', {}, title, snes && el('small', {}, `SNES ${snes}`)), choice(name, title, false), choice(name, title, true)])])),
    el('p.lead', {}, 'Controller names are those of an Xbox one. The left stick always moves Samus too. What each does is as the game begins: its own options menu can change that too.')];
}

let listening = null, padChoosing = false;   // a button of the controller is being chosen: it does nothing else (pad.js)

async function listen(name, title, pad) {
  let value = null;
  const take = found => { value = found; $('ask').close('yes'); };
  const note = el('p', {}, pad ? 'Press a button on the controller. Escape cancels.' : 'Press a key. Escape cancels.');
  const none = el('button.quiet', { type: 'button', onclick: () => take('') }, 'Use none');
  const cancel = el('button.quiet', { type: 'button', onclick: () => $('ask').close('') }, 'Cancel');
  let before = null;
  listening = e => {
    if (e.code === 'Escape') return $('ask').close('');
    if (pad || e.repeat) return;
    const key = keyOf(e);
    if (key) take(key); else note.textContent = 'The game cannot use that key. Press another, or Escape to cancel.';
  };
  const look = () => {
    // Pressed since the dialog opened: one still held from before does not count
    const now = [...navigator.getGamepads()].filter(p => p?.mapping === 'standard').map(p => p.buttons.map(b => b.pressed || b.value > .5));
    const found = before && padButtons.findIndex((_, i) => now.some((p, n) => p[i] && before[n] && !before[n][i]));
    before = now;
    if (found != null && found >= 0) take(padButtons[found]);
  };
  const looking = pad && setInterval(look, 16);
  padChoosing = pad;
  const answer = await dialog(el('h2', {}, title), note, el('div.row', {}, none, cancel));
  listening = null;
  padChoosing = false;
  clearInterval(looking);
  if (answer !== 'yes') return;
  const other = value && state.controls.find(c => c.name !== name && c[pad ? 'pad' : 'key'] === value);
  if (await act('control', { name, pad, value }) && other) {
    const its = controls.flatMap(g => g[1]).find(c => c[0] === other.name)[1];
    say(`${its} had it: it is now ${labelOf(state.controls.find(c => c.name === other.name)[pad ? 'pad' : 'key'], pad)}.`);
  }
}

// First of all: a key being chosen does nothing else. And the web view never loads its page again
addEventListener('keydown', e => {
  if (listening) { e.preventDefault(); e.stopPropagation(); listening(e); }
  else if (e.key === 'F5' || e.ctrlKey && /^r$/i.test(e.key)) e.preventDefault();
}, true);
addEventListener('keyup', e => { if (listening || e.key === 'Alt') e.preventDefault(); }, true);

async function resetControls() {
  if (await confirmed('Reset the controls?', 'The keyboard and the controller go back to the way they came, for this profile.', 'Reset'))
    act('resetControls', {}, 'Reset.');
}

// ---- Achievements: Norforge's own, by profile, and RetroAchievements' for who has an account there

let achievements = null, retroShown = false, typedName = '';

async function showAchievements() {
  achievements = (await ask('achievements')).achievements;
  if (tab === 'achievements') draw();
}

function drawAchievements() {
  const part = (retro, name) => el('button.quiet', { 'aria-pressed': String(retro === retroShown), 'data-key': 'part-' + retro, onclick: () => { retroShown = retro; draw(); } }, name);
  return [
    el('div.row', {}, el('h2', {}, 'Achievements'), el('span.push', {}), part(false, 'Norforge'), part(true, 'RetroAchievements')),
    ...(retroShown ? drawRetro() : drawOwn())];
}

function earnedCard(a, picture, count) {
  return el(a.earned ? 'div.card.earned' : 'div.card', {},
    picture ? el('img', { src: picture, alt: '' }) : el('span.badge', {}),
    el('div', {}, el('h3', {}, a.title ?? 'Secret', a.points != null && el('small', {}, `${a.points} ${a.points === 1 ? 'point' : 'points'}`)), el('p', {}, a.description ?? 'Shown once you earn it.'), count),
    el('span.when', {}, a.earned ? day(a.earned) : a.rarity > 0 ? `${a.rarity.toFixed(0)} % have it` : ''));
}

function drawOwn() {
  const groups = achievements?.own ?? [], all = groups.flatMap(g => g.all), had = list => list.filter(a => a.earned).length;
  const part = g => el('section', {}, el('h3', {}, g.name, el('small', {}, ` ${had(g.all)} of ${g.all.length}`)),
    el('div.list.two', {}, g.all.map(a => earnedCard(a, a.picture ?? g.picture,
      a.told && !a.earned && a.goal > 1 && el('p.count', {}, el('progress', { max: a.goal, value: a.best, 'aria-label': a.title }), `${a.best} of ${a.goal}`)))));
  return [
    el('p.lead', {}, `${had(all)} of ${all.length} earned in ${chosen().name}, with any of its saves. No account needed. In the game, ${state.controls.find(c => c.name === 'Achievements').key || 'a key you choose in Controls'} opens this list.`),
    el('div.list', {}, el('div.card', {}, el('div', {}, el('h3', {}, 'Earn achievements'), el('p', {}, 'Norforge\'s own, and those of your mods.')),
      toggle('option-achievements', 'Earn achievements', state.options.achievements, value => act('option', { name: 'achievements', value })))),
    ...groups.filter(g => !g.mod).map(part), ...groups.filter(g => g.mod).map(part)];
}

function drawRetro() {
  const { user, possible } = state.retro, site = () => el('button.quiet', { type: 'button', onclick: () => act('retroAchievements') }, 'Open retroachievements.org');
  if (!possible) return [el('p.lead', {}, 'This Norforge was built without RetroAchievements\' library.')];
  if (!user) {
    const name = el('input', { type: 'text', required: true, autocomplete: 'off', spellcheck: 'false', 'aria-label': 'RetroAchievements name', placeholder: 'Name', value: typedName, 'data-key': 'ra-name' });
    const password = el('input', { type: 'password', required: true, autocomplete: 'off', 'aria-label': 'Password', placeholder: 'Password', 'data-key': 'ra-password' });
    const button = el('button.quiet', {}, 'Sign in');
    return [
      el('p.lead', {}, 'A bonus if you have a free RetroAchievements account: their Super Metroid achievements count there too, in their casual mode.'),
      el('form.setup', { onsubmit: e => { e.preventDefault(); signIn(name.value, password.value, button); } }, name, password,
        el('p', {}, 'Your password is sent to RetroAchievements once and never saved.'), el('div.row', {}, button, site()))];
  }
  const all = achievements?.retro?.all ?? [], had = all.filter(a => a.earned), points = list => list.reduce((sum, a) => sum + a.points, 0);
  const card = a => earnedCard(a, a.picture, !a.earned && a.progress && el('p', {}, a.progress));
  return [
    el('p.lead', {}, `Signed in as ${user}, for every profile. ` + (all.length ? `${had.length} of ${all.length} earned, ${points(had)} of ${points(all)} points.` : 'The list appears here after you play once.')),
    el('div.row', {}, site(), el('button.quiet', { onclick: signOut }, 'Sign out')),
    el('div.list.after', {},
      el('div.card', {}, el('div', {}, el('h3', {}, `Use it in ${chosen().name}`), el('p', {}, 'A mod that changes how the game plays turns it off until the game is started again. Norforge\'s own achievements go on.')),
        toggle('option-retro', 'Use RetroAchievements', state.options.retroAchievements, value => act('option', { name: 'retroAchievements', value }))),
      had.sort((a, b) => b.earned.localeCompare(a.earned)).map(card), all.filter(a => !a.earned).map(card))];
}

async function signIn(name, password, button) {
  typedName = name;
  button.disabled = true;
  button.textContent = 'Signing in';
  if (await act('signIn', { name, password }, 'Signed in.')) showAchievements();
}

async function signOut() {
  if (await confirmed('Sign out of RetroAchievements?', 'What you earned stays on your account there.', 'Sign out')) { if (await act('signOut', {}, 'Signed out.')) showAchievements(); }
}

function drawProfiles() {
  return [
    el('div.row', {}, el('h2', {}, 'Profiles'), el('button.quiet.push', { onclick: newProfile }, 'New profile')),
    el('p.lead', {}, 'Each has its own saves, options and choice of mods.'),
    el('div.list', {}, state.profiles.map(p => el(p.id === state.chosen ? 'div.card.chosen' : 'div.card', {},
      el('div', {}, el('h3', {}, p.name), el('p', {}, p.lastPlayed ? `Last played ${day(p.lastPlayed)}, ${long(p.secondsPlayed)} in all` : 'Not played yet'), el('p', {}, `${p.achievements.earned} of ${p.achievements.all} achievements`), p.patch && el('p', {}, `Patch: ${p.patch}`)),
      el('button.quiet', { onclick: () => rename(p) }, 'Rename'),
      el('button.quiet', { onclick: () => act('duplicate', { profile: p.id }, 'Copied, with its saves.') }, 'Duplicate'),
      state.profiles.length > 1 && el('button.quiet.danger', { onclick: () => deleteProfile(p) }, 'Delete'),
      p.id === state.chosen ? el('span.tag', {}, 'Chosen') : el('button.quiet', { onclick: () => act('choose', { profile: p.id }) }, 'Choose')))),
    el('section', {},
      el('div.row', {}, el('h3', {}, `Backups of ${chosen().name}`), el('button.quiet.push', { onclick: () => act('backup', {}, 'Backed up.') }, 'Back up now'), el('button.quiet', { onclick: () => act('open', { what: 'profile' }) }, 'Open folder')),
      el('p.lead', {}, 'Made before each game if the saves changed. The last 20 are kept.'),
      el('div.list', {}, state.backups.map(b => el('div.card', {}, el('div', {}, b.replaceAll('.', ':')), el('button.quiet', { onclick: () => bringBack(b) }, 'Restore')))))];
}

async function newProfile() {
  const name = await prompted('New profile', 'Its name', '', 'Create');
  if (name) act('newProfile', { name });
}
async function rename(p) {
  const name = await prompted('Rename the profile', 'Its name', p.name, 'Rename');
  if (name) act('rename', { profile: p.id, name });
}
async function deleteProfile(p) {
  if (await confirmed(`Delete ${p.name}?`, 'Its saves go with it. The launcher keeps them in its deleted folder.', 'Delete'))
    act('deleteProfile', { profile: p.id }, 'Deleted.');
}
async function bringBack(name) {
  if (await confirmed('Restore this backup?', 'It replaces the three saves of this profile. Those of now are backed up first.', 'Restore'))
    act('bringBack', { name }, 'Restored.');
}

let updating = null;   // told how much of the new version is here, in %

async function update() {
  if (state.playing) return say('Close the game first.', true);
  if (!await confirmed(`Update to Norforge ${state.update.newer}?`, 'It is downloaded and takes the place of this version, then the launcher starts again. Your profiles, saves, mods and the game\'s data stay as they are.', 'Update')) return;
  const bar = el('progress', { max: 100, value: 0, 'aria-label': 'Downloaded' }), note = el('p', {}, 'Downloading'), cancel = el('button.quiet', { type: 'button', onclick: () => $('ask').close('') }, 'Cancel');
  updating = part => { bar.value = part; note.textContent = part < 100 ? `Downloading, ${part} %` : 'Putting it in place'; cancel.disabled = part >= 100; };
  dialog(el('h2', {}, `Norforge ${state.update.newer}`), note, bar, el('div.row', {}, cancel)).then(() => updating && ask('cancelUpdate'));   // Escape too
  const answer = await ask('update');
  updating = null;
  $('ask').close('');
  if (!answer.ok) say(answer.error, true);
}

function drawUpdate() {
  const { newer, looked } = state.update;
  return el('section', {}, el('h3', {}, 'Updates'),
    el('p.lead', {}, newer ? `Norforge ${newer} is available.` : looked ? 'This is the newest version.' : looked === false ? 'Could not look for updates.' : 'Looking for updates.'),
    el('div.row', {}, newer ? el('button.quiet', { 'data-key': 'update', onclick: update }, `Update to ${newer}`) : el('button.quiet', { 'data-key': 'update', onclick: () => act('lookForUpdate') }, 'Look for updates')));
}

const keyFor = name => { const { key, pad } = state.controls.find(c => c.name === name); return key ? labelOf(key, false) : pad ? labelOf(pad, true) : 'the key you choose in Controls'; };

function drawAbout() {
  return [
    el('h2', {}, 'Norforge ' + state.version),
    el('p.lead', {}, 'Super Metroid on the PC from your own ROM, in C#, open to mods. Fan-made, with no link to Nintendo.'),
    ...(state.update ? [drawUpdate()] : []),
    el('section', {}, el('h3', {}, 'Something went wrong in the game?'),
      el('p.lead', {}, `Press ${keyFor('Report')} when it happens. Norforge saves a report with a screenshot, every button you pressed since the game started, your save and your list of mods, so that it can be seen again. Nothing is sent: attach the file yourself when you tell about the problem.`),
      el('div.row', {}, el('button.quiet', { onclick: () => act('open', { what: 'reports' }) }, 'Open reports'))),
    el('section', {}, el('h3', {}, 'Screenshots'), el('p.lead', {}, `${keyFor('Screenshot')} saves one while you play. Those of ${chosen().name} are here.`),
      el('div.row', {}, el('button.quiet', { onclick: () => act('open', { what: 'screenshots' }) }, 'Open screenshots'))),
    el('section', {}, el('h3', {}, 'Files'), el('p.lead', {}, state.folder),
      el('div.row', {}, el('button.quiet', { onclick: () => act('open', { what: 'player' }) }, 'Open folder'), el('button.quiet', { onclick: () => act('open', { what: 'deleted' }) }, 'Open deleted things')))];
}

// ---- Words, dialogs

function day(text) {
  const d = new Date(text), days = Math.round((new Date().setHours(0, 0, 0, 0) - new Date(text).setHours(0, 0, 0, 0)) / 864e5);
  return days === 0 ? 'today' : days === 1 ? 'yesterday' : d.toLocaleDateString(undefined, { day: 'numeric', month: 'long', year: 'numeric' });
}
function long(seconds) {
  const minutes = Math.floor(seconds / 60);
  return minutes < 1 ? 'less than a minute' : minutes < 60 ? `${minutes} min` : `${Math.floor(minutes / 60)} h ${minutes % 60} min`;
}

let silence;
function say(text, bad = false) {
  $('say').textContent = text;
  $('say').className = bad ? 'on bad' : 'on';
  clearTimeout(silence);
  silence = setTimeout(() => $('say').className = '', bad ? 7000 : 3000);
}

function dialog(...children) {
  const box = $('ask');
  box.replaceChildren(...children);
  box.returnValue = '';
  box.showModal();
  return new Promise(done => box.onclose = () => done(box.returnValue));
}
const buttons = yes => el('div.row', {}, el('button.quiet', { type: 'button', onclick: () => $('ask').close('') }, 'Cancel'), el('button.quiet', { value: 'yes' }, yes));
const confirmed = async (title, text, yes) => await dialog(el('form', { method: 'dialog' }, el('h2', {}, title), el('p', {}, text), buttons(yes))) === 'yes';
async function prompted(title, label, value, yes) {
  const input = el('input', { type: 'text', maxlength: 40, value, required: true, 'aria-label': label, autofocus: true });
  return await dialog(el('form', { method: 'dialog' }, el('h2', {}, title), input, buttons(yes))) === 'yes' ? input.value : null;
}
function showCrash(text) {
  dialog(el('form', { method: 'dialog' }, el('h2', {}, 'The game stopped on an error'), el('p', {}, 'Your last save is safe. This is what the game said:'), el('pre', {}, text), el('div.row', {}, el('button.quiet', { value: 'yes' }, 'Close'))));
}

// ---- Files dropped on the window

let over = 0;
const hasFiles = e => e.dataTransfer?.types.includes('Files');
addEventListener('dragenter', e => { if (hasFiles(e)) { over++; document.body.classList.add('dropping'); } });
addEventListener('dragleave', e => { if (hasFiles(e) && --over <= 0) { over = 0; document.body.classList.remove('dropping'); } });
addEventListener('dragover', e => e.preventDefault());
addEventListener('drop', async e => {
  e.preventDefault();
  over = 0;
  document.body.classList.remove('dropping');
  const file = e.dataTransfer.files[0];
  if (!file) return;
  if (file.size > 64 << 20) return say('That file is too large to be dropped: use the button.', true);
  const reader = new FileReader();
  reader.onload = async () => {
    const dropped = { name: file.name, data: reader.result.split(',')[1] ?? '' }, answer = await ask('drop', dropped);
    if (!answer.ok) say(answer.error, true);
    else if (answer.what === 'patch') putPatch(answer.patches);
    else if (answer.what === 'mod') {
      if (await confirmed('Add this mod?', `${file.name} is a program and can do anything on this computer that you can. Only add mods from people you trust.`, 'Add')) act('drop', { ...dropped, sure: true }, 'Added.');
    } else { say('Ready to play.'); showPicture(); }
  };
  reader.readAsDataURL(file);
});

// ---- Start

function cover(picture) {
  if (picture) { $('cover').style.backgroundImage = `url(${picture})`; $('cover').className = 'on'; }
}
async function showPicture() { cover((await ask('picture')).picture); }

if (window.shown) {   // a picture of the page, without the program
  state = window.shown.state;
  achievements = window.shown.achievements;
  tab = location.hash.slice(1) || 'play';
  draw();
  cover(window.shown.picture);
} else {
  window.external.receiveMessage(receive);
  act('start').then(ok => { if (ok && state.updated) say(`Norforge ${state.version} is installed.`); showPicture(); });
}
