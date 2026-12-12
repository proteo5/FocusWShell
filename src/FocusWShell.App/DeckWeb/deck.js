// El deck por la red (ADR 0021). Recibe el estado de FocusWShell por WebSocket y manda comandos (protocolo v1).
'use strict';

const T = {
  es: {
    focus: 'Foco', previous: 'Anterior', toPanel: 'Al panel', freeAll: 'Liberar todas', move: 'Mover…', moving: 'Moviendo…', pin: 'Anclar…', pinning: 'Anclando…', inUse: 'en uso',
    minimize: 'Minimizar…', minimizing: 'Minimizando…', close: 'Cerrar…', closing: 'Cerrando…',
    pickMinimize: 'Toca una app de un panel para minimizarla (o devolverla).',
    full: 'Pantalla…', fulling: 'Eligiendo…', pickFull: 'Toca la app que quieres en pantalla completa. Para salir, tócala en el foco.', pickScreen: n => `¿En qué monitor va ${n}?`, from: n => `de ${n}`, pickClose: 'Toca la app que quieres cerrar. Si tiene algo sin guardar, ella pregunta en el PC.',
    freeAllSure: '¿Liberar? Toca otra vez', layout: 'Disposición del principal', system: 'Sistema', awakeOn: 'Pantalla encendida', awakeOff: 'Pantalla: normal',
    mouse: 'Ratón al foco', rearrange: 'Reordenar todas', resetTip: 'Mantén apretado para restablecer el ancho',
    tiles: 'Cuadrícula', stack: 'Pestañas', list: 'Lista', fill: 'Llenar', prevTab: 'Pestaña anterior', nextTab: 'Pestaña siguiente',
    pickPin: 'Toca una app para anclarla o desanclarla en su panel. Toca Anclar otra vez para terminar.',
    pickApp: 'Toca las apps que quieres mover (una o varias del mismo panel).', pickPanel: n => n === 1 ? 'Toca otra del mismo panel, o el panel donde va (o Libres).' : `${n} apps elegidas: toca el panel donde van, o Libres.`, noRoom: (n, why) => `${n} no cabe aquí: ${why}`, fixMisfit: why => `Mover lo que no cabe. ${why}`, all: 'Todas', none: 'Ninguna',
    free: 'Libres', noFree: 'Sin ventanas libres.', pages: 'Páginas', nothingInFocus: 'Nada en el foco',
    monitors: n => `${n} ${n === 1 ? 'monitor' : 'monitores'}`, apps: n => `${n} apps`,
    locked: 'El PC está bloqueado', lockedHelp: 'Desbloquéalo en el PC y el deck vuelve solo.',
    connecting: 'Conectando…', reconnecting: 'Reconectando… los toques no llegan al PC', sites: 'Sitios', loose: 'Páginas sueltas',
    retryNow: 'Reintentar ahora', since: m => m < 1 ? 'Hace un momento' : m < 60 ? `Hace ${m} min` : `Hace ${Math.floor(m / 60)} h`,
    away: {
      sleep: ['🌙', 'El PC está en suspensión', 'Cuando lo despiertes, el deck vuelve solo.'],
      shutdown: ['⏻', 'El PC se está apagando', 'Cuando lo enciendas e inicies sesión, el deck vuelve solo.'],
      logoff: ['👋', 'Se cerró la sesión de Windows', 'Cuando inicies sesión otra vez, el deck vuelve solo.'],
      closed: ['✕', 'FocusWShell se cerró', 'Cuando lo abras otra vez, el deck vuelve solo.'],
      off: ['📴', 'El deck en la red se apagó', 'Cuando lo prendas otra vez en FocusWShell, el deck vuelve solo.'],
      lost: ['📡', 'Sin conexión con el PC', 'Puede estar apagado o fuera de la red. Cuando vuelva, el deck vuelve solo.'],
    },
    privateWindows: 'Ventanas privadas', privateWindow: n => `🕶 Ventana privada · ${n} pestañas`, back: '‹ Sitios',
    loading: 'Leyendo las páginas…', noPages: 'No hay pestañas que leer en Chrome ni en Edge.', closeAll: 'Cerrar todas',
  },
  en: {
    focus: 'Focus', previous: 'Previous', toPanel: 'To panel', freeAll: 'Free all', move: 'Move…', moving: 'Moving…', pin: 'Pin…', pinning: 'Pinning…', inUse: 'in use',
    minimize: 'Minimize…', minimizing: 'Minimizing…', close: 'Close…', closing: 'Closing…',
    pickMinimize: 'Tap an app in a panel to minimize it (or bring it back).',
    full: 'Fullscreen…', fulling: 'Choosing…', pickFull: 'Tap the app you want in fullscreen. To leave, tap it in the focus.', pickScreen: n => `Which monitor for ${n}?`, from: n => `from ${n}`, pickClose: 'Tap the app you want to close. If it has unsaved work, it asks on the PC.',
    freeAllSure: 'Free all? Tap again', layout: 'Main screen layout', system: 'System', awakeOn: 'Screen kept on', awakeOff: 'Screen: normal',
    mouse: 'Mouse to focus', rearrange: 'Rearrange all', resetTip: 'Press and hold to reset the width',
    tiles: 'Tiles', stack: 'Tabs', list: 'List', fill: 'Fill', prevTab: 'Previous tab', nextTab: 'Next tab',
    pickPin: 'Tap an app to pin or unpin it in its panel. Tap Pin again to finish.',
    pickApp: 'Tap the apps you want to move (one, or several from the same panel).', pickPanel: n => n === 1 ? 'Tap another one from the same panel, or the panel where it goes (or Free).' : `${n} apps chosen: tap the panel where they go, or Free.`, noRoom: (n, why) => `${n} doesn’t fit here: ${why}`, fixMisfit: why => `Move what doesn’t fit. ${why}`, all: 'All', none: 'None',
    free: 'Free', noFree: 'No free windows.', pages: 'Pages', nothingInFocus: 'Nothing in focus',
    monitors: n => `${n} ${n === 1 ? 'monitor' : 'monitors'}`, apps: n => `${n} apps`,
    locked: 'The PC is locked', lockedHelp: 'Unlock it on the PC and the deck comes back by itself.',
    connecting: 'Connecting…', reconnecting: 'Reconnecting… taps don’t reach the PC', sites: 'Sites', loose: 'Single pages',
    retryNow: 'Retry now', since: m => m < 1 ? 'Just now' : m < 60 ? `${m} min ago` : `${Math.floor(m / 60)} h ago`,
    away: {
      sleep: ['🌙', 'The PC is asleep', 'When you wake it up, the deck comes back by itself.'],
      shutdown: ['⏻', 'The PC is shutting down', 'When you turn it on and sign in, the deck comes back by itself.'],
      logoff: ['👋', 'You signed out of Windows', 'When you sign in again, the deck comes back by itself.'],
      closed: ['✕', 'FocusWShell was closed', 'When you open it again, the deck comes back by itself.'],
      off: ['📴', 'The deck on the network was turned off', 'When you turn it on again in FocusWShell, the deck comes back by itself.'],
      lost: ['📡', 'No connection to the PC', 'It may be off or out of the network. When it\'s back, the deck comes back by itself.'],
    },
    privateWindows: 'Private windows', privateWindow: n => `🕶 Private window · ${n} tabs`, back: '‹ Sites',
    loading: 'Reading the pages…', noPages: 'No Chrome or Edge tabs to read.', closeAll: 'Close all',
  },
};
const L = T[(navigator.language || 'en').toLowerCase().startsWith('es') ? 'es' : 'en'];
document.querySelectorAll('[data-t]').forEach(e => { e.textContent = L[e.dataset.t]; });

