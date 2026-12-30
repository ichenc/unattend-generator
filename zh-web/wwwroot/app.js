'use strict';

const $ = (id) => document.getElementById(id);
const state = { options: null, scripts: [], components: [] };

// ---------- 初始化 ----------
async function init() {
  const response = await fetch('/api/options');
  state.options = await response.json();

  fillSelect($('displayLanguage'), state.options.displayLanguages, true);
  fillSelect($('locale'), state.options.locales, true);
  fillSelect($('keyboard'), state.options.keyboards, true);
  fillSelect($('geoLocation'), state.options.geoLocations, true);
  fillSelect($('secondaryLocale'), state.options.locales, false);
  fillSelect($('secondaryKeyboard'), state.options.keyboards, false);
  fillSelect($('tertiaryLocale'), state.options.locales, false);
  fillSelect($('tertiaryKeyboard'), state.options.keyboards, false);
  fillSelect($('timeZone'), state.options.timeZones, true);
  fillSelect($('diskEdition'), state.options.editions.filter((e) => e.visible !== false), true);
  fillSelect($('editionSelect'), state.options.editions.filter((e) => e.visible !== false), true);

  // 默认选中中文（中国），并按区域自动带出键盘与地理位置
  selectByValue($('displayLanguage'), 'zh-CN');
  selectByValue($('locale'), 'zh-Hans-CN');
  syncFromLocale('locale', 'keyboard', 'geoLocation');
  selectByValue($('timeZone'), 'China Standard Time');
  selectByValue($('editionSelect'), 'pro');
  selectByValue($('diskEdition'), 'pro');

  // 预装应用列表
  const list = $('bloatwareList');
  list.innerHTML = '';
  for (const item of state.options.bloatware) {
    const label = document.createElement('label');
    label.dataset.search = (item.name + ' ' + item.id).toLowerCase();
    const box = document.createElement('input');
    box.type = 'checkbox';
    box.value = item.id;
    const text = document.createElement('span');
    text.textContent = item.name + (item.steps ? `　（${item.steps}）` : '');
    label.appendChild(box);
    label.appendChild(text);
    list.appendChild(label);
  }

  $('bloatwareSearch').addEventListener('input', (event) => {
    const query = event.target.value.trim().toLowerCase();
    for (const label of list.children) {
      label.hidden = query.length > 0 && !label.dataset.search.includes(query);
    }
  });

  // 选择区域时自动带出对应的键盘布局与地理位置
  $('locale').addEventListener('change', () => syncFromLocale('locale', 'keyboard', 'geoLocation'));
  $('secondaryLocale').addEventListener('change', () => syncFromLocale('secondaryLocale', 'secondaryKeyboard', null));
  $('tertiaryLocale').addEventListener('change', () => syncFromLocale('tertiaryLocale', 'tertiaryKeyboard', null));

  // 账户模式联动
  for (const radio of document.querySelectorAll('input[name="accountMode"]')) {
    radio.addEventListener('change', updateAccountVisibility);
  }
  updateAccountVisibility();

  $('addScript').addEventListener('click', () => addScriptRow());
  $('addComponent').addEventListener('click', () => addComponentRow());

  for (const button of document.querySelectorAll('[data-preset]')) {
    button.addEventListener('click', () => applyPreset(button.dataset.preset));
  }

  $('generate').addEventListener('click', generate);
}

function fillSelect(select, items, includeEmpty) {
  select.innerHTML = '';
  if (includeEmpty) {
    const empty = document.createElement('option');
    empty.value = '';
    empty.textContent = '（不设置 / 交由安装程序决定）';
    select.appendChild(empty);
  }
  for (const item of items) {
    const option = document.createElement('option');
    option.value = item.id;
    option.textContent = item.name;
    select.appendChild(option);
  }
}

function syncFromLocale(localeId, keyboardId, geoId) {
  const value = $(localeId).value;
  if (!value) {
    return;
  }
  const locale = state.options.locales.find((l) => l.id === value);
  if (!locale) {
    return;
  }
  if (keyboardId) {
    // 简体中文/繁体中文的内置默认项指向的是繁体检索器，这里按简繁给出更合适的键盘
    let keyboard = locale.keyboard;
    if (locale.id.startsWith('zh-Hans')) {
      keyboard = '00000804';
    } else if (locale.id.startsWith('zh-Hant')) {
      keyboard = '00000404';
    }
    if (keyboard) {
      selectByValue($(keyboardId), keyboard);
    }
  }
  if (geoId && locale.geo) {
    selectByValue($(geoId), locale.geo);
  }
}

