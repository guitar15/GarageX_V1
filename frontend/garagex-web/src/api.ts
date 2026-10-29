/** File role: Shared browser API client for branch scope, CSRF, refresh and error handling. */
export class ApiError extends Error {
  constructor(public code: string, public status = 0) { super(code); }
}
export let branchId = '';
/** Update the branch header used for subsequent API requests. */
export function setBranch(id: string) { branchId = id; }
let refreshPromise: Promise<boolean> | undefined;
/** Fetch the CSRF token required for mutation requests. */
async function csrf(): Promise<string> {
  const response = await fetch('/api/auth/csrf', { credentials: 'same-origin', cache: 'no-store' });
  if (!response.ok) throw new ApiError('NETWORK_ERROR', response.status);
  const data = await response.json();
  if (typeof data.token !== 'string') throw new ApiError('NETWORK_ERROR');
  return data.token;
}
/** Rotate an expired session once across concurrent browser tabs. */
async function refresh(): Promise<boolean> {
  if (!refreshPromise) {
    const rotate = async () => {
      if ((await fetch('/api/auth/me', { cache: 'no-store', credentials: 'same-origin' })).ok) return true;
      return (await fetch('/api/auth/refresh', { method: 'POST', credentials: 'same-origin', headers: { 'X-CSRF-TOKEN': await csrf() } })).ok;
    };
    // Serialize across tabs so a legitimate concurrent refresh does not replay a consumed token.
    refreshPromise = (navigator.locks ? navigator.locks.request('garagex-refresh', rotate) : rotate()).finally(() => { refreshPromise = undefined; });
  }
  return refreshPromise;
}
export async function request<T>(path: string, method = 'GET', data?: unknown, signal?: AbortSignal): Promise<T> {
  const selectedBranch = branchId;
  const send = async () => {
    const headers: Record<string, string> = { 'Content-Type': 'application/json' };
    if (selectedBranch) headers['X-Branch-Id'] = selectedBranch;
    if (method !== 'GET') headers['X-CSRF-TOKEN'] = await csrf();
    if (selectedBranch !== branchId) throw new ApiError('SCOPE_CHANGED');
    return fetch(path, { method, headers, credentials: 'same-origin', cache: 'no-store', body: data === undefined ? undefined : JSON.stringify(data), signal: signal ?? AbortSignal.timeout(15000) });
  };
  let response = await send();
  if (response.status === 401 && !path.endsWith('/login') && !path.endsWith('/setup')) {
    if (await refresh()) response = await send();
  }
  if (!response.ok) {
    const problem = await response.json().catch(() => ({}));
    throw new ApiError(typeof problem.code === 'string' ? problem.code : response.status === 404 ? 'NOT_FOUND' : 'REQUEST_FAILED', response.status);
  }
  return response.status === 204 ? undefined as T : await response.json() as T;
}

/** Send import downloads/uploads with the current branch, CSRF token, session refresh, and JSON/blob response handling. */
export async function importRequest<T>(path:string, method:'GET'|'POST', form?:FormData):Promise<T> {
  const selectedBranch=branchId;
  const send=async()=>{
    const headers:Record<string,string>={'X-Branch-Id':selectedBranch};
    if(method==='POST')headers['X-CSRF-TOKEN']=await csrf();
    if(selectedBranch!==branchId)throw new ApiError('SCOPE_CHANGED');
    return fetch(path,{method,headers,body:form,credentials:'same-origin',cache:'no-store',signal:AbortSignal.timeout(15000)});
  };
  let response=await send();
  if(response.status===401&&await refresh())response=await send();
  if(!response.ok){const problem=await response.json().catch(()=>({}));throw new ApiError(typeof problem.code==='string'?problem.code:'REQUEST_FAILED',response.status);}
  return (response.headers.get('content-type')??'').includes('application/json')?await response.json() as T:await response.blob() as T;
}