const $ = id => document.getElementById(id);
const esc = x => String(x).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
const icon = key => `/icon?key=${encodeURIComponent(key)}`;
// Si no hay icono, la inicial de la app en su lugar (no una imagen rota).
const img = (key, name) => `<img src="${icon(key)}" alt="" data-i="${esc((name || '?')[0].toUpperCase())}" onerror="noIcon(this)">`;
function noIcon(el) { const s = document.createElement('span'); s.className = 'ph'; s.textContent = el.dataset.i; el.replaceWith(s); }

let state = null, ws = null, seq = 0;
let moving = null;            // null | 'app' | 'panel'
let picked = [];             // las apps elegidas para mover: una o varias, todas del mismo panel (o de Libres)
const pickedFrom = () => picked.length ? picked[0].panel || null : undefined;
const isPicked = a => picked.some(x => x.id === a.id);
// Por qué no caben las elegidas en un panel (la primera que no cabe), o null si es un destino.
function whyNot(panel) {
  const a = picked.find(x => x.noRoom && x.noRoom[panel]);
  return a ? L.noRoom(a.name, a.noRoom[panel]) : null;
}
function moveTo(panel) { if (whyNot(panel)) return; send('move', { ids: picked.map(a => a.id), panel }); endMove(); }
let pinning = false;          // modo Anclar: tocar alterna el ancla; sigue prendido hasta tocarlo otra vez
let minimizing = false, closing = false;   // Minimizar y Cerrar: se apagan tras un toque, como en el deck del PC
let fulling = false, fullApp = null;       // Pantalla…: la app y, si hay varios monitores, el monitor
let freeAllArmed = 0;         // «Liberar todas» pide un segundo toque en 4 s
const anyMode = () => !!moving || pinning || minimizing || closing || fulling;
function clearModes() { moving = null; picked = []; pinning = false; minimizing = false; closing = false; fulling = false; fullApp = null; status(''); }
let pagesOpen = false, pages = null, site = null;