function selectByValue(select, value) {
  if (!value) {
    return;
  }
  const option = Array.from(select.options).find((o) => o.value === value);
  if (option) {
    select.value = value;
  }
}

function updateAccountVisibility() {
  const mode = document.querySelector('input[name="accountMode"]:checked').value;
  $('accountFields').hidden = mode !== 'unattended';
  $('autoLogonFields').hidden = mode !== 'unattended';
}

// ---------- 收集表单 ----------
function checked(name) {
  const box = document.querySelector(`input[name="${name}"]:checked`);
  return box ? box.value : null;
}

function collect() {
  const bloatware = [];
  for (const box of $('bloatwareList').querySelectorAll('input:checked')) {
    bloatware.push(box.value);
  }

  const architectures = [];
  for (const box of document.querySelectorAll('input[name="arch"]:checked')) {
    architectures.push(box.value);
  }

  const scripts = state.scripts
    .filter((s) => s.content.trim().length > 0)
    .map((s) => ({ phase: s.phase, type: s.type, content: s.content }));

  const components = state.components
    .filter((c) => c.xml.trim().length > 0 && c.component.trim().length > 0)
    .map((c) => ({ pass: c.pass, component: c.component, xml: c.xml }));

  return {
    language: {
      displayLanguage: $('displayLanguage').value,
      locale: $('locale').value,
      keyboard: $('keyboard').value,
      secondaryLocale: $('secondaryLocale').value,
      secondaryKeyboard: $('secondaryKeyboard').value,
      tertiaryLocale: $('tertiaryLocale').value,
      tertiaryKeyboard: $('tertiaryKeyboard').value,
      geoLocation: $('geoLocation').value,
    },
    timeZone: $('timeZone').value,
    account: {
      mode: checked('accountMode'),
      name: $('accountName').value,
      displayName: $('accountDisplayName').value,
      password: $('accountPassword').value,
      autoLogon: checked('autoLogon'),
    },
    computerName: {
      mode: checked('computerNameMode'),
      name: $('computerName').value,
    },
    password: {
      mode: $('passwordMode').value,
      maxAge: Number($('passwordMaxAge').value),
    },
    lockout: {
      mode: $('lockoutMode').value,
      threshold: Number($('lockoutThreshold').value),
      duration: Number($('lockoutDuration').value),
      window: Number($('lockoutWindow').value),
    },
    security: {
      bypassRequirementsCheck: $('secBypassRequirements').checked,
      bypassNetworkCheck: $('secBypassNetwork').checked,
      disableUac: $('secDisableUac').checked,
      disableSmartScreen: $('secDisableSmartScreen').checked,
      disableSac: $('secDisableSac').checked,
      disableCoreIsolation: $('secDisableCoreIsolation').checked,
      preventDeviceEncryption: $('secPreventDeviceEncryption').checked,
      enableLongPaths: $('secEnableLongPaths').checked,
      enableRemoteDesktop: $('secEnableRemoteDesktop').checked,
      allowPowerShellScripts: $('secAllowPowerShellScripts').checked,
      preventAutomaticReboot: $('secPreventAutomaticReboot').checked,
      disableAutomaticRestartSignOn: $('secDisableAutomaticRestartSignOn').checked,
      hardenSystemDriveAcl: $('secHardenSystemDriveAcl').checked,
      preventDeviceApps: $('secPreventDeviceApps').checked,
      disableWpbt: $('secDisableWpbt').checked,
      appLockerPolicyXml: $('secAppLockerXml').value,
    },
    optimizations: {
      taskbarSearch: $('optTaskbarSearch').value,
      leftTaskbar: $('optLeftTaskbar').checked,
      hideTaskViewButton: $('optHideTaskViewButton').checked,
      showFileExtensions: $('optShowFileExtensions').checked,
      showAllTrayIcons: $('optShowAllTrayIcons').checked,
      classicContextMenu: $('optClassicContextMenu').checked,
      disablePointerPrecision: $('optDisablePointerPrecision').checked,
      showEndTask: $('optShowEndTask').checked,
      hideInfoTip: $('optHideInfoTip').checked,
      deleteWindowsOld: $('optDeleteWindowsOld').checked,
      disableLastAccess: $('optDisableLastAccess').checked,
      deleteJunctions: $('optDeleteJunctions').checked,
      launchToThisPC: $('optLaunchToThisPC').checked,
      hideEdgeFre: $('optHideEdgeFre').checked,
      disableEdgeStartupBoost: $('optDisableEdgeStartupBoost').checked,
      makeEdgeUninstallable: $('optMakeEdgeUninstallable').checked,
      deleteEdgeDesktopIcon: $('optDeleteEdgeDesktopIcon').checked,
      enableProcessAudit: $('optEnableProcessAudit').checked,
      includeCommandLine: $('optEnableProcessAudit').checked,
      vBoxGuestAdditions: $('optVBoxGuestAdditions').checked,
      vmwareTools: $('optVMwareTools').checked,
      virtIoGuestTools: $('optVirtIoGuestTools').checked,
      parallelsTools: $('optParallelsTools').checked,
      hideFiles: $('optHideFiles').value,
      effects: $('optEffects').value,
      stickyKeys: $('optStickyKeys').value,
      deleteWindowsOld: $('optDeleteWindowsOld').checked,
      disableWindowsUpdate: false,
      disableFastStartup: false,
      disableSystemRestore: false,
      disableWidgets: false,
      turnOffSystemSounds: false,
      disableAppSuggestions: false,
      disableBingResults: false,
    },
    personalization: {
      colorMode: $('optColorMode').value,
      systemTheme: $('optSystemTheme').value,
      appsTheme: $('optAppsTheme').value,
      enableTransparency: $('optEnableTransparency').checked,
      accentColorOnStart: $('optAccentOnStart').checked,
      accentColorOnBorders: $('optAccentOnBorders').checked,
      accentColor: $('optAccentColor').value,
      wallpaperMode: $('optWallpaperMode').value,
      wallpaperColor: $('optWallpaperColor').value,
    },
    wifi: {
      enabled: $('wifiEnabled').checked,
      ssid: $('wifiSsid').value,
      password: $('wifiPassword').value,
      connectAutomatically: $('wifiAutoConnect').checked,
    },
    disk: {
      mode: checked('diskMode'),
      partitionLayout: $('diskPartitionLayout').value,
      recoveryMode: $('diskRecoveryMode').value,
      systemSize: Number($('diskSystemSize').value),
      recoverySize: Number($('diskRecoverySize').value),
      targetDiskMode: $('diskTargetMode').value,
      targetDiskIndex: Number($('diskTargetIndex').value),
      minSizeGiB: Number($('diskMinSize').value),
      maxSizeGiB: Number($('diskMaxSize').value),
      assertNoPartitions: $('diskAssertNoPartitions').checked,
      installFromMode: $('diskInstallFrom').value,
      edition: $('diskEdition').value,
      installIndex: Number($('diskInstallIndex').value),
      compactOs: $('diskCompactOs').checked,
      skipIntegrityCheck: $('diskSkipIntegrityCheck').checked,
      disable8Dot3Names: $('diskDisable8Dot3').checked,
      pauseBeforeFormatting: $('diskPauseBeforeFormatting').checked,
      pauseBeforeReboot: $('diskPauseBeforeReboot').checked,
      disableDefender: $('diskDisableDefender').checked,
      useConfigurationSet: $('diskUseConfigurationSet').checked,
    },
    edition: {
      mode: $('editionMode').value,
      edition: $('editionSelect').value,
      productKey: $('productKey').value,
    },
    bloatware,
    scripts,
    components,
    architectures,
    useNarrator: $('useNarrator').checked,
    hidePowerShellWindows: $('hidePowerShellWindows').checked,
    keepSensitiveFiles: $('keepSensitiveFiles').checked,
  };
}

