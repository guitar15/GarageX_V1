/** File role: Shared visual icons and GarageX wordmark rendering. */
const paths: Record<string, string> = {
  wrench: '<path d="M14 6a5 5 0 0 0-6 6L2 18a3 3 0 0 0 4 4l6-6a5 5 0 0 0 6-6l-4 2-2-2 2-4Z"/>',
  box: '<path d="m12 3 9 5v9l-9 5-9-5V8l9-5Zm-9 5 9 5 9-5M12 13v9M7.5 5.5l9 5"/>',
  cart: '<path d="M2 3h3l3 12h11l3-9H6M8 15l-1 3h13"/><circle cx="9" cy="21" r="1"/><circle cx="18" cy="21" r="1"/>',
  wallet: '<rect x="3" y="5" width="18" height="16" rx="2"/><path d="M3 7V4l14-2v3M21 11h-6v5h6"/><circle cx="17" cy="13.5" r=".5"/>',
  tag: '<path d="M3 3h8l10 10-8 8L3 11V3Z"/><circle cx="7.5" cy="7.5" r="1"/>',
  calendar: '<rect x="3" y="5" width="18" height="16" rx="2"/><path d="M7 2v6M17 2v6M3 11h18M7 15h3M14 15h3M7 18h3"/>',
  megaphone: '<path d="m3 10 15-6v16L3 14v-4Zm4 5 2 7h4l-2-6M21 8v8"/>',
  play: '<rect x="3" y="3" width="18" height="18" rx="4"/><path d="m10 8 6 4-6 4V8Z"/>',
  user: '<path d="M20 21v-2a7 7 0 0 0-14 0v2M13 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8Z"/>',
  users: '<path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2m20 0v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75"/><circle cx="9" cy="7" r="4"/>',
  lock: '<rect x="5" y="10" width="14" height="11" rx="2"/><path d="M8 10V6a4 4 0 0 1 8 0v4m-4 5v2"/>',
  building: '<path d="M3 21h18M5 21V3h10v18m0-12h5v12M8 7h3m-3 4h3m-3 4h3m-3 4h3m6-6h1m-1 4h1"/>',
  pin: '<path d="M20 10c0 6-8 12-8 12S4 16 4 10a8 8 0 1 1 16 0Z"/><circle cx="12" cy="10" r="2.5"/>',
  eye: '<path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12Z"/><circle cx="12" cy="12" r="3"/>',
  login: '<path d="M15 3h5v18h-5M3 12h12m-5-5 5 5-5 5"/>',
  key: '<circle cx="16" cy="8" r="5"/><path d="m12.5 11.5-9 9H1v-3l9-9M5 17l2 2"/>',
  car: '<path d="m5 7 2-4h10l2 4m-16 8V9a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2v6H3Zm2 0v4m14-4v4M6 11h2m8 0h2"/>',
  clipboard: '<rect x="5" y="4" width="14" height="18" rx="2"/><path d="M9 4V2h6v2M9 9h6m-6 4h6m-6 4h4"/>',
  chart: '<path d="M5 20v-6m7 6V9m7 11V3"/>',
  settings: '<path d="m9 3 1-2h4l1 2 3 2 2-.2 2 3-1 2v4l1 2-2 3-2-.2-3 2-1 2h-4l-1-2-3-2-2 .2-2-3 1-2v-4l-1-2 2-3 2 .2 3-2Z"/><circle cx="12" cy="12" r="3"/>',
  arrow: '<path d="M5 12h14m-5-5 5 5-5 5"/>',
  shield: '<path d="m12 2 9 4v6c0 6-9 10-9 10S3 18 3 12V6l9-4Z"/><path d="m8 12 3 3 5-6"/>',
  globe: '<circle cx="12" cy="12" r="10"/><ellipse cx="12" cy="12" rx="4" ry="10"/><path d="M2 12h20"/>',
};
/** Return the shared SVG icon for a named UI action. */
export function icon(name: string) {
  return `<svg class="gx-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${paths[name] ?? paths.settings}</svg>`;
}
/** Render the GarageX brand mark for light or dark surfaces. */
export function wordmark(light = false) {
  return `<span class="gx-wordmark${light ? ' gx-wordmark-light' : ''}" aria-label="GarageX">Garage<span class="gx-x">X</span></span>`;
}