function lock(on) {
  if (document.body.classList.contains('locked') === on) return;
  document.body.classList.toggle('locked', on);
  if (on) { state = null; pages = null; pagesOpen = false; site = null; clearModes(); $('monitors').innerHTML = ''; $('free').innerHTML = ''; $('focusTile').innerHTML = ''; $('pagesView').innerHTML = ''; }
}

function status(text, bad) { $('status').textContent = text || ''; $('status').className = 'status' + (bad ? ' bad' : ''); }
function send(cmd, data) {
  if (ws && ws.readyState === 1) ws.send(JSON.stringify({ cmd, seq: ++seq, ...data }));
  else if (downSince) notice(true); // un toque sin conexión se pierde: que se vea por qué
}

// --- Conexión ---------------------------------------------------------------------------------------------
// El PC manda algo al menos cada 3 s (un latido). Si pasan 8 s sin nada, la conexión se da por muerta: así se nota
// en segundos que el PC se apagó o se cayó la red, aunque el navegador no se entere. Cuando el PC puede, avisa
// antes por qué se va («bye»). La página no se recarga nunca: con el PC apagado, recargar deja la página de error
// del navegador y ya nada reintenta. Sólo se vuelve a abrir la conexión, hasta que el PC conteste.
const STALE = 8000;
// Un corte breve (la wifi de la tablet que se duerme) no tapa el deck: pasado NOTICE, un aviso y el deck atenuado;
// pasado COVER, la pantalla negra. Los dos cuentan desde que la conexión se dio por muerta.
const NOTICE = 1200, COVER = 10000;
let alive = false, lastMsg = 0, downSince = 0, why = null, attempt = 0, retryTimer = 0, showTimer = 0, noticeTimer = 0, openTimer = 0;

function notice(on) {
  clearTimeout(noticeTimer); noticeTimer = 0;
  document.body.classList.toggle('reconnecting', on && !document.body.classList.contains('offline'));
}

function offline(on) {
  if (document.body.classList.contains('offline') === on) { renderOffline(); return; }
  document.body.classList.toggle('offline', on);
  if (on) notice(false);
  if (on) { pagesOpen = false; site = null; clearModes(); }
  renderOffline();
}

function renderOffline() {
  if (!document.body.classList.contains('offline')) return;
  const [ico, title, help] = L.away[why] || L.away.lost;
  $('offIcon').textContent = ico; $('offTitle').textContent = title; $('offHelp').textContent = help;
  $('offSince').textContent = L.since(Math.floor((Date.now() - downSince) / 60000));
}

// Llegó el estado (o «bloqueado»): el PC está ahí.
function back() {
  clearTimeout(showTimer); showTimer = 0; downSince = 0; why = null; attempt = 0;
  notice(false);
  offline(false);
}

function connect() {
  clearTimeout(retryTimer); retryTimer = 0;
  if (ws) return; // ya hay una abriéndose o abierta
  if (!state) status(L.connecting); // al reconectar, la guía del modo («elige un panel») se queda
  const s = ws = new WebSocket(`ws://${location.host}/ws${location.search}`);
  // Con el PC suspendido, abrir puede tardar mucho en fallar: a los 6 s se da por fallido.
  openTimer = setTimeout(() => { if (s.readyState === 0) drop(s); }, 6000);
  s.onopen = () => { clearTimeout(openTimer); alive = true; lastMsg = Date.now(); if (!state) status(''); };
  s.onclose = () => drop(s);
  s.onmessage = e => {
    lastMsg = Date.now();
    const m = JSON.parse(e.data);
    if (m.type === 'ping') return;
    if (m.type === 'bye') { why = m.reason; drop(s); return; }
    // Con el PC bloqueado no llega el estado: se tapa todo y se olvida lo que había.
    if (m.type === 'locked') { back(); lock(true); return; }
    if (m.type === 'state') { back(); lock(false); state = m.state; render(); }
    if (m.type === 'pages') { pages = m.pages; renderPages(); }
  };
}

