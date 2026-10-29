/** File role: Permission-aware first-level navigation grouping. */
import { icon } from './design';
type Entry = { key: string; html: string };
const groupIcons=['wrench','car','box','wallet','megaphone','users','settings','play'];
const routeIcons:Record<string,string>={
  overview:'chart',workorders:'clipboard',services:'wrench',posDesk:'cart',billingDesk:'wallet',
  customers:'users',contacts:'user',vehicles:'car',brands:'car',vehicleModels:'car',vehicleTypes:'car',energyTypes:'car',tiers:'tag',
  items:'box',units:'box',conversions:'arrow',warehouses:'building',bins:'box',suppliers:'cart',supplierTerms:'clipboard',
  paymentChannels:'wallet',accounts:'wallet',periods:'calendar',accountMappings:'clipboard',taxes:'clipboard',credits:'wallet',
  cmsDesk:'megaphone',content:'globe',promotions:'tag',discounts:'tag',
  employees:'users',departments:'building',positions:'user',skills:'wrench',calendars:'calendar',calendarDays:'calendar',shifts:'calendar',leaveTypes:'calendar',otRules:'clipboard',compensationRules:'wallet',
  settings:'settings',company:'building',branches:'pin',users:'user',roles:'shield',approvals:'shield',menus:'clipboard',audit:'eye',demo:'play',importMaster:'arrow'
};
/** Choose the related icon for a route, with a safe default for custom routes. */
export const menuIcon=(key:string)=>routeIcons[key]??'clipboard';
const groups = [
  { th:'งานบริการและขาย', en:'Service & sales', keys:['workorders','services','posDesk','billingDesk'] },
  { th:'ลูกค้าและรถยนต์', en:'Customers & vehicles', keys:['customers','contacts','vehicles','brands','vehicleModels','vehicleTypes','energyTypes','tiers'] },
  { th:'คลังและจัดซื้อ', en:'Inventory & purchasing', keys:['items','units','conversions','warehouses','bins','suppliers','supplierTerms'] },
  { th:'การเงินและบัญชี', en:'Finance & accounting', keys:['paymentChannels','accounts','periods','accountMappings','taxes','credits'] },
  { th:'การตลาดและเนื้อหา', en:'Marketing & content', keys:['cmsDesk','content','promotions','discounts'] },
  { th:'บุคลากร', en:'People', keys:['employees','departments','positions','skills','calendars','calendarDays','shifts','leaveTypes','otRules','compensationRules'] },
  { th:'ตั้งค่าระบบ', en:'Administration', keys:['settings','importMaster','company','branches','users','roles','approvals','menus','audit'] },
  { th:'ระบบตัวอย่าง', en:'Demo workspace', keys:['demo'] }
];

// Entries have already passed the existing permission and configured-menu filters.
export function groupedNavigation(entries:Entry[], language:'th'|'en', active:string) {
  const home=entries.filter(x=>x.key==='overview').map(x=>x.html).join('');
  const known=new Set(['overview',...groups.flatMap(x=>x.keys)]);
  const sections=[...groups,{th:'เมนูอื่น ๆ',en:'Other',keys:entries.filter(x=>!known.has(x.key)).map(x=>x.key)}];
  return home+sections.map((group,index)=>{
    const children=group.keys.flatMap(key=>entries.filter(x=>x.key===key));
    if(!children.length)return '';
    return `<details class="nav-category nav-category-${index}" ${group.keys.includes(active)?'open':''}><summary><span class="nav-group-icon">${icon(groupIcons[index]??'clipboard')}</span><span class="nav-group-label">${group[language]}</span><small>${children.length}</small></summary><div class="nav-category-links">${children.map(x=>x.html).join('')}</div></details>`;
  }).join('');
}
