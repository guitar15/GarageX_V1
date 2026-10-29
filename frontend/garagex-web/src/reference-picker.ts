/** File role: Search dialog for scoped reference records. */
import { request } from './api';
/** Open a scoped reference search dialog and return the selected record. */
export async function pickReference(path:string,t:(key:string)=>string,esc:(value:unknown)=>string):Promise<{id:string;name:string;code:string;version?:string}|undefined> {
  const dialog=document.createElement('dialog');dialog.className='reference-dialog';document.body.append(dialog);
  let number=1,search='',loading=false,total=0;let rows:{id:string;name:string;code:string;version?:string}[]=[];
  const result=new Promise<{id:string;name:string;code:string;version?:string}|undefined>(resolve=>{
    dialog.addEventListener('close',()=>{resolve(undefined);dialog.remove();});
    dialog.addEventListener('click',event=>{const button=(event.target as HTMLElement).closest<HTMLButtonElement>('button');if(!button||loading)return;
      if(button.dataset.select){resolve(rows.find(x=>x.id===button.dataset.select));dialog.close();}
      if(button.dataset.action==='close')dialog.close();
      if(button.dataset.action==='previous'&&number>1){number--;void load();}
      if(button.dataset.action==='next'&&number*20<total){number++;void load();}
    });
    dialog.addEventListener('submit',event=>{event.preventDefault();if(loading)return;search=String(new FormData(event.target as HTMLFormElement).get('search')??'');number=1;void load();});
  });
  /** Refresh reference-search results inside the dialog. */
  async function load(){loading=true;dialog.innerHTML=`<h2>${esc(t('chooseReference'))}</h2><p role="status">${esc(t('loading'))}</p>`;
    try{type Ref={id:string;name?:string;code?:string;displayName?:string;userName?:string;version?:string;active?:boolean};const result=await request<{items:Ref[];total:number}|Ref[]>(`${path}?page=${number}&pageSize=20&search=${encodeURIComponent(search)}`);const matches=Array.isArray(result)?result.filter(x=>x.active!==false&&`${x.code??''} ${x.name??''}`.toLocaleLowerCase().includes(search.toLocaleLowerCase())):[];const data=Array.isArray(result)?{items:matches.slice((number-1)*20,number*20),total:matches.length}:result;total=data.total;rows=data.items.map(x=>({id:x.id,name:x.name??x.displayName??'',code:x.code??x.userName??'',version:x.version}));
      dialog.innerHTML=`<h2>${esc(t('chooseReference'))}</h2><form class="flex gap-2 my-4"><label class="field"><span>${esc(t('search'))}</span><input name="search" maxlength="80" value="${esc(search)}" /></label><button type="submit" class="secondary">${esc(t('search'))}</button></form><div class="reference-results">${rows.map(x=>`<button class="reference-option" type="button" data-select="${esc(x.id)}"><strong>${esc(x.code)}</strong> · ${esc(x.name)}</button>`).join('')||`<p>${esc(t('empty'))}</p>`}</div><p>${esc(t('total'))} ${total} · ${esc(t('page'))} ${number}</p><div class="flex flex-wrap gap-2 mt-4"><button type="button" class="secondary" data-action="previous" ${number<=1?'disabled':''}>${esc(t('previous'))}</button><button type="button" class="secondary" data-action="next" ${number*20>=total?'disabled':''}>${esc(t('next'))}</button><button type="button" class="secondary" data-action="close">${esc(t('cancel'))}</button></div>`;
    }catch{dialog.innerHTML=`<p role="alert">${esc(t('referenceFailed'))}</p><form><button type="submit" class="secondary">${esc(t('refresh'))}</button></form><button type="button" class="secondary" data-action="close">${esc(t('cancel'))}</button>`;}
    finally{loading=false;dialog.querySelector('input')?.focus();}
  }
  dialog.showModal();await load();return result;
}