function drop(s) {
  if (s !== ws) return; // una conexión vieja
  clearTimeout(openTimer);
  s.onopen = s.onclose = s.onmessage = null;
  try { s.close(); } catch { /* ya cerrada */ }
  ws = null; alive = false;
  if (!downSince) downSince = Date.now();
  // Si el PC dijo por qué se va, se tapa ya; un corte sin aviso, sólo si dura más de COVER.
  if (why) offline(true);
  else if (!showTimer && !document.body.classList.contains('offline')) {
    showTimer = setTimeout(() => { showTimer = 0; if (!ws || !alive) { why = why || 'lost'; offline(true); } }, COVER);
    noticeTimer = setTimeout(() => notice(true), NOTICE);
  }
  // Rápido el primer minuto; después cada 30 s, sin rendirse.
  const delay = Date.now() - downSince < 60000 ? Math.min(500 * 2 ** attempt, 8000) : 30000;
  attempt++;
  clearTimeout(retryTimer);
  retryTimer = setTimeout(connect, delay);
}

// Al volver a la pestaña, a la red o al despertar la tablet, se prueba de inmediato: con la pantalla apagada el
// navegador frena los temporizadores.
function wake() {
  if (ws && alive && Date.now() - lastMsg > STALE) drop(ws);
  if (!ws) connect();
}
setInterval(() => { if (ws && alive && Date.now() - lastMsg > STALE) drop(ws); renderOffline(); }, 2000);
document.addEventListener('visibilitychange', () => { if (!document.hidden) wake(); });
addEventListener('online', wake);
addEventListener('pageshow', wake);
$('retryNow').onclick = () => { attempt = 0; if (ws && !alive) drop(ws); connect(); };

// --- Izquierda ------------------------------------------------------------------------------------------

function renderLeft() {
  const apps = state.monitors.reduce((n, m) => n + m.panels.reduce((k, p) => k + p.apps.filter(a => a.state !== 'Closed').length, 0), 0);
  $('summary').textContent = `${L.monitors(state.monitors.length)} · ${L.apps(apps)}`;
  const f = state.focus, tile = $('focusTile');
  tile.className = 'focusTile' + (f ? '' : ' empty') + (moving === 'panel' && picked.length === 1 && (!f || picked[0].id !== f.id) ? ' pick' : '');
  // Como en el deck del PC: si el teclado está en otra app, se ve a su lado, más pequeña y con borde blanco.
  const use = f && state.foreground && state.foreground !== f.id ? findApp(state.foreground) : null;
  // Como en el deck del PC: debajo del nombre, de qué panel viene.
  const home = f && f.panel ? state.monitors.flatMap(m => m.panels).find(p => p.id === f.panel) : null;
  const from = home ? `<small class="from">${esc(L.from(home.name))}</small>` : '';
  tile.innerHTML = !f ? esc(L.nothingInFocus)
    : !use ? `${img(f.key, f.name)}<span>${esc(f.name)}</span>${from}`
    : `<div class="duo"><div class="main">${img(f.key, f.name)}<span>${esc(f.name)}</span>${from}</div><div class="sep"></div>`
      + `<div class="use">${img(use.key, use.name)}<span>${esc(use.name)}</span><small>${esc(L.inUse)}</small></div></div>`;
  $('previous').disabled = !state.hasPrevious;
  $('toPanel').disabled = !f;
  const move = $('move');
  move.classList.toggle('on', !!moving);
  move.querySelector('span').textContent = moving ? L.moving : L.move;
  const bad = moving && picked.find(a => a.misfit);
  if (moving) status((bad ? L.noRoom(bad.name, bad.misfit) + '. ' : '') + (moving === 'app' ? L.pickApp : L.pickPanel(picked.length)));
  $('pin').classList.toggle('on', pinning);
  $('pin').querySelector('span').textContent = pinning ? L.pinning : L.pin;
  if (pinning) status(L.pickPin);
  for (const [id, on, text, busy] of [['minimize', minimizing, L.minimize, L.minimizing], ['close', closing, L.close, L.closing]]) {
    $(id).classList.toggle('on', on);
    $(id).querySelector('span').textContent = on ? busy : text;
  }
  if (minimizing) status(L.pickMinimize);
  $('fullMode').classList.toggle('on', fulling);
  $('fullMode').querySelector('span').textContent = fulling ? L.fulling : L.full;
  // Elegida la app, los monitores aparecen como botones debajo de los modos.
  const screens = $('screens'); screens.innerHTML = '';
  screens.hidden = !(fulling && fullApp);
  if (fulling && fullApp) {
    status(L.pickScreen(fullApp.name));
    for (const sc of state.screens || []) {
      const b = document.createElement('button'); b.textContent = sc.name;
      b.onclick = () => { send('fullscreen', { id: fullApp.id, display: sc.id }); clearModes(); render(); };
      screens.appendChild(b);
    }
  } else if (fulling) status(L.pickFull);
  if (closing) status(L.pickClose);
  const armed = Date.now() - freeAllArmed < 4000;
  $('freeAll').classList.toggle('armed', armed);
  $('freeAll').querySelector('span').textContent = armed ? L.freeAllSure : L.freeAll;

  // La disposición del principal: azul, prendida. Mantener apretado restablece el ancho.
  const lay = $('layout'); lay.innerHTML = '';
  for (const b of state.layout || []) {
    const btn = document.createElement('button');
    btn.textContent = b.label; btn.title = L.resetTip; btn.className = b.on ? 'on' : '';
    // Su parte del ancho, debajo del nombre.
    const share = b.on && (state.widths || []).find(w => w.side === b.key);
    if (share) { const pct = document.createElement('small'); pct.textContent = `${share.pct} %`; btn.append(document.createElement('br'), pct); }
    btn.onclick = () => send('view', { key: b.key });
    holdToReset(btn);
    lay.appendChild(btn);
  }

  $('awake').classList.toggle('on', !!state.keepAwake);
  $('awake').querySelector('span').textContent = state.keepAwake ? L.awakeOn : L.awakeOff;
  $('rearrange').hidden = !state.canRearrange;
}