// ---------- 自定义脚本 / 组件 ----------
function addScriptRow(preset = { phase: 'System', type: 'Ps1', content: '' }) {
  const row = document.createElement('div');
  row.className = 'row';
  row.innerHTML = `
    <select class="row-phase">
      <option value="System">System（system 上下文，创建账户前）</option>
      <option value="FirstLogon">FirstLogon（首次登录）</option>
      <option value="UserOnce">UserOnce（每位用户首次登录）</option>
      <option value="DefaultUser">DefaultUser（默认用户注册表）</option>
    </select>
    <select class="row-type">
      <option value="Ps1">PowerShell (.ps1)</option>
      <option value="Cmd">CMD (.cmd)</option>
      <option value="Reg">注册表 (.reg)</option>
      <option value="Vbs">VBScript (.vbs)</option>
    </select>
    <textarea class="row-content" rows="3" placeholder="脚本内容"></textarea>
    <button type="button" class="btn btn-danger row-remove">删除</button>`;
  row.querySelector('.row-phase').value = preset.phase;
  row.querySelector('.row-type').value = preset.type;
  row.querySelector('.row-content').value = preset.content;
  row.querySelector('.row-remove').addEventListener('click', () => {
    state.scripts = state.scripts.filter((s) => s.row !== row);
    row.remove();
  });
  $('scriptList').appendChild(row);
  state.scripts.push({ row, phase: preset.phase, type: preset.type, content: preset.content });
}

