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
  if (message.state) { state = message.state; draw(); }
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
  e.append(...children.flat().filter(c => c != null && c !== false));
  return e;
}

const tabs = { play: ['Play', drawPlay], mods: ['Mods', drawMods], options: ['Options', drawOptions], profiles: ['Profiles', drawProfiles], about: ['About', drawAbout] };
const chosen = () => state.profiles.find(p => p.id === state.chosen);

function draw() {
  const focused = document.activeElement?.dataset?.key, scrolled = $('page').scrollTop;
  document.body.className = tab === 'play' ? 'home' : '';
  $('tabs').replaceChildren(...Object.entries(tabs).map(([id, [name]]) =>
    el('button', { role: 'tab', 'aria-selected': String(id === tab), 'data-key': 'tab-' + id, onclick: () => go(id) }, name)));
  $('who').replaceChildren(el('small', {}, 'Profile'), el('button', { 'data-key': 'who', title: 'Choose another profile', onclick: () => go('profiles') }, chosen().name));
  $('page').replaceChildren(...tabs[tab][1]());
  $('page').scrollTop = scrolled;
  if (focused) document.querySelector(`[data-key="${CSS.escape(focused)}"]`)?.focus();
}

function go(id) { tab = id; $('page').scrollTop = 0; draw(); }

function drawPlay() {
  if (!state.ready)
    return [el('div.setup', {},
      el('h2', {}, state.busy ? 'Reading your ROM' : 'Norforge needs your Super Metroid ROM'),
      el('p', {}, 'Once only: it makes the game\'s data from it, on this computer, and does not need the ROM after. It has to be the original Japan/USA version, a .sfc or .smc file.'),
      el('button.go', { disabled: state.busy, onclick: () => act('chooseRom').then(ok => ok && showPicture()) }, state.busy ? 'One moment' : 'Choose the ROM'))];
  const p = chosen(), here = state.playing === p.id;
  return [
    el('div.row', {}, el('button.go', { 'data-key': 'play', disabled: !!state.playing, onclick: () => act('play') }, state.playing ? 'Playing' : 'Play'),
      el('span', {}, here ? 'The game is running.' : p.lastPlayed ? `Last played ${day(p.lastPlayed)}, ${long(p.secondsPlayed)} in all` : 'Not played yet')),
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
    el('div.list', {}, state.mods.length ? state.mods.map(drawMod) : el('p', {}, 'There are no mods yet. Add one, or drop its .zip on this window.'))];
}

function drawMod(m) {
  return el('div.card', {},
    el('div', {},
      el('h3', {}, m.name ?? m.folder, m.version && el('small', {}, `${m.version} by ${m.author}`)),
      m.description && el('p', {}, m.description),
      m.needs.length > 0 && el('p', {}, 'Needs ' + m.needs.join(', ')),
      m.problem && el('p.bad', {}, 'Cannot run: ' + m.problem.split('\n')[0])),
    !m.ofTheGame && el('button.quiet.danger', { onclick: () => removeMod(m) }, 'Remove'),
    toggle('mod-' + m.folder, m.name ?? m.folder, m.on, on => act('mod', { folder: m.folder, on })));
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
  ['widescreen', 'Widescreen', 'Shows the room beside the original picture, up to 21:9. F4 in the game.'],
  ['hd', 'HD', 'Four times the resolution, with smooth edges. F5 in the game. Turn it off if the game is slow.'],
  ['wideGame', 'Enemies move across the wide picture', 'Off: only near the original screen, as on the console.'],
  ['fullscreen', 'Start in full screen', 'F11 in the game.'],
];

function drawOptions() {
  const volume = el('input', { type: 'range', min: 0, max: 100, step: 5, value: state.options.volume, 'aria-label': 'Volume', 'data-key': 'volume' });
  volume.onchange = () => act('option', { name: 'volume', value: Number(volume.value) });
  return [
    el('h2', {}, 'Options'), el('p.lead', {}, `For ${chosen().name}. Changes take effect the next time the game starts.`),
    el('div.list', {}, options.map(([name, title, help]) =>
      el('div.card', {}, el('div', {}, el('h3', {}, title), el('p', {}, help)), toggle('option-' + name, title, state.options[name], value => act('option', { name, value })))),
      el('div.card', {}, el('div', {}, el('h3', {}, 'Volume')), volume))];
}

function drawProfiles() {
  return [
    el('div.row', {}, el('h2', {}, 'Profiles'), el('button.quiet.push', { onclick: newProfile }, 'New profile')),
    el('p.lead', {}, 'Each has its own saves, options and choice of mods.'),
    el('div.list', {}, state.profiles.map(p => el(p.id === state.chosen ? 'div.card.chosen' : 'div.card', {},
      el('div', {}, el('h3', {}, p.name), el('p', {}, p.lastPlayed ? `Last played ${day(p.lastPlayed)}, ${long(p.secondsPlayed)} in all` : 'Not played yet')),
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

function drawAbout() {
  const keys = [['Arrows', 'D-pad'], ['Z, X, A, S', 'B, A, Y, X'], ['C, V', 'L, R'], ['Enter, right Shift', 'Start, Select'], ['Tab, held', 'Fast forward'], ['F2', 'Dynamic lights'], ['F4, F5', 'Widescreen, HD'], ['F11', 'Full screen']];
  return [
    el('h2', {}, 'Norforge ' + state.version),
    el('p.lead', {}, 'Super Metroid on the PC from your own ROM, in C#, open to mods. Fan-made, with no link to Nintendo.'),
    el('section', {}, el('h3', {}, 'Keys'), el('table', {}, keys.map(([key, what]) => el('tr', {}, el('td', {}, key), el('td', {}, what)))), el('p', {}, 'A controller works too.')),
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
  const zip = /\.zip$/i.test(file.name);
  if (zip && !await confirmed('Add this mod?', `${file.name} is a program and can do anything on this computer that you can. Only add mods from people you trust.`, 'Add')) return;
  const reader = new FileReader();
  reader.onload = async () => {
    if (await act('drop', { name: file.name, data: reader.result.split(',')[1] ?? '' }, zip ? 'Added.' : 'Ready to play.') && !zip) showPicture();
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
  tab = location.hash.slice(1) || 'play';
  draw();
  cover(window.shown.picture);
} else {
  window.external.receiveMessage(receive);
  act('start').then(showPicture);
}