function holdToReset(btn) {
  let timer = null, held = false;
  btn.addEventListener('pointerdown', () => { held = false; timer = setTimeout(() => { held = true; send('resetWidth'); }, 700); });
  ['pointerup', 'pointerleave', 'pointercancel'].forEach(e => btn.addEventListener(e, () => clearTimeout(timer)));
  btn.addEventListener('click', e => { if (held) { e.stopImmediatePropagation(); held = false; } }, true);
  btn.addEventListener('contextmenu', e => e.preventDefault());
}

const findApp = id => [...state.monitors.flatMap(m => m.panels.flatMap(p => p.apps)), ...state.free].find(a => a.id === id);

$('focusTile').onclick = () => {
  if (moving) { if (picked.length === 1) { send('tap', { id: picked[0].id }); endMove(); } return; } // al foco, sólo una
  if (state && state.focus) send('tap', { id: state.focus.id });
};
$('previous').onclick = () => send('previous');
$('toPanel').onclick = () => send('toPanel');
$('freeAll').onclick = () => {
  if (Date.now() - freeAllArmed < 4000) { freeAllArmed = 0; send('freeAll'); render(); return; }
  freeAllArmed = Date.now(); render(); setTimeout(render, 4100);
};
$('awake').onclick = () => send('keepAwake');
$('mouse').onclick = () => send('mouseToFocus');
$('rearrange').onclick = () => send('rearrange');
$('minimize').onclick = () => { const on = !minimizing; clearModes(); minimizing = on; render(); };
$('close').onclick = () => { const on = !closing; clearModes(); closing = on; render(); };
$('fullMode').onclick = () => { const on = !fulling; clearModes(); fulling = on; render(); };
$('move').onclick = () => { const on = !moving; clearModes(); moving = on ? 'app' : null; render(); };
$('pin').onclick = () => { const on = !pinning; clearModes(); pinning = on; render(); };
// ⛶ entra y sale de pantalla completa; el icono dice qué hará.
const isFull = () => !!(document.fullscreenElement || document.webkitFullscreenElement);
$('full').onclick = () => {
  const d = document.documentElement;
  if (isFull()) (document.exitFullscreen || document.webkitExitFullscreen).call(document);
  else (d.requestFullscreen || d.webkitRequestFullscreen || (() => {})).call(d);
};
const fullIcon = () => { $('full').textContent = isFull() ? '🗗' : '⛶'; };
document.addEventListener('fullscreenchange', fullIcon);
document.addEventListener('webkitfullscreenchange', fullIcon);