function addComponentRow() {
  const row = document.createElement('div');
  row.className = 'row';
  row.innerHTML = `
    <select class="row-pass"></select>
    <select class="row-component"></select>
    <textarea class="row-xml" rows="3" placeholder="&lt;Component&gt;…&lt;/Component&gt;"></textarea>
    <button type="button" class="btn btn-danger row-remove">删除</button>`;

  const passSelect = row.querySelector('.row-pass');
  for (const pass of state.options.passes) {
    const option = document.createElement('option');
    option.value = pass;
    option.textContent = pass;
    passSelect.appendChild(option);
  }
  passSelect.value = 'specialize';

  const compSelect = row.querySelector('.row-component');
  for (const component of state.options.components) {
    const option = document.createElement('option');
    option.value = component.id;
    option.textContent = component.id;
    compSelect.appendChild(option);
  }

  row.querySelector('.row-remove').addEventListener('click', () => {
    state.components = state.components.filter((c) => c.row !== row);
    row.remove();
  });

  $('componentList').appendChild(row);
  state.components.push({ row, pass: 'specialize', component: '', xml: '' });
}

// 读取动态行内容
function readDynamicRows() {
  for (const row of $('scriptList').children) {
    const entry = state.scripts.find((s) => s.row === row);
    if (!entry) {
      continue;
    }
    entry.phase = row.querySelector('.row-phase').value;
    entry.type = row.querySelector('.row-type').value;
    entry.content = row.querySelector('.row-content').value;
  }
  for (const row of $('componentList').children) {
    const entry = state.components.find((c) => c.row === row);
    if (!entry) {
      continue;
    }
    entry.pass = row.querySelector('.row-pass').value;
    entry.component = row.querySelector('.row-component').value;
    entry.xml = row.querySelector('.row-xml').value;
  }
}

// ---------- 生成 ----------
async function generate() {
  readDynamicRows();
  const status = $('status');
  status.textContent = '正在生成…';
  status.className = 'status';

  try {
    const response = await fetch('/api/generate', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(collect()),
    });

    const data = await response.json();
    if (!response.ok) {
      status.textContent = '生成失败：' + (data.error || '未知错误');
      status.className = 'status error';
      return;
    }

    status.textContent = `生成成功，共 ${data.bytes} 字节。把它放到安装 U 盘根目录即可自动安装。`;
    status.className = 'status ok';

    const summary = $('summary');
    summary.innerHTML = '';
    for (const line of data.summary) {
      const li = document.createElement('li');
      li.textContent = line;
      summary.appendChild(li);
    }

    $('preview').textContent = data.xml;

    const link = $('download');
    const blob = new Blob([data.xml], { type: 'application/xml' });
    link.href = URL.createObjectURL(blob);
    link.hidden = false;
  } catch (e) {
    status.textContent = '请求失败：' + e.message;
    status.className = 'status error';
  }
}

// ---------- 预设 ----------
function applyPreset(kind) {
  const set = (id, value) => {
    const el = $(id);
    if (!el) {
      return;
    }
    if (el.type === 'checkbox') {
      el.checked = value;
    } else {
      el.value = value;
    }
  };

  // 先复位
  for (const el of document.querySelectorAll('input[type="checkbox"]')) {
    el.checked = false;
  }
  set('secBypassRequirements', true);

  if (kind === 'minimal') {
    // 只保留必要配置，不做任何额外优化
  } else if (kind === 'local') {
    document.querySelector('input[name="accountMode"][value="unattended"]').checked = true;
    updateAccountVisibility();
    set('accountName', 'user');
    set('accountDisplayName', 'User');
    set('accountPassword', '');
    document.querySelector('input[name="autoLogon"][value="own"]').checked = true;
    set('optShowFileExtensions', true);
    set('optClassicContextMenu', true);
    set('optDisableWidgets', true);
  } else if (kind === 'privacy') {
    set('secDisableSmartScreen', true);
    set('secDisableSac', true);
    set('optDisableBingResults', true);
    set('optDisableAppSuggestions', true);
    set('optDisableWidgets', true);
    set('optDisableLastAccess', true);
    set('optShowAllTrayIcons', false);
    set('useNarrator', false);
  }
}

init();
