// Doplnky sablony modern: odkaz na GitHub a prepinac verzii.
// GitHub Pages ma kazdu hlavnu verziu vo vlastnom priecinku (v2/) a v koreni versions.json, ktory zapisuje
// workflow docs.yml: { "latest": "v2", "versions": [ { "folder": "v2", "version": "2.1.0" }, ... ] }.
// Lokalne (docfx serve) versions.json nie je a prepinac sa neukaze.

export default {
  iconLinks: [
    { icon: 'github', href: 'https://github.com/filif123/ExControls', title: 'GitHub' }
  ]
}

const rel = document.querySelector('meta[name="docfx:rel"]')?.content ?? ''
const versionRoot = new URL(rel || './', location.href)
const siteRoot = new URL('../', versionRoot)
const currentFolder = versionRoot.pathname.split('/').filter(Boolean).pop() ?? ''

collapseInheritedMembers()
selectScreenshotTab()
loadVersions()

// zalozky snimok (System / Light / Dark): posledna volba citatela, inak podla farebneho rezimu webu. Docfx zalozky
// inicializuje (triedy nav-link, obsluha kliku, ?tabs= v adrese) az po nacitani main.js - klik caka na inicializaciu
// a adresu s ?tabs= od citatela berie z navigacie, nie z location (tu uz moze byt ?tabs= od docfx)
function selectScreenshotTab() {
  const key = 'excontrols-screenshot-tab'
  const tabs = ['system', 'light', 'dark']
  document.addEventListener('click', e => {
    const tab = e.target.closest?.('a[role="tab"][data-tab]')
    if (e.isTrusted && tab && tabs.includes(tab.dataset.tab)) {
      try { localStorage.setItem(key, tab.dataset.tab) } catch { /* bez ulozenia volby */ }
    }
  })

  const navigation = performance.getEntriesByType('navigation')[0]?.name ?? location.href
  if (new URL(navigation).searchParams.has('tabs'))
    return

  let wanted = null
  try { wanted = localStorage.getItem(key) } catch { /* bez ulozenej volby */ }
  if (!tabs.includes(wanted))
    wanted = document.documentElement.getAttribute('data-bs-theme') === 'dark' ? 'dark' : 'light'

  const start = Date.now()
  const select = () => {
    const link = document.querySelector(`div.tabGroup a[role="tab"][data-tab="${wanted}"]`)
    if (!link)
      return
    if (!link.classList.contains('nav-link')) {
      if (Date.now() - start < 3000)
        setTimeout(select, 50)
      return
    }
    if (link.getAttribute('aria-selected') !== 'true')
      link.click()
  }
  select()
}

// prvky WinForms zdedia stovky clenov - zoznam je zbaleny, aby neprekryl vlastne cleny triedy
function collapseInheritedMembers() {
  for (const list of document.querySelectorAll('dl.typelist.inheritedMembers')) {
    const title = list.querySelector(':scope > dt')
    if (!title)
      continue

    const details = document.createElement('details')
    details.className = 'inherited-members'
    const summary = document.createElement('summary')
    summary.textContent = title.textContent
    list.before(details)
    details.append(summary, list)
    title.remove()
  }
}

async function loadVersions() {
  let data
  try {
    const response = await fetch(new URL('versions.json', siteRoot), { cache: 'no-cache' })
    if (!response.ok)
      return
    data = await response.json()
  } catch {
    return
  }

  const versions = Array.isArray(data?.versions) ? data.versions : []
  const current = versions.find(v => v.folder === currentFolder)
  if (!current)
    return

  addPicker(versions, current)
  if (data.latest && data.latest !== current.folder) {
    const latest = versions.find(v => v.folder === data.latest)
    if (latest)
      addOutdatedBanner(current, latest)
  }
}

function addPicker(versions, current) {
  const brand = document.querySelector('.navbar-brand')
  if (!brand)
    return

  const select = document.createElement('select')
  select.className = 'form-select form-select-sm version-picker'
  select.setAttribute('aria-label', 'Version')
  for (const v of versions) {
    const option = document.createElement('option')
    option.value = v.folder
    option.textContent = v.version
    option.selected = v === current
    select.append(option)
  }

  select.addEventListener('change', () => openVersion(select.value))
  brand.after(select)
}

function addOutdatedBanner(current, latest) {
  const article = document.querySelector('article')
  if (!article)
    return

  const banner = document.createElement('div')
  banner.className = 'alert alert-warning version-banner'
  banner.append(`This is the documentation of ExControls ${current.version}. The latest version is `)
  const link = document.createElement('a')
  link.href = new URL(`${latest.folder}/`, siteRoot).href
  link.textContent = latest.version
  link.addEventListener('click', e => {
    e.preventDefault()
    openVersion(latest.folder)
  })
  banner.append(link, '.')
  article.prepend(banner)
}

// rovnaka stranka v inej verzii, ak tam je - inak jej uvodna stranka
async function openVersion(folder) {
  const page = location.href.startsWith(versionRoot.href) ? location.href.substring(versionRoot.href.length) : ''
  const home = new URL(`${folder}/`, siteRoot)
  const target = new URL(page, home)
  try {
    const response = await fetch(new URL(target.pathname, target), { method: 'HEAD' })
    location.href = response.ok ? target.href : home.href
  } catch {
    location.href = home.href
  }
}