function endMove() { moving = null; picked = []; status(''); render(); }

// --- Paneles ---------------------------------------------------------------------------------------------

function appButton(a) {
  const b = document.createElement('button');
  const away = ['Closed', 'InTray', 'OtherDesktop', 'Unmovable'].includes(a.state);
  const mark = { InFocus: ' ↑', Parked: ' ⏸', Detached: ' ↗', OtherDesktop: ' ⧉', InTray: ' ▴', Unmovable: ' 🛡' }[a.state] || '';
  b.className = 'app' + (away ? ' away' : '') + (a.state === 'InFocus' ? ' infocus' : '')
    + (state.foreground === a.id && a.state !== 'InFocus' && !anyMode() ? ' inuse' : '')
    + (a.tab === 'visible' ? ' tabvisible' : '')
    + (moving && canMove(a) && !isPicked(a) && (!picked.length || (a.panel || null) === pickedFrom()) ? ' pick' : '') + (isPicked(a) ? ' chosen' : '')
    + (pinning ? (a.canPin ? ' pinnable' + (a.pinned ? ' pinnedOn' : '') : ' away') : '')
    + (minimizing ? (canMinimize(a) ? ' minimizable' + (a.state === 'Parked' ? ' parked' : '') : ' away') : '')
    + (closing ? (canMove(a) ? ' closable' : ' away') : '')
    + (fulling ? (canMove(a) ? ' fullable' + (fullApp && fullApp.id === a.id ? ' chosen' : '') : ' away') : '');
  if (a.misfit) { b.title = L.noRoom(a.name, a.misfit); b.setAttribute('aria-label', b.title); }
  b.innerHTML = `${a.misfit ? '<span class="misfit">⚠</span>' : ''}${a.pinned ? '<span class="pin">📌</span>' : ''}${img(a.key, a.name)}<span>${esc(a.name + mark)}</span>`;
  b.onclick = e => {
    e.stopPropagation();
    if (pinning) { if (a.canPin) send('pin', { id: a.id }); return; }
    if (minimizing) { if (canMinimize(a)) { send('minimize', { id: a.id }); clearModes(); render(); } return; }
    if (closing) { if (canMove(a)) { send('close', { id: a.id }); clearModes(); render(); } return; }
    if (fulling) {
      if (!canMove(a)) return;
      const screens = state.screens || [];
      if (screens.length === 1) { send('fullscreen', { id: a.id, display: screens[0].id }); clearModes(); }
      else fullApp = fullApp && fullApp.id === a.id ? null : a;
      render();
      return;
    }
    if (moving) {
      // Elegidas, todo otro panel es el destino, también sus iconos: un panel lleno no deja hueco donde tocar. Lo
      // mismo con Libres. Las del mismo panel (o de Libres, si de ahí vienen) se suman o se quitan.
      if (picked.length && (a.panel || null) !== pickedFrom()) {
        if (a.panel) { moveTo(a.panel); return; }
        if (pickedFrom()) { moveTo('free'); return; }
      }
      if (!canMove(a)) return;
      picked = isPicked(a) ? picked.filter(x => x.id !== a.id) : [...picked, a];
      moving = picked.length ? 'panel' : 'app';
      render();
      return;
    }
    send('tap', { id: a.id });
  };
  return b;
}

const canMove = a => !['Closed', 'InTray', 'OtherDesktop', 'Unmovable'].includes(a.state);
const canMinimize = a => canMove(a) && !!a.panel;

// Los iconos no cambian de lugar: el PC ordena las pestañas con la visible primero, y al tocar una oculta se
// movería bajo el dedo. Como en el deck del PC (StableOrder), cada panel recuerda el orden en que vio sus apps;
// las nuevas van al final.
const panelOrder = {};
// Como el deck del PC: una app cerrada sólo se ve si está anclada; en el modo Anclar se ven todas, para anclarlas.
// El panel la sigue recordando (al abrirla vuelve a él); sólo no se muestra. Las de la bandeja sí: están corriendo.
const shown = a => a.state !== 'Closed' || a.pinned || pinning;

function stable(p) {
  const known = panelOrder[p.id] || [];
  const ordered = [...p.apps].sort((a, b) => {
    const ia = known.indexOf(a.id), ib = known.indexOf(b.id);
    return (ia < 0 ? Infinity : ia) - (ib < 0 ? Infinity : ib);
  });
  panelOrder[p.id] = ordered.map(a => a.id);
  return ordered;
}

// La cabecera de un panel, como en el deck del PC: ◀ ▶ si está en pestañas, y su presentación (la activa en azul).
function panelTools(p) {
  const tools = document.createElement('div'); tools.className = 'tools';
  const add = (text, title, on, click) => {
    const b = document.createElement('button'); b.textContent = text; b.title = title; b.setAttribute('aria-label', title);
    if (on) b.className = 'on';
    b.onclick = e => { e.stopPropagation(); if (!anyMode()) click(); };
    tools.appendChild(b);
  };
  // Apps que no caben aquí: un toque las elige para mover, y los paneles donde sí caben se encienden.
  const misfits = p.apps.filter(a => a.misfit);
  if (misfits.length && !anyMode()) {
    add('⚠', L.fixMisfit(misfits.map(a => L.noRoom(a.name, a.misfit)).join('. ')), false, () => { picked = misfits; moving = 'panel'; render(); });
    tools.lastChild.className = 'fix';
  }
  if (p.tabs > 1) {
    add('◀', L.prevTab, false, () => send('tabPrev', { panel: p.id }));
    add('▶', L.nextTab, false, () => send('tabNext', { panel: p.id }));
    tools.insertAdjacentHTML('beforeend', '<span class="gap"></span>');
  }
  const templates = [['Tiles', '▦', L.tiles], ['Stack', '⧉', L.stack], ['List', '☰', L.list]];
  if (p.canFill) templates.push(['Fill', '⛶', L.fill]);
  for (const [t, icon, name] of templates) add(icon, name, p.template === t, () => send('presentation', { panel: p.id, template: t }));
  return tools;
}

// En Mover…, «Todas» elige de un toque las apps del panel (y «Ninguna» las suelta). Sólo en el panel de donde
// salen las elegidas, o en todos si aún no hay ninguna.
function pickAll(p) {
  const tools = document.createElement('div'); tools.className = 'tools';
  const movable = p.apps.filter(a => canMove(a) && shown(a));
  if (movable.length < 2 || (picked.length && pickedFrom() !== p.id)) return tools;
  const every = movable.every(isPicked);
  const b = document.createElement('button'); b.className = 'pickAll' + (every ? ' on' : ''); b.textContent = every ? L.none : L.all;
  b.onclick = e => { e.stopPropagation(); picked = every ? [] : movable; moving = picked.length ? 'panel' : 'app'; render(); };
  tools.appendChild(b);
  return tools;
}

function panelCard(p) {
  const card = document.createElement('section');
  const other = moving === 'panel' && pickedFrom() !== p.id;
  const why = other ? whyNot(p.id) : null, target = other && !why;
  card.className = 'panel' + (p.off ? ' off' : '') + (target ? ' target' : '') + (why ? ' noroom' : '');
  const side = { Left: { es: 'izquierda', en: 'left' }, Right: { es: 'derecha', en: 'right' } }[p.side];
  const h3 = document.createElement('h3');
  h3.innerHTML = `<span class="title"><b>${esc(p.name.toUpperCase())}</b> <span>${side ? side[L === T.es ? 'es' : 'en'] : ''}</span></span>`;
  h3.appendChild(moving ? pickAll(p) : panelTools(p));
  card.appendChild(h3);
  const apps = document.createElement('div'); apps.className = 'apps';
  stable(p).filter(shown).forEach(a => apps.appendChild(appButton(a)));
  card.appendChild(apps);
  if (target) card.onclick = () => moveTo(p.id);
  if (why) card.insertAdjacentHTML('beforeend', `<div class="why"><span>${esc(why)}</span></div>`);
  return card;
}

function render() {
  if (!state) return;
  renderLeft();
  const box = $('monitors');
  box.hidden = pagesOpen; $('pagesView').hidden = !pagesOpen;
  box.innerHTML = '';
  for (const m of state.monitors) {
    const row = document.createElement('div'); row.className = 'monitor';
    if (state.monitors.length > 1) row.innerHTML = `<div class="mname${m.connected ? '' : ' gone'}">${esc(m.name)}</div>`;
    const panels = document.createElement('div'); panels.className = 'panels';
    // Una columna por lado, como en el monitor: dos paneles del mismo lado van uno arriba del otro.
    const sides = [];
    for (const p of m.panels) {
      let col = sides.find(c => c.side === p.side);
      if (!col) { col = { side: p.side, list: [] }; sides.push(col); }
      col.list.push(p);
    }
    for (const c of sides) {
      const col = document.createElement('div'); col.className = 'col';
      c.list.sort((a, b) => (a.slot === 'Lower') - (b.slot === 'Lower')).forEach(p => col.appendChild(panelCard(p)));
      panels.appendChild(col);
    }
    row.appendChild(panels); box.appendChild(row);
  }

  const free = $('free'); free.innerHTML = state.free.length ? '' : `<small>${esc(L.noFree)}</small>`;
  state.free.forEach(a => free.appendChild(appButton(a)));
  const freeCard = $('freeCard');
  const releasing = moving === 'panel' && !!pickedFrom();
  freeCard.classList.toggle('target', !!releasing);
  freeCard.onclick = releasing ? () => moveTo('free') : null;

  const pb = $('pagesBtn');
  pb.hidden = !state.pages && !pagesOpen;
  pb.classList.toggle('on', pagesOpen);
}

// --- Páginas ---------------------------------------------------------------------------------------------

$('pagesBtn').onclick = () => {
  pagesOpen = !pagesOpen; site = null;
  if (pagesOpen) { pages = null; renderPages(); send('pages'); }
  render();
};

function pageRow(p, label) {
  const row = document.createElement('div'); row.className = 'pageRow';
  const go = document.createElement('button'); go.className = 'go' + (p.active ? ' active' : '');
  go.textContent = label; go.title = p.where;
  go.onclick = () => { send('selectPage', { id: p.id }); pagesOpen = false; render(); };
  const x = document.createElement('button'); x.className = 'x'; x.textContent = '✕';
  x.onclick = () => { send('closePage', { id: p.id }); pages.list = pages.list.filter(q => q.id !== p.id); renderPages(); setTimeout(() => send('pages'), 600); };
  row.append(go, x);
  return row;
}

function renderPages() {
  const v = $('pagesView'); v.innerHTML = '';
  if (!pages) { v.innerHTML = `<small>${esc(L.loading)}</small>`; return; }
  if (!pages.list.length && !pages.privateWindows.length) { v.innerHTML = `<small>${esc(L.noPages)}</small>`; return; }
  if (site) {
    const head = document.createElement('div'); head.className = 'pagesHead';
    const back = document.createElement('button'); back.textContent = L.back; back.style.padding = '0 12px';
    back.onclick = () => { site = null; renderPages(); };
    const inSite = pages.list.filter(p => p.site === site);
    const all = document.createElement('button'); all.textContent = L.closeAll; all.style.padding = '0 12px'; all.style.color = '#e57373';
    all.onclick = () => { inSite.forEach(p => send('closePage', { id: p.id })); pages.list = pages.list.filter(p => p.site !== site); site = null; renderPages(); setTimeout(() => send('pages'), 900); };
    const title = document.createElement('b'); title.textContent = `${site} · ${inSite.length}`;
    head.append(back, title, all); v.appendChild(head);
    inSite.forEach(p => v.appendChild(pageRow(p, p.title)));
    return;
  }

  const groups = {};
  pages.list.filter(p => p.site).forEach(p => { (groups[p.site] = groups[p.site] || []).push(p); });
  const names = Object.keys(groups).sort((a, b) => groups[b].length - groups[a].length);
  if (names.length) {
    v.insertAdjacentHTML('beforeend', `<div class="section">${esc(L.sites)}</div>`);
    const grid = document.createElement('div'); grid.className = 'sites';
    names.forEach(n => {
      const b = document.createElement('button'); b.style.padding = '0 12px'; b.style.textAlign = 'left';
      b.innerHTML = `<b>${esc(n)}</b> <small>${groups[n].length} ›</small>`;
      b.onclick = () => { site = n; renderPages(); };
      grid.appendChild(b);
    });
    v.appendChild(grid);
  }

  const loose = pages.list.filter(p => !p.site);
  if (loose.length) {
    v.insertAdjacentHTML('beforeend', `<div class="section">${esc(L.loose)}</div>`);
    loose.forEach(p => v.appendChild(pageRow(p, p.title)));
  }

  if (pages.privateWindows.length) {
    v.insertAdjacentHTML('beforeend', `<div class="section">${esc(L.privateWindows)}</div>`);
    pages.privateWindows.forEach(w => {
      const b = document.createElement('button'); b.style.padding = '0 12px'; b.style.textAlign = 'left';
      b.textContent = `${L.privateWindow(w.tabs)} · ${w.where}`;
      b.onclick = () => { send('selectPage', { id: w.id }); pagesOpen = false; render(); };
      v.appendChild(b);
    });
  }
}

connect();
